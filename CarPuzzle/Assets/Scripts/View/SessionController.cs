using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;

namespace CarMatch.View
{
    /// <summary>
    /// Plays one level: a tap goes to <see cref="GameSession.Pick"/>, and the events it returns are shown.
    /// A tapped car starts driving at once, so several cars can be on the road together, and flies on into
    /// its tray slot without stopping. Only the tray's bookkeeping (insert, clear) is played in tap order,
    /// because each car's slot was computed after the previous car (and its triple) went in.
    /// </summary>
    public sealed class SessionController : MonoBehaviour
    {
        public const float SecondsPerCell = 0.06f;
        public const float RoadToTraySeconds = 0.25f;
        /// <summary>When more cars are waiting for the tray, each one is played this much faster.</summary>
        public const float BusyPace = 0.6f;

        public event Action<GamePhase> Finished;

        public GameSession Session { get; private set; }

        private BoardView board;
        private TrayView tray;
        private readonly Queue<Turn> trayQueue = new Queue<Turn>();
        private bool trayBusy;

        private sealed class Turn
        {
            public CarView view;
            public int slotIndex;
            public CarColor? cleared;
            public GamePhase phase;
            public bool arrived;
        }

        public void Begin(GameSession session, BoardView board, TrayView tray)
        {
            Session = session;
            this.board = board;
            this.tray = tray;
            board.CarTapped += OnCarTapped;
            board.ApplyEyes(EyeSnapshot());
            tray.UpdateWarning();
        }

        private void OnCarTapped(CarView view)
        {
            if (Session.Phase != GamePhase.Playing) return;
            if (!Session.TryFind(view.Car, out _, out _)) return;
            var events = Session.Pick(view.Car);
            if (events == null)
            {
                view.Shake();
                Sfx.Buzz();
                return;
            }

            TurnEvent move = events[0];
            var driving = board.TakeCar(move.car);
            if (driving == null)
            {
                Debug.LogError($"SessionController: no view for {move.car}");
                return;
            }

            var turn = new Turn { view = driving, slotIndex = move.slotIndex, phase = Session.Phase };
            foreach (var e in events)
                if (e.type == TurnEventType.TripleCleared) turn.cleared = e.color;

            Drive(turn, move);
            StartCoroutine(ShowBoardChanges(events));
            trayQueue.Enqueue(turn);
            if (!trayBusy) StartCoroutine(PlayTray());
        }

        /// <summary>The car leaves its cell along the path the core computed and flies straight on to its tray slot.</summary>
        private void Drive(Turn turn, TurnEvent move)
        {
            var points = new List<Vector2>();
            int exitCol = move.col;
            if (move.path != null)
                foreach (var (r, c) in move.path)
                {
                    points.Add(board.CellPos(r, c));
                    exitCol = c;
                }
            points.Add(board.ExitPos(exitCol));
            turn.view.Drive(points, board.CellSize / SecondsPerCell,
                            tray.SlotPos(turn.slotIndex), tray.CarScale, RoadToTraySeconds,
                            () => turn.arrived = true);
        }

        /// <summary>Boxes open and tunnels release once the car has started moving off its cell.</summary>
        private IEnumerator ShowBoardChanges(List<TurnEvent> events)
        {
            yield return new WaitForSeconds(SecondsPerCell);
            for (int i = 1; i < events.Count; i++)
            {
                var e = events[i];
                if (e.type == TurnEventType.BoxOpened) board.OpenBox(e.row, e.col, e.car);
                else if (e.type == TurnEventType.TunnelReleased) board.ReleaseFromTunnel(e.tunnel, e.car, e.row, e.col);
            }
            board.ApplyEyes(EyeSnapshot());
        }

        private IEnumerator PlayTray()
        {
            trayBusy = true;
            while (trayQueue.Count > 0)
            {
                var turn = trayQueue.Peek();
                // The car is already flying to its slot by now; this only books it into the tray in tap order.
                while (!turn.arrived) yield return null;

                float pace = trayQueue.Count > 1 ? BusyPace : 1f;
                tray.Insert(turn.slotIndex, turn.view, RoadToTraySeconds);

                if (turn.cleared.HasValue)
                {
                    // Let the third car land so the triple is seen, then clear it before the next car is booked in.
                    while (turn.view != null && turn.view.IsMoving) yield return null;
                    Sfx.Pop();
                    float vanish = tray.ClearTriple(turn.cleared.Value);
                    yield return new WaitForSeconds(vanish * 0.5f * pace);
                }
                trayQueue.Dequeue();

                if (turn.phase != GamePhase.Playing)
                {
                    while (turn.view != null && turn.view.IsMoving) yield return null;
                    yield return new WaitForSeconds(0.35f);
                    trayBusy = false;
                    Finished?.Invoke(turn.phase);
                    yield break;
                }
            }
            trayBusy = false;
        }

        private HashSet<Car> EyeSnapshot()
        {
            var set = new HashSet<Car>();
            var b = Session.board;
            for (int r = 0; r < b.Rows; r++)
                for (int c = 0; c < b.Cols; c++)
                    if (b[r, c].type == CellType.Car && Session.HasEyes(r, c))
                        set.Add(b[r, c].car);
            return set;
        }
    }
}

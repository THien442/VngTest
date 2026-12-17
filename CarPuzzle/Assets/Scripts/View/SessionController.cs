using System;
using System.Collections;
using System.Collections.Generic;
using CarMatch.Core;
using UnityEngine;

namespace CarMatch.View
{
    public sealed class SessionController : MonoBehaviour
    {
        public const float SecondsPerCell = 0.06f;
        public const float RoadToTraySeconds = 0.25f;

        public event Action<GamePhase> Finished;

        public GameSession Session { get; private set; }

        private BoardView board;
        private TrayView tray;
        private readonly Queue<Turn> pending = new Queue<Turn>();
        private bool playing;

        private sealed class Turn
        {
            public List<TurnEvent> events;
            public HashSet<Car> eyes;
            public GamePhase phase;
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
            view.Interactable = false;
            pending.Enqueue(new Turn { events = events, eyes = EyeSnapshot(), phase = Session.Phase });
            if (!playing) StartCoroutine(PlayPending());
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

        private IEnumerator PlayPending()
        {
            playing = true;
            while (pending.Count > 0)
                yield return PlayTurn(pending.Dequeue());
            playing = false;
        }

        private IEnumerator PlayTurn(Turn turn)
        {
            float pace = pending.Count > 0 ? 0.6f : 1f;
            TurnEvent move = turn.events[0];
            var view = board.TakeCar(move.car);
            if (view == null)
            {
                Debug.LogError($"SessionController: no view for {move.car}");
                yield break;
            }

            var points = new List<Vector2>();
            int exitCol = move.col;
            if (move.path != null)
                foreach (var (r, c) in move.path)
                {
                    points.Add(board.CellPos(r, c));
                    exitCol = c;
                }
            points.Add(board.ExitPos(exitCol));

            bool driving = true;
            StartCoroutine(Track(view.Drive(points, board.CellSize / (SecondsPerCell * pace)), () => driving = false));
            yield return new WaitForSeconds(SecondsPerCell * pace);

            CarColor? cleared = null;
            for (int i = 1; i < turn.events.Count; i++)
            {
                var e = turn.events[i];
                switch (e.type)
                {
                    case TurnEventType.BoxOpened:
                        board.OpenBox(e.row, e.col, e.car);
                        break;
                    case TurnEventType.TunnelReleased:
                        board.ReleaseFromTunnel(e.tunnel, e.car, e.row, e.col);
                        break;
                    case TurnEventType.TripleCleared:
                        cleared = e.color;
                        break;
                }
            }

            while (driving) yield return null;

            float travel = RoadToTraySeconds * pace;
            tray.Insert(move.slotIndex, view, travel);
            yield return new WaitForSeconds(travel);

            if (cleared.HasValue)
            {
                Sfx.Pop();
                yield return new WaitForSeconds(tray.ClearTriple(cleared.Value));
            }

            board.ApplyEyes(turn.eyes);

            if (turn.phase != GamePhase.Playing)
            {
                yield return new WaitForSeconds(0.35f);
                Finished?.Invoke(turn.phase);
            }
        }

        private static IEnumerator Track(Coroutine routine, Action done)
        {
            yield return routine;
            done();
        }
    }
}

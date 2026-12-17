using System.Collections.Generic;

namespace CarMatch.Core
{
    public sealed class GameSession
    {
        public readonly Board board;
        public readonly Tray tray;
        private readonly int[] tunnelNext;
        public GamePhase Phase { get; private set; }
        public bool recordEvents;

        private readonly Tunnel[] tunnels;
        private readonly (int row, int col)[] tunnelFront;
        private readonly ExitPathFinder finder;

        private static readonly int[] DR = { -1, 1, 0, 0 };
        private static readonly int[] DC = { 0, 0, -1, 1 };

        public GameSession(Board board, Tunnel[] tunnels, (int row, int col)[] tunnelFront,
                           int trayCapacity, bool recordEvents = true)
        {
            this.board = board;
            this.tunnels = tunnels;
            this.tunnelFront = tunnelFront;
            this.recordEvents = recordEvents;
            tray = new Tray(trayCapacity);
            tunnelNext = new int[tunnels.Length];
            Phase = GamePhase.Playing;
            finder = new ExitPathFinder(board.Rows, board.Cols);

            for (int i = 0; i < tunnels.Length; i++)
            {
                var (fr, fc) = tunnelFront[i];
                if (board[fr, fc].type == CellType.Road)
                    TryRelease(i);
            }
            finder.Run(board);
        }

        private GameSession(GameSession src)
        {
            board = src.board.Clone();
            tray = src.tray.Clone();
            tunnelNext = (int[])src.tunnelNext.Clone();
            Phase = src.Phase;
            recordEvents = false;
            tunnels = src.tunnels;
            tunnelFront = src.tunnelFront;
            finder = src.finder.Clone();
        }

        public GameSession Clone() => new GameSession(this);

        public void ForcePhase(GamePhase phase) => Phase = phase;

        public IReadOnlyList<Tunnel> Tunnels => tunnels;
        public (int row, int col) TunnelFront(int index) => tunnelFront[index];
        public int TunnelRemaining(int index) => tunnels[index].cars.Length - tunnelNext[index];

        public int Dist(int row, int col) => finder.Dist(row, col);

        public bool HasEyes(int row, int col) =>
            board.InBounds(row, col) && board[row, col].type == CellType.Car && finder.HasEyes(row, col);

        public bool HasEyes(Car car) => TryFind(car, out int r, out int c) && finder.HasEyes(r, c);

        public bool TryFind(Car car, out int row, out int col)
        {
            for (row = 0; row < board.Rows; row++)
                for (col = 0; col < board.Cols; col++)
                    if (board[row, col].type == CellType.Car && board[row, col].car == car)
                        return true;
            row = col = -1;
            return false;
        }

        public List<TurnEvent> Pick(Car car)
        {
            if (Phase != GamePhase.Playing || car == null) return null;
            if (!TryFind(car, out int r, out int c) || !finder.HasEyes(r, c)) return null;

            var events = new List<TurnEvent>(recordEvents ? 4 : 0);
            (int, int)[] path = recordEvents ? finder.Path(r, c) : null;
            if (recordEvents) events.Add(null);

            board.Set(r, c, Cell.Road);

            for (int k = 0; k < 4; k++)
            {
                int nr = r + DR[k], nc = c + DC[k];
                if (!board.InBounds(nr, nc) || board[nr, nc].type != CellType.Box) continue;
                Car hidden = board[nr, nc].box.hidden;
                board.Set(nr, nc, Cell.OfCar(hidden));
                if (recordEvents) events.Add(TurnEvent.BoxOpened(nr, nc, hidden));
            }

            for (int i = 0; i < tunnels.Length; i++)
            {
                if (tunnelFront[i].row != r || tunnelFront[i].col != c) continue;
                Car released = TryRelease(i);
                if (released != null && recordEvents)
                    events.Add(TurnEvent.TunnelReleased(tunnels[i], released, r, c));
                break;
            }

            int slot = tray.Add(car, out bool cleared);
            if (recordEvents)
            {
                events[0] = TurnEvent.CarToTray(car, r, c, path, slot);
                if (cleared) events.Add(TurnEvent.TripleCleared(car.color));
            }

            if (tray.IsEmpty && BoardEmpty()) Phase = GamePhase.Won;
            else if (tray.IsFull) Phase = GamePhase.Lost;

            finder.Run(board);
            return events;
        }

        public bool BoardEmpty()
        {
            for (int i = 0; i < tunnels.Length; i++)
                if (tunnelNext[i] < tunnels[i].cars.Length) return false;
            for (int r = 0; r < board.Rows; r++)
                for (int c = 0; c < board.Cols; c++)
                {
                    var t = board[r, c].type;
                    if (t == CellType.Car || t == CellType.Box) return false;
                }
            return true;
        }

        private Car TryRelease(int i)
        {
            var t = tunnels[i];
            if (tunnelNext[i] >= t.cars.Length) return null;
            Car car = t.cars[tunnelNext[i]++];
            var (fr, fc) = tunnelFront[i];
            board.Set(fr, fc, Cell.OfCar(car));
            return car;
        }
    }
}

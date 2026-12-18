using System.Collections.Generic;

namespace CarMatch.Core
{
    public static class BoardParser
    {
        public const int MaxCars = 128;

        private static readonly int[] DR = { -1, 1, 0, 0 };
        private static readonly int[] DC = { 0, 0, -1, 1 };

        public static bool IsTunnelChar(char ch) => ch == '^' || ch == 'v' || ch == '<' || ch == '>';

        public static Dir TunnelDir(char ch) => ch switch
        {
            '^' => Dir.Up,
            'v' => Dir.Down,
            '<' => Dir.Left,
            _ => Dir.Right,
        };

        public static (int row, int col) Front(int row, int col, Dir dir) => dir switch
        {
            Dir.Up => (row - 1, col),
            Dir.Down => (row + 1, col),
            Dir.Left => (row, col - 1),
            _ => (row, col + 1),
        };

        public static GameSession Parse(string[] grid, string[] colors, TunnelData[] tunnels, int trayCapacity)
        {
            var errors = Validate(grid, colors, tunnels);
            if (colors == null) errors.Add(new BoardError(-1, -1, "colors is missing (level not colored yet)"));
            if (errors.Count > 0) throw new LevelDataException(errors);
            return Build(grid, colors, tunnels, trayCapacity, true);
        }

        // Builds the session without validating. colors may be null (every car is then red): Validate uses that to
        // play a structure-only board.
        private static GameSession Build(string[] grid, string[] colors, TunnelData[] tunnels, int trayCapacity,
                                         bool recordEvents)
        {
            tunnels ??= new TunnelData[0];

            int rows = grid.Length, cols = grid[0].Length;
            var cells = new Cell[rows, cols];
            int nextId = 0;
            var tunnelCells = new List<(int r, int c)>();

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    switch (ch)
                    {
                        case '.': cells[r, c] = Cell.Road; break;
                        case '#': cells[r, c] = Cell.Outside; break;
                        case 'C':
                            cells[r, c] = Cell.OfCar(new Car(nextId++, ColorAt(colors, r, c)));
                            break;
                        case '?':
                            cells[r, c] = Cell.OfBox(new MysteryBox(new Car(nextId++, ColorAt(colors, r, c))));
                            break;
                        default: tunnelCells.Add((r, c)); break;
                    }
                }

            var tunnelArr = new Tunnel[tunnelCells.Count];
            var fronts = new (int, int)[tunnelCells.Count];
            for (int i = 0; i < tunnelCells.Count; i++)
            {
                var (r, c) = tunnelCells[i];
                string s = FindTunnelData(tunnels, r, c).colors;
                var cars = new Car[s.Length];
                for (int k = 0; k < s.Length; k++)
                {
                    CarColors.TryParse(s[k], out var color);
                    cars[k] = new Car(nextId++, color);
                }
                Dir dir = TunnelDir(grid[r][c]);
                tunnelArr[i] = new Tunnel(i, cars, dir);
                cells[r, c] = Cell.OfTunnel(tunnelArr[i]);
                fronts[i] = Front(r, c, dir);
            }

            return new GameSession(new Board(cells), tunnelArr, fronts, trayCapacity, recordEvents);
        }

        private static CarColor ColorAt(string[] colors, int r, int c)
        {
            if (colors == null) return CarColor.Red;
            CarColors.TryParse(colors[r][c], out var color);
            return color;
        }

        private static TunnelData FindTunnelData(TunnelData[] tunnels, int r, int c)
        {
            foreach (var t in tunnels)
                if (t != null && t.row == r && t.col == c) return t;
            return null;
        }

        public static List<BoardError> Validate(string[] grid, string[] colors, TunnelData[] tunnels)
        {
            var errors = new List<BoardError>();
            tunnels ??= new TunnelData[0];

            if (grid == null || grid.Length == 0 || grid[0] == null || grid[0].Length == 0)
            {
                errors.Add(new BoardError(-1, -1, "grid is empty"));
                return errors;
            }
            int rows = grid.Length, cols = grid[0].Length;
            for (int r = 1; r < rows; r++)
                if (grid[r] == null || grid[r].Length != cols)
                    errors.Add(new BoardError(r, -1, $"length {grid[r]?.Length ?? 0} differs from row 0 ({cols})"));
            if (errors.Count > 0) return errors;

            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    if (ch != '.' && ch != 'C' && ch != '?' && ch != '#' && !IsTunnelChar(ch))
                        errors.Add(new BoardError(r, c, $"invalid character '{ch}'"));
                }
            if (errors.Count > 0) return errors;

            var fronts = new List<(int r, int c)>();
            var frontOwner = new Dictionary<(int, int), (int, int)>();
            int tunnelCars = 0;
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    if (!IsTunnelChar(grid[r][c])) continue;
                    int matches = 0;
                    TunnelData data = null;
                    foreach (var t in tunnels)
                        if (t != null && t.row == r && t.col == c) { matches++; data = t; }
                    if (matches == 0) errors.Add(new BoardError(r, c, "tunnel cell has no TunnelData"));
                    else if (matches > 1) errors.Add(new BoardError(r, c, $"tunnel cell has {matches} TunnelData"));
                    if (data != null)
                    {
                        if (string.IsNullOrEmpty(data.colors)) errors.Add(new BoardError(r, c, "tunnel has no cars"));
                        else tunnelCars += data.colors.Length;
                    }

                    var (fr, fc) = Front(r, c, TunnelDir(grid[r][c]));
                    if (fr < 0 || fr >= rows || fc < 0 || fc >= cols)
                        errors.Add(new BoardError(r, c, "tunnel front cell is outside the board"));
                    else if (grid[fr][fc] == '#')
                        errors.Add(new BoardError(r, c, $"tunnel front cell ({fr},{fc}) is a wall"));
                    else if (IsTunnelChar(grid[fr][fc]))
                        errors.Add(new BoardError(r, c, $"tunnel front cell ({fr},{fc}) is a tunnel"));
                    else if (frontOwner.TryGetValue((fr, fc), out var other))
                        errors.Add(new BoardError(r, c,
                            $"shares front cell ({fr},{fc}) with tunnel ({other.Item1},{other.Item2})"));
                    else
                    {
                        frontOwner[(fr, fc)] = (r, c);
                        fronts.Add((fr, fc));
                    }
                }
            foreach (var t in tunnels)
            {
                if (t == null) { errors.Add(new BoardError(-1, -1, "TunnelData null")); continue; }
                bool onTunnel = t.row >= 0 && t.row < rows && t.col >= 0 && t.col < cols
                                && IsTunnelChar(grid[t.row][t.col]);
                if (!onTunnel) errors.Add(new BoardError(t.row, t.col, "TunnelData is not on a tunnel cell"));
            }

            var cells = new Cell[rows, cols];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    cells[r, c] = ch == '#' ? Cell.Outside
                                : IsTunnelChar(ch) ? new Cell { type = CellType.Tunnel }
                                : Cell.Road;
                }
            var finder = new ExitPathFinder(rows, cols);
            finder.Run(new Board(cells));
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    if ((ch == 'C' || ch == '?') && !finder.HasEyes(r, c))
                        errors.Add(new BoardError(r, c, ch == 'C' ? "car cannot reach the exit" : "box cannot reach the exit"));
                }
            foreach (var (fr, fc) in fronts)
                if (!finder.HasEyes(fr, fc))
                    errors.Add(new BoardError(fr, fc, "tunnel front cell cannot reach the exit"));

            // A box opens when a car next to it is picked; an opened box is a car, so it can open the next box. Flood
            // from every car and every tunnel front cell (a released car stands there) through adjacent boxes: a box
            // the flood never reaches belongs to a chain that touches no car and never opens. A front cell that is
            // itself a box releases nothing until that box opens, so it is not a starting point.
            int gridCars = 0;
            var opened = new bool[rows, cols];
            var boxQueue = new Queue<(int, int)>();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    if (ch == 'C' || ch == '?') gridCars++;
                    if (ch == 'C') boxQueue.Enqueue((r, c));
                }
            foreach (var (fr, fc) in fronts)
                if (grid[fr][fc] != '?') boxQueue.Enqueue((fr, fc));
            while (boxQueue.Count > 0)
            {
                var (r, c) = boxQueue.Dequeue();
                for (int k = 0; k < 4; k++)
                {
                    int nr = r + DR[k], nc = c + DC[k];
                    if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                    if (grid[nr][nc] != '?' || opened[nr, nc]) continue;
                    opened[nr, nc] = true;
                    boxQueue.Enqueue((nr, nc));
                }
            }
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    if (grid[r][c] == '?' && !opened[r, c])
                        errors.Add(new BoardError(r, c, "box is not linked to any car or tunnel front cell (through adjacent boxes)"));

            if (errors.Count == 0) CheckEveryCarComesOut(grid, tunnels, gridCars + tunnelCars, errors);

            int total = gridCars + tunnelCars;
            if (total == 0) errors.Add(new BoardError(-1, -1, "level has no cars"));
            else if (total % 3 != 0) errors.Add(new BoardError(-1, -1, $"total car count {total} is not divisible by 3"));
            if (total > MaxCars) errors.Add(new BoardError(-1, -1, $"total car count {total} exceeds the limit of {MaxCars}"));

            if (colors != null) ValidateColors(grid, colors, tunnels, errors);
            return errors;
        }

        // A car only ever leaves the board, so picking one never blocks another: with a tray that never fills, any
        // order empties the board or none does. Play one such game; whatever is left can never come out, whatever
        // the player does (e.g. boxes that only touch other boxes).
        private static void CheckEveryCarComesOut(string[] grid, TunnelData[] tunnels, int totalCars,
                                                  List<BoardError> errors)
        {
            var session = Build(grid, null, tunnels, totalCars + 1, false);
            var board = session.board;
            bool picked = true;
            while (picked && session.Phase == GamePhase.Playing)
            {
                picked = false;
                for (int r = 0; r < board.Rows && !picked; r++)
                    for (int c = 0; c < board.Cols && !picked; c++)
                        if (session.HasEyes(r, c))
                        {
                            session.Pick(board[r, c].car);
                            picked = true;
                        }
            }
            for (int r = 0; r < board.Rows; r++)
                for (int c = 0; c < board.Cols; c++)
                {
                    var type = board[r, c].type;
                    if (type == CellType.Car) errors.Add(new BoardError(r, c, "car can never come out, even with an endless tray"));
                    else if (type == CellType.Box) errors.Add(new BoardError(r, c, "box can never be opened, even with an endless tray"));
                }
            int tunnel = 0; // Build numbers tunnels in row-major order of their cells
            for (int r = 0; r < board.Rows; r++)
                for (int c = 0; c < board.Cols; c++)
                {
                    if (!IsTunnelChar(grid[r][c])) continue;
                    int left = session.TunnelRemaining(tunnel++);
                    if (left > 0) errors.Add(new BoardError(r, c, $"tunnel keeps {left} car(s) that can never come out"));
                }
        }

        private static void ValidateColors(string[] grid, string[] colors, TunnelData[] tunnels, List<BoardError> errors)
        {
            int rows = grid.Length, cols = grid[0].Length;
            if (colors.Length != rows)
            {
                errors.Add(new BoardError(-1, -1, $"colors has {colors.Length} rows, grid has {rows}"));
                return;
            }
            bool sizeOk = true;
            for (int r = 0; r < rows; r++)
                if (colors[r] == null || colors[r].Length != cols)
                {
                    errors.Add(new BoardError(r, -1, $"colors length {colors[r]?.Length ?? 0}, grid length {cols}"));
                    sizeOk = false;
                }
            if (!sizeOk) return;

            var count = new int[6];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                {
                    char ch = grid[r][c];
                    if (ch != 'C' && ch != '?') continue;
                    if (CarColors.TryParse(colors[r][c], out var color)) count[(int)color]++;
                    else errors.Add(new BoardError(r, c, $"{(ch == 'C' ? "car" : "box")} cell has no valid color ('{colors[r][c]}')"));
                }
            foreach (var t in tunnels)
            {
                if (t == null || string.IsNullOrEmpty(t.colors)) continue;
                for (int k = 0; k < t.colors.Length; k++)
                {
                    if (CarColors.TryParse(t.colors[k], out var color)) count[(int)color]++;
                    else errors.Add(new BoardError(t.row, t.col, $"tunnel car {k} has no valid color ('{t.colors[k]}')"));
                }
            }
            for (int i = 0; i < count.Length; i++)
                if (count[i] % 3 != 0)
                    errors.Add(new BoardError(-1, -1, $"color {CarColors.ToChar((CarColor)i)} has {count[i]} cars, not divisible by 3"));
        }
    }
}

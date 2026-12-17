using System;
using System.Collections.Generic;
using System.Linq;
using CarMatch.Core;

namespace CarMatch.Tools
{
    /// <summary>
    /// Pure edits of a level's shape (grid + tunnels) for the Level Painter window.
    /// Every edit returns new arrays; tunnel colors become placeholders and must be recolored (C1).
    /// </summary>
    public static class LevelPainter
    {
        public const char Uncolored = '-';
        public const int MaxSize = 12;
        public const int MaxTunnelCars = 9;

        public static bool IsCarChar(char ch) => ch == 'C' || ch == '?';

        public static string[] NewGrid(int rows, int cols, char fill = '.')
        {
            var grid = new string[rows];
            for (int r = 0; r < rows; r++) grid[r] = new string(fill, cols);
            return grid;
        }

        /// <summary>Puts <paramref name="tool"/> on cell (r,c). A tunnel char gets a TunnelData of
        /// <paramref name="tunnelCars"/> placeholder cars; any other char removes the cell's TunnelData.</summary>
        public static (string[] grid, TunnelData[] tunnels) Paint(string[] grid, TunnelData[] tunnels,
                                                                  int r, int c, char tool, int tunnelCars = 3)
        {
            if (r < 0 || r >= grid.Length || c < 0 || c >= grid[r].Length)
                throw new ArgumentOutOfRangeException($"cell ({r},{c}) is outside the grid");
            var newGrid = (string[])grid.Clone();
            var row = newGrid[r].ToCharArray();
            row[c] = tool;
            newGrid[r] = new string(row);

            var list = (tunnels ?? new TunnelData[0]).Where(t => t != null && !(t.row == r && t.col == c))
                                                     .Select(Copy).ToList();
            if (BoardParser.IsTunnelChar(tool))
                list.Add(new TunnelData(r, c, new string(Uncolored, Math.Max(1, Math.Min(MaxTunnelCars, tunnelCars)))));
            return (newGrid, Sort(list));
        }

        /// <summary>Changes the board size, keeping the top-left part; new cells are walls.
        /// Tunnels outside the new size are dropped.</summary>
        public static (string[] grid, TunnelData[] tunnels) Resize(string[] grid, TunnelData[] tunnels, int rows, int cols)
        {
            rows = Math.Max(1, Math.Min(MaxSize, rows));
            cols = Math.Max(1, Math.Min(MaxSize, cols));
            var newGrid = new string[rows];
            for (int r = 0; r < rows; r++)
            {
                var row = new char[cols];
                for (int c = 0; c < cols; c++)
                    row[c] = grid != null && r < grid.Length && grid[r] != null && c < grid[r].Length ? grid[r][c] : '#';
                newGrid[r] = new string(row);
            }
            var kept = (tunnels ?? new TunnelData[0])
                .Where(t => t != null && t.row < rows && t.col < cols).Select(Copy).ToList();
            return (newGrid, Sort(kept));
        }

        /// <summary>Tunnels with their colors replaced by placeholders (same car count).</summary>
        public static TunnelData[] Uncolor(TunnelData[] tunnels) =>
            (tunnels ?? new TunnelData[0]).Where(t => t != null)
                .Select(t => new TunnelData(t.row, t.col, new string(Uncolored, t.colors?.Length ?? 0))).ToArray();

        /// <summary>True when colors match the grid's shape and every car cell has a color.</summary>
        public static bool IsColored(string[] grid, string[] colors, TunnelData[] tunnels)
        {
            if (grid == null || colors == null || colors.Length != grid.Length || colors.Length == 0) return false;
            for (int r = 0; r < grid.Length; r++)
            {
                if (colors[r] == null || colors[r].Length != grid[r].Length) return false;
                for (int c = 0; c < grid[r].Length; c++)
                    if (IsCarChar(grid[r][c]) && !CarColors.TryParse(colors[r][c], out _)) return false;
            }
            if (tunnels != null)
                foreach (var t in tunnels)
                    if (t?.colors != null && t.colors.Any(ch => !CarColors.TryParse(ch, out _))) return false;
            return true;
        }

        public static string[] Mirror(string[] grid)
        {
            var result = new string[grid.Length];
            for (int r = 0; r < grid.Length; r++)
            {
                var row = grid[r].ToCharArray();
                Array.Reverse(row);
                for (int c = 0; c < row.Length; c++)
                    row[c] = row[c] == '<' ? '>' : row[c] == '>' ? '<' : row[c];
                result[r] = new string(row);
            }
            return result;
        }

        public static TunnelData[] MirrorTunnels(TunnelData[] tunnels, int cols) =>
            Sort((tunnels ?? new TunnelData[0]).Where(t => t != null)
                .Select(t => new TunnelData(t.row, cols - 1 - t.col, t.colors)).ToList());

        private static TunnelData Copy(TunnelData t) => new TunnelData(t.row, t.col, t.colors);

        private static TunnelData[] Sort(List<TunnelData> list) =>
            list.OrderBy(t => t.row).ThenBy(t => t.col).ToArray();
    }
}

using CarMatch.Core;
using CarMatch.Data;

namespace CarMatch.Tools
{
    /// <summary>D1 for one tray size: can the level be won at all? Difficulty itself is the bot win rate (E2).</summary>
    public static class DifficultyMeter
    {
        public static SolveOutcome Winnable(LevelData level, int tray = WinRateMeter.DefaultTray,
                                            int maxStates = Solver.DefaultMaxStates) =>
            Winnable(level.grid, level.colors, level.tunnels, tray, maxStates);

        // Finding one winning order is the cheap direction: the search stops at the first win.
        public static SolveOutcome Winnable(string[] grid, string[] colors, TunnelData[] tunnels,
                                            int tray = WinRateMeter.DefaultTray, int maxStates = Solver.DefaultMaxStates) =>
            new Solver(maxStates).Solve(BoardParser.Parse(grid, colors, tunnels, tray)).outcome;

        /// <summary>A bot win is a winning order played out, so the solver only runs when the bot never won.</summary>
        public static SolveOutcome Check(string[] grid, string[] colors, TunnelData[] tunnels, float botWinRate,
                                         int tray = WinRateMeter.DefaultTray) =>
            botWinRate > 0f ? SolveOutcome.Won : Winnable(grid, colors, tunnels, tray);

        /// <summary>True only when a win was found. A solver that hit its state cap proved nothing: use <see cref="Check"/>.</summary>
        public static bool IsWinnable(string[] grid, string[] colors, TunnelData[] tunnels, float botWinRate,
                                      int tray = WinRateMeter.DefaultTray) =>
            Check(grid, colors, tunnels, botWinRate, tray) == SolveOutcome.Won;
    }
}

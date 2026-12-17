using CarMatch.Core;
using CarMatch.Data;

namespace CarMatch.Tools
{
    public readonly struct TrayPeakResult
    {
        public readonly int peak;
        public readonly bool capReached;
        public readonly int statesExpanded;

        public TrayPeakResult(int peak, bool capReached, int statesExpanded)
        {
            this.peak = peak;
            this.capReached = capReached;
            this.statesExpanded = statesExpanded;
        }

        public bool Found => peak > 0;
    }

    public static class DifficultyMeter
    {
        public const int MinTray = 3;
        public const int MaxTray = 7;

        public static TrayPeakResult TrayPeak(LevelData level, int maxStates = Solver.DefaultMaxStates) =>
            TrayPeak(level.grid, level.colors, level.tunnels, maxStates);

        public static TrayPeakResult TrayPeak(string[] grid, string[] colors, TunnelData[] tunnels,
                                              int maxStates = Solver.DefaultMaxStates)
        {
            var solver = new Solver(maxStates);
            int total = 0;
            for (int k = MinTray; k <= MaxTray; k++)
            {
                var result = solver.Solve(BoardParser.Parse(grid, colors, tunnels, k));
                total += result.statesExpanded;
                if (result.outcome == SolveOutcome.Won) return new TrayPeakResult(k, false, total);
                if (result.outcome == SolveOutcome.StateCapReached) return new TrayPeakResult(-1, true, total);
            }
            return new TrayPeakResult(-1, false, total);
        }
    }
}

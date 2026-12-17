using System;
using System.Collections.Generic;
using CarMatch.Core;

namespace CarMatch.Tools
{
    public sealed class ColorAssignment
    {
        public readonly int seed;
        public readonly string[] colors;
        public readonly TunnelData[] tunnels;

        public ColorAssignment(int seed, string[] colors, TunnelData[] tunnels)
        {
            this.seed = seed;
            this.colors = colors;
            this.tunnels = tunnels;
        }
    }

    public readonly struct ColorTrial
    {
        public readonly int seed;
        public readonly int peak;
        public readonly float winRate;

        public ColorTrial(int seed, int peak, float winRate)
        {
            this.seed = seed;
            this.peak = peak;
            this.winRate = winRate;
        }

        public bool WinRateMeasured => !float.IsNaN(winRate);
    }

    public sealed class ColorSearchResult
    {
        public readonly ColorAssignment best;
        public readonly ColorTrial bestTrial;
        public readonly IReadOnlyList<ColorTrial> trials;

        public ColorSearchResult(ColorAssignment best, ColorTrial bestTrial, IReadOnlyList<ColorTrial> trials)
        {
            this.best = best;
            this.bestTrial = bestTrial;
            this.trials = trials;
        }

        public bool Found => best != null;

        public int PeakMatches
        {
            get
            {
                int n = 0;
                foreach (var t in trials)
                    if (t.WinRateMeasured) n++;
                return n;
            }
        }
    }

    public static class ColorAssigner
    {
        public const int DefaultTries = 200;
        public const int MaxColors = 6;

        public static ColorAssignment Assign(string[] grid, TunnelData[] tunnels, int colorCount, int seed)
        {
            var structure = BoardParser.Validate(grid, null, tunnels);
            if (structure.Count > 0)
                throw new InvalidOperationException($"Board has {structure.Count} B1 error(s), first: {structure[0]}");

            int cars = CountCars(grid, tunnels);
            if (colorCount < 1 || colorCount > MaxColors)
                throw new ArgumentOutOfRangeException(nameof(colorCount), $"colorCount must be 1..{MaxColors}, got {colorCount}");
            if (cars / 3 < colorCount)
                throw new InvalidOperationException($"{cars} cars cannot hold {colorCount} colors in sets of 3");

            var pool = Pool(cars, colorCount);
            var rng = new Random(seed);
            for (int i = pool.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            int next = 0;
            var colors = new string[grid.Length];
            for (int r = 0; r < grid.Length; r++)
            {
                var row = grid[r].ToCharArray();
                for (int c = 0; c < row.Length; c++)
                    row[c] = row[c] == 'C' || row[c] == '?' ? pool[next++] : '.';
                colors[r] = new string(row);
            }

            var colored = new TunnelData[tunnels?.Length ?? 0];
            for (int t = 0; t < colored.Length; t++)
            {
                var src = tunnels[t];
                colored[t] = new TunnelData(src.row, src.col, new string(pool, next, src.colors.Length));
                next += src.colors.Length;
            }
            return new ColorAssignment(seed, colors, colored);
        }

        public static ColorSearchResult Search(string[] grid, TunnelData[] tunnels, int colorCount,
                                               int targetPeak, float targetWinRate,
                                               int tries = DefaultTries, int games = WinRateMeter.DefaultGames,
                                               Action<int> progress = null)
        {
            var trials = new List<ColorTrial>(tries);
            ColorAssignment best = null;
            ColorTrial bestTrial = default;
            float bestGap = float.MaxValue;
            for (int seed = 0; seed < tries; seed++)
            {
                progress?.Invoke(seed);
                var a = Assign(grid, tunnels, colorCount, seed);
                var peak = DifficultyMeter.TrayPeak(grid, a.colors, a.tunnels);
                if (!peak.Found || peak.peak != targetPeak)
                {
                    trials.Add(new ColorTrial(seed, peak.peak, float.NaN));
                    continue;
                }
                float rate = WinRateMeter.WinRate(grid, a.colors, a.tunnels, BotProfile.Mixed, games);
                var trial = new ColorTrial(seed, peak.peak, rate);
                trials.Add(trial);
                float gap = Math.Abs(rate - targetWinRate);
                if (gap < bestGap)
                {
                    bestGap = gap;
                    best = a;
                    bestTrial = trial;
                }
            }
            return new ColorSearchResult(best, bestTrial, trials);
        }

        public static int CountCars(string[] grid, TunnelData[] tunnels)
        {
            int n = 0;
            foreach (var row in grid)
                foreach (char ch in row)
                    if (ch == 'C' || ch == '?') n++;
            if (tunnels != null)
                foreach (var t in tunnels)
                    n += t.colors.Length;
            return n;
        }

        private static char[] Pool(int cars, int colorCount)
        {
            int sets = cars / 3;
            var pool = new char[cars];
            int next = 0;
            for (int k = 0; k < colorCount; k++)
            {
                int setsOfColor = sets / colorCount + (k < sets % colorCount ? 1 : 0);
                char ch = CarColors.ToChar((CarColor)k);
                for (int i = 0; i < setsOfColor * 3; i++) pool[next++] = ch;
            }
            return pool;
        }
    }
}

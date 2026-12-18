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
        /// <summary>Won: a bot or the solver found a winning order. Lost: proven unwinnable. StateCapReached: not decided.</summary>
        public readonly SolveOutcome outcome;
        public readonly float winRate;

        public ColorTrial(int seed, SolveOutcome outcome, float winRate)
        {
            this.seed = seed;
            this.outcome = outcome;
            this.winRate = winRate;
        }

        public ColorTrial(int seed, bool winnable, float winRate)
            : this(seed, winnable ? SolveOutcome.Won : SolveOutcome.Lost, winRate) { }

        public bool winnable => outcome == SolveOutcome.Won;
        public bool inconclusive => outcome == SolveOutcome.StateCapReached;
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

        public int Winnable
        {
            get
            {
                int n = 0;
                foreach (var t in trials)
                    if (t.winnable) n++;
                return n;
            }
        }

        /// <summary>Seeds the solver could not decide within its state cap (not the same as unwinnable).</summary>
        public int Inconclusive
        {
            get
            {
                int n = 0;
                foreach (var t in trials)
                    if (t.inconclusive) n++;
                return n;
            }
        }
    }

    public static class ColorAssigner
    {
        public const int DefaultTries = 200;
        public const int MaxColors = 6;
        public const int MaxThreads = 4;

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
                                               float targetWinRate,
                                               int tries = DefaultTries, int games = WinRateMeter.DefaultGames,
                                               Action<int> progress = null, bool parallel = true,
                                               int tray = WinRateMeter.DefaultTray)
        {
            // Seeds are independent, so they can run on all cores. Results are collected by seed and the best one
            // is picked in seed order, so the outcome is identical to a sequential run.
            var assignments = new ColorAssignment[tries];
            var measured = new ColorTrial[tries];
            if (parallel && tries > 1)
            {
                // More than ~4 threads stops helping in the Unity editor (allocation-heavy code contends on the GC).
                int threads = Math.Max(1, Math.Min(MaxThreads, Environment.ProcessorCount));
                var options = new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = threads };
                int done = 0;
                var work = System.Threading.Tasks.Task.Run(() =>
                    System.Threading.Tasks.Parallel.For(0, tries, options, seed =>
                    {
                        Evaluate(seed);
                        System.Threading.Interlocked.Increment(ref done);
                    }));
                // `progress` is called on the caller's thread only (Unity UI needs that).
                while (!work.IsCompleted)
                {
                    progress?.Invoke(System.Threading.Volatile.Read(ref done));
                    System.Threading.Thread.Sleep(50);
                }
                work.Wait();
            }
            else
            {
                for (int seed = 0; seed < tries; seed++)
                {
                    progress?.Invoke(seed);
                    Evaluate(seed);
                }
            }

            var trials = new List<ColorTrial>(tries);
            ColorAssignment best = null;
            ColorTrial bestTrial = default;
            float bestGap = float.MaxValue;
            for (int seed = 0; seed < tries; seed++)
            {
                var trial = measured[seed];
                trials.Add(trial);
                if (!trial.winnable) continue;
                float gap = Math.Abs(trial.winRate - targetWinRate);
                if (gap < bestGap)
                {
                    bestGap = gap;
                    best = assignments[seed];
                    bestTrial = trial;
                }
            }
            return new ColorSearchResult(best, bestTrial, trials);

            void Evaluate(int seed)
            {
                var a = Assign(grid, tunnels, colorCount, seed);
                float rate = WinRateMeter.WinRate(grid, a.colors, a.tunnels, BotProfile.Mixed, games, 0, tray);
                var outcome = DifficultyMeter.Check(grid, a.colors, a.tunnels, rate, tray);
                assignments[seed] = a;
                measured[seed] = new ColorTrial(seed, outcome, rate);
            }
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

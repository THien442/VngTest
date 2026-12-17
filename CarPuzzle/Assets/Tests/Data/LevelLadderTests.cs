using System.Collections.Generic;
using CarMatch.Core;
using NUnit.Framework;

namespace CarMatch.Data.Tests
{
    public class LevelLadderTests
    {
        private static LevelLadder ladder;
        private static GameConfig config;

        [OneTimeSetUp]
        public void Load()
        {
            ladder = LevelLadder.Load();
            config = GameConfig.Load();
        }

        private static IEnumerable<int> Indices()
        {
            for (int i = 0; i < 5; i++) yield return i;
        }

        [Test]
        public void ConfigMatchesRules()
        {
            Assert.IsNotNull(config);
            Assert.AreEqual(7, config.trayCapacity);
            Assert.AreEqual(5, config.maxLives);
            Assert.AreEqual(60, config.lifeRegenSeconds);
            Assert.AreEqual(100, config.startCoins);
            Assert.AreEqual(50, config.winCoins);
            Assert.AreEqual(20, config.loseCoins);
        }

        [Test]
        public void LadderHasFiveLevels()
        {
            Assert.IsNotNull(ladder);
            Assert.AreEqual(5, ladder.Count);
            for (int i = 0; i < ladder.Count; i++) Assert.IsNotNull(ladder[i].level, $"entry {i}");
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelIsValidAndParses(int index)
        {
            var level = ladder[index].level;
            var errors = level.Validate();
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.LessOrEqual(level.CarCount, 64);
            var session = level.CreateSession(config.trayCapacity);
            Assert.AreEqual(GamePhase.Playing, session.Phase);
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelMatchesColorTarget(int index)
        {
            var entry = ladder[index];
            var used = new HashSet<char>();
            var level = entry.level;
            for (int r = 0; r < level.grid.Length; r++)
                for (int c = 0; c < level.grid[r].Length; c++)
                    if (level.grid[r][c] == 'C' || level.grid[r][c] == '?') used.Add(level.colors[r][c]);
            foreach (var t in level.tunnels) foreach (char ch in t.colors) used.Add(ch);
            Assert.AreEqual(entry.colorCount, used.Count);
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelIsWinnableWithoutDeadEnd(int index)
        {
            var level = ladder[index].level;
            var search = new Search(level.CreateSession(config.trayCapacity));
            Assert.IsTrue(search.winnable, "level cannot be won");
            Assert.AreEqual(0, search.deadEnds, "level can reach a state with no movable car");
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelMatchesTrayPeakTarget(int index)
        {
            var entry = ladder[index];
            int peak = -1;
            for (int k = 3; k <= config.trayCapacity && peak < 0; k++)
                if (new Search(entry.level.CreateSession(k)).winnable) peak = k;
            Assert.AreEqual(entry.trayPeak, peak);
        }

        private sealed class Search
        {
            public bool winnable;
            public int deadEnds;
            private readonly Dictionary<ulong, bool> memo = new Dictionary<ulong, bool>();

            public Search(GameSession start)
            {
                start.recordEvents = false;
                winnable = Visit(start, 0UL);
            }

            private bool Visit(GameSession s, ulong key)
            {
                if (memo.TryGetValue(key, out bool known)) return known;
                bool win = false, any = false;
                for (int r = 0; r < s.board.Rows; r++)
                    for (int c = 0; c < s.board.Cols; c++)
                    {
                        if (!s.HasEyes(r, c)) continue;
                        any = true;
                        var car = s.board[r, c].car;
                        var next = s.Clone();
                        next.Pick(car);
                        ulong nextKey = key | (1UL << car.id);
                        if (next.Phase == GamePhase.Won) win = true;
                        else if (next.Phase == GamePhase.Playing && Visit(next, nextKey)) win = true;
                    }
                if (!any) deadEnds++;
                memo[key] = win;
                return win;
            }
        }
    }
}

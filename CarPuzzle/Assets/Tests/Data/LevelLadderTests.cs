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
            // Every level in the ladder, however many there are (at least 5 are required).
            var all = LevelLadder.Load();
            for (int i = 0; i < (all == null ? 0 : all.Count); i++) yield return i;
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
        public void LadderHasAtLeastFiveLevels()
        {
            Assert.IsNotNull(ladder);
            Assert.GreaterOrEqual(ladder.Count, 5);
            for (int i = 0; i < ladder.Count; i++) Assert.IsNotNull(ladder[i].level, $"entry {i}");
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelIsValidAndParses(int index)
        {
            var level = ladder[index].level;
            var errors = level.Validate();
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.LessOrEqual(level.CarCount, BoardParser.MaxCars);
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
    }
}

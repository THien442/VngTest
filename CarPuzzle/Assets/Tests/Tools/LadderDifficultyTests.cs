using System.Collections.Generic;
using CarMatch.Data;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class LadderDifficultyTests
    {
        private static LevelLadder ladder;
        private static GameConfig config;

        [OneTimeSetUp]
        public void Load()
        {
            ladder = LevelLadder.Load();
            config = GameConfig.Load();
            Assert.IsNotNull(ladder);
            Assert.IsNotNull(config);
        }

        private static IEnumerable<int> Indices()
        {
            // Every level in the ladder, however many there are (at least 5 are required).
            var all = LevelLadder.Load();
            for (int i = 0; i < (all == null ? 0 : all.Count); i++) yield return i;
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelIsWinnableWithGameTray(int index)
        {
            Assert.AreEqual(SolveOutcome.Won, DifficultyMeter.Winnable(ladder[index].level, config.trayCapacity));
        }

        [Test]
        public void ColorCountDoesNotDecrease()
        {
            Assert.GreaterOrEqual(ladder.Count, 5);
            for (int i = 1; i < ladder.Count; i++)
                Assert.GreaterOrEqual(ladder[i].colorCount, ladder[i - 1].colorCount, $"level {i + 1} has fewer colors");
        }
    }
}

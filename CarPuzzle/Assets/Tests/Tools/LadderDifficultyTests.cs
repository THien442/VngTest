using System.Collections.Generic;
using CarMatch.Data;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class LadderDifficultyTests
    {
        private static LevelLadder ladder;
        private static readonly Dictionary<int, TrayPeakResult> peaks = new Dictionary<int, TrayPeakResult>();

        [OneTimeSetUp]
        public void Load()
        {
            peaks.Clear();
            ladder = LevelLadder.Load();
            Assert.IsNotNull(ladder);
        }

        private static IEnumerable<int> Indices()
        {
            for (int i = 0; i < 5; i++) yield return i;
        }

        private static TrayPeakResult Peak(int index)
        {
            if (!peaks.TryGetValue(index, out var result))
            {
                result = DifficultyMeter.TrayPeak(ladder[index].level);
                peaks[index] = result;
            }
            return result;
        }

        [TestCaseSource(nameof(Indices))]
        public void LevelIsWinnableWithFullTray(int index)
        {
            var start = ladder[index].level.CreateSession(DifficultyMeter.MaxTray);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
        }

        [TestCaseSource(nameof(Indices))]
        public void TrayPeakFitsTray(int index)
        {
            var result = Peak(index);
            Assert.IsFalse(result.capReached, "state cap reached");
            Assert.IsTrue(result.Found, "level is not winnable with a full tray");
            Assert.LessOrEqual(result.peak, DifficultyMeter.MaxTray);
        }

        [Test]
        public void ColorCountDoesNotDecrease()
        {
            Assert.AreEqual(5, ladder.Count);
            for (int i = 1; i < ladder.Count; i++)
                Assert.GreaterOrEqual(ladder[i].colorCount, ladder[i - 1].colorCount, $"level {i + 1} has fewer colors");
        }
    }
}

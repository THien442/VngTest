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
        public void TrayPeakMatchesLadder(int index)
        {
            var result = Peak(index);
            Assert.IsFalse(result.capReached, "state cap reached");
            Assert.AreEqual(ladder[index].trayPeak, result.peak);
        }

        [Test]
        public void DifficultyIncreases()
        {
            Assert.AreEqual(5, ladder.Count);
            for (int i = 1; i < ladder.Count; i++)
            {
                var prev = ladder[i - 1];
                var cur = ladder[i];
                int prevPeak = Peak(i - 1).peak, curPeak = Peak(i).peak;
                Assert.GreaterOrEqual(cur.colorCount, prev.colorCount, $"level {i + 1} has fewer colors");
                Assert.GreaterOrEqual(curPeak, prevPeak, $"level {i + 1} has a lower tray peak");
                Assert.IsTrue(cur.colorCount > prev.colorCount || curPeak > prevPeak,
                    $"level {i + 1} is not harder than level {i}");
            }
        }
    }
}

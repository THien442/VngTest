using System.Collections.Generic;
using CarMatch.Core;
using CarMatch.Data;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class WinRateTests
    {
        private static readonly string[] OneColor = { "CCC", "CCC" };
        private static readonly string[] OneColorColors = { "RRR", "RRR" };

        private static readonly string[] Column = { "C", "C", "C", "C", "C", "C" };
        private static readonly string[] ColumnColors = { "R", "R", "G", "G", "R", "G" };

        [Test]
        public void AllPickableWinsAlways()
        {
            Assert.AreEqual(1f, WinRateMeter.WinRate(OneColor, OneColorColors, null, BotProfile.Mixed, 200, 0, 3));
            Assert.AreEqual(1f, WinRateMeter.WinRate(OneColor, OneColorColors, null, BotProfile.Random, 200, 0, 3));
        }

        [Test]
        public void ForcedFullTrayLosesAlways()
        {
            Assert.AreEqual(0f, WinRateMeter.WinRate(Column, ColumnColors, null, BotProfile.Mixed, 200, 0, 3));
            Assert.AreEqual(0f, WinRateMeter.WinRate(Column, ColumnColors, null, BotProfile.Random, 200, 0, 3));
        }

        [Test]
        public void SameSeedSameResult()
        {
            var grid = new[] { "C#C", "C#C", "C#C" };
            var colors = new[] { "G.G", "G.R", "R.R" };
            float a = WinRateMeter.WinRate(grid, colors, null, BotProfile.Mixed, 500, 7, 3);
            float b = WinRateMeter.WinRate(grid, colors, null, BotProfile.Mixed, 500, 7, 3);
            Assert.AreEqual(a, b);
            Assert.Greater(a, 0f);
            Assert.Less(a, 1f);
        }

        [Test]
        public void GreedyTakesTripleOverOthers()
        {
            var grid = new[] { "C#C", "C#C", "C#C" };
            var colors = new[] { "G.G", "G.R", "R.R" };
            var greedy = new BotProfile(1f, 0f, 0f, 3);
            var random = BotProfile.Random;
            Assert.GreaterOrEqual(WinRateMeter.WinRate(grid, colors, null, greedy, 500, 0, 3),
                                  WinRateMeter.WinRate(grid, colors, null, random, 500, 0, 3));
        }
    }

    public class LadderWinRateTests
    {
        private static LevelLadder ladder;
        private static readonly List<float> rates = new List<float>();

        [OneTimeSetUp]
        public void Measure()
        {
            ladder = LevelLadder.Load();
            rates.Clear();
            for (int i = 0; i < ladder.Count; i++)
            {
                var level = ladder[i].level;
                rates.Add(WinRateMeter.WinRate(level.CreateSession, BotProfile.Mixed));
            }
        }

        [Test]
        public void FirstLevelAlwaysWon()
        {
            Assert.AreEqual(1f, rates[0]);
        }

        [Test]
        public void WinRateDoesNotIncrease()
        {
            for (int i = 1; i < rates.Count; i++)
                Assert.LessOrEqual(rates[i], rates[i - 1],
                    $"level {i + 1} win rate {rates[i]:P1} is higher than level {i} ({rates[i - 1]:P1})");
        }
    }
}

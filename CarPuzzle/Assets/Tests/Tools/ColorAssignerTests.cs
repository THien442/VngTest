using CarMatch.Core;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class ColorAssignerTests
    {
        private static readonly string[] Grid = { "v#C", "C.?", "CCC" };

        private static TunnelData[] Tunnels() => new[] { new TunnelData(0, 0, "XXX") };

        [Test]
        public void SameSeedSameColors()
        {
            var a = ColorAssigner.Assign(Grid, Tunnels(), 3, 42);
            var b = ColorAssigner.Assign(Grid, Tunnels(), 3, 42);
            CollectionAssert.AreEqual(a.colors, b.colors);
            Assert.AreEqual(a.tunnels[0].colors, b.tunnels[0].colors);
        }

        [Test]
        public void DifferentSeedsGiveDifferentColorings()
        {
            var first = ColorAssigner.Assign(Grid, Tunnels(), 3, 0);
            bool differs = false;
            for (int seed = 1; seed < 20 && !differs; seed++)
            {
                var other = ColorAssigner.Assign(Grid, Tunnels(), 3, seed);
                differs = string.Join("|", other.colors) + other.tunnels[0].colors !=
                          string.Join("|", first.colors) + first.tunnels[0].colors;
            }
            Assert.IsTrue(differs);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(7)]
        public void EveryColorIsMultipleOfThree(int seed)
        {
            var a = ColorAssigner.Assign(Grid, Tunnels(), 3, seed);
            var count = new int[ColorAssigner.MaxColors];
            foreach (var row in a.colors)
                foreach (char ch in row)
                    if (CarColors.TryParse(ch, out var color)) count[(int)color]++;
            foreach (char ch in a.tunnels[0].colors)
                if (CarColors.TryParse(ch, out var color)) count[(int)color]++;
            int used = 0;
            foreach (int n in count)
            {
                Assert.AreEqual(0, n % 3);
                if (n > 0) used++;
            }
            Assert.AreEqual(3, used);
        }

        [TestCase(0)]
        [TestCase(5)]
        public void ResultPassesB1(int seed)
        {
            var a = ColorAssigner.Assign(Grid, Tunnels(), 3, seed);
            CollectionAssert.IsEmpty(BoardParser.Validate(Grid, a.colors, a.tunnels));
        }

        [Test]
        public void InvalidBoardIsRejected()
        {
            Assert.Throws<System.InvalidOperationException>(() =>
                ColorAssigner.Assign(new[] { "CC" }, null, 1, 0));
        }

        [Test]
        public void SearchKeepsSmallestSeedOnTie()
        {
            var grid = new[] { "CCCCCC" };
            var result = ColorAssigner.Search(grid, null, 2, 3, 1f, 5, 50);
            Assert.IsTrue(result.Found);
            Assert.AreEqual(0, result.best.seed);
            Assert.AreEqual(1f, result.bestTrial.winRate);
            Assert.AreEqual(5, result.PeakMatches);
        }
    }
}

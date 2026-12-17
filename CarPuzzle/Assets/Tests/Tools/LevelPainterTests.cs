using CarMatch.Core;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class LevelPainterTests
    {
        [Test]
        public void PaintChangesOnlyThatCell()
        {
            var grid = new[] { "...", "..." };
            var (g, t) = LevelPainter.Paint(grid, null, 1, 2, 'C');
            CollectionAssert.AreEqual(new[] { "...", "..C" }, g);
            CollectionAssert.AreEqual(new[] { "...", "..." }, grid, "input must not change");
            Assert.AreEqual(0, t.Length);
        }

        [Test]
        public void PaintTunnelAddsPlaceholderTunnelData()
        {
            var (g, t) = LevelPainter.Paint(new[] { "...", "..." }, null, 0, 1, 'v', 4);
            Assert.AreEqual(".v.", g[0]);
            Assert.AreEqual(1, t.Length);
            Assert.AreEqual((0, 1, "----"), (t[0].row, t[0].col, t[0].colors));
        }

        [Test]
        public void RepaintTunnelReplacesItsData()
        {
            var tunnels = new[] { new TunnelData(0, 1, "RGB") };
            var (_, t) = LevelPainter.Paint(new[] { ".v.", "..." }, tunnels, 0, 1, '>', 6);
            Assert.AreEqual(1, t.Length);
            Assert.AreEqual("------", t[0].colors);
        }

        [Test]
        public void PaintOverTunnelRemovesItsData()
        {
            var tunnels = new[] { new TunnelData(0, 1, "RGB"), new TunnelData(1, 0, "RRR") };
            var (_, t) = LevelPainter.Paint(new[] { ".v.", ">.." }, tunnels, 0, 1, '.');
            Assert.AreEqual(1, t.Length);
            Assert.AreEqual((1, 0), (t[0].row, t[0].col));
        }

        [Test]
        public void ResizeKeepsTopLeftAndFillsWalls()
        {
            var tunnels = new[] { new TunnelData(0, 2, "RGB") };
            var (g, t) = LevelPainter.Resize(new[] { "C.v", "CCC" }, tunnels, 3, 2);
            CollectionAssert.AreEqual(new[] { "C.", "CC", "##" }, g);
            Assert.AreEqual(0, t.Length, "tunnel at col 2 is cut off");
        }

        [Test]
        public void IsColoredNeedsEveryCarColored()
        {
            var grid = new[] { "C?", ".." };
            Assert.IsTrue(LevelPainter.IsColored(grid, new[] { "RG", ".." }, null));
            Assert.IsFalse(LevelPainter.IsColored(grid, new[] { "R.", ".." }, null));
            Assert.IsFalse(LevelPainter.IsColored(grid, new string[0], null));
            Assert.IsFalse(LevelPainter.IsColored(grid, new[] { "RG", ".." }, new[] { new TunnelData(1, 0, "--") }));
        }

        [Test]
        public void MirrorFlipsTunnelDirections()
        {
            CollectionAssert.AreEqual(new[] { ">.C", "v.<" }, LevelPainter.Mirror(new[] { "C.<", ">.v" }));
            var t = LevelPainter.MirrorTunnels(new[] { new TunnelData(1, 0, "RRR") }, 3);
            Assert.AreEqual((1, 2), (t[0].row, t[0].col));
        }

        [Test]
        public void PaintedBoardPassesValidation()
        {
            var (g, t) = LevelPainter.Resize(null, null, 2, 3);
            for (int c = 0; c < 3; c++) (g, t) = LevelPainter.Paint(g, t, 0, c, 'C');
            for (int c = 0; c < 3; c++) (g, t) = LevelPainter.Paint(g, t, 1, c, '.');
            CollectionAssert.IsEmpty(BoardParser.Validate(g, null, t));
        }
    }
}

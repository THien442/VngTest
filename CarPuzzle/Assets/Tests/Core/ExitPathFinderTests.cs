using NUnit.Framework;

namespace CarMatch.Core.Tests
{
    public class ExitPathFinderTests
    {
        private static ExitPathFinder Run(Board b)
        {
            var f = new ExitPathFinder(b.Rows, b.Cols);
            f.Run(b);
            return f;
        }

        [Test]
        public void A1_XeHangCuoi_CoMat()
        {
            var f = Run(TestUtil.MakeBoard("CCC"));
            Assert.IsTrue(f.HasEyes(0, 0));
            Assert.IsTrue(f.HasEyes(0, 1));
            Assert.IsTrue(f.HasEyes(0, 2));
        }

        [Test]
        public void A1_HangLoiRa_DistBang0()
        {
            var f = Run(TestUtil.MakeBoard("...", "..."));
            for (int c = 0; c < 3; c++)
            {
                Assert.AreEqual(0, f.Dist(2, c));
                Assert.AreEqual(1, f.Dist(1, c));
                Assert.AreEqual(2, f.Dist(0, c));
            }
        }

        [Test]
        public void A1_OTrongBiBitKin_KhongTinhLaMat()
        {
            var f = Run(TestUtil.MakeBoard(
                "#C#",
                "C.C",
                "#C#",
                "CC."));
            Assert.AreEqual(-1, f.Dist(1, 1));
            Assert.IsFalse(f.HasEyes(0, 1));
            Assert.IsFalse(f.HasEyes(1, 0));
            Assert.IsFalse(f.HasEyes(1, 2));
            Assert.IsFalse(f.HasEyes(2, 1));
            Assert.IsTrue(f.HasEyes(3, 0));
            Assert.IsTrue(f.HasEyes(3, 1));
        }

        [Test]
        public void A1_TuongChan_KhongCoMat()
        {
            var f = Run(TestUtil.MakeBoard(
                "C.",
                "##"));
            Assert.IsFalse(f.HasEyes(0, 0));
        }

        [Test]
        public void A2_XeSatLoiRa_PathRong()
        {
            var f = Run(TestUtil.MakeBoard("C"));
            Assert.AreEqual(0, f.Path(0, 0).Length);
        }

        [Test]
        public void A2_PathDiTheoDistGiamDan_DoDaiBangDistOKe()
        {
            var f = Run(TestUtil.MakeBoard(
                "C..",
                "##.",
                "..."));
            var p = f.Path(0, 0);
            CollectionAssert.AreEqual(new[] { (0, 1), (0, 2), (1, 2), (2, 2) }, p);
            Assert.AreEqual(f.Dist(0, 1), p.Length);
        }

        [Test]
        public void A2_BangNhau_UuTienTrenDuoiTraiPhai()
        {
            var f = Run(TestUtil.MakeBoard(
                ".C.",
                ".#.",
                "..."));
            CollectionAssert.AreEqual(new[] { (0, 0), (1, 0), (2, 0) }, f.Path(0, 1));
        }

        [Test]
        public void A2_ChonOKeDistNhoNhat()
        {
            var f = Run(TestUtil.MakeBoard(
                ".C",
                ".."));
            CollectionAssert.AreEqual(new[] { (1, 1) }, f.Path(0, 1));
        }

        [Test]
        public void A2_KhongCoMat_PathNull()
        {
            var f = Run(TestUtil.MakeBoard("C#", "C#"));
            Assert.IsNull(f.Path(0, 0));
        }
    }
}

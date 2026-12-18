using System.Linq;
using NUnit.Framework;

namespace CarMatch.Core.Tests
{
    public class BoardParserTests
    {
        private static System.Collections.Generic.List<BoardError> V(string[] grid, string[] colors = null, params TunnelData[] tunnels) =>
            BoardParser.Validate(grid, colors, tunnels);

        private static void AssertHasError(System.Collections.Generic.List<BoardError> errors, int row, int col, string contains)
        {
            Assert.IsTrue(errors.Any(e => e.row == row && e.col == col && e.message.Contains(contains)),
                $"Missing error ({row},{col}) '{contains}'. Got: {string.Join(" | ", errors)}");
        }

        [Test]
        public void ManHopLe_KhongLoi()
        {
            var errors = V(new[] { "?C<", "#.C", "C.." }, new[] { "GR.", "..R", "R.." }, new TunnelData(0, 2, "GG"));
            CollectionAssert.IsEmpty(errors);
        }

        [Test]
        public void ChuaTo_ColorsNull_BoQuaKiemMau()
        {
            var errors = V(new[] { "?C<", "C.C" }, null, new TunnelData(0, 2, "CC"));
            CollectionAssert.IsEmpty(errors);
        }

        [Test]
        public void HopChiKeHop_KhongBaoGioMo_TuChoi()
        {
            var errors = V(new[] { "CCC#???" }, new[] { "RRR.RRR" });
            AssertHasError(errors, 0, 4, "not linked to any car");
            AssertHasError(errors, 0, 5, "not linked to any car");
            AssertHasError(errors, 0, 6, "not linked to any car");
        }

        [Test]
        public void ChuoiHopNoiOTruocMiengHam_HopLe()
        {
            // The tunnel releases into the empty front cell; picking that car opens the chain.
            var errors = V(new[] { "??.<", "#..." }, null, new TunnelData(0, 3, "RRR"));
            Assert.IsFalse(errors.Any(e => e.message.Contains("not linked")), string.Join(" | ", errors));
        }

        [Test]
        public void ChuoiHopNoiVoiXe_HopLe()
        {
            CollectionAssert.IsEmpty(V(new[] { "CCC???" }, new[] { "RRRRRR" }));
        }

        [Test]
        public void HamBiHopKetChan_TuChoi()
        {
            // The tunnel's front cell is a box that only touches another box: nothing ever opens it, so the tunnel
            // never releases either. A box on the front cell is not a starting point of the box chain.
            var errors = V(new[] { "??<" }, null, new TunnelData(0, 2, "R"));
            AssertHasError(errors, 0, 0, "not linked to any car");
            AssertHasError(errors, 0, 1, "not linked to any car");
        }

        [Test]
        public void HangDaiNganKhacNhau()
        {
            AssertHasError(V(new[] { "CCC", "CC" }), 1, -1, "differs from row 0");
        }

        [Test]
        public void KyTuKhongHopLe()
        {
            AssertHasError(V(new[] { "CCX" }), 0, 2, "invalid character");
        }

        [Test]
        public void KhongCoXe()
        {
            AssertHasError(V(new[] { "..." }), -1, -1, "level has no cars");
        }

        [Test]
        public void HamKhongCoTunnelData()
        {
            AssertHasError(V(new[] { "CC>." }), 0, 2, "has no TunnelData");
        }

        [Test]
        public void TunnelDataKhongNamTrenHam()
        {
            AssertHasError(V(new[] { "CCC" }, null, new TunnelData(0, 1, "RRR")), 0, 1, "not on a tunnel cell");
        }

        [Test]
        public void HaiTunnelDataCungMotHam()
        {
            AssertHasError(V(new[] { ">." }, null, new TunnelData(0, 0, "RR"), new TunnelData(0, 0, "R")), 0, 0, "2 TunnelData");
        }

        [Test]
        public void HamKhongCoXe()
        {
            AssertHasError(V(new[] { "CCC>." }, null, new TunnelData(0, 3, "")), 0, 3, "tunnel has no cars");
        }

        [Test]
        public void OTruocMieng_NgoaiBai()
        {
            AssertHasError(V(new[] { "^CC" }, null, new TunnelData(0, 0, "R")), 0, 0, "outside the board");
            AssertHasError(V(new[] { "vCC" }, null, new TunnelData(0, 0, "R")), 0, 0, "outside the board");
        }

        [Test]
        public void OTruocMieng_LaTuong()
        {
            AssertHasError(V(new[] { "#<CC" }, null, new TunnelData(0, 1, "R")), 0, 1, "is a wall");
        }

        [Test]
        public void OTruocMieng_LaHam()
        {
            AssertHasError(V(new[] { "<<C" }, null, new TunnelData(0, 0, "R"), new TunnelData(0, 1, "R")), 0, 1, "is a tunnel");
        }

        [Test]
        public void HaiHamChungOTruocMieng()
        {
            AssertHasError(V(new[] { ">.<", "C.C" }, null, new TunnelData(0, 0, "R"), new TunnelData(0, 2, "R")),
                0, 2, "shares front cell (0,1)");
        }

        [Test]
        public void XeBiTuongBaoKin_KhongToiLoiRa()
        {
            AssertHasError(V(new[] { "C#", "##", "CC" }), 0, 0, "car cannot reach the exit");
        }

        [Test]
        public void HopBiHamVaTuongChan_KhongToiLoiRa()
        {
            var errors = V(new[] { "?C#", "^##", "C.C" }, null, new TunnelData(1, 0, "R"));
            AssertHasError(errors, 0, 0, "box cannot reach the exit");
        }

        [Test]
        public void OTruocMiengHam_KhongToiLoiRa()
        {
            var errors = V(new[] { ".#C", "^#C", "##C" }, null, new TunnelData(1, 0, "RRR"));
            AssertHasError(errors, 0, 0, "tunnel front cell cannot reach the exit");
        }

        [Test]
        public void HopKhongCoOKeHopLe()
        {
            AssertHasError(V(new[] { "?.C", "..C" }), 0, 0, "not linked to any car");
        }

        [Test]
        public void HopKeOTruocMiengHam_HopLe()
        {
            var errors = V(new[] { "?.<", "..." }, null, new TunnelData(0, 2, "RR"));
            Assert.IsFalse(errors.Any(e => e.message.Contains("not linked to any car")), string.Join(" | ", errors));
        }

        [Test]
        public void SoXeKhongChiaHetCho3()
        {
            AssertHasError(V(new[] { "CC>." }, null, new TunnelData(0, 2, "RR")), -1, -1, "4 is not divisible by 3");
        }

        [Test]
        public void Mau_ColorsKhacCo()
        {
            AssertHasError(V(new[] { "CCC" }, new[] { "RR" }), 0, -1, "colors length");
            AssertHasError(V(new[] { "CCC" }, new[] { "RRR", "RRR" }), -1, -1, "colors has 2 rows");
        }

        [Test]
        public void Mau_OXeThieuMau()
        {
            AssertHasError(V(new[] { "CC?" }, new[] { "RR." }), 0, 2, "box cell has no valid color");
        }

        [Test]
        public void Mau_XeTrongHamThieuMau()
        {
            AssertHasError(V(new[] { "CC>." }, new[] { "RR..", }, new TunnelData(0, 2, "X")), 0, 2, "tunnel car 0");
        }

        [Test]
        public void Mau_MoiMauPhaiChiaHetCho3()
        {
            AssertHasError(V(new[] { "CCCCCC" }, new[] { "RRRRGG" }), -1, -1, "color R has 4 cars");
            AssertHasError(V(new[] { "CCCCCC" }, new[] { "RRRRGG" }), -1, -1, "color G has 2 cars");
        }

        [Test]
        public void Parse_CoLoi_NemLevelDataException()
        {
            var ex = Assert.Throws<LevelDataException>(() => BoardParser.Parse(new[] { "CC" }, new[] { "RR" }, null, 7));
            Assert.IsNotEmpty(ex.errors);
        }

        [Test]
        public void Parse_ThieuColors_NemLevelDataException()
        {
            Assert.Throws<LevelDataException>(() => BoardParser.Parse(new[] { "CCC" }, null, null, 7));
        }

        [Test]
        public void Parse_IdTheoHangRoiToiHam_IndexHamTheoLuoi()
        {
            var s = BoardParser.Parse(
                new[] { "C?.", ".C<", "^.." },
                new[] { "RG.", ".B.", "..." },
                new[] { new TunnelData(2, 0, "GB"), new TunnelData(1, 2, "RRGB") }, 7);
            var cells = s.board;
            Assert.AreEqual(0, cells[0, 0].car.id);
            Assert.AreEqual(1, cells[0, 1].box.hidden.id);
            Assert.AreEqual(CarColor.Green, cells[0, 1].box.hidden.color);
            Assert.AreEqual(2, cells[1, 1].car.id);
            Assert.AreEqual(0, cells[1, 2].tunnel.index);
            Assert.AreEqual(1, cells[2, 0].tunnel.index);
            Assert.AreEqual(Dir.Left, cells[1, 2].tunnel.dir);
            Assert.AreEqual(Dir.Up, cells[2, 0].tunnel.dir);
            CollectionAssert.AreEqual(new[] { 3, 4, 5, 6 }, cells[1, 2].tunnel.Cars.Select(c => c.id));
            CollectionAssert.AreEqual(new[] { 7, 8 }, cells[2, 0].tunnel.Cars.Select(c => c.id));
            Assert.AreEqual(CarColor.Green, cells[2, 0].tunnel.Cars[0].color);
            Assert.AreEqual(7, s.tray.capacity);
        }
    }
}

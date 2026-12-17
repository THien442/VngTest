using NUnit.Framework;
using static CarMatch.Core.Tests.TestUtil;

namespace CarMatch.Core.Tests
{
    public class GameSessionTests
    {

        [Test]
        public void XeKhongCoMat_TuChoi_KhongDoiGi()
        {
            var s = Parse(
                new[] { "C", "C", "C" },
                new[] { "R", "R", "R" });
            Car top = CarAt(s, 0, 0);
            Assert.IsNull(s.Pick(top));
            Assert.AreSame(top, CarAt(s, 0, 0));
            Assert.AreEqual(0, s.tray.Count);
            Assert.AreEqual(GamePhase.Playing, s.Phase);
        }

        [Test]
        public void LayXe_OThanhDuong_XeVaoKhay_XeSauCoMat()
        {
            var s = Parse(
                new[] { "C", "C", "C" },
                new[] { "R", "R", "R" });
            Assert.IsFalse(s.HasEyes(1, 0));
            var ev = PickAt(s, 2, 0);
            Assert.AreEqual(1, ev.Count);
            Assert.AreEqual(TurnEventType.CarToTray, ev[0].type);
            Assert.AreEqual(0, ev[0].path.Length);
            Assert.AreEqual(0, ev[0].slotIndex);
            Assert.AreEqual(CellType.Road, s.board[2, 0].type);
            Assert.AreEqual(1, s.tray.Count);
            Assert.IsTrue(s.HasEyes(1, 0));
            CollectionAssert.AreEqual(new[] { (2, 0) }, PickAt(s, 1, 0)[0].path);
        }

        [Test]
        public void LayHet_Thang()
        {
            var s = Parse(new[] { "CCC" }, new[] { "RRR" });
            PickAt(s, 0, 0);
            PickAt(s, 0, 1);
            var ev = PickAt(s, 0, 2);
            Assert.AreEqual(TurnEventType.TripleCleared, ev[ev.Count - 1].type);
            Assert.AreEqual(GamePhase.Won, s.Phase);
        }

        [Test]
        public void KhayDay_Thua_SauDoTuChoi()
        {
            var s = Parse(new[] { "CCCCCCCCC" }, new[] { "RGBRGBRGB" }, capacity: 3);
            PickAt(s, 0, 0);
            PickAt(s, 0, 1);
            Assert.AreEqual(GamePhase.Playing, s.Phase);
            PickAt(s, 0, 2);
            Assert.AreEqual(GamePhase.Lost, s.Phase);
            Assert.IsNull(PickAt(s, 0, 3));
            Assert.AreEqual(3, s.tray.Count);
        }

        [Test]
        public void XeCuoiTaoBo3_KhiKhayGanDay_KhongThua()
        {
            var s = Parse(new[] { "CCCCCC" }, new[] { "RGRGRG" }, capacity: 3);
            PickAt(s, 0, 0); PickAt(s, 0, 1);
            PickAt(s, 0, 2);
            Assert.AreEqual(GamePhase.Lost, s.Phase);

            var s2 = Parse(new[] { "CCCCCC" }, new[] { "RRGRGG" }, capacity: 3);
            PickAt(s2, 0, 0); PickAt(s2, 0, 1);
            PickAt(s2, 0, 3);
            Assert.AreEqual(GamePhase.Playing, s2.Phase);
            Assert.AreEqual(0, s2.tray.Count);
        }

        [Test]
        public void Hop_MoKhiXeKeBiLay_KhongMoKhiXeCheo()
        {
            var s = Parse(
                new[] { "?.", "CC" },
                new[] { "R.", "RR" });
            var box = s.board[0, 0].box;
            var ev = PickAt(s, 1, 1);
            Assert.AreEqual(1, ev.Count);
            Assert.AreEqual(CellType.Box, s.board[0, 0].type);

            ev = PickAt(s, 1, 0);
            Assert.AreEqual(2, ev.Count);
            Assert.AreEqual(TurnEventType.BoxOpened, ev[1].type);
            Assert.AreEqual((0, 0), (ev[1].row, ev[1].col));
            Assert.AreSame(box.hidden, ev[1].car);
            Assert.AreEqual(CellType.Car, s.board[0, 0].type);
            Assert.AreSame(box.hidden, s.board[0, 0].car);

            PickAt(s, 0, 0);
            Assert.AreEqual(GamePhase.Won, s.Phase);
        }

        [Test]
        public void Hop_KhongPhanUngDayChuyen()
        {
            var s = Parse(
                new[] { "??", "C." },
                new[] { "RR", "R." });
            PickAt(s, 1, 0);
            Assert.AreEqual(CellType.Car, s.board[0, 0].type);
            Assert.AreEqual(CellType.Box, s.board[0, 1].type);
            PickAt(s, 0, 0);
            Assert.AreEqual(CellType.Car, s.board[0, 1].type);
        }

        [Test]
        public void Hop_MoCaKhiOVuaTrongBiHamLapNgay()
        {
            var s = Parse(
                new[] { "?C<", "#.C", "C.." },
                new[] { "GR.", "..R", "R.." },
                new[] { new TunnelData(0, 2, "GG") });
            PickAt(s, 2, 0);
            PickAt(s, 1, 2);
            Car picked = CarAt(s, 0, 1);
            var ev = PickAt(s, 0, 1);

            Assert.AreEqual(4, ev.Count);
            Assert.AreEqual(TurnEventType.CarToTray, ev[0].type);
            Assert.AreSame(picked, ev[0].car);
            Assert.AreEqual(2, ev[0].slotIndex);
            CollectionAssert.AreEqual(new[] { (1, 1), (2, 1) }, ev[0].path);
            Assert.AreEqual(TurnEventType.BoxOpened, ev[1].type);
            Assert.AreEqual(TurnEventType.TunnelReleased, ev[2].type);
            Assert.AreEqual((0, 1), (ev[2].row, ev[2].col));
            Assert.AreEqual(0, ev[2].tunnel.index);
            Assert.AreEqual(TurnEventType.TripleCleared, ev[3].type);
            Assert.AreEqual(CarColor.Red, ev[3].color);

            Assert.AreEqual(CellType.Car, s.board[0, 0].type);
            Assert.AreSame(ev[2].car, CarAt(s, 0, 1));
            Assert.AreEqual(1, s.TunnelRemaining(0));
            Assert.AreEqual(0, s.tray.Count);

            ev = PickAt(s, 0, 1);
            Assert.AreEqual(TurnEventType.TunnelReleased, ev[1].type);
            Assert.AreEqual(0, s.TunnelRemaining(0));
            PickAt(s, 0, 1);
            Assert.AreEqual(CellType.Road, s.board[0, 1].type);
            Assert.AreEqual(CellType.Tunnel, s.board[0, 2].type);
            PickAt(s, 0, 0);
            Assert.AreEqual(GamePhase.Won, s.Phase);
        }

        [Test]
        public void Ham_NhaNgayLucTaoVan_KhiOTruocMiengTrong()
        {
            var s = Parse(
                new[] { "..", ">." },
                new[] { "..", ".." },
                new[] { new TunnelData(1, 0, "RRR") });
            Assert.AreEqual(2, s.TunnelRemaining(0));
            Car first = CarAt(s, 1, 1);
            Assert.IsNotNull(first);
            Assert.AreSame(s.Tunnels[0].Cars[0], first);
            Assert.IsTrue(s.HasEyes(first));
        }

        [Test]
        public void Ham_NhaVaoOVuaTrong_DungThuTu_ChanDuongKhiHet()
        {
            var s = Parse(
                new[] { "C.", "^." },
                new[] { "R.", ".." },
                new[] { new TunnelData(1, 0, "RR") });
            Assert.AreEqual(2, s.TunnelRemaining(0));
            var t = s.Tunnels[0];
            PickAt(s, 0, 0);
            Assert.AreSame(t.Cars[0], CarAt(s, 0, 0));
            PickAt(s, 0, 0);
            Assert.AreSame(t.Cars[1], CarAt(s, 0, 0));
            Assert.AreEqual(0, s.TunnelRemaining(0));
            PickAt(s, 0, 0);
            Assert.AreEqual(GamePhase.Won, s.Phase);
            Assert.AreEqual(-1, s.Dist(1, 0));
        }

        [Test]
        public void RecordEventsTat_TraDanhSachRong_VanChoiDung()
        {
            var s = Parse(new[] { "CCC" }, new[] { "RRR" });
            s.recordEvents = false;
            var ev = PickAt(s, 0, 0);
            Assert.IsNotNull(ev);
            Assert.AreEqual(0, ev.Count);
            Assert.AreEqual(1, s.tray.Count);
        }

        [Test]
        public void Clone_DocLapVoiVanGoc()
        {
            var s = Parse(
                new[] { "?C<", "#.C", "C.." },
                new[] { "GR.", "..R", "R.." },
                new[] { new TunnelData(0, 2, "GG") });
            PickAt(s, 2, 0);
            var c = s.Clone();
            Assert.IsFalse(c.recordEvents);
            Assert.IsTrue(c.HasEyes(0, 1));

            PickAt(c, 1, 2);
            PickAt(c, 0, 1);

            Assert.AreEqual(1, s.tray.Count);
            Assert.AreEqual(CellType.Box, s.board[0, 0].type);
            Assert.AreEqual(CellType.Car, s.board[1, 2].type);
            Assert.AreEqual(2, s.TunnelRemaining(0));
            Assert.AreEqual(-1, s.Dist(1, 2));
            Assert.AreEqual(0, c.tray.Count);
            Assert.AreEqual(CellType.Car, c.board[0, 0].type);
            Assert.AreEqual(1, c.TunnelRemaining(0));
            Assert.AreSame(s.board[0, 0].box.hidden, c.board[0, 0].car);

            PickAt(s, 1, 2);
            Assert.AreEqual(2, s.tray.Count);
            Assert.AreEqual(0, c.tray.Count);
        }

        [Test]
        public void Clone_PhaDuocChep()
        {
            var s = Parse(new[] { "CCCCCCCCC" }, new[] { "RGBRGBRGB" }, capacity: 3);
            PickAt(s, 0, 0); PickAt(s, 0, 1); PickAt(s, 0, 2);
            Assert.AreEqual(GamePhase.Lost, s.Clone().Phase);
        }

        [Test]
        public void CarToTray_GhiOXuatPhat_KeCaKhiHamLapNgay()
        {
            var s = Parse(
                new[] { "...", ">C." },
                new[] { "...", ".R." },
                new[] { new TunnelData(1, 0, "RR") });
            var ev = PickAt(s, 1, 1);
            Assert.AreEqual(TurnEventType.CarToTray, ev[0].type);
            Assert.AreEqual((1, 1), (ev[0].row, ev[0].col));
            Assert.AreEqual(0, ev[0].path.Length);
            Assert.AreEqual(TurnEventType.TunnelReleased, ev[1].type);
            Assert.AreEqual((1, 1), (ev[1].row, ev[1].col));
        }

        [Test]
        public void ForcePhase_DatThangPha()
        {
            var s = Parse(new[] { "CCC" }, new[] { "RRR" });
            s.ForcePhase(GamePhase.Won);
            Assert.AreEqual(GamePhase.Won, s.Phase);
            Assert.IsNull(PickAt(s, 0, 0));
        }

        [Test]
        public void Board_ChepMangDauVao_SuaMangGocKhongAnhHuong()
        {
            var cells = new Cell[1, 1];
            cells[0, 0] = Cell.Road;
            var b = new Board(cells);
            cells[0, 0] = Cell.Outside;
            Assert.AreEqual(CellType.Road, b[0, 0].type);
        }

        [Test]
        public void Tunnel_ChepMangXe()
        {
            var cars = new[] { Red(0) };
            var t = new Tunnel(0, cars, Dir.Up);
            cars[0] = Red(1);
            Assert.AreEqual(0, t.Cars[0].id);
        }
    }
}

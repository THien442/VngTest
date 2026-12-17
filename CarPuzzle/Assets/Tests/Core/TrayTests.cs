using System.Linq;
using NUnit.Framework;
using static CarMatch.Core.Tests.TestUtil;

namespace CarMatch.Core.Tests
{
    public class TrayTests
    {
        [Test]
        public void ChuaCoMau_DungCuoi()
        {
            var t = new Tray(7);
            Assert.AreEqual(0, t.Add(Red(0), out _));
            Assert.AreEqual(1, t.Add(Green(1), out _));
            Assert.AreEqual(2, t.Add(Blue(2), out _));
        }

        [Test]
        public void CungMau_DungSauXeCungMauCuoi()
        {
            var t = new Tray(7);
            t.Add(Red(0), out _);
            t.Add(Green(1), out _);
            int slot = t.Add(Red(2), out bool cleared);
            Assert.AreEqual(1, slot);
            Assert.IsFalse(cleared);
            CollectionAssert.AreEqual(new[] { 0, 2, 1 }, t.Cars.Select(c => c.id));
        }

        [Test]
        public void DuBo3_Xoa_ConLaiDonTrai()
        {
            var t = new Tray(7);
            t.Add(Red(0), out _);
            t.Add(Green(1), out _);
            t.Add(Red(2), out _);
            t.Add(Blue(3), out _);
            int slot = t.Add(Red(4), out bool cleared);
            Assert.AreEqual(2, slot);
            Assert.IsTrue(cleared);
            CollectionAssert.AreEqual(new[] { 1, 3 }, t.Cars.Select(c => c.id));
        }

        [Test]
        public void XeThu7TaoBo3_VanXoa_KhongDay()
        {
            var t = new Tray(7);
            t.Add(Red(0), out _); t.Add(Red(1), out _);
            t.Add(Green(2), out _); t.Add(Green(3), out _);
            t.Add(Blue(4), out _); t.Add(Blue(5), out _);
            Assert.IsFalse(t.IsFull);
            t.Add(Green(6), out bool cleared);
            Assert.IsTrue(cleared);
            Assert.AreEqual(4, t.Count);
            Assert.IsFalse(t.IsFull);
        }

        [Test]
        public void Du7XeKhongBo3_Day()
        {
            var t = new Tray(7);
            t.Add(Red(0), out _); t.Add(Red(1), out _);
            t.Add(Green(2), out _); t.Add(Green(3), out _);
            t.Add(Blue(4), out _); t.Add(Blue(5), out _);
            t.Add(Yellow(6), out bool cleared);
            Assert.IsFalse(cleared);
            Assert.IsTrue(t.IsFull);
        }

        [Test]
        public void Clone_DocLap()
        {
            var t = new Tray(7);
            t.Add(Red(0), out _);
            var c = t.Clone();
            c.Add(Green(1), out _);
            Assert.AreEqual(1, t.Count);
            Assert.AreEqual(2, c.Count);
        }
    }
}

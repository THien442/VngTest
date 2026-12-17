using System.Linq;
using CarMatch.Core;
using NUnit.Framework;

namespace CarMatch.Tools.Tests
{
    public class SolverTests
    {
        private static GameSession Parse(string[] grid, string[] colors, int k, TunnelData[] tunnels = null) =>
            BoardParser.Parse(grid, colors, tunnels, k);

        private static void AssertOrderWins(GameSession start, SolveResult result)
        {
            var s = start.Clone();
            foreach (int id in result.winningOrder)
            {
                Car car = null;
                for (int r = 0; r < s.board.Rows && car == null; r++)
                    for (int c = 0; c < s.board.Cols && car == null; c++)
                        if (s.board[r, c].type == CellType.Car && s.board[r, c].car.id == id) car = s.board[r, c].car;
                Assert.IsNotNull(car, $"car {id} not on board");
                Assert.IsNotNull(s.Pick(car), $"car {id} could not be picked");
            }
            Assert.AreEqual(GamePhase.Won, s.Phase);
        }

        private static readonly string[] Column = { "C", "C", "C", "C", "C", "C" };
        private static readonly string[] ColumnColors = { "R", "R", "G", "G", "R", "G" };

        [Test]
        public void SingleTripleIsWon()
        {
            var start = Parse(new[] { "CCC" }, new[] { "RRR" }, 3);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
            Assert.AreEqual(3, result.winningOrder.Count);
            AssertOrderWins(start, result);
        }

        [Test]
        public void ForcedOrderNeedsFourSlots()
        {
            Assert.AreEqual(SolveOutcome.Lost, new Solver().Solve(Parse(Column, ColumnColors, 3)).outcome);
            var start = Parse(Column, ColumnColors, 4);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
            AssertOrderWins(start, result);
        }

        [Test]
        public void BacktracksFromFirstWrongChoice()
        {
            var grid = new[] { "C#C", "C#C", "C#C" };
            var colors = new[] { "G.G", "G.R", "R.R" };
            var start = Parse(grid, colors, 3);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
            Assert.Greater(result.statesExpanded, result.winningOrder.Count);
            AssertOrderWins(start, result);
        }

        [Test]
        public void OpensBoxes()
        {
            var start = Parse(new[] { "C", "?", "C" }, new[] { "R", "R", "R" }, 3);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
            AssertOrderWins(start, result);
        }

        [Test]
        public void ReleasesTunnelCars()
        {
            var grid = new[] { "v", "C" };
            var tunnels = new[] { new TunnelData { row = 0, col = 0, colors = "RR" } };
            var start = Parse(grid, new[] { ".", "R" }, 3, tunnels);
            var result = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, result.outcome);
            Assert.AreEqual(3, result.winningOrder.Count);
            AssertOrderWins(start, result);
        }

        [Test]
        public void StopsAtStateCap()
        {
            var result = new Solver(2).Solve(Parse(Column, ColumnColors, 4));
            Assert.AreEqual(SolveOutcome.StateCapReached, result.outcome);
            Assert.AreEqual(2, result.statesExpanded);
        }

        [Test]
        public void DoesNotChangeStartSession()
        {
            var start = Parse(Column, ColumnColors, 4);
            new Solver().Solve(start);
            Assert.AreEqual(GamePhase.Playing, start.Phase);
            Assert.AreEqual(0, start.tray.Count);
            Assert.AreEqual(CellType.Car, start.board[5, 0].type);
        }

        [Test]
        public void TrayPeakOfHandBoards()
        {
            Assert.AreEqual(3, DifficultyMeter.TrayPeak(new[] { "CCC" }, new[] { "RRR" }, null).peak);
            Assert.AreEqual(4, DifficultyMeter.TrayPeak(Column, ColumnColors, null).peak);
        }

        [Test]
        public void TrayPeakNotFoundAboveSeven()
        {
            var grid = Enumerable.Repeat("C", 36).ToArray();
            var colors = Enumerable.Range(0, 36).Select(i => "PRGBYO"[(36 - i) % 6].ToString()).ToArray();
            var result = DifficultyMeter.TrayPeak(grid, colors, null);
            Assert.IsFalse(result.Found);
            Assert.IsFalse(result.capReached);
        }

        [Test]
        public void ValidateRejectsMoreThan64Cars()
        {
            string row = new string('C', 66);
            var errors = BoardParser.Validate(new[] { row }, new[] { new string('R', 66) }, null);
            Assert.IsTrue(errors.Any(e => e.message.Contains("exceeds")), string.Join("\n", errors));
            Assert.IsEmpty(BoardParser.Validate(new[] { new string('C', 63) }, new[] { new string('R', 63) }, null));
        }
    }
}

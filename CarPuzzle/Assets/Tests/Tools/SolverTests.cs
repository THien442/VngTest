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
        public void WinnableAsksOneTray()
        {
            Assert.AreEqual(SolveOutcome.Won, DifficultyMeter.Winnable(new[] { "CCC" }, new[] { "RRR" }, null, 3));
            Assert.AreEqual(SolveOutcome.Lost, DifficultyMeter.Winnable(Column, ColumnColors, null, 3));
            Assert.AreEqual(SolveOutcome.Won, DifficultyMeter.Winnable(Column, ColumnColors, null, 4));
        }

        [Test]
        public void NotWinnableWithSevenSlots()
        {
            var grid = Enumerable.Repeat("C", 36).ToArray();
            var colors = Enumerable.Range(0, 36).Select(i => "PRGBYO"[(36 - i) % 6].ToString()).ToArray();
            Assert.AreEqual(SolveOutcome.Lost, DifficultyMeter.Winnable(grid, colors, null, 7));
        }

        [Test]
        public void BotWinSkipsTheSolver()
        {
            // A positive win rate is trusted as proof; zero falls back to the solver.
            Assert.IsTrue(DifficultyMeter.IsWinnable(Column, ColumnColors, null, 0.5f, 3));
            Assert.IsFalse(DifficultyMeter.IsWinnable(Column, ColumnColors, null, 0f, 3));
            Assert.IsTrue(DifficultyMeter.IsWinnable(Column, ColumnColors, null, 0f, 4));
        }

        [Test]
        public void CheckKeepsThreeOutcomes()
        {
            Assert.AreEqual(SolveOutcome.Won, DifficultyMeter.Check(Column, ColumnColors, null, 0.5f, 3));
            Assert.AreEqual(SolveOutcome.Lost, DifficultyMeter.Check(Column, ColumnColors, null, 0f, 3));
            Assert.AreEqual(SolveOutcome.Won, DifficultyMeter.Check(Column, ColumnColors, null, 0f, 4));
        }

        [Test]
        public void UndecidedTrialIsNeitherWinnableNorLost()
        {
            var trial = new ColorTrial(1, SolveOutcome.StateCapReached, 0f);
            Assert.IsFalse(trial.winnable);
            Assert.IsTrue(trial.inconclusive);
            Assert.IsFalse(new ColorTrial(2, false, 0f).inconclusive);
        }

        // Bottom row: 24 red cars, all free from the start. Left column: B, G, B, B, G, G (bottom to top), which must
        // come out in that order, so a tray of 3 fills up (B, G, B) and a tray of 4 wins.
        private static readonly string[] ManyFreeRedsGrid =
            Enumerable.Repeat("C" + new string('#', 23), 6).Append(new string('C', 24)).ToArray();
        private static readonly string[] ManyFreeRedsColors =
            "GGBBGB".Select(ch => ch + new string('.', 23)).Append(new string('R', 24)).ToArray();

        [Test]
        public void InterchangeableCarsAreTriedOnce()
        {
            // Without grouping same-colored free cars, proving tray 3 lost walks every subset of the 24 reds
            // and hits the 1,000,000 state cap.
            var result = new Solver().Solve(Parse(ManyFreeRedsGrid, ManyFreeRedsColors, 3));
            Assert.AreEqual(SolveOutcome.Lost, result.outcome);
            Assert.Less(result.statesExpanded, 1000);

            var start = Parse(ManyFreeRedsGrid, ManyFreeRedsColors, 4);
            var won = new Solver().Solve(start);
            Assert.AreEqual(SolveOutcome.Won, won.outcome);
            AssertOrderWins(start, won);
        }

        [Test]
        public void SolverHandlesMoreThan64Cars()
        {
            // 9 x 11 = 99 cars, 33 per color, colors laid out in diagonal stripes.
            var grid = Enumerable.Repeat(new string('C', 11), 9).ToArray();
            var colors = Enumerable.Range(0, 9)
                .Select(r => new string(Enumerable.Range(0, 11).Select(c => "RGB"[(r + c) % 3]).ToArray())).ToArray();
            Assert.IsEmpty(BoardParser.Validate(grid, colors, null));
            var start = Parse(grid, colors, 5);
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var result = new Solver().Solve(start);
            UnityEngine.Debug.Log($"99 cars: {result.outcome}, {result.statesExpanded} states, {watch.ElapsedMilliseconds} ms");
            Assert.AreNotEqual(SolveOutcome.Lost, result.outcome);
            if (result.outcome == SolveOutcome.Won) AssertOrderWins(start, result);
        }

        [Test]
        public void ValidateRejectsMoreThan128Cars()
        {
            string row = new string('C', 129);
            var errors = BoardParser.Validate(new[] { row }, new[] { new string('R', 129) }, null);
            Assert.IsTrue(errors.Any(e => e.message.Contains("exceeds")), string.Join("\n", errors));
            Assert.IsEmpty(BoardParser.Validate(new[] { new string('C', 66) }, new[] { new string('R', 66) }, null));
        }
    }
}

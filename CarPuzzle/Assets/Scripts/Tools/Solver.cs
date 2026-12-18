using System.Collections.Generic;
using CarMatch.Core;

namespace CarMatch.Tools
{
    public enum SolveOutcome { Won, Lost, StateCapReached }

    public readonly struct SolveResult
    {
        public readonly SolveOutcome outcome;
        public readonly int statesExpanded;
        public readonly IReadOnlyList<int> winningOrder;

        public SolveResult(SolveOutcome outcome, int statesExpanded, IReadOnlyList<int> winningOrder)
        {
            this.outcome = outcome;
            this.statesExpanded = statesExpanded;
            this.winningOrder = winningOrder;
        }
    }

    public sealed class Solver
    {
        public const int DefaultMaxStates = 1_000_000;

        private readonly int maxStates;
        private readonly HashSet<CarSetKey> deadStates = new HashSet<CarSetKey>();
        private readonly List<int> order = new List<int>();
        private int statesExpanded;
        private bool capReached;

        public Solver(int maxStates = DefaultMaxStates)
        {
            this.maxStates = maxStates;
        }

        public SolveResult Solve(GameSession start)
        {
            deadStates.Clear();
            order.Clear();
            statesExpanded = 0;
            capReached = false;

            if (start.Phase == GamePhase.Won)
                return new SolveResult(SolveOutcome.Won, 0, new int[0]);
            if (start.Phase == GamePhase.Lost)
                return new SolveResult(SolveOutcome.Lost, 0, null);

            var root = start.Clone();
            bool won = Visit(root, default);
            if (won) return new SolveResult(SolveOutcome.Won, statesExpanded, order.ToArray());
            return new SolveResult(capReached ? SolveOutcome.StateCapReached : SolveOutcome.Lost, statesExpanded, null);
        }

        private bool Visit(GameSession state, CarSetKey key)
        {
            foreach (var car in MovableCars(state))
            {
                var childKey = key.With(car.id);
                if (deadStates.Contains(childKey)) continue;
                if (statesExpanded >= maxStates)
                {
                    capReached = true;
                    return false;
                }
                statesExpanded++;

                var child = state.Clone();
                child.Pick(car);
                order.Add(car.id);
                if (child.Phase == GamePhase.Won) return true;
                if (child.Phase == GamePhase.Playing && Visit(child, childKey)) return true;
                order.RemoveAt(order.Count - 1);
                if (capReached) return false;
                deadStates.Add(childKey);
            }
            return false;
        }

        private static readonly int ColorCount = System.Enum.GetValues(typeof(CarColor)).Length;
        private static readonly int[] DR = { -1, 1, 0, 0 };
        private static readonly int[] DC = { 0, 0, -1, 1 };

        // Picking an "inert" car changes nothing but the tray: it opens no box, releases no tunnel car and gives no
        // other car its eyes. Two inert cars of the same color are interchangeable (either one leads to the same
        // future), so only the first of each color is tried. On a board with many free cars of one color this cuts
        // the search from every subset of those cars down to how many of them were taken.
        private static List<Car> MovableCars(GameSession state)
        {
            var movable = new List<Car>();
            var inertColorTried = new bool[ColorCount];
            for (int r = 0; r < state.board.Rows; r++)
                for (int c = 0; c < state.board.Cols; c++)
                {
                    if (!state.HasEyes(r, c)) continue;
                    var car = state.board[r, c].car;
                    if (IsInert(state, r, c))
                    {
                        if (inertColorTried[(int)car.color]) continue;
                        inertColorTried[(int)car.color] = true;
                    }
                    movable.Add(car);
                }
            return movable;
        }

        private static bool IsInert(GameSession state, int r, int c)
        {
            for (int i = 0; i < state.Tunnels.Count; i++)
                if (state.TunnelFront(i) == (r, c)) return false;
            for (int k = 0; k < 4; k++)
            {
                int nr = r + DR[k], nc = c + DC[k];
                if (!state.board.InBounds(nr, nc)) continue;
                switch (state.board[nr, nc].type)
                {
                    case CellType.Box: return false;
                    case CellType.Car when !state.HasEyes(nr, nc): return false;
                    case CellType.Road when state.Dist(nr, nc) < 0: return false;
                }
            }
            return true;
        }
    }
}

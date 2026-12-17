using System.Collections.Generic;

namespace CarMatch.Core
{
    public sealed class ExitPathFinder
    {
        private readonly int rows, cols;
        private readonly int[,] dist;
        private readonly Queue<(int, int)> frontier = new Queue<(int, int)>();

        private static readonly int[] DR = { -1, 1, 0, 0 };
        private static readonly int[] DC = { 0, 0, -1, 1 };

        public ExitPathFinder(int rows, int cols)
        {
            this.rows = rows;
            this.cols = cols;
            dist = new int[rows + 1, cols];
        }

        public int Rows => rows;
        public int Cols => cols;

        public int Dist(int r, int c) => dist[r, c];

        public void Run(Board board)
        {
                        for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    dist[r, c] = -1;

            frontier.Clear();
            for (int c = 0; c < cols; c++)
            {
                dist[rows, c] = 0;
                frontier.Enqueue((rows, c));
            }

            while (frontier.Count > 0)
            {
                var (r, c) = frontier.Dequeue();
                int d = dist[r, c] + 1;
                for (int k = 0; k < 4; k++)
                {
                    int nr = r + DR[k], nc = c + DC[k];
                    if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                    if (dist[nr, nc] != -1) continue;
                    if (board[nr, nc].type != CellType.Road) continue;
                    dist[nr, nc] = d;
                    frontier.Enqueue((nr, nc));
                }
            }
        }

        public bool HasEyes(int r, int c) => BestNeighbor(r, c, out _, out _) >= 0;

        public (int, int)[] Path(int r, int c)
        {
            int d = BestNeighbor(r, c, out int cr, out int cc);
            if (d < 0) return null;
            var path = new (int, int)[d];
            for (int i = 0; i < d; i++)
            {
                path[i] = (cr, cc);
                if (i == d - 1) break;
                int want = d - 1 - i;
                for (int k = 0; k < 4; k++)
                {
                    int nr = cr + DR[k], nc = cc + DC[k];
                    if (nr < 0 || nr >= rows || nc < 0 || nc >= cols) continue;
                    if (dist[nr, nc] == want) { cr = nr; cc = nc; break; }
                }
            }
            return path;
        }

        private int BestNeighbor(int r, int c, out int br, out int bc)
        {
            int best = -1; br = -1; bc = -1;
            for (int k = 0; k < 4; k++)
            {
                int nr = r + DR[k], nc = c + DC[k];
                if (nr < 0 || nr > rows || nc < 0 || nc >= cols) continue;
                int d = dist[nr, nc];
                if (d < 0) continue;
                if (best < 0 || d < best) { best = d; br = nr; bc = nc; }
            }
            return best;
        }

        public ExitPathFinder Clone()
        {
            var copy = new ExitPathFinder(rows, cols);
            System.Array.Copy(dist, copy.dist, dist.Length);
            return copy;
        }
    }
}

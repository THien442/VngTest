namespace CarMatch.Core
{
    public sealed class Board
    {
        private readonly Cell[,] cells;

        public Board(Cell[,] cells) : this(cells, copy: true) { }

        private Board(Cell[,] cells, bool copy) { this.cells = copy ? (Cell[,])cells.Clone() : cells; }

        public int Rows => cells.GetLength(0);
        public int Cols => cells.GetLength(1);

        public Cell this[int row, int col] => cells[row, col];

        internal void Set(int row, int col, Cell cell) => cells[row, col] = cell;

        public bool InBounds(int r, int c) => r >= 0 && r < Rows && c >= 0 && c < Cols;

        public Board Clone() => new Board(cells, copy: true);
    }
}

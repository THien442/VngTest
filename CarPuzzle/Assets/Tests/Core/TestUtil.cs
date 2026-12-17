using System.Collections.Generic;

namespace CarMatch.Core.Tests
{
    internal static class TestUtil
    {
        public static Board MakeBoard(params string[] rows)
        {
            var cells = new Cell[rows.Length, rows[0].Length];
            int id = 0;
            for (int r = 0; r < rows.Length; r++)
                for (int c = 0; c < rows[0].Length; c++)
                    cells[r, c] = rows[r][c] switch
                    {
                        '.' => Cell.Road,
                        'C' => Cell.OfCar(new Car(id++, CarColor.Red)),
                        _ => Cell.Outside,
                    };
            return new Board(cells);
        }

        public static GameSession Parse(string[] grid, string[] colors, TunnelData[] tunnels = null, int capacity = 7) =>
            BoardParser.Parse(grid, colors, tunnels, capacity);

        public static Car CarAt(GameSession s, int r, int c)
        {
            var cell = s.board[r, c];
            return cell.type == CellType.Car ? cell.car : null;
        }

        public static List<TurnEvent> PickAt(GameSession s, int r, int c) => s.Pick(CarAt(s, r, c));

        public static Car Red(int id) => new Car(id, CarColor.Red);
        public static Car Green(int id) => new Car(id, CarColor.Green);
        public static Car Blue(int id) => new Car(id, CarColor.Blue);
        public static Car Yellow(int id) => new Car(id, CarColor.Yellow);
    }
}

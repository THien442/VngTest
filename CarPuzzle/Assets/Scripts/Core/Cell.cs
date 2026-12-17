namespace CarMatch.Core
{
    public struct Cell
    {
        public CellType type;
        public Car car;
        public Tunnel tunnel;
        public MysteryBox box;

        public static Cell Road => new Cell { type = CellType.Road };
        public static Cell Outside => new Cell { type = CellType.Outside };
        public static Cell OfCar(Car car) => new Cell { type = CellType.Car, car = car };
        public static Cell OfBox(MysteryBox box) => new Cell { type = CellType.Box, box = box };
        public static Cell OfTunnel(Tunnel tunnel) => new Cell { type = CellType.Tunnel, tunnel = tunnel };
    }
}

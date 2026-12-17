namespace CarMatch.Core
{
    public enum TurnEventType { CarToTray, BoxOpened, TunnelReleased, TripleCleared }

    public sealed class TurnEvent
    {
        public readonly TurnEventType type;
        public readonly Car car;
        public readonly (int row, int col)[] path;
        public readonly int slotIndex;
        public readonly int row, col;
        public readonly Tunnel tunnel;
        public readonly CarColor color;

        private TurnEvent(TurnEventType type, Car car, (int, int)[] path, int slotIndex,
                          int row, int col, Tunnel tunnel, CarColor color)
        {
            this.type = type;
            this.car = car;
            this.path = path;
            this.slotIndex = slotIndex;
            this.row = row;
            this.col = col;
            this.tunnel = tunnel;
            this.color = color;
        }

        public static TurnEvent CarToTray(Car car, int fromRow, int fromCol, (int, int)[] path, int slotIndex) =>
            new TurnEvent(TurnEventType.CarToTray, car, path, slotIndex, fromRow, fromCol, null, car.color);

        public static TurnEvent BoxOpened(int row, int col, Car car) =>
            new TurnEvent(TurnEventType.BoxOpened, car, null, -1, row, col, null, car.color);

        public static TurnEvent TunnelReleased(Tunnel tunnel, Car car, int row, int col) =>
            new TurnEvent(TurnEventType.TunnelReleased, car, null, -1, row, col, tunnel, car.color);

        public static TurnEvent TripleCleared(CarColor color) =>
            new TurnEvent(TurnEventType.TripleCleared, null, null, -1, -1, -1, null, color);

        public override string ToString() => type switch
        {
            TurnEventType.CarToTray => $"CarToTray({car} from ({row},{col}), path={path?.Length}, slot={slotIndex})",
            TurnEventType.BoxOpened => $"BoxOpened(({row},{col}), {car})",
            TurnEventType.TunnelReleased => $"TunnelReleased(#{tunnel.index}, {car} -> ({row},{col}))",
            _ => $"TripleCleared({color})",
        };
    }
}

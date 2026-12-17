using System.Collections.Generic;

namespace CarMatch.Core
{
    public sealed class Tunnel
    {
        public readonly int index;
        public readonly Dir dir;
        internal readonly Car[] cars;

        public Tunnel(int index, Car[] cars, Dir dir)
        {
            this.index = index;
            this.cars = (Car[])cars.Clone();
            this.dir = dir;
        }

        public IReadOnlyList<Car> Cars => cars;
        public int Count => cars.Length;
    }
}

using System.Collections.Generic;

namespace CarMatch.Core
{
    public sealed class Tray
    {
        private readonly List<Car> cars;
        public readonly int capacity;

        public Tray(int capacity) : this(capacity, new List<Car>(capacity)) { }

        private Tray(int capacity, List<Car> cars)
        {
            this.capacity = capacity;
            this.cars = cars;
        }

        public IReadOnlyList<Car> Cars => cars;
        public int Count => cars.Count;
        public bool IsEmpty => cars.Count == 0;
        public bool IsFull => cars.Count >= capacity;

        internal int Add(Car car, out bool tripleCleared)
        {
            int last = -1, same = 0;
            for (int i = 0; i < cars.Count; i++)
            {
                if (cars[i].color == car.color) { last = i; same++; }
            }
            int slot = last >= 0 ? last + 1 : cars.Count;
            cars.Insert(slot, car);
            same++;

            tripleCleared = same >= 3;
            if (tripleCleared)
                cars.RemoveRange(slot - 2, 3);
            return slot;
        }

        public Tray Clone() => new Tray(capacity, new List<Car>(cars));
    }
}

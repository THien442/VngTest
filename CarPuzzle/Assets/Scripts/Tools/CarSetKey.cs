using System;

namespace CarMatch.Tools
{
    /// <summary>Set of car ids (0..127) as a 128-bit key, for solver memo tables.</summary>
    public readonly struct CarSetKey : IEquatable<CarSetKey>
    {
        private readonly ulong lo, hi;

        private CarSetKey(ulong lo, ulong hi)
        {
            this.lo = lo;
            this.hi = hi;
        }

        public CarSetKey With(int id) =>
            id < 64 ? new CarSetKey(lo | (1UL << id), hi) : new CarSetKey(lo, hi | (1UL << (id - 64)));

        public bool Equals(CarSetKey other) => lo == other.lo && hi == other.hi;
        public override bool Equals(object obj) => obj is CarSetKey k && Equals(k);
        public override int GetHashCode() => unchecked((int)((lo * 0x9E3779B97F4A7C15UL ^ hi * 0xC2B2AE3D27D4EB4FUL) >> 32));
    }
}

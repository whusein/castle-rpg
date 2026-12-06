namespace CastleRPG.Dungeon
{
    /// <summary>
    /// Deterministic random numbers (xorshift64*). The same seed gives the same
    /// sequence on every platform, so a server-issued daily seed gives every
    /// player the same dungeon. Never use UnityEngine.Random for generation.
    /// </summary>
    public sealed class SeededRandom
    {
        private ulong state;

        public SeededRandom(ulong seed)
        {
            state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
        }

        public ulong NextULong()
        {
            state ^= state >> 12;
            state ^= state << 25;
            state ^= state >> 27;
            return state * 0x2545F4914F6CDD1DUL;
        }

        /// <summary>Float in [0, 1).</summary>
        public float NextFloat() => (NextULong() >> 40) / (float)(1UL << 24);

        /// <summary>Int in [minInclusive, maxExclusive).</summary>
        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            ulong span = (ulong)(maxExclusive - minInclusive);
            return minInclusive + (int)(NextULong() % span);
        }

        public T Pick<T>(T[] items) => items == null || items.Length == 0 ? default : items[Range(0, items.Length)];

        /// <summary>Derives an independent stream, e.g. one per room, so adding rooms does not shift loot.</summary>
        public SeededRandom Fork(ulong salt) => new SeededRandom(NextULong() ^ (salt * 0xBF58476D1CE4E5B9UL));
    }
}

using System;

namespace CastleRPG.Dungeon
{
    /// <summary>
    /// Where a run's seed comes from. Story runs use a local seed. Daily and
    /// weekly runs will get their seed from the server (roadmap step 5); until
    /// then a placeholder derives one from the UTC date so testing works offline.
    /// </summary>
    public static class RunSeed
    {
        public static ulong Local() => (ulong)DateTime.UtcNow.Ticks;

        /// <summary>Placeholder only. The real daily seed is issued and validated by the server.</summary>
        public static ulong OfflineDaily(DateTime utcDate) => Hash($"daily:{utcDate:yyyy-MM-dd}");

        /// <summary>Placeholder only. ISO week, so all players share one boss per week.</summary>
        public static ulong OfflineWeekly(DateTime utcDate)
        {
            var week = System.Globalization.ISOWeek.GetWeekOfYear(utcDate);
            var year = System.Globalization.ISOWeek.GetYear(utcDate);
            return Hash($"weekly:{year}-W{week:00}");
        }

        /// <summary>FNV-1a 64-bit. Stable across platforms and runtimes, unlike string.GetHashCode.</summary>
        public static ulong Hash(string s)
        {
            ulong h = 14695981039346656037UL;
            foreach (char c in s)
            {
                h ^= c;
                h *= 1099511628211UL;
            }
            return h;
        }
    }
}

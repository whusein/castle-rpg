using System.Collections.Generic;
using CastleRPG.Data;

namespace CastleRPG.Dungeon
{
    /// <summary>
    /// Plain C# state for one dungeon run. The room generator and combat fill
    /// this in during the combat milestone; the castle only reads the result.
    /// </summary>
    public sealed class DungeonRun
    {
        public DungeonDef Dungeon { get; }
        public DungeonModifierDef Modifier { get; }
        public ulong Seed { get; }
        public SeededRandom Rng { get; }

        public readonly List<(ItemDef item, int count)> Loot = new List<(ItemDef, int)>();
        public readonly List<RecruitDef> Rescued = new List<RecruitDef>();
        public bool Completed { get; private set; }
        public float ElapsedSeconds { get; set; }

        public DungeonRun(DungeonDef dungeon, ulong seed, DungeonModifierDef modifier = null)
        {
            Dungeon = dungeon;
            Modifier = modifier;
            Seed = seed;
            Rng = new SeededRandom(seed);
        }

        public int RollRoomCount() => Rng.Range(Dungeon.minRooms, Dungeon.maxRooms + 1);

        public void Complete()
        {
            Completed = true;
            if (Dungeon.completionLoot != null)
                Dungeon.completionLoot.Roll(Rng.Fork(1), Loot);
        }
    }
}

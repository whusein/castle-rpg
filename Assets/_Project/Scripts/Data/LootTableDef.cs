using System;
using System.Collections.Generic;
using UnityEngine;

namespace CastleRPG.Data
{
    [CreateAssetMenu(menuName = "CastleRPG/Loot Table", fileName = "LOOT_New")]
    public class LootTableDef : GameDef
    {
        [Serializable]
        public struct Entry
        {
            public ItemDef item;
            [Min(0)] public float weight;
            [Min(1)] public int minCount;
            [Min(1)] public int maxCount;
        }

        [Min(0)] public int rolls = 1;
        public List<Entry> entries = new List<Entry>();

        /// <summary>Rolls the table with a deterministic random source.</summary>
        public void Roll(CastleRPG.Dungeon.SeededRandom rng, List<(ItemDef item, int count)> results)
        {
            float total = 0f;
            foreach (var e in entries) total += e.weight;
            if (total <= 0f) return;

            for (int r = 0; r < rolls; r++)
            {
                float pick = rng.NextFloat() * total;
                foreach (var e in entries)
                {
                    pick -= e.weight;
                    if (pick > 0f) continue;
                    int count = rng.Range(e.minCount, Mathf.Max(e.minCount, e.maxCount) + 1);
                    results.Add((e.item, count));
                    break;
                }
            }
        }

        protected override string IdPrefix => "loot";
    }
}

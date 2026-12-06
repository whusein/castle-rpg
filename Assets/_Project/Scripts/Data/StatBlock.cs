using System;
using System.Collections.Generic;
using UnityEngine;

namespace CastleRPG.Data
{
    [Serializable]
    public struct StatValue
    {
        public StatKind stat;
        public float value;
    }

    /// <summary>A flat list of stats. Kept simple so it reads well in the Inspector and in JSON.</summary>
    [Serializable]
    public class StatBlock
    {
        public List<StatValue> values = new List<StatValue>();

        public float Get(StatKind stat)
        {
            float total = 0f;
            foreach (var v in values)
                if (v.stat == stat) total += v.value;
            return total;
        }
    }
}

using System;
using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>
    /// A reference to player-facing text. All visible text lives in
    /// Resources/Text/&lt;language&gt;.json so it can be translated later.
    /// </summary>
    [Serializable]
    public struct TextKey
    {
        [SerializeField] private string key;

        public TextKey(string key) { this.key = key; }

        public string Key => key;
        public bool IsEmpty => string.IsNullOrEmpty(key);

        public override string ToString() => CastleRPG.Text.TextDB.Get(this);
    }
}

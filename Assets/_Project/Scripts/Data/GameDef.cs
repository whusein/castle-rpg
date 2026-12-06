using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>
    /// Base class for every piece of game content. Content is data: add a new
    /// recruit, item or dungeon by creating an asset, not by writing code.
    /// The id is stable and is what save files and the server refer to.
    /// </summary>
    public abstract class GameDef : ScriptableObject
    {
        [Tooltip("Stable, lowercase, unique id, e.g. recruit.blacksmith_01. Never change after release: saves refer to it.")]
        [SerializeField] private string id;

        [Tooltip("Key into the text table for the display name.")]
        [SerializeField] private TextKey displayName;

        public string Id => id;
        public TextKey DisplayName => displayName;

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(id))
                id = $"{IdPrefix}.{name.ToLowerInvariant().Replace(' ', '_')}";
        }
#endif

        /// <summary>Prefix used when an id is generated, e.g. "item".</summary>
        protected abstract string IdPrefix { get; }
    }
}

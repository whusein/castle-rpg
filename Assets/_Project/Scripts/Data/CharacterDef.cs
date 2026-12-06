using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>A playable fighter that can join the swap party.</summary>
    [CreateAssetMenu(menuName = "CastleRPG/Character", fileName = "CHAR_New")]
    public class CharacterDef : GameDef
    {
        public SpriteSetDef sprites;
        public Sprite portrait;
        public StatBlock baseStats = new StatBlock();
        [Tooltip("Abilities are added in the combat milestone.")]
        public string[] abilityIds = System.Array.Empty<string>();

        protected override string IdPrefix => "char";
    }
}

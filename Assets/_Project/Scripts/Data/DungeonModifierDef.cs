using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>A daily or weekly rule twist: enemy mix, hazard or loot bonus.</summary>
    [CreateAssetMenu(menuName = "CastleRPG/Dungeon Modifier", fileName = "MOD_New")]
    public class DungeonModifierDef : GameDef
    {
        public TextKey description;
        [Min(0)] public float enemyHealthMultiplier = 1f;
        [Min(0)] public float enemyDamageMultiplier = 1f;
        [Min(0)] public float lootMultiplier = 1f;
        public EnemyDef[] extraEnemies = System.Array.Empty<EnemyDef>();

        protected override string IdPrefix => "mod";
    }
}

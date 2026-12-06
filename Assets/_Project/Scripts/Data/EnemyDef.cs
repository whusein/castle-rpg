using UnityEngine;

namespace CastleRPG.Data
{
    [CreateAssetMenu(menuName = "CastleRPG/Enemy", fileName = "ENEMY_New")]
    public class EnemyDef : GameDef
    {
        public SpriteSetDef sprites;
        public StatBlock stats = new StatBlock();
        public LootTableDef loot;
        [Tooltip("Behaviour id, implemented in the combat milestone.")]
        public string behaviourId = "chaser";

        protected override string IdPrefix => "enemy";
    }
}

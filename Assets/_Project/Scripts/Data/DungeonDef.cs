using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>A dungeon template. Story, daily and weekly runs all use this, fed a different seed.</summary>
    [CreateAssetMenu(menuName = "CastleRPG/Dungeon", fileName = "DUN_New")]
    public class DungeonDef : GameDef
    {
        public TextKey description;
        [Tooltip("Target run length in minutes (brief: 5 to 10).")]
        [Range(3, 15)] public int targetMinutes = 7;
        [Min(1)] public int minRooms = 5;
        [Min(1)] public int maxRooms = 8;
        public GameObject[] roomPrefabs = System.Array.Empty<GameObject>();
        public EnemyDef[] enemyPool = System.Array.Empty<EnemyDef>();
        public EnemyDef boss;
        public LootTableDef completionLoot;
        [Tooltip("Recruits that can be rescued in this dungeon.")]
        public RecruitDef[] rescuableRecruits = System.Array.Empty<RecruitDef>();

        protected override string IdPrefix => "dungeon";
    }
}

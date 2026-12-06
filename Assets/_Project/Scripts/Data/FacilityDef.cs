using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>A castle facility (blacksmith, inn, shop, kitchen, farm plot). Opened by a recruit.</summary>
    [CreateAssetMenu(menuName = "CastleRPG/Facility", fileName = "FAC_New")]
    public class FacilityDef : GameDef
    {
        [Tooltip("Fixed building slot in the castle scene. No free placement.")]
        public string castleSlotId;
        public TextKey description;
        [Tooltip("Prefab placed in the slot when the facility opens.")]
        public GameObject buildingPrefab;
        [Tooltip("Items this facility can sell or craft. Expanded in later milestones.")]
        public ItemDef[] offers = System.Array.Empty<ItemDef>();

        protected override string IdPrefix => "facility";
    }
}

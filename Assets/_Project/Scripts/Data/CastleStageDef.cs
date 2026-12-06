using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>One preset growth stage of the castle (ruin, then new wings, light and residents).</summary>
    [CreateAssetMenu(menuName = "CastleRPG/Castle Stage", fileName = "STAGE_New")]
    public class CastleStageDef : GameDef
    {
        [Min(0)] public int order;
        [Tooltip("Recruits living in the castle needed to reach this stage.")]
        [Min(0)] public int recruitsRequired;
        [Tooltip("Specific recruits that must have joined, if any.")]
        public RecruitDef[] requiredRecruits = System.Array.Empty<RecruitDef>();
        [Tooltip("Scene objects with these tags are switched on at this stage.")]
        public string[] unlockedSlotIds = System.Array.Empty<string>();
        public TextKey announcement;

        protected override string IdPrefix => "stage";
    }
}

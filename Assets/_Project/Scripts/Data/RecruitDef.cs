using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>
    /// A castle resident. Every recruit follows the same fixed template:
    /// one facility, one short personal quest, ambient dialogue.
    /// Residents are always earned through play.
    /// </summary>
    [CreateAssetMenu(menuName = "CastleRPG/Recruit", fileName = "REC_New")]
    public class RecruitDef : GameDef
    {
        [Header("Who")]
        public SpriteSetDef sprites;
        public Sprite portrait;
        [Tooltip("Optional: if set, this recruit can also fight in the swap party.")]
        public CharacterDef fighter;

        [Header("Where they come from")]
        public RecruitSource source;
        [Tooltip("Story chapter, dungeon or boss id that awards this recruit.")]
        public string sourceId;

        [Header("Template: facility + quest + chatter")]
        public FacilityDef facility;
        [Tooltip("Yarn node or Ink knot that starts the personal quest.")]
        public string personalQuestDialogue;
        [Tooltip("Yarn nodes or Ink knots for ambient chatter in the castle.")]
        public string[] ambientDialogue = System.Array.Empty<string>();

        protected override string IdPrefix => "recruit";
    }
}

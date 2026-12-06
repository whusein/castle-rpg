using UnityEngine;

namespace CastleRPG.Data
{
    [CreateAssetMenu(menuName = "CastleRPG/Item", fileName = "ITEM_New")]
    public class ItemDef : GameDef
    {
        public ItemKind kind;
        public Rarity rarity;
        public Sprite icon;
        public TextKey description;
        [Min(1)] public int maxStack = 1;
        public StatBlock stats = new StatBlock();
        [Tooltip("Sell or craft value in the base currency.")]
        public int value;

        protected override string IdPrefix => "item";
    }
}

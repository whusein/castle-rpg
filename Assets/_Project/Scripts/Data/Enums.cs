namespace CastleRPG.Data
{
    public enum Rarity { Common, Uncommon, Rare, Epic, Legendary }

    public enum ItemKind { Weapon, Armour, Accessory, Material, Consumable, Furniture, Costume, KeyItem }

    public enum StatKind { MaxHealth, Attack, Defence, Speed, CritChance, CritDamage }

    /// <summary>Where a recruit is found. Each mode feeds the same castle.</summary>
    public enum RecruitSource { Story, DailyDungeon, WeeklyBoss, Castle }

    /// <summary>Four-way facing for pixel sprites.</summary>
    public enum Facing { Down, Up, Left, Right }
}

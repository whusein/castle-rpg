using System.IO;
using CastleRPG.Data;
using UnityEditor;
using UnityEngine;

namespace CastleRPG.EditorTools
{
    /// <summary>Creates one example of each content type so the data layout is easy to copy.</summary>
    public static class SampleDataCreator
    {
        private const string Root = "Assets/_Project/Data";
        private static readonly System.Collections.Generic.List<Object> made = new System.Collections.Generic.List<Object>();

        [MenuItem("CastleRPG/Setup/3. Create sample data", priority = 2)]
        public static void Create()
        {
            var sprites = Make<SpriteSetDef>("Sprites", "SPRSET_Hero", "sprset.hero", "char.hero.name");

            var hero = Make<CharacterDef>("Characters", "CHAR_Hero", "char.hero", "char.hero.name");
            hero.sprites = sprites;
            if (hero.baseStats.values.Count == 0)
            {
                hero.baseStats.values.Add(new StatValue { stat = StatKind.MaxHealth, value = 100 });
                hero.baseStats.values.Add(new StatValue { stat = StatKind.Attack, value = 10 });
                hero.baseStats.values.Add(new StatValue { stat = StatKind.Speed, value = 4.5f });
            }

            var ore = Make<ItemDef>("Items", "ITEM_IronOre", "item.iron_ore", "item.iron_ore.name");
            ore.kind = ItemKind.Material; ore.maxStack = 99; ore.value = 5;

            var loot = Make<LootTableDef>("Loot", "LOOT_OldCellar", "loot.old_cellar", "");
            loot.rolls = 2;
            loot.entries.Clear();
            loot.entries.Add(new LootTableDef.Entry { item = ore, weight = 1, minCount = 1, maxCount = 3 });

            var forge = Make<FacilityDef>("Facilities", "FAC_Forge", "facility.forge", "facility.forge.name");
            forge.castleSlotId = "slot.courtyard_east";

            var smith = Make<RecruitDef>("Recruits", "REC_Smith", "recruit.smith", "recruit.smith.name");
            smith.facility = forge; smith.source = RecruitSource.Story; smith.sourceId = "dungeon.old_cellar";
            smith.personalQuestDialogue = "Smith_Quest_Start";

            var ruin = Make<CastleStageDef>("CastleStages", "STAGE_0_Ruin", "stage.ruin", "castle.stage.ruin");
            ruin.order = 0; ruin.recruitsRequired = 0;

            var cellar = Make<DungeonDef>("Dungeons", "DUN_OldCellar", "dungeon.old_cellar", "dungeon.old_cellar.name");
            cellar.completionLoot = loot;
            cellar.rescuableRecruits = new[] { smith };

            foreach (var a in made) EditorUtility.SetDirty(a);
            made.Clear();
            AssetDatabase.SaveAssets();
            DatabaseTools.Refresh();
        }

        private static T Make<T>(string folder, string file, string id, string nameKey) where T : GameDef
        {
            var dir = $"{Root}/{folder}";
            Directory.CreateDirectory(dir);
            var path = $"{dir}/{file}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) { made.Add(existing); return existing; }

            var asset = ScriptableObject.CreateInstance<T>();
            var so = new SerializedObject(asset);
            so.FindProperty("id").stringValue = id;
            so.FindProperty("displayName").FindPropertyRelative("key").stringValue = nameKey;
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.CreateAsset(asset, path);
            made.Add(asset);
            return asset;
        }
    }
}

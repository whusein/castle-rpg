using System.Collections.Generic;
using System.IO;
using System.Linq;
using CastleRPG.Data;
using UnityEditor;
using UnityEngine;

namespace CastleRPG.EditorTools
{
    public static class DatabaseTools
    {
        public const string DatabasePath = "Assets/_Project/Resources/GameDatabase.asset";

        [MenuItem("CastleRPG/Data/Refresh Database", priority = 20)]
        public static GameDatabase Refresh()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (db == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath));
                db = ScriptableObject.CreateInstance<GameDatabase>();
                AssetDatabase.CreateAsset(db, DatabasePath);
            }

            var defs = AssetDatabase.FindAssets("t:GameDef")
                .Select(g => AssetDatabase.LoadAssetAtPath<GameDef>(AssetDatabase.GUIDToAssetPath(g)))
                .Where(d => d != null)
                .OrderBy(d => d.GetType().Name).ThenBy(d => d.Id)
                .ToList();

            db.EditorSetDefs(defs);
            EditorUtility.SetDirty(db);
            AssetDatabase.SaveAssets();
            Debug.Log($"[CastleRPG] Database refreshed: {defs.Count} entries.");
            Validate(defs);
            return db;
        }

        [MenuItem("CastleRPG/Data/Validate", priority = 21)]
        public static void ValidateMenu()
        {
            var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (db == null) { Debug.LogError("[CastleRPG] No database yet. Run Refresh Database."); return; }
            Validate(db.All.ToList());
        }

        private static void Validate(List<GameDef> defs)
        {
            int problems = 0;
            foreach (var group in defs.GroupBy(d => d.Id).Where(g => g.Count() > 1))
            {
                problems++;
                Debug.LogError($"[CastleRPG] Duplicate id '{group.Key}': {string.Join(", ", group.Select(d => d.name))}");
            }
            foreach (var d in defs)
            {
                if (d.DisplayName.IsEmpty) { problems++; Debug.LogWarning($"[CastleRPG] {d.name} has no display name key.", d); }
                if (d is RecruitDef r && r.facility == null) { problems++; Debug.LogWarning($"[CastleRPG] Recruit {d.name} opens no facility.", d); }
                if (d is DungeonDef dn && dn.minRooms > dn.maxRooms) { problems++; Debug.LogError($"[CastleRPG] Dungeon {d.name}: minRooms > maxRooms.", d); }
            }
            Debug.Log(problems == 0 ? "[CastleRPG] Data valid." : $"[CastleRPG] Data check found {problems} problem(s).");
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>
    /// The single list of all content. Kept in Resources so it loads on every
    /// platform without extra setup. Use CastleRPG > Data > Refresh Database to
    /// rebuild the list from every GameDef asset in the project.
    /// </summary>
    [CreateAssetMenu(menuName = "CastleRPG/Game Database", fileName = "GameDatabase")]
    public class GameDatabase : ScriptableObject
    {
        public const string ResourcePath = "GameDatabase";

        [SerializeField] private List<GameDef> defs = new List<GameDef>();

        private Dictionary<string, GameDef> byId;

        public IReadOnlyList<GameDef> All => defs;

        public T Get<T>(string id) where T : GameDef
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (byId == null) BuildIndex();
            return byId.TryGetValue(id, out var def) ? def as T : null;
        }

        public IEnumerable<T> AllOf<T>() where T : GameDef
        {
            foreach (var d in defs)
                if (d is T t) yield return t;
        }

        private void BuildIndex()
        {
            byId = new Dictionary<string, GameDef>();
            foreach (var d in defs)
            {
                if (d == null) continue;
                if (byId.ContainsKey(d.Id))
                    Debug.LogError($"Duplicate content id '{d.Id}' on {d.name}", d);
                else
                    byId.Add(d.Id, d);
            }
        }

#if UNITY_EDITOR
        public void EditorSetDefs(List<GameDef> list)
        {
            defs = list;
            byId = null;
        }
#endif

        private static GameDatabase instance;
        public static GameDatabase Instance
        {
            get
            {
                if (instance == null) instance = Resources.Load<GameDatabase>(ResourcePath);
                if (instance == null) Debug.LogError("GameDatabase missing. Run CastleRPG > Data > Refresh Database.");
                return instance;
            }
        }
    }
}

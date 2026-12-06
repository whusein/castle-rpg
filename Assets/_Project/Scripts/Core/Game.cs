using CastleRPG.Castle;
using CastleRPG.Data;
using CastleRPG.Save;
using CastleRPG.Text;
using UnityEngine;

namespace CastleRPG.Core
{
    /// <summary>
    /// The one place game-wide services live. Created automatically before the
    /// first scene loads, so any scene can be played directly from the editor.
    /// Access with Game.Save, Game.Castle, and so on.
    /// </summary>
    public sealed class Game : MonoBehaviour
    {
        public static Game Instance { get; private set; }

        public static GameDatabase Database { get; private set; }
        public static SaveSystem Save { get; private set; }
        public static CastleState Castle { get; private set; }
        public static Inventory Inventory { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (Instance != null) return;
            var go = new GameObject("[Game]");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<Game>();
            Instance.Init();
        }

        private void Init()
        {
            Application.targetFrameRate = 60;

            Database = GameDatabase.Instance;
            Save = new SaveSystem(new LocalFileSaveStore());
            Save.Loaded += OnSaveLoaded;
            Save.Load();
        }

        private void OnSaveLoaded(SaveData data)
        {
            TextDB.Load(data.settings.language);
            Inventory = new Inventory(data);
            if (Database != null) Castle = new CastleState(Database, data.castle);
            QualitySettingsService.Apply(data.settings);
        }

        // Save when the app is backgrounded or closed. Phones often kill apps without OnApplicationQuit.
        private void OnApplicationPause(bool paused) { if (paused) Save?.Save(); }
        private void OnApplicationQuit() => Save?.Save();
    }
}

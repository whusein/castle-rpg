using System;
using UnityEngine;

namespace CastleRPG.Save
{
    public sealed class SaveSystem
    {
        public const string DefaultSlot = "save_0";

        private readonly ISaveStore store;
        public SaveData Data { get; private set; } = new SaveData();
        public event Action<SaveData> Loaded;

        public SaveSystem(ISaveStore store) { this.store = store; }

        public void Load(string slot = DefaultSlot)
        {
            if (store.TryRead(slot, out var json))
            {
                try
                {
                    Data = JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
                    Migrate(Data);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Save '{slot}' could not be read, starting fresh. {e.Message}");
                    Data = new SaveData();
                }
            }
            else
            {
                Data = new SaveData();
            }
            Loaded?.Invoke(Data);
        }

        public void Save(string slot = DefaultSlot)
        {
            Data.version = SaveData.CurrentVersion;
            Data.lastSavedUtc = DateTime.UtcNow.ToString("o");
            store.Write(slot, JsonUtility.ToJson(Data, prettyPrint: true));
        }

        public void Reset(string slot = DefaultSlot)
        {
            store.Delete(slot);
            Data = new SaveData();
            Loaded?.Invoke(Data);
        }

        private static void Migrate(SaveData data)
        {
            // Add steps here when SaveData.CurrentVersion goes up, e.g.
            // if (data.version < 2) { ...; data.version = 2; }
            data.version = SaveData.CurrentVersion;
        }
    }
}

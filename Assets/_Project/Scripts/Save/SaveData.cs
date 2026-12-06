using System;
using System.Collections.Generic;

namespace CastleRPG.Save
{
    /// <summary>
    /// Everything that persists between sessions. Only ids and numbers, never
    /// asset references, so the file can move to cloud saves later.
    /// Bump Version and add a migration in SaveSystem when the shape changes.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string lastSavedUtc;

        public CastleSave castle = new CastleSave();
        public List<ItemStack> inventory = new List<ItemStack>();
        public List<CurrencyAmount> currencies = new List<CurrencyAmount>();
        public List<string> partyCharacterIds = new List<string>();
        public List<string> completedStoryIds = new List<string>();
        public SettingsSave settings = new SettingsSave();
    }

    [Serializable]
    public class CastleSave
    {
        public int stageOrder;
        public List<string> recruitIds = new List<string>();
        public List<string> completedQuestIds = new List<string>();
    }

    [Serializable]
    public struct ItemStack
    {
        public string itemId;
        public int count;
    }

    [Serializable]
    public struct CurrencyAmount
    {
        public string currencyId;
        public long amount;
    }

    [Serializable]
    public class SettingsSave
    {
        public string language = "en";
        public int qualityLevel = -1; // -1 = pick by device
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.8f;
    }
}

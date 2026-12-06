using System;
using System.Collections.Generic;
using CastleRPG.Data;
using UnityEngine;

namespace CastleRPG.Text
{
    /// <summary>
    /// Loads player-facing text from Resources/Text/&lt;language&gt;.json.
    /// File format: { "entries": [ { "key": "ui.start", "value": "Start" } ] }
    /// Missing keys show as [key] so they are easy to spot.
    /// </summary>
    public static class TextDB
    {
        [Serializable] private class Entry { public string key; public string value; }
        [Serializable] private class FileData { public List<Entry> entries = new List<Entry>(); }

        private static Dictionary<string, string> table;
        public static string Language { get; private set; } = "en";

        public static void Load(string language)
        {
            Language = language;
            table = new Dictionary<string, string>();
            var asset = Resources.Load<TextAsset>($"Text/{language}");
            if (asset == null)
            {
                Debug.LogWarning($"No text file for language '{language}'.");
                return;
            }
            var data = JsonUtility.FromJson<FileData>(asset.text);
            foreach (var e in data.entries)
                table[e.key] = e.value;
        }

        public static string Get(string key)
        {
            if (table == null) Load(Language);
            if (string.IsNullOrEmpty(key)) return string.Empty;
            return table.TryGetValue(key, out var v) ? v : $"[{key}]";
        }

        public static string Get(TextKey key) => Get(key.Key);

        public static string Format(string key, params object[] args) => string.Format(Get(key), args);
    }
}

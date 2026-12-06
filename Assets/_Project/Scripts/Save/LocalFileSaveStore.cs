using System.IO;
using UnityEngine;

namespace CastleRPG.Save
{
    /// <summary>Saves to Application.persistentDataPath, writing to a temp file first so a crash cannot corrupt the save.</summary>
    public sealed class LocalFileSaveStore : ISaveStore
    {
        private static string PathFor(string slot) => Path.Combine(Application.persistentDataPath, $"{slot}.json");

        public bool TryRead(string slot, out string json)
        {
            var path = PathFor(slot);
            if (!File.Exists(path)) { json = null; return false; }
            json = File.ReadAllText(path);
            return true;
        }

        public void Write(string slot, string json)
        {
            var path = PathFor(slot);
            var tmp = path + ".tmp";
            File.WriteAllText(tmp, json);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        public void Delete(string slot)
        {
            var path = PathFor(slot);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}

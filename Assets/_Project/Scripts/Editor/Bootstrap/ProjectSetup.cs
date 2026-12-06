using System.Collections.Generic;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace CastleRPG.EditorTools
{
    /// <summary>
    /// Step 1 after opening the project. This assembly has no package
    /// dependencies, so it compiles before Cinemachine and the Input System exist.
    /// The game scripts compile automatically once both packages are installed.
    /// </summary>
    public static class ProjectSetup
    {
        private static readonly string[] Packages =
        {
            "com.unity.inputsystem",
            "com.unity.cinemachine",
        };

        private static readonly Queue<string> pending = new Queue<string>();
        private static AddRequest current;

        [MenuItem("CastleRPG/Setup/1. Install packages and project settings", priority = 0)]
        public static void Run()
        {
            ApplySettings();
            pending.Clear();
            foreach (var p in Packages) pending.Enqueue(p);
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
            Next();
        }

        private static void ApplySettings()
        {
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";
            PlayerSettings.runInBackground = true; // lets the AI agent drive the editor while it is not focused
            PlayerSettings.companyName = string.IsNullOrEmpty(PlayerSettings.companyName) || PlayerSettings.companyName == "DefaultCompany"
                ? "CastleRPG" : PlayerSettings.companyName;
            Debug.Log("[CastleRPG] Settings applied: Force Text, Visible Meta Files, Run In Background.");
        }

        private static void Next()
        {
            if (pending.Count == 0)
            {
                EditorApplication.update -= Tick;
                Debug.Log("[CastleRPG] Packages ready. After scripts recompile, run CastleRPG > Setup > 2.");
                return;
            }
            var id = pending.Dequeue();
            Debug.Log($"[CastleRPG] Adding package {id}...");
            current = Client.Add(id);
        }

        private static void Tick()
        {
            if (current == null || !current.IsCompleted) return;
            if (current.Status == StatusCode.Success)
                Debug.Log($"[CastleRPG] Installed {current.Result.name} {current.Result.version}");
            else
                Debug.LogError($"[CastleRPG] Package add failed: {current.Error?.message}");
            current = null;
            Next();
        }
    }
}

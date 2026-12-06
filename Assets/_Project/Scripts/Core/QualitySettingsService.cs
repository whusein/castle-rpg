using CastleRPG.Save;
using UnityEngine;

namespace CastleRPG.Core
{
    /// <summary>
    /// Low and high quality. Index 0 = low, last index = high, matching the
    /// URP quality levels in Project Settings > Quality.
    /// </summary>
    public static class QualitySettingsService
    {
        public static void Apply(SettingsSave settings)
        {
            int level = settings.qualityLevel >= 0 ? settings.qualityLevel : DefaultLevel();
            level = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(level, applyExpensiveChanges: true);
        }

        public static void Set(SettingsSave settings, bool high)
        {
            settings.qualityLevel = high ? QualitySettings.names.Length - 1 : 0;
            Apply(settings);
        }

        private static int DefaultLevel() =>
            Application.isMobilePlatform ? 0 : QualitySettings.names.Length - 1;
    }
}

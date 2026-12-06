using UnityEngine;

namespace CastleRPG.UI
{
    /// <summary>Shows a smoothed FPS readout in development builds and the editor only.</summary>
    public sealed class FrameRateCounter : MonoBehaviour
    {
        [SerializeField] private int fontSize = 28;
        private float smoothed;
        private GUIStyle style;

        private void Awake()
        {
            if (!Debug.isDebugBuild) enabled = false;
        }

        private void Update()
        {
            float fps = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            smoothed = smoothed <= 0 ? fps : Mathf.Lerp(smoothed, fps, 0.1f);
        }

        private void OnGUI()
        {
            style ??= new GUIStyle(GUI.skin.label) { fontSize = fontSize };
            style.normal.textColor = smoothed >= 55 ? Color.green : smoothed >= 30 ? Color.yellow : Color.red;
            var safe = Screen.safeArea;
            GUI.Label(new Rect(safe.x + 12, Screen.height - safe.yMax + 12, 200, 40), $"{smoothed:0} FPS", style);
        }
    }
}

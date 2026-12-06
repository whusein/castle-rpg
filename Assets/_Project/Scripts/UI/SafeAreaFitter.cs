using UnityEngine;

namespace CastleRPG.UI
{
    /// <summary>
    /// Fits a full-screen UI panel inside the phone's safe area so notches and
    /// rounded corners never cover buttons. Put on a child RectTransform of the Canvas.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rect;
        private Rect lastSafe;
        private Vector2Int lastSize;

        private void Awake() { rect = GetComponent<RectTransform>(); Apply(); }

        private void Update()
        {
            if (Screen.safeArea != lastSafe || Screen.width != lastSize.x || Screen.height != lastSize.y) Apply();
        }

        private void Apply()
        {
            lastSafe = Screen.safeArea;
            lastSize = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width == 0 || Screen.height == 0) return;
            var min = lastSafe.position;
            var max = lastSafe.position + lastSafe.size;
            min.x /= Screen.width; min.y /= Screen.height;
            max.x /= Screen.width; max.y /= Screen.height;
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}

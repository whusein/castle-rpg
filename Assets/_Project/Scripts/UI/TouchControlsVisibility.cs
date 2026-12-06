using UnityEngine;
using UnityEngine.InputSystem;

namespace CastleRPG.UI
{
    /// <summary>Shows on-screen controls on touch devices and hides them once a keyboard or gamepad is used.</summary>
    public sealed class TouchControlsVisibility : MonoBehaviour
    {
        [SerializeField] private GameObject touchControls;
        [Tooltip("Show touch controls in the editor for testing.")]
        [SerializeField] private bool showInEditor = true;

        private void Start()
        {
            bool show = Application.isMobilePlatform || (Application.isEditor && showInEditor);
            if (touchControls != null) touchControls.SetActive(show);
        }

        private void Update()
        {
            if (touchControls == null || !touchControls.activeSelf || Application.isMobilePlatform) return;
            // The on-screen stick creates a virtual (non-native) gamepad, so only real pads count.
            foreach (var pad in Gamepad.all)
            {
                if (!pad.native) continue;
                if (pad.leftStick.ReadValue().sqrMagnitude > 0.04f || pad.buttonSouth.isPressed)
                {
                    touchControls.SetActive(false);
                    return;
                }
            }
        }
    }
}

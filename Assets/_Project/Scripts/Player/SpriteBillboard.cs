using UnityEngine;

namespace CastleRPG.Player
{
    /// <summary>
    /// Keeps a flat sprite facing the camera. Only matches the camera's tilt and
    /// yaw, so the sprite stays upright on the ground. Put it on the child that
    /// holds the SpriteRenderer, not on the moving root.
    /// </summary>
    [ExecuteAlways]
    public sealed class SpriteBillboard : MonoBehaviour
    {
        private Transform cam;

        private void LateUpdate()
        {
            if (cam == null)
            {
                if (Camera.main == null) return;
                cam = Camera.main.transform;
            }
            transform.rotation = cam.rotation;
        }
    }
}

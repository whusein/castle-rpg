using CastleRPG.Data;
using UnityEngine;

namespace CastleRPG.Player
{
    /// <summary>
    /// Top-down movement relative to the camera's facing, with collisions from
    /// a CharacterController. Exposes Velocity and Facing for the sprite animator.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMover : MonoBehaviour
    {
        [SerializeField] private InputReader input;
        [SerializeField, Min(0)] private float speed = 4.5f;
        [SerializeField, Min(0)] private float acceleration = 30f;
        [SerializeField] private float gravity = -20f;
        [Tooltip("Stick values below this are ignored.")]
        [SerializeField, Range(0, 0.5f)] private float deadZone = 0.15f;

        private CharacterController controller;
        private Transform cam;
        private Vector3 planarVelocity;
        private float verticalVelocity;

        public Vector3 Velocity => planarVelocity;
        public Facing Facing { get; private set; } = Facing.Down;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (input == null) input = GetComponent<InputReader>();
        }

        private void Start()
        {
            if (Camera.main != null) cam = Camera.main.transform;
        }

        private void Update()
        {
            Vector2 stick = input != null ? input.Move : Vector2.zero;
            if (stick.magnitude < deadZone) stick = Vector2.zero;
            stick = Vector2.ClampMagnitude(stick, 1f);

            // Flatten the camera's axes so a tilted camera still moves the player on the ground.
            Vector3 forward = cam != null ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized : Vector3.forward;
            Vector3 right = cam != null ? Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized : Vector3.right;
            Vector3 target = (right * stick.x + forward * stick.y) * speed;

            planarVelocity = Vector3.MoveTowards(planarVelocity, target, acceleration * Time.deltaTime);

            verticalVelocity = controller.isGrounded ? -1f : verticalVelocity + gravity * Time.deltaTime;

            controller.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (stick != Vector2.zero) Facing = FacingFrom(stick);
        }

        private static Facing FacingFrom(Vector2 v)
        {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y)) return v.x > 0 ? Facing.Right : Facing.Left;
            return v.y > 0 ? Facing.Up : Facing.Down;
        }
    }
}

using CastleRPG.Data;
using UnityEngine;

namespace CastleRPG.Player
{
    /// <summary>
    /// Plays idle or walk frames from a SpriteSetDef in the player's facing
    /// direction. Pixel-art frames are swapped directly, no Animator needed.
    /// </summary>
    public sealed class SpriteDirectionAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteSetDef sprites;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private PlayerMover mover;
        [SerializeField] private float walkThreshold = 0.1f;

        private float timer;
        private int frame;
        private bool wasWalking;

        public void SetSprites(SpriteSetDef set) { sprites = set; frame = 0; timer = 0; }

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (mover == null) mover = GetComponentInParent<PlayerMover>();
        }

        private void Update()
        {
            if (sprites == null || spriteRenderer == null || mover == null) return;

            bool walking = mover.Velocity.magnitude > walkThreshold;
            if (walking != wasWalking) { frame = 0; timer = 0; wasWalking = walking; }

            var clip = walking ? sprites.walk : sprites.idle;
            var frames = clip.For(mover.Facing, out bool flip);
            if (frames == null || frames.Length == 0) return;

            timer += Time.deltaTime;
            float step = 1f / Mathf.Max(1f, sprites.framesPerSecond);
            while (timer >= step) { timer -= step; frame++; }

            spriteRenderer.sprite = frames[frame % frames.Length];
            spriteRenderer.flipX = flip;
        }
    }
}

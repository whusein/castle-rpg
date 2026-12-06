using System;
using UnityEngine;

namespace CastleRPG.Data
{
    /// <summary>
    /// Pixel-art frames for one character. Right-facing frames are optional:
    /// if empty, left frames are mirrored.
    /// </summary>
    [CreateAssetMenu(menuName = "CastleRPG/Sprite Set", fileName = "SPRSET_New")]
    public class SpriteSetDef : GameDef
    {
        [Serializable]
        public class DirectionalClip
        {
            public Sprite[] down = Array.Empty<Sprite>();
            public Sprite[] up = Array.Empty<Sprite>();
            public Sprite[] left = Array.Empty<Sprite>();
            public Sprite[] right = Array.Empty<Sprite>();

            public Sprite[] For(Facing facing, out bool flipX)
            {
                flipX = false;
                switch (facing)
                {
                    case Facing.Up: return up;
                    case Facing.Left: return left;
                    case Facing.Right:
                        if (right != null && right.Length > 0) return right;
                        flipX = true;
                        return left;
                    default: return down;
                }
            }
        }

        public DirectionalClip idle = new DirectionalClip();
        public DirectionalClip walk = new DirectionalClip();
        [Min(1)] public float framesPerSecond = 8f;
        [Tooltip("Pixels per unit used by every character sprite (style lock).")]
        public int pixelsPerUnit = 32;

        protected override string IdPrefix => "sprset";
    }
}

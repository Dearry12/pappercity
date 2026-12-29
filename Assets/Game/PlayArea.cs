using UnityEngine;

namespace PaperCityPanic.Game
{
    // The size of the diorama box in world units. Its middle is at (0, 0).
    public static class PlayArea
    {
        // How much bigger the box is than the first one. Fall speeds and places are still written for the first box,
        // so they are multiplied by this. Things keep their own size, and that is what gives them more room.
        public const float Scale = 1.15f;

        public const float HalfWidth = 3.6f * Scale;
        public const float HalfHeight = 7.6f * Scale;
        public const float GroundTop = -6.9f * Scale;
        public const float RoofHeight = GroundTop + 2.9f;
        public const float DropHeight = HalfHeight - 0.9f;
        public const float DropHalfWidth = HalfWidth - 0.35f;
        public const float AmmoHalfWidth = HalfWidth - 0.7f;
        public const float LostBelow = -HalfHeight - 3f;

        private const float MagnetMargin = 0.7f;
        private const float MagnetBottom = GroundTop + 1f;
        private const float MagnetTop = HalfHeight - 2f;

        public static Vector2 ClampMagnet(Vector2 position)
        {
            position.x = Mathf.Clamp(position.x, -HalfWidth + MagnetMargin, HalfWidth - MagnetMargin);
            position.y = Mathf.Clamp(position.y, MagnetBottom, MagnetTop);
            return position;
        }
    }
}

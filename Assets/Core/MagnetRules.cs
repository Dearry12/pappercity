using System;

namespace PaperCityPanic.Core
{
    // Magnet maths that does not need Unity: reach, pull and speed.
    public static class MagnetRules
    {
        // 1 right at the magnet, falling to 0 at the edge of the reach.
        public static float PullStrength(float distance, float radius)
        {
            if (radius <= 0f || distance >= radius) return 0f;
            return 1f - Math.Max(0f, distance) / radius;
        }

        // The circle grows while the thumb is down. charge: 0 just pressed, 1 full.
        public static float ChargedReach(float fullReach, float startShare, float charge)
        {
            float filled = Math.Max(0f, Math.Min(1f, charge));
            return fullReach * (startShare + (1f - startShare) * filled);
        }

        // The heavier the load, the slower the magnet follows the thumb.
        public static float FollowSpeed(float baseSpeed, float carriedWeight, float slowPerWeight)
        {
            return baseSpeed / (1f + Math.Max(0f, carriedWeight) * slowPerWeight);
        }
    }
}

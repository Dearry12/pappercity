using System;

namespace PaperCityPanic.Core
{
    // Notices when the magnet stays in one place. The cat is clever: it then drops its next item far away from it.
    public sealed class IdleWatch
    {
        private const float IdleTime = 2f;
        private const float SmallMove = 1f;

        private float homeX;
        private float homeY;
        private float still;

        public bool IsIdle => still >= IdleTime;

        public void Tick(float deltaTime, float x, float y)
        {
            float moveX = x - homeX;
            float moveY = y - homeY;
            still += deltaTime;
            if (Math.Sqrt(moveX * moveX + moveY * moveY) <= SmallMove) return;
            homeX = x;
            homeY = y;
            still = 0f;
        }

        // The place from -1 (left wall) to 1 (right wall) that is furthest from x. Near the middle, `side` decides.
        public static float FarSide(float x, float side)
        {
            const float middle = 0.5f;
            return Math.Abs(x) < middle ? side : -Math.Sign(x);
        }
    }
}

using System;

namespace PaperCityPanic.Core
{
    // The magnet's power, shown as the size of its circle. A sting takes one away, and none left means a short stun.
    public sealed class MagnetPower
    {
        public const int Max = 4;

        private const int AfterStun = 2;
        private const float SmallestReach = 0.55f;

        private readonly float safeTime;
        private readonly float recoverTime;
        private readonly float stunTime;
        private float safeLeft;
        private float recoverLeft;
        private float stunLeft;

        public MagnetPower(float safeTime, float recoverTime, float stunTime)
        {
            this.safeTime = safeTime;
            this.recoverTime = recoverTime;
            this.stunTime = stunTime;
        }

        public int Current { get; private set; } = Max;
        public bool IsStunned => stunLeft > 0f;
        public bool IsSafe => safeLeft > 0f;
        public float ReachScale => SmallestReach + (1f - SmallestReach) * Current / Max;

        // Returns false while the magnet is still safe from the last sting.
        public bool TryHit()
        {
            if (IsSafe || IsStunned) return false;
            Current--;
            safeLeft = safeTime;
            recoverLeft = recoverTime;
            if (Current <= 0) stunLeft = stunTime;
            return true;
        }

        // Full power again, also out of a stun.
        public void Restore()
        {
            Current = Max;
            stunLeft = 0f;
        }

        public void MakeSafe(float seconds)
        {
            safeLeft = Math.Max(safeLeft, seconds);
        }

        public void Tick(float deltaTime)
        {
            if (IsStunned)
            {
                stunLeft -= deltaTime;
                if (IsStunned) return;
                Current = AfterStun;
                safeLeft = safeTime;
                recoverLeft = recoverTime;
                return;
            }

            safeLeft = Math.Max(0f, safeLeft - deltaTime);
            if (Current >= Max) return;
            recoverLeft -= deltaTime;
            if (recoverLeft > 0f) return;
            Current++;
            recoverLeft = recoverTime;
        }
    }
}

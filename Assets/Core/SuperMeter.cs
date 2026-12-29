using System;

namespace PaperCityPanic.Core
{
    // Super mode. Enough hostiles in one unbroken combo make it ready, and then it waits until the player starts it.
    public sealed class SuperMeter
    {
        public const int LevelNeed = 10;
        public const int EndlessNeed = 20;
        public const float Duration = 6f;

        // Every bit of time in the circle of Super mode costs a boss this share of its hit points.
        public const float BossTick = 0.5f;

        private const float BossShare = 0.02f;

        private readonly int needed;
        private int charge;

        public SuperMeter(int needed, int charge = 0)
        {
            this.needed = Math.Max(1, needed);
            this.charge = Math.Max(0, Math.Min(this.needed, charge));
        }

        public int Charge => charge;
        public float Fill => (float)charge / needed;
        public bool IsReady => charge >= needed && !IsActive;
        public bool IsActive => TimeLeft > 0f;
        public float TimeLeft { get; private set; }

        public static int BossDamage(int fullHitPoints)
        {
            return Math.Max(1, (int)Math.Ceiling(fullHitPoints * BossShare));
        }

        // Hostiles that fall asleep during Super mode do not count for the next one.
        public void Add()
        {
            if (!IsActive) charge = Math.Min(needed, charge + 1);
        }

        // The combo ended. Once it is full, nothing takes it away.
        public void Break()
        {
            if (charge < needed) charge = 0;
        }

        public bool TryStart()
        {
            if (!IsReady) return false;
            charge = 0;
            TimeLeft = Duration;
            return true;
        }

        // Returns true at the moment Super mode ends.
        public bool Tick(float deltaTime)
        {
            if (!IsActive) return false;
            TimeLeft = Math.Max(0f, TimeLeft - deltaTime);
            return !IsActive;
        }

        public void Stop()
        {
            TimeLeft = 0f;
        }
    }
}

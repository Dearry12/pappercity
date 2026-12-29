using System;

namespace PaperCityPanic.Core
{
    // The state of the city in percent. The city falls at zero.
    public sealed class CityState
    {
        public const float Full = 100f;

        public float Integrity { get; private set; } = Full;
        public bool IsDestroyed => Integrity <= 0f;
        public bool IsWhole => Integrity >= Full;

        public void TakeDamage(float amount)
        {
            if (amount < 0f) throw new ArgumentOutOfRangeException(nameof(amount));
            Integrity = Math.Max(0f, Integrity - amount);
        }

        // Tape repairs a city that is still standing.
        public void Repair(float amount)
        {
            if (IsDestroyed) return;
            Integrity = Math.Min(Full, Integrity + amount);
        }
    }
}

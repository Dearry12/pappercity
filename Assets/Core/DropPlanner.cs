using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // One kind of item that may appear, from the cat or from the city.
    public readonly struct DropEntry
    {
        public readonly ItemRole Role;
        public readonly float UnlockTime;
        public readonly float Chance;
        public readonly bool IsLight;

        // isLight: a light hostile that may join the panic.
        public DropEntry(ItemRole role, float unlockTime, float chance, bool isLight)
        {
            Role = role;
            UnlockTime = unlockTime;
            Chance = chance;
            IsLight = isLight;
        }
    }

    // Entry: the item's number in the list. Position: -1 at the left edge, 1 at the right edge.
    public readonly struct Drop
    {
        public readonly int Entry;
        public readonly float Position;

        public Drop(int entry, float position)
        {
            Entry = entry;
            Position = position;
        }
    }

    public readonly struct DropPace
    {
        public readonly float StartInterval;
        public readonly float EndInterval;
        public readonly int MaxAmmo;

        public DropPace(float startInterval, float endInterval, int maxAmmo)
        {
            StartInterval = startInterval;
            EndInterval = endInterval;
            MaxAmmo = maxAmmo;
        }
    }

    // Decides which item appears, when, and where.
    // The same seed gives the same order, so a round can be repeated for balancing.
    public sealed class DropPlanner
    {
        private const float MinPositionGap = 0.35f;
        private const float PanicInterval = 0.5f;

        private readonly IReadOnlyList<DropEntry> entries;
        private readonly DropPace pace;
        private readonly Random random;
        private float wait;
        private float lastPosition;

        public DropPlanner(IReadOnlyList<DropEntry> entries, DropPace pace, int seed)
        {
            this.entries = entries;
            this.pace = pace;
            random = new Random(seed);
        }

        // ammoInPlay keeps the screen from filling up with ammo.
        public bool TryPlan(float deltaTime, float elapsed, float progress, bool isPanic, int ammoInPlay, out Drop drop)
        {
            drop = default;
            wait -= deltaTime;
            if (wait > 0f) return false;

            wait = pace.StartInterval + (pace.EndInterval - pace.StartInterval) * progress;
            if (isPanic) wait *= PanicInterval;
            int entry = PickEntry(elapsed, isPanic, ammoInPlay);
            if (entry < 0) return false;

            drop = new Drop(entry, PickPosition());
            return true;
        }

        private int PickEntry(float elapsed, bool isPanic, int ammoInPlay)
        {
            float total = 0f;
            for (int i = 0; i < entries.Count; i++)
            {
                if (IsAllowed(entries[i], elapsed, isPanic, ammoInPlay)) total += entries[i].Chance;
            }
            if (total <= 0f) return -1;

            float roll = (float)random.NextDouble() * total;
            int picked = -1;
            for (int i = 0; i < entries.Count; i++)
            {
                if (!IsAllowed(entries[i], elapsed, isPanic, ammoInPlay)) continue;
                picked = i;
                roll -= entries[i].Chance;
                if (roll < 0f) break;
            }
            return picked;
        }

        private bool IsAllowed(DropEntry entry, float elapsed, bool isPanic, int ammoInPlay)
        {
            if (elapsed < entry.UnlockTime) return false;
            if (entry.Role == ItemRole.Hostile) return !isPanic || entry.IsLight;
            return ammoInPlay < pace.MaxAmmo;
        }

        // Moved away when it is too close to the last drop, so the player keeps moving.
        private float PickPosition()
        {
            float position = (float)random.NextDouble() * 2f - 1f;
            if (Math.Abs(position - lastPosition) < MinPositionGap)
            {
                position += position < 0f ? MinPositionGap * 2f : -MinPositionGap * 2f;
            }
            lastPosition = position;
            return position;
        }
    }
}

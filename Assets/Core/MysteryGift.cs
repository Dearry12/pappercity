using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // What can be in a mystery gift. All of it is good.
    public enum Treat { Magic, Repair, Pulse, Scraps }

    // The gift that floats into the box. The player has to hold it in the circle for a while, with hostiles all around.
    public sealed class MysteryGift
    {
        public const float OpenTime = 3f;
        public const int Scraps = 15;
        public const float Repair = 15f;

        // The city is fine above this, so a repair would be a poor gift.
        private const float GoodCity = 90f;

        // Letting go for a throw costs only a little.
        private const float LoseSpeed = 0.35f;

        private float held;

        public float Progress => Math.Min(1f, held / OpenTime);
        public bool IsOpen { get; private set; }

        // Returns true at the moment it opens.
        public bool Tick(float deltaTime, bool isInCircle)
        {
            if (IsOpen) return false;
            held = isInCircle ? held + deltaTime : Math.Max(0f, held - deltaTime * LoseSpeed);
            IsOpen = held >= OpenTime;
            return IsOpen;
        }

        // Only something the player can use right now.
        public static Treat Pick(float cityIntegrity, bool hasMagic, bool canFillPulse, int seed)
        {
            var choices = new List<Treat> { Treat.Scraps };
            if (hasMagic) choices.Add(Treat.Magic);
            if (canFillPulse) choices.Add(Treat.Pulse);
            if (cityIntegrity < GoodCity) choices.Add(Treat.Repair);
            return choices[new Random(seed).Next(choices.Count)];
        }
    }
}

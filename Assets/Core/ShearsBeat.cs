using System;

namespace PaperCityPanic.Core
{
    // Pruning shears open and close in a steady beat. Closed, they shrug off half of every hit. Open, metal hits twice as hard.
    public static class ShearsBeat
    {
        public const float ClosedTime = 1.6f;
        public const float OpenTime = 1.7f;

        private const int OpenStrength = 2;

        // age: how long the shears have been falling. They come down closed.
        public static bool IsOpen(float age)
        {
            return age % (ClosedTime + OpenTime) >= ClosedTime;
        }

        public static int Strength(int power, bool isOpen)
        {
            return isOpen ? power * OpenStrength : Math.Max(1, power / 2);
        }
    }
}

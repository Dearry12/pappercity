using System;

namespace PaperCityPanic.Core
{
    // The maths for ammo hitting a hostile.
    public static class HitRules
    {
        private const float LeverStart = 0.5f;
        private const int LeverMultiplier = 2;

        // distanceFromCenter: 0 in the middle of the item, 1 at its end.
        // A long item such as the ruler takes double damage near its ends.
        public static int Damage(int power, bool isLever, float distanceFromCenter)
        {
            bool isNearEnd = isLever && Math.Abs(distanceFromCenter) >= LeverStart;
            return isNearEnd ? power * LeverMultiplier : power;
        }

        // The power it takes to use up these hit points. damageOfHundred: what a throw with a power of 100 does right now.
        public static int PowerNeeded(int hitPoints, int damageOfHundred)
        {
            return (hitPoints * 100 + damageOfHundred - 1) / damageOfHundred;
        }
    }
}

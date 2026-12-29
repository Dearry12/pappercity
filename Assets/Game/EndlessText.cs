using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What the player reads about waves and gifts.
    public static class EndlessText
    {
        public static string Title(int wave)
        {
            if (EndlessRules.IsBoss(wave)) return "The boss is coming!";
            switch (EndlessRules.TwistOf(wave))
            {
                case Twist.Swarm: return "Swarm: weak, but many!";
                case Twist.HeavyMetal: return "Only the tough ones!";
                case Twist.SlowGlue: return "Glue rain: slow, but thick!";
                case Twist.Blackout: return "Lights out!";
                case Twist.FullPanic: return "Full panic!";
                default: return "Protect the city!";
            }
        }

        public static string Title(Gift gift)
        {
            switch (gift)
            {
                case Gift.Repair: return "City repair";
                case Gift.FullPulse: return "Full pulse";
                default: return "Double score";
            }
        }

        public static string Description(Gift gift)
        {
            switch (gift)
            {
                case Gift.Repair: return "The city gets " + EndlessRules.GiftRepair + "% back";
                case Gift.FullPulse: return "The pulse is ready right away";
                default: return "Every point counts twice for " + (int)EndlessRules.GoldenTime + " s";
            }
        }

        public static string Thousands(int score)
        {
            return score.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

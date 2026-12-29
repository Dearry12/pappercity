using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What the player reads about difficulties and challenge cards.
    public static class DifficultyText
    {
        public static string Title(Difficulty difficulty)
        {
            return difficulty == Difficulty.VeryHard ? "Very Hard" : difficulty.ToString();
        }

        public static string Description(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Hard: return "Tougher hostiles\n1 challenge card";
                case Difficulty.VeryHard: return "Much tougher hostiles\n2 challenge cards";
                default: return "The level you know";
            }
        }

        public static string Title(ChallengeCard card)
        {
            switch (card)
            {
                case ChallengeCard.LightsOut: return "Lights out";
                case ChallengeCard.Swarm: return "Swarm";
                case ChallengeCard.ToughOnes: return "Tough ones";
                case ChallengeCard.GlueRain: return "Glue rain";
                case ChallengeCard.FullPanic: return "Full panic";
                case ChallengeCard.SmallCircle: return "Small circle";
                case ChallengeCard.LightHands: return "Light hands";
                case ChallengeCard.NoPulse: return "No pulse";
                case ChallengeCard.OneCard: return "One card";
                case ChallengeCard.GlassCity: return "Glass city";
                default: return card.ToString();
            }
        }

        public static string Description(ChallengeCard card)
        {
            switch (card)
            {
                case ChallengeCard.LightsOut: return "Light only near the magnet";
                case ChallengeCard.Swarm: return "Twice as many hostiles";
                case ChallengeCard.ToughOnes: return "No easy hostiles";
                case ChallengeCard.GlueRain: return "Slow, but with more hit points";
                case ChallengeCard.FullPanic: return "The cat panics from the start";
                case ChallengeCard.SmallCircle: return "The magnet reaches less far";
                case ChallengeCard.LightHands: return "Carry only " + ChallengeSet.PiecesInLightHands + " pieces";
                case ChallengeCard.NoPulse: return "The pulse button is off";
                case ChallengeCard.OneCard: return "Only your first card works";
                case ChallengeCard.GlassCity: return "The city takes double damage";
                default: return "";
            }
        }

        // Empty when the magnet is strong enough. power: the number on the Upgrade page.
        public static string PowerAdvice(Difficulty difficulty, int world, int power)
        {
            int fitting = DifficultyRules.FittingPower(difficulty, world);
            return power >= fitting ? "" : "Magnet power " + fitting + " fits here. Yours is " + power + ".";
        }
    }
}

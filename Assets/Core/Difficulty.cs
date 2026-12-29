using System;

namespace PaperCityPanic.Core
{
    // Every level can be played three times over. The order is used in the save file.
    public enum Difficulty { Normal, Hard, VeryHard }

    // The numbers behind Hard and Very Hard.
    // The first world grows most, because the player comes back to it with a much stronger magnet.
    public static class DifficultyRules
    {
        public static readonly int Count = Enum.GetValues(typeof(Difficulty)).Length;

        private static readonly float[] HardHitPoints = { 4.4f, 2.2f, 2.2f, 1.8f, 1.6f };
        private static readonly float[] VeryHardHitPoints = { 18f, 6.2f, 4.1f, 2.5f, 1.9f };
        private static readonly int[] HardPower = { 3, 5, 7, 9, 11 };
        private static readonly int[] VeryHardPower = { 8, 9, 10, 10, 12 };

        // How many challenge cards the player has to pick, and how many there are to choose from.
        public static int CardsToPick(Difficulty difficulty)
        {
            return (int)difficulty;
        }

        public static int CardsOffered(Difficulty difficulty)
        {
            return difficulty == Difficulty.Normal ? 0 : (int)difficulty + 2;
        }

        public static float HitPointScale(Difficulty difficulty, int world)
        {
            switch (difficulty)
            {
                case Difficulty.Hard: return At(HardHitPoints, world);
                case Difficulty.VeryHard: return At(VeryHardHitPoints, world);
                default: return 1f;
            }
        }

        public static int HitPoints(int usual, float scale)
        {
            return Math.Max(1, (int)Math.Round(usual * scale));
        }

        // The time between two drops.
        public static float IntervalScale(Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Hard: return 0.92f;
                case Difficulty.VeryHard: return 0.82f;
                default: return 1f;
            }
        }

        // The magnet power that fits, as shown on the Upgrade page. 0 when there is nothing to say.
        public static int FittingPower(Difficulty difficulty, int world)
        {
            switch (difficulty)
            {
                case Difficulty.Hard: return At(HardPower, world);
                case Difficulty.VeryHard: return At(VeryHardPower, world);
                default: return 0;
            }
        }

        private static T At<T>(T[] values, int world)
        {
            return values[Math.Max(0, Math.Min(world, values.Length - 1))];
        }
    }
}

namespace PaperCityPanic.Core
{
    // Up to three stars for a won level: finish it, keep the city whole, and never get stunned.
    public readonly struct LevelStars
    {
        public const int Max = 3;
        public const float SafeCity = 80f;

        private const int ScrapsPerStar = 5;

        public readonly bool IsCitySafe;
        public readonly bool WasNeverStunned;

        public LevelStars(float cityIntegrity, bool wasStunned)
        {
            IsCitySafe = cityIntegrity >= SafeCity;
            WasNeverStunned = !wasStunned;
        }

        public int Count => 1 + (IsCitySafe ? 1 : 0) + (WasNeverStunned ? 1 : 0);

        // Every sleeping hostile gives back one scrap of the paper it cut.
        public int Scraps(int hostilesAsleep)
        {
            return hostilesAsleep + Count * ScrapsPerStar;
        }
    }
}

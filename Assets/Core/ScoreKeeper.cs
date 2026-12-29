using System;

namespace PaperCityPanic.Core
{
    // Score and combo. The combo grows with every sleeping hostile, and ends after too long a wait or when the city is hit.
    public sealed class ScoreKeeper
    {
        public const int MaxMultiplier = 10;

        private readonly float comboTime;
        private float timeLeft;
        private float doubleLeft;

        public ScoreKeeper(float comboTime)
        {
            this.comboTime = comboTime;
        }

        public int Score { get; private set; }
        public int Combo { get; private set; }
        public int BestCombo { get; private set; }

        // For a while, every point counts twice.
        public bool IsDouble => doubleLeft > 0f;
        public float DoubleLeft => doubleLeft;
        public int Multiplier => Math.Min(MaxMultiplier, Math.Max(1, Combo));

        public void HostileSlept(int points)
        {
            Combo++;
            BestCombo = Math.Max(BestCombo, Combo);
            timeLeft = comboTime;
            Score += points * Multiplier * (IsDouble ? 2 : 1);
        }

        // Points for a good deed. It also keeps the combo alive, but does not make it longer.
        public void AddBonus(int points)
        {
            if (Combo > 0) timeLeft = comboTime;
            Score += points * (IsDouble ? 2 : 1);
        }

        public void StartDouble(float seconds)
        {
            doubleLeft = seconds;
        }

        public void BreakCombo()
        {
            Combo = 0;
            timeLeft = 0f;
        }

        public void Tick(float deltaTime)
        {
            doubleLeft = Math.Max(0f, doubleLeft - deltaTime);
            if (Combo == 0) return;
            timeLeft -= deltaTime;
            if (timeLeft <= 0f) BreakCombo();
        }
    }
}

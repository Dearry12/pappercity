namespace PaperCityPanic.Core
{
    public enum RoundResult { Playing, Won, Lost }

    // One round: hold out until the cat is tired, then clean up the hostiles that are left.
    public sealed class RoundState
    {
        private const float PanicStart = 0.55f;
        private const float PanicTime = 7f;

        private readonly float duration;
        private readonly bool hasPanic;
        private readonly bool isAllPanic;

        public RoundState(float duration, bool hasPanic, bool isAllPanic = false)
        {
            this.duration = duration;
            this.hasPanic = hasPanic || isAllPanic;
            this.isAllPanic = isAllPanic;
        }

        public float Elapsed { get; private set; }
        public RoundResult Result { get; private set; }
        public bool IsCatTired => Elapsed >= duration;
        public bool IsPanic => hasPanic && Elapsed >= duration * PanicFrom && Elapsed < duration * PanicTo;

        // When the panic starts and ends, as a share of the round. Both are 0 without a panic.
        public float PanicFrom => hasPanic && !isAllPanic ? PanicStart : 0f;
        public float PanicTo => isAllPanic ? 1f : hasPanic ? PanicStart + PanicTime / duration : 0f;
        public float Progress => IsCatTired ? 1f : Elapsed / duration;

        public void Tick(float deltaTime, bool isCityDestroyed, int hostilesLeft)
        {
            if (Result != RoundResult.Playing) return;
            Elapsed += deltaTime;
            if (isCityDestroyed) Result = RoundResult.Lost;
            else if (IsCatTired && hostilesLeft == 0) Result = RoundResult.Won;
        }
    }
}

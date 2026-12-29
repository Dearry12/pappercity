namespace PaperCityPanic.Core
{
    // Decides when to tell the player to let go. New players need it most: many of them keep holding, and never find out how to throw.
    // It stops after a few good throws, and comes back for anyone who keeps holding with a clear shot.
    public sealed class ReleaseCoach
    {
        public const int ThrowsToLearn = 3;

        private const float NewDelay = 0.12f;
        private const float WaitDelay = 2f;
        private const float LearnedDelay = 4f;

        // The game only waits for so long, so nobody can win by standing still.
        private const float SlowTime = 3f;

        private readonly bool isNew;
        private int goodThrows;
        private float shotTime;

        public ReleaseCoach(bool isNew)
        {
            this.isNew = isNew;
        }

        public bool HasLearned => goodThrows >= ThrowsToLearn;
        public bool IsShowing { get; private set; }
        public bool IsSlow => IsShowing && isNew && !HasLearned && shotTime < Delay + SlowTime;
        private float Delay => HasLearned ? LearnedDelay : isNew ? NewDelay : WaitDelay;

        // hasShot: letting go now would hit something.
        public void Tick(float deltaTime, bool isHolding, bool hasShot)
        {
            shotTime = isHolding && hasShot ? shotTime + deltaTime : 0f;
            IsShowing = shotTime >= Delay;
        }

        public void Thrown()
        {
            goodThrows++;
            shotTime = 0f;
            IsShowing = false;
        }
    }
}

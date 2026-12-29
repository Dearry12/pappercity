using System;

namespace PaperCityPanic.Core
{
    // What can happen to a city in the middle of a level. Fan and Tilt make it harder, the others help.
    public enum Surprise { None, Fan, Steam, Buttons, Tilt, Sunflowers }

    public enum SurprisePhase { Waiting, Warning, Running, Over }

    // Picks the moment of the one surprise in a level. It waits for a panic to end, and it always gives a warning first.
    public sealed class SurprisePlan
    {
        public const float WarningTime = 1.5f;
        public const float RunTime = 6f;

        private const float Earliest = 0.22f;
        private const float Latest = 0.42f;

        // The panic starts soon after this share of the round, so a late surprise moves behind it.
        private const float LastBeforePanic = 0.38f;
        private const float AfterPanic = 0.74f;

        private readonly float startAt;
        private float phaseLeft;

        public SurprisePlan(Surprise surprise, float duration, bool hasPanic, int seed)
        {
            Surprise = surprise;
            Phase = surprise == Surprise.None ? SurprisePhase.Over : SurprisePhase.Waiting;
            float share = Earliest + (Latest - Earliest) * (float)new Random(seed).NextDouble();
            if (hasPanic && share > LastBeforePanic) share = AfterPanic;
            startAt = share * duration;
        }

        public Surprise Surprise { get; }
        public SurprisePhase Phase { get; private set; }

        // Returns true at the moment a new phase starts.
        public bool Tick(float deltaTime, float elapsed, bool isPanic)
        {
            switch (Phase)
            {
                case SurprisePhase.Waiting:
                    if (elapsed < startAt || isPanic) return false;
                    Phase = SurprisePhase.Warning;
                    phaseLeft = WarningTime;
                    return true;
                case SurprisePhase.Warning:
                    phaseLeft -= deltaTime;
                    if (phaseLeft > 0f) return false;
                    Phase = SurprisePhase.Running;
                    phaseLeft = RunTime;
                    return true;
                case SurprisePhase.Running:
                    phaseLeft -= deltaTime;
                    if (phaseLeft > 0f) return false;
                    Phase = SurprisePhase.Over;
                    return true;
                default: return false;
            }
        }
    }
}

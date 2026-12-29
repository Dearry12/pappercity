using System;

namespace PaperCityPanic.Core
{
    public enum TutorialStep { Welcome, PickUp, Shoot, Tough, Practice, CatBar, CityBar, Ready }

    // Explain: a sheet or a pointer waits for a tap. Try: the player does it. Praise: a short moment of joy.
    public enum TutorialPhase { Explain, Try, Praise }

    public enum TutorialHint { HoldAndDrag, PickUpMore, GetCloser, LetGo, KeepAway, Defend, Refill, CityHit }

    // The lessons before the first level. Every step teaches one thing, and the next one only starts once the player has done it.
    // Nothing here can be lost.
    public sealed class Tutorial
    {
        public const int MetalNeeded = 3;
        public const int PracticeHostiles = 3;

        private const float PraiseTime = 1.7f;
        private const float NoticeTime = 2.2f;

        private int asleepBefore;
        private int asleepNow;
        private float praiseLeft;
        private float hurtLeft;
        private float cityHitLeft;

        public TutorialStep Step { get; private set; }
        public TutorialPhase Phase { get; private set; }

        // How many hostiles fell asleep in this step.
        public int Asleep => asleepNow - asleepBefore;
        public bool IsDone => Step == TutorialStep.Ready;

        private bool IsTask => Step >= TutorialStep.PickUp && Step <= TutorialStep.Practice;

        // The player tapped the button of the sheet.
        public void Confirm()
        {
            if (Phase != TutorialPhase.Explain || IsDone) return;
            if (!IsTask)
            {
                Step++;
                return;
            }
            Phase = TutorialPhase.Try;
            asleepBefore = asleepNow;
            hurtLeft = 0f;
            cityHitLeft = 0f;
        }

        // asleep: all hostiles put to sleep since the start.
        public void Tick(float deltaTime, int metalHeld, int asleep)
        {
            asleepNow = asleep;
            hurtLeft = Math.Max(0f, hurtLeft - deltaTime);
            cityHitLeft = Math.Max(0f, cityHitLeft - deltaTime);
            if (Phase == TutorialPhase.Try && IsTaskDone(metalHeld))
            {
                Phase = TutorialPhase.Praise;
                praiseLeft = PraiseTime;
            }
            else if (Phase == TutorialPhase.Praise)
            {
                praiseLeft -= deltaTime;
                if (praiseLeft > 0f) return;
                Phase = TutorialPhase.Explain;
                Step++;
            }
        }

        public void MagnetWasStung()
        {
            hurtLeft = NoticeTime;
        }

        public void CityWasHit()
        {
            cityHitLeft = NoticeTime;
        }

        // What helps the player most right now.
        // isInReach: a hostile is inside the circle, so letting go would hit it.
        public TutorialHint Hint(int metalHeld, bool isInReach)
        {
            if (Step == TutorialStep.PickUp) return TutorialHint.HoldAndDrag;
            if (hurtLeft > 0f) return TutorialHint.KeepAway;
            if (cityHitLeft > 0f) return TutorialHint.CityHit;
            if (Step == TutorialStep.Practice)
            {
                if (metalHeld == 0) return TutorialHint.Refill;
                return isInReach ? TutorialHint.LetGo : TutorialHint.Defend;
            }
            if (metalHeld < (Step == TutorialStep.Tough ? MetalNeeded : 1)) return TutorialHint.PickUpMore;
            return isInReach ? TutorialHint.LetGo : TutorialHint.GetCloser;
        }

        private bool IsTaskDone(int metalHeld)
        {
            switch (Step)
            {
                case TutorialStep.PickUp: return metalHeld >= MetalNeeded;
                case TutorialStep.Practice: return Asleep >= PracticeHostiles;
                default: return Asleep >= 1;
            }
        }
    }
}

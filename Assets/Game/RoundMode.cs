using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // What happened in a round, for the screen that follows.
    public readonly struct RoundReport
    {
        public readonly int Asleep;
        public readonly bool WasStunned;
        public readonly int PulseCharge;
        public readonly int SuperCharge;
        public readonly int PeopleSaved;
        public readonly int PulsesUsed;

        public RoundReport(int asleep, bool wasStunned, int pulseCharge, int superCharge, int peopleSaved, int pulsesUsed)
        {
            Asleep = asleep;
            WasStunned = wasStunned;
            PulseCharge = pulseCharge;
            SuperCharge = superCharge;
            PeopleSaved = peopleSaved;
            PulsesUsed = pulsesUsed;
        }
    }

    // What a round is played for: a level on the map, or a wave of Endless Panic.
    // The mode decides the level, the strength of the magnet and the hostiles, and what comes after the round.
    public abstract class RoundMode
    {
        public abstract WorldDefinition World { get; }
        public abstract LevelDefinition Level { get; }

        // Shown at the start of the round.
        public abstract string Title { get; }
        public abstract CardBook Cards { get; }
        public abstract CityState City { get; }
        public abstract ScoreKeeper Score { get; }

        // Added to every piece of metal.
        public abstract int ExtraPower { get; }
        public abstract float FallScale { get; }
        public virtual float CityDamageScale => 1f;
        public virtual int PulseCharge => 0;
        public virtual int SuperNeed => SuperMeter.LevelNeed;
        public virtual int SuperCharge => 0;

        // In a lesson, the cat only drops what the lesson asks for, and the round cannot be won or lost.
        public virtual bool IsLesson => false;

        // The tips that were already shown, or null when this mode gives none.
        public virtual TipBook Tips => null;
        public virtual Twist Twist => Twist.None;

        // The challenge cards of Hard and Very Hard. None of them anywhere else.
        public virtual ChallengeSet Challenge => ChallengeSet.None;

        // The missions of today, or null when nothing counts for them.
        public virtual DailyMissions Missions => null;

        // A player who may not know yet how to throw.
        public virtual bool IsBeginner => false;

        // The demos the player has seen, or null when this mode shows none.
        public virtual DemoBook Demos => null;

        // The album of sleeping tools, or null when nothing counts for it.
        public virtual ToolAlbum Album => null;

        // Only set in Endless Panic.
        public virtual EndlessRun Run => null;

        public virtual int HitPointsOf(ItemDefinition item)
        {
            return item.hitPoints;
        }

        // Paper scraps found in the middle of a round.
        public virtual void AddScraps(int amount)
        {
        }

        // Saves what has been counted so far, because the player may leave from the pause sheet.
        public virtual void Keep()
        {
        }

        public virtual void Lose()
        {
        }

        public abstract void ShowWon(RoundReport report);
        public abstract void ShowLost(RoundReport report);
        public abstract Dialog OpenPause(System.Action onResume);
    }
}

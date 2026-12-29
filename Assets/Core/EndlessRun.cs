using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    public enum Gift { Repair, FullPulse, GoldenTime }

    // One choice after a wave: more magnet power, or a card.
    public readonly struct RunSkill
    {
        public readonly bool IsPower;
        public readonly CardId Card;

        private RunSkill(bool isPower, CardId card)
        {
            IsPower = isPower;
            Card = card;
        }

        public static RunSkill Power => new RunSkill(true, default);

        public static RunSkill Of(CardId card)
        {
            return new RunSkill(false, card);
        }
    }

    // One run of Endless Panic, kept from wave to wave. Everyone starts with the same magnet and one card of their choice,
    // so the record shows skill and not how much was bought.
    public sealed class EndlessRun
    {
        private const int CardOffers = 2;

        public EndlessRun(CardId? firstCard, float comboTime, int scoreToBeat = 0)
        {
            ScoreToBeat = scoreToBeat;
            Cards.OpenSlots(CardBook.Kinds);
            if (firstCard.HasValue) Cards.Add(firstCard.Value);
            Score = new ScoreKeeper(comboTime);
        }

        public CardBook Cards { get; } = new CardBook();
        public CityState City { get; } = new CityState();
        public ScoreKeeper Score { get; }

        // The record from before this run.
        public int ScoreToBeat { get; }

        // The wave being played, counted from 0. That is also the number of waves done.
        public int Wave { get; private set; }
        public int Power { get; private set; }
        public int GiftsTaken { get; private set; }

        // How full the pulse was at the end of the last wave.
        public int PulseCharge { get; set; }

        // How full Super mode was at the end of the last wave.
        public int SuperCharge { get; set; }
        public int NextGiftAt => EndlessRules.GiftScore(GiftsTaken);
        public bool HasGiftWaiting => Score.Score >= NextGiftAt;

        // How far the score is between the last gift and the next one, from 0 to 1.
        public float GiftProgress
        {
            get
            {
                float from = GiftsTaken == 0 ? 0f : EndlessRules.GiftScore(GiftsTaken - 1);
                return Math.Max(0f, Math.Min(1f, (Score.Score - from) / (NextGiftAt - from)));
            }
        }

        public void FinishWave()
        {
            City.Repair(EndlessRules.RepairAfter(Wave));
            Wave++;
        }

        // Power can always be picked. The cards are random, and never one that is already full.
        public List<RunSkill> OfferSkills(Random random)
        {
            var skills = new List<RunSkill> { RunSkill.Power };
            foreach (CardId card in Cards.Offer(CardOffers, random)) skills.Add(RunSkill.Of(card));
            return skills;
        }

        public void Take(RunSkill skill)
        {
            if (skill.IsPower) Power++;
            else Cards.Add(skill.Card);
        }

        // The caller fills the pulse, because the pulse belongs to the round.
        public void Open(Gift gift)
        {
            GiftsTaken++;
            if (gift == Gift.Repair) City.Repair(EndlessRules.GiftRepair);
            else if (gift == Gift.GoldenTime) Score.StartDouble(EndlessRules.GoldenTime);
        }
    }
}

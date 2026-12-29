using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // The order is used for the pictures. New cards go at the end.
    public enum ChallengeCard
    {
        LightsOut,
        Swarm,
        ToughOnes,
        GlueRain,
        FullPanic,
        SmallCircle,
        LightHands,
        NoPulse,
        OneCard,
        GlassCity
    }

    // The challenge cards picked for one round on Hard or Very Hard, and everything they change together.
    public sealed class ChallengeSet
    {
        public const int PiecesInLightHands = 3;

        public static readonly int Kinds = Enum.GetValues(typeof(ChallengeCard)).Length;
        public static readonly ChallengeSet None = new ChallengeSet(new ChallengeCard[0]);

        private readonly List<ChallengeCard> cards;

        public ChallengeSet(IEnumerable<ChallengeCard> cards)
        {
            this.cards = new List<ChallengeCard>(cards);
        }

        public IReadOnlyList<ChallengeCard> Cards => cards;

        public bool IsDark => Has(ChallengeCard.LightsOut);
        public bool IsAllPanic => Has(ChallengeCard.FullPanic);
        public bool HasOnlyToughOnes => Has(ChallengeCard.ToughOnes);
        public bool HasPulse => !Has(ChallengeCard.NoPulse);
        public bool HasOneCard => Has(ChallengeCard.OneCard);

        public float ReachScale => Has(ChallengeCard.SmallCircle) ? 0.8f : 1f;
        public float CityDamageScale => Has(ChallengeCard.GlassCity) ? 2f : 1f;
        public float FallScale => Has(ChallengeCard.GlueRain) ? 0.65f : 1f;

        public float HitPointScale
        {
            get
            {
                float scale = 1f;
                if (Has(ChallengeCard.Swarm)) scale *= 0.9f;
                if (Has(ChallengeCard.GlueRain)) scale *= 1.55f;
                if (Has(ChallengeCard.LightHands)) scale *= 0.8f;
                if (Has(ChallengeCard.OneCard)) scale *= 0.62f;
                return scale;
            }
        }

        public float IntervalScale
        {
            get
            {
                float scale = 1f;
                if (Has(ChallengeCard.Swarm)) scale *= 0.5f;
                if (Has(ChallengeCard.ToughOnes)) scale *= 1.3f;
                if (Has(ChallengeCard.FullPanic)) scale *= 1.3f;
                return scale;
            }
        }

        public bool Has(ChallengeCard card)
        {
            return cards.Contains(card);
        }

        public int Capacity(int usual)
        {
            return Has(ChallengeCard.LightHands) ? Math.Min(usual, PiecesInLightHands) : usual;
        }

        // Random cards without twins. Three of them decide who the cat drops, and only one of those can be there at a time.
        public static List<ChallengeCard> Offer(int count, int seed)
        {
            var random = new Random(seed);
            var crowds = new List<ChallengeCard> { ChallengeCard.Swarm, ChallengeCard.ToughOnes, ChallengeCard.FullPanic };
            ChallengeCard crowd = crowds[random.Next(crowds.Count)];
            var left = new List<ChallengeCard>();
            for (int i = 0; i < Kinds; i++)
            {
                var card = (ChallengeCard)i;
                if (card == crowd || !crowds.Contains(card)) left.Add(card);
            }

            var offer = new List<ChallengeCard>();
            while (offer.Count < count && left.Count > 0)
            {
                int pick = random.Next(left.Count);
                offer.Add(left[pick]);
                left.RemoveAt(pick);
            }
            return offer;
        }
    }
}

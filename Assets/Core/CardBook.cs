using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // The order is used in the save file. New cards go at the end.
    public enum CardId
    {
        BigPull,
        ExtraClips,
        HeavyShot,
        Ricochet,
        PaperFan,
        PatchTape,
        QuickPulse,
        Shield,
        StickyAir,
        Boomerang,
        PaperPopper,
        StaticSpark
    }

    // The Magnet Cards the player has, and the ones in use. Only as many as there are slots work at the same time.
    // Finding the same card again raises its level, up to the limit of that card.
    public sealed class CardBook
    {
        public const int FirstSlots = 3;
        public static readonly int Kinds = Enum.GetValues(typeof(CardId)).Length;

        // What one level of a card is worth. The card texts use the same numbers.
        public const int ReachPercent = 8;
        public const int PiecesHeld = 2;
        public const int SlowFallPercent = 8;
        public const int CircleSlowPercent = 15;
        public const int SleepersSaved = 2;
        public const float RepairPercent = 0.8f;

        private const int UsualLimit = 3;
        private const int SlowestSpark = 6;
        private const int SecondLevelCost = 60;
        private const int ThirdLevelCost = 120;

        private readonly int[] levels = new int[Kinds];
        private readonly List<CardId> inUse = new List<CardId>();

        public int Slots { get; private set; } = FirstSlots;
        public IReadOnlyList<CardId> InUse => inUse;

        // True when the player has more cards than are in use, so there is something to choose.
        public bool HasSpare => Owned > inUse.Count;

        public int Owned
        {
            get
            {
                int count = 0;
                foreach (int level in levels) count += level > 0 ? 1 : 0;
                return count;
            }
        }

        public float ReachScale => 1f + ReachPercent * 0.01f * Active(CardId.BigPull);
        public int ExtraCapacity => PiecesHeld * Active(CardId.ExtraClips);
        public int FirstShotBonus => Active(CardId.HeavyShot);
        public int Bounces => Active(CardId.Ricochet);
        public float FallScale => 1f - SlowFallPercent * 0.01f * Active(CardId.PaperFan);
        public float RepairPerHostile => RepairPercent * Active(CardId.PatchTape);
        public int PulseDiscount => SleepersSaved * Active(CardId.QuickPulse);
        public bool HasShield => Active(CardId.Shield) > 0;

        // How fast hostiles fall inside the magnet's circle.
        public float CircleFallScale => 1f - CircleSlowPercent * 0.01f * Active(CardId.StickyAir);

        // How many pieces of every volley fly back to the magnet.
        public int ReturningPieces => Active(CardId.Boomerang);

        // How many pieces of a ball fly on to other hostiles.
        public int BurstPieces => BurstAt(Active(CardId.PaperPopper));

        // A spark jumps after this many hits. Zero means never.
        public int HitsPerSpark => SparkAt(Active(CardId.StaticSpark));

        public static int BurstAt(int level)
        {
            return level == 0 ? 0 : 1 + level;
        }

        public static int SparkAt(int level)
        {
            return level == 0 ? 0 : SlowestSpark - level;
        }

        // The paper scraps for the next level, or 0 when there is nothing to upgrade.
        public int UpgradeCost(CardId card)
        {
            int level = Level(card);
            if (level == 0 || IsFull(card)) return 0;
            return level == 1 ? SecondLevelCost : ThirdLevelCost;
        }

        // The level the player has, also when the card is not in use.
        public int Level(CardId card)
        {
            return levels[(int)card];
        }

        public bool IsInUse(CardId card)
        {
            return inUse.Contains(card);
        }

        public bool IsFull(CardId card)
        {
            return Level(card) >= LimitOf(card);
        }

        // A new card goes straight into a free slot.
        public void Add(CardId card)
        {
            if (IsFull(card)) return;
            levels[(int)card]++;
            if (Level(card) == 1) SetInUse(card, true);
        }

        // A copy with nothing but one card, for the One card challenge. Without a card in use it stays empty.
        public CardBook OnlyFirst()
        {
            var one = new CardBook();
            if (inUse.Count == 0) return one;
            CardId first = inUse[0];
            for (int i = 0; i < Level(first); i++) one.Add(first);
            return one;
        }

        // Returns false when the card is not owned, or when every slot is taken.
        public bool SetInUse(CardId card, bool isUsed)
        {
            if (!isUsed)
            {
                inUse.Remove(card);
                return true;
            }
            if (IsInUse(card)) return true;
            if (Level(card) == 0 || inUse.Count >= Slots) return false;
            inUse.Add(card);
            return true;
        }

        // Every sleeping boss opens one more slot.
        public void OpenSlots(int count)
        {
            Slots = count;
            while (inUse.Count > Slots) inUse.RemoveAt(inUse.Count - 1);
        }

        // Puts back a saved choice. The slots are counted afterwards, with OpenSlots.
        public void LoadInUse(IEnumerable<int> cards)
        {
            inUse.Clear();
            foreach (int number in cards)
            {
                var card = (CardId)number;
                if (number < Kinds && Level(card) > 0 && !IsInUse(card)) inUse.Add(card);
            }
        }

        // Random choices without twins, and without cards that are already full.
        public List<CardId> Offer(int count, Random random)
        {
            var choices = new List<CardId>();
            for (int i = 0; i < Kinds; i++)
            {
                if (!IsFull((CardId)i)) choices.Add((CardId)i);
            }
            while (choices.Count > count) choices.RemoveAt(random.Next(choices.Count));
            return choices;
        }

        private int Active(CardId card)
        {
            return IsInUse(card) ? Level(card) : 0;
        }

        public static int LimitOf(CardId card)
        {
            switch (card)
            {
                case CardId.Shield: return 1;
                case CardId.PaperPopper: return 2;
                default: return UsualLimit;
            }
        }
    }
}

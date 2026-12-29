using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // Three things a day that the player does not have yet. The shop needs no materials, so it helps when a recipe lacks one.
    public sealed class DailyShop
    {
        public const int Offers = 3;

        private readonly List<TownGood> offers = new List<TownGood>();

        public int Day { get; private set; } = -1;
        public IReadOnlyList<TownGood> Today => offers;

        // Returns true when there is something new. At most one offer is rare.
        public bool StartDay(int day, Town town)
        {
            if (day == Day) return false;
            Day = day;
            offers.Clear();
            var random = new Random(day * 31 + 7);
            var left = new List<TownGood>();
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                if (TownGoods.TierOf(good) != GoodTier.Gift && !town.Owns(good)) left.Add(good);
            }
            while (offers.Count < Offers && left.Count > 0)
            {
                TownGood good = left[random.Next(left.Count)];
                offers.Add(good);
                left.Remove(good);
                if (TownGoods.TierOf(good) == GoodTier.Rare) left.RemoveAll(other => TownGoods.TierOf(other) == GoodTier.Rare);
            }
            return offers.Count > 0;
        }

        public List<int> ToNumbers()
        {
            var numbers = new List<int>();
            if (Day < 0) return numbers;
            numbers.Add(Day);
            foreach (TownGood good in offers) numbers.Add((int)good);
            return numbers;
        }

        public void Load(int[] numbers)
        {
            if (numbers.Length == 0) return;
            Day = numbers[0];
            offers.Clear();
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < TownGoods.Count) offers.Add((TownGood)numbers[i]);
            }
        }
    }
}

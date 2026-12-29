using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // Origami gems and the materials of every world. Gems are only earned by playing, and never sold.
    public sealed class Wallet
    {
        public static readonly int Materials = Enum.GetValues(typeof(CraftMaterial)).Length;

        private readonly int[] materials = new int[Materials];

        public int Gems { get; private set; }

        public int Count(CraftMaterial material)
        {
            return materials[(int)material];
        }

        public void Add(Prize prize)
        {
            AddGems(prize.Gems);
            Add(prize.Material, prize.MaterialCount);
        }

        public void Add(CraftMaterial material, int count)
        {
            materials[(int)material] += Math.Max(0, count);
        }

        public void AddGems(int count)
        {
            Gems += Math.Max(0, count);
        }

        // How many pieces of one material the shop takes for one piece of another.
        public const int TradeRate = 3;

        public bool Trade(CraftMaterial from, CraftMaterial to)
        {
            if (from == to || Count(from) < TradeRate) return false;
            materials[(int)from] -= TradeRate;
            materials[(int)to]++;
            return true;
        }

        public bool Has(Price price)
        {
            return Gems >= price.Gems && Count(price.Material) >= price.MaterialCount;
        }

        public void Spend(Price price)
        {
            if (!Has(price)) throw new InvalidOperationException("Not enough in the wallet");
            Gems -= price.Gems;
            materials[(int)price.Material] -= price.MaterialCount;
        }

        public bool IsEmpty
        {
            get
            {
                foreach (int count in materials)
                {
                    if (count > 0) return false;
                }
                return Gems == 0;
            }
        }

        // Pours everything into another wallet.
        public void MoveTo(Wallet other)
        {
            other.AddGems(Gems);
            Gems = 0;
            for (int i = 0; i < materials.Length; i++)
            {
                other.materials[i] += materials[i];
                materials[i] = 0;
            }
        }

        public List<int> ToNumbers()
        {
            var numbers = new List<int> { Gems };
            numbers.AddRange(materials);
            return numbers;
        }

        // start: where the numbers of this wallet begin. Missing ones count as zero.
        public void Load(int[] numbers, int start)
        {
            Gems = At(numbers, start);
            for (int i = 0; i < materials.Length; i++) materials[i] = At(numbers, start + 1 + i);
        }

        private static int At(int[] numbers, int index)
        {
            return index < numbers.Length ? numbers[index] : 0;
        }
    }
}

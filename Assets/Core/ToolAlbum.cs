using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // Every kind of sharp tool that can fall asleep. The order is used in the save file. New tools go at the end.
    public enum ToolId
    {
        None, Pushpin, Compass, Scissors, Ruler, GiantScissors, Toothpick, Fork, Grater, PizzaCutter,
        Needle, SafetyPin, SeamRipper, PincushionKing, Nail, Screw, BoxCutter, OldSaw, PushpinBox, TwinScissors,
        Rose, Trowel, Claw, Shears, OldRake
    }

    // Collects the tools that were put to sleep. Every tool has three stars, every world has a page, and a full page brings something for the town.
    public sealed class ToolAlbum
    {
        public const int StarsPerTool = 3;
        public const int PageGems = 3;

        private static readonly int[] Goals = { 10, 50, 200 };
        private static readonly int[] BossGoals = { 1, 3, 10 };

        // The boss lies at the end of its page.
        private static readonly ToolId[][] Pages =
        {
            new[] { ToolId.Pushpin, ToolId.Compass, ToolId.Scissors, ToolId.Ruler, ToolId.PushpinBox, ToolId.GiantScissors },
            new[] { ToolId.Toothpick, ToolId.Fork, ToolId.Grater, ToolId.PizzaCutter },
            new[] { ToolId.Needle, ToolId.SafetyPin, ToolId.SeamRipper, ToolId.TwinScissors, ToolId.PincushionKing },
            new[] { ToolId.Nail, ToolId.Screw, ToolId.BoxCutter, ToolId.OldSaw },
            new[] { ToolId.Rose, ToolId.Trowel, ToolId.Claw, ToolId.Shears, ToolId.OldRake }
        };

        // A tidy place for the tools of every page.
        private static readonly TownGood[] PageGoods = { TownGood.PencilCup, TownGood.CutleryTray, TownGood.SewingTin, TownGood.ToolBox, TownGood.GardenShed };

        private static readonly int Kinds = Enum.GetValues(typeof(ToolId)).Length;

        private readonly int[] counts = new int[Kinds];
        private readonly int[] starsTaken = new int[Kinds];
        private readonly bool[] pagesTaken = new bool[Pages.Length];

        public static int PageCount => Pages.Length;

        // Without None.
        public static int ToolCount => Kinds - 1;

        public static IReadOnlyList<ToolId> PageOf(int page)
        {
            return Pages[page];
        }

        public static bool IsBoss(ToolId tool)
        {
            foreach (ToolId[] page in Pages)
            {
                if (page[page.Length - 1] == tool) return true;
            }
            return false;
        }

        // How often a tool has to fall asleep for its next stars.
        public static int GoalOf(ToolId tool, int star)
        {
            return (IsBoss(tool) ? BossGoals : Goals)[star];
        }

        public static TownGood GoodOf(int page)
        {
            return PageGoods[page];
        }

        // What one star brings: scraps, then the material of its world, then gems.
        public static Prize PrizeOf(ToolId tool, int star)
        {
            bool isBoss = IsBoss(tool);
            switch (star)
            {
                case 0: return new Prize(isBoss ? 30 : 20, 0);
                case 1: return new Prize(0, 0, Prize.MaterialOf(FindPage(tool)), isBoss ? 8 : 5);
                default: return new Prize(0, isBoss ? 2 : 1);
            }
        }

        private static int FindPage(ToolId tool)
        {
            return Array.FindIndex(Pages, page => Array.IndexOf(page, tool) >= 0);
        }

        public int Count(ToolId tool)
        {
            return counts[(int)tool];
        }

        public bool IsFound(ToolId tool)
        {
            return Count(tool) > 0;
        }

        public int FoundCount
        {
            get
            {
                int found = 0;
                foreach (int count in counts)
                {
                    if (count > 0) found++;
                }
                return found;
            }
        }

        public int FoundOn(int page)
        {
            int found = 0;
            foreach (ToolId tool in Pages[page])
            {
                if (IsFound(tool)) found++;
            }
            return found;
        }

        public int StarsOf(ToolId tool)
        {
            int stars = 0;
            while (stars < StarsPerTool && Count(tool) >= GoalOf(tool, stars)) stars++;
            return stars;
        }

        // Returns true the first time this tool falls asleep.
        public bool Add(ToolId tool)
        {
            if (tool == ToolId.None) return false;
            return ++counts[(int)tool] == 1;
        }

        // For tools the player must have met before there was an album.
        public void Find(ToolId tool)
        {
            if (tool != ToolId.None && !IsFound(tool)) counts[(int)tool] = 1;
        }

        public int StarsTaken(ToolId tool)
        {
            return starsTaken[(int)tool];
        }

        public bool HasStarGift(ToolId tool)
        {
            return StarsOf(tool) > StarsTaken(tool);
        }

        // One star at a time, from the first to the last.
        public Prize TakeStar(ToolId tool)
        {
            return HasStarGift(tool) ? PrizeOf(tool, starsTaken[(int)tool]++) : default;
        }

        public bool IsPageFull(int page)
        {
            return FoundOn(page) == Pages[page].Length;
        }

        public bool IsPageTaken(int page)
        {
            return pagesTaken[page];
        }

        public bool HasPageGift(int page)
        {
            return IsPageFull(page) && !pagesTaken[page];
        }

        public bool TakePage(int page)
        {
            if (!HasPageGift(page)) return false;
            pagesTaken[page] = true;
            return true;
        }

        // A gift on this page, for a tool or for the whole page.
        public bool HasGiftOn(int page)
        {
            return HasPageGift(page) || Array.Exists(Pages[page], HasStarGift);
        }

        public bool HasGift
        {
            get
            {
                for (int page = 0; page < Pages.Length; page++)
                {
                    if (HasGiftOn(page)) return true;
                }
                return false;
            }
        }

        // First how often every tool slept, then the stars taken, and then one number for every page.
        public List<int> ToNumbers()
        {
            var numbers = new List<int>();
            for (int i = 1; i < Kinds; i++)
            {
                numbers.Add(counts[i]);
                numbers.Add(starsTaken[i]);
            }
            return numbers;
        }

        public List<int> PageNumbers()
        {
            var numbers = new List<int>();
            foreach (bool isTaken in pagesTaken) numbers.Add(isTaken ? 1 : 0);
            return numbers;
        }

        // Missing numbers count as zero, so an old save can have fewer tools.
        public void Load(int[] numbers, int[] pageNumbers)
        {
            for (int i = 1; i < Kinds; i++)
            {
                counts[i] = At(numbers, (i - 1) * 2);
                starsTaken[i] = Math.Min(StarsPerTool, At(numbers, (i - 1) * 2 + 1));
            }
            for (int i = 0; i < pagesTaken.Length; i++) pagesTaken[i] = At(pageNumbers, i) > 0;
        }

        private static int At(int[] numbers, int index)
        {
            return index < numbers.Length ? numbers[index] : 0;
        }
    }
}

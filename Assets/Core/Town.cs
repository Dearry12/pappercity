using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // The places at a house and on its resident that can be dressed up.
    public enum LookSpot { Wall, Roof, Door, Left, Right, Hat, Clothes }

    // Someone who lives in the town, with a house and up to five hearts.
    public sealed class Resident
    {
        public static readonly int Spots = Enum.GetValues(typeof(LookSpot)).Length;

        private readonly TownGood?[] looks = new TownGood?[Spots];

        public Resident(ResidentId id)
        {
            Id = id;
            looks[(int)LookSpot.Wall] = Residents.HomeOf(id, GoodKind.Wall);
            looks[(int)LookSpot.Roof] = Residents.HomeOf(id, GoodKind.Roof);
            looks[(int)LookSpot.Door] = Residents.HomeOf(id, GoodKind.Door);
        }

        public ResidentId Id { get; }
        public int Hearts { get; internal set; }

        // Null after the last wish.
        public TownGood? Wish => Hearts < Residents.Wishes ? Residents.WishOf(Id, Hearts) : (TownGood?)null;

        // Null for an empty place.
        public TownGood? Look(LookSpot spot)
        {
            return looks[(int)spot];
        }

        internal void SetLook(LookSpot spot, TownGood? good)
        {
            looks[(int)spot] = good;
        }

        // Which goods fit into a place.
        public static GoodKind KindFor(LookSpot spot)
        {
            switch (spot)
            {
                case LookSpot.Wall: return GoodKind.Wall;
                case LookSpot.Roof: return GoodKind.Roof;
                case LookSpot.Door: return GoodKind.Door;
                case LookSpot.Hat: return GoodKind.Hat;
                case LookSpot.Clothes: return GoodKind.Clothes;
                default: return GoodKind.Yard;
            }
        }

        // A house always has walls, a roof and a door. Everything else can be left out.
        public static bool CanBeEmpty(LookSpot spot)
        {
            return spot > LookSpot.Door;
        }
    }

    // The town of the saved paper people. Wishes bring hearts, and hearts open more plots, so there is always something to do
    // with the people who already live here. Nothing in the town ever goes away or gets sad.
    public sealed class Town
    {
        public const int PeoplePerResident = 8;
        public const int Choices = 2;
        public const int Stages = 5;

        private const int NumbersPerResident = 9;

        private static readonly int[] HeartsForStage = { 0, 6, 16, 26, 40 };
        private static readonly int[] PlotsAtStage = { 2, 4, 6, 9, 12 };

        private readonly List<Resident> residents = new List<Resident> { new Resident(ResidentId.Bella), new Resident(ResidentId.Flora) };
        private readonly HashSet<TownGood> owned = new HashSet<TownGood>();

        public IReadOnlyList<Resident> Residents => residents;

        // How many saved people have already brought someone new.
        public int PeopleUsed { get; private set; }

        public int Hearts
        {
            get
            {
                int total = 0;
                foreach (Resident resident in residents) total += resident.Hearts;
                return total;
            }
        }

        // From 1 to Stages.
        public int Stage
        {
            get
            {
                int stage = 1;
                while (stage < Stages && Hearts >= HeartsForStage[stage]) stage++;
                return stage;
            }
        }

        public int Plots => PlotsAt(Stage);
        public bool HasFreePlot => residents.Count < Plots;

        public static int PlotsAt(int stage)
        {
            return PlotsAtStage[stage - 1];
        }

        public static int HeartsFor(int stage)
        {
            return HeartsForStage[stage - 1];
        }

        // The stage that opens a plot, counted from 0.
        public static int StageOfPlot(int plot)
        {
            int stage = 1;
            while (stage < Stages && PlotsAt(stage) <= plot) stage++;
            return stage;
        }

        public bool Owns(TownGood good)
        {
            return owned.Contains(good);
        }

        public bool Lives(ResidentId id)
        {
            return residents.Exists(resident => resident.Id == id);
        }

        public bool Add(TownGood good)
        {
            return owned.Add(good);
        }

        // Someone new is at the gate: enough people were saved, and there is a plot and a resident left.
        public bool CanWelcome(int savedPeople)
        {
            return savedPeople - PeopleUsed >= PeoplePerResident && HasFreePlot && NextChoices(null).Count > 0;
        }

        // The two who would like to move in. Worlds where the player saved the most people come first,
        // and the two come from different worlds when that is possible.
        // peopleFrom: how many people were saved in a world, or null when that does not matter.
        public List<ResidentId> NextChoices(Func<int, int> peopleFrom)
        {
            var waiting = new List<ResidentId>();
            for (ResidentId id = 0; (int)id < Core.Residents.Count; id++)
            {
                if (!Lives(id) && !Core.Residents.IsRare(id)) waiting.Add(id);
            }
            if (peopleFrom != null)
            {
                waiting.Sort((a, b) =>
                {
                    int byPeople = peopleFrom(Core.Residents.WorldOf(b)).CompareTo(peopleFrom(Core.Residents.WorldOf(a)));
                    return byPeople != 0 ? byPeople : a.CompareTo(b);
                });
            }

            var choices = new List<ResidentId>();
            foreach (ResidentId id in waiting)
            {
                bool isNewWorld = !choices.Exists(other => Core.Residents.WorldOf(other) == Core.Residents.WorldOf(id));
                if (choices.Count < Choices && isNewWorld) choices.Add(id);
            }
            foreach (ResidentId id in waiting)
            {
                if (choices.Count < Choices && !choices.Contains(id)) choices.Add(id);
            }
            return choices;
        }

        public bool Welcome(ResidentId id, int savedPeople)
        {
            if (!CanWelcome(savedPeople) || Core.Residents.IsRare(id) || Lives(id)) return false;
            PeopleUsed += PeoplePerResident;
            residents.Add(new Resident(id));
            return true;
        }

        // For the rare ones, after they have been paid for.
        public bool WelcomeRare(ResidentId id)
        {
            if (!HasFreePlot || !Core.Residents.IsRare(id) || Lives(id)) return false;
            residents.Add(new Resident(id));
            return true;
        }

        // What the wish of a resident costs: the recipe the first time, and only a little for one more.
        public Price WishPrice(Resident resident)
        {
            if (!resident.Wish.HasValue) return default;
            TownGood good = resident.Wish.Value;
            return Owns(good) ? TownGoods.AgainPriceOf(good) : TownGoods.RecipeOf(good);
        }

        // Puts the wish at the house and gives a heart. The yard fills up left and right in turn.
        // Returns the gift for the fifth heart, or null.
        public TownGood? Grant(Resident resident)
        {
            if (!resident.Wish.HasValue) return null;
            TownGood good = resident.Wish.Value;
            Add(good);
            resident.SetLook(resident.Hearts % 2 == 0 ? LookSpot.Left : LookSpot.Right, good);
            resident.Hearts++;
            if (resident.Hearts < Core.Residents.Wishes) return null;

            TownGood gift = Core.Residents.GiftOf(resident.Id);
            Add(gift);
            for (LookSpot spot = 0; (int)spot < Resident.Spots; spot++)
            {
                if (Resident.KindFor(spot) != TownGoods.KindOf(gift)) continue;
                resident.SetLook(spot, gift);
                break;
            }
            return gift;
        }

        // Everything a resident can have in one place: the look they brought, and what the player owns.
        public List<TownGood> ChoicesFor(Resident resident, LookSpot spot)
        {
            GoodKind kind = Resident.KindFor(spot);
            var found = new List<TownGood>();
            if (!Resident.CanBeEmpty(spot)) found.Add(Core.Residents.HomeOf(resident.Id, kind));
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                if (TownGoods.KindOf(good) == kind && Owns(good) && !found.Contains(good)) found.Add(good);
            }
            return found;
        }

        // Changing a look is free. Returns false for something the player does not have.
        public bool Dress(Resident resident, LookSpot spot, TownGood? good)
        {
            if (!good.HasValue && !Resident.CanBeEmpty(spot)) return false;
            if (good.HasValue && !ChoicesFor(resident, spot).Contains(good.Value)) return false;
            resident.SetLook(spot, good);
            return true;
        }

        public List<int> ToNumbers()
        {
            var numbers = new List<int> { PeopleUsed };
            foreach (Resident resident in residents)
            {
                numbers.Add((int)resident.Id);
                numbers.Add(resident.Hearts);
                for (LookSpot spot = 0; (int)spot < Resident.Spots; spot++) numbers.Add(resident.Look(spot).HasValue ? (int)resident.Look(spot).Value + 1 : 0);
            }
            return numbers;
        }

        public List<int> OwnedNumbers()
        {
            var numbers = new List<int>();
            foreach (TownGood good in owned) numbers.Add((int)good);
            numbers.Sort();
            return numbers;
        }

        // Numbers that make no sense are left out, so one bad entry does not cost the rest of the town.
        public void Load(int[] numbers, int[] ownedNumbers)
        {
            foreach (int number in ownedNumbers)
            {
                if (number < TownGoods.Count) Add((TownGood)number);
            }
            if (numbers.Length <= NumbersPerResident) return;
            PeopleUsed = numbers[0];
            residents.Clear();
            for (int start = 1; start + NumbersPerResident <= numbers.Length; start += NumbersPerResident)
            {
                var id = (ResidentId)numbers[start];
                if (numbers[start] >= Core.Residents.Count || Lives(id)) continue;
                var resident = new Resident(id) { Hearts = Math.Min(Core.Residents.Wishes, numbers[start + 1]) };
                residents.Add(resident);
                for (LookSpot spot = 0; (int)spot < Resident.Spots; spot++)
                {
                    int look = numbers[start + 2 + (int)spot];
                    Dress(resident, spot, look > 0 ? (TownGood)(look - 1) : (TownGood?)null);
                }
            }
        }
    }
}

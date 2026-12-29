using System;
using System.Collections.Generic;
using System.Globalization;

namespace PaperCityPanic.Core
{
    // The player's progress: open levels, stars, paper scraps, Magnet Cards, crafted things, and losses in a row on the current level.
    // Losing never takes anything away. The level is played again with slightly slower hostiles.
    public sealed class Campaign
    {
        private const float HelpPerLoss = 0.08f;
        private const int MaxHelp = 4;
        private const int FirstPowerCost = 100;
        private const int PowerCostStep = 60;
        private const int TutorialScraps = 30;
        private const int TutorialSkipped = 1;
        private const int TutorialFinished = 2;
        private const string Version = "v2";
        private const char PartSeparator = '|';
        private const char NumberSeparator = ',';

        // Saves from before the world map only knew how many levels were won, and the first world has five levels.
        private const int OldLevelCount = 5;

        // One list for every difficulty.
        private readonly List<int>[] stars = { new List<int>(), new List<int>(), new List<int>() };
        private readonly List<int> people = new List<int>();
        private int tutorialState;

        // The number of levels won in a row, which is also the number of the newest open level.
        public int Unlocked { get; private set; }
        public int Current { get; private set; }

        // How the current level is played.
        public Difficulty Difficulty { get; private set; }
        public int Losses { get; private set; }
        public int Scraps { get; private set; }

        // The records of Endless Panic.
        public int EndlessScore { get; private set; }
        public int EndlessWaves { get; private set; }

        // Magnet power bought with scraps. Every level makes all metal hit 1 harder.
        public int PowerBought { get; private set; }
        public int PowerCost => FirstPowerCost + PowerCostStep * PowerBought;
        public CardBook Cards { get; } = new CardBook();
        public CraftBook Crafts { get; } = new CraftBook();

        public DemoBook Demos { get; } = new DemoBook();
        public TipBook Tips { get; } = new TipBook();
        public Wallet Wallet { get; } = new Wallet();
        public DailyMissions Missions { get; } = new DailyMissions();
        public Town Town { get; } = new Town();
        public DailyShop Shop { get; } = new DailyShop();
        public ToolAlbum Album { get; } = new ToolAlbum();

        // True for a save from before there was an album. The tools of the levels won so far still have to be found.
        public bool MissesAlbum { get; private set; }

        // True for a save from before there were materials and gems. The prizes of the levels won so far are still to come.
        public bool MissesPrizes { get; private set; }

        // Only someone who has never played gets the tutorial by itself.
        public bool NeedsTutorial => tutorialState == 0 && Unlocked == 0 && Losses == 0 && EndlessScore == 0;

        // After every loss the hostiles fall a little slower.
        public float HelpScale => 1f - HelpPerLoss * Math.Min(MaxHelp, Losses);
        public float FallScale => Cards.FallScale * HelpScale;

        public int TotalStars
        {
            get
            {
                int total = 0;
                foreach (List<int> list in stars)
                {
                    foreach (int count in list) total += count;
                }
                return total;
            }
        }

        // All paper people saved so far.
        public int TotalPeople
        {
            get
            {
                int total = 0;
                foreach (int count in people) total += count;
                return total;
            }
        }

        public int PeopleFrom(int world)
        {
            return world >= 0 && world < people.Count ? people[world] : 0;
        }

        // Saved people stay saved, also when the level is lost.
        public void AddPeople(int world, int count)
        {
            if (world < 0 || count <= 0) return;
            while (people.Count <= world) people.Add(0);
            people[world] += count;
        }

        public bool IsOpen(int level)
        {
            return level >= 0 && level <= Unlocked;
        }

        public int StarsAt(int level, Difficulty difficulty = Difficulty.Normal)
        {
            List<int> list = stars[(int)difficulty];
            return level >= 0 && level < list.Count ? list[level] : 0;
        }

        public bool IsCleared(int level, Difficulty difficulty = Difficulty.Normal)
        {
            return StarsAt(level, difficulty) > 0;
        }

        public void Select(int level, Difficulty difficulty = Difficulty.Normal)
        {
            if (!IsOpen(level) || level == Current && difficulty == Difficulty) return;
            Current = level;
            Difficulty = difficulty;
            Losses = 0;
        }

        // Only a better result replaces the stars from an earlier try.
        public void Win(int starCount, int scraps)
        {
            List<int> list = stars[(int)Difficulty];
            while (list.Count <= Current) list.Add(0);
            list[Current] = Math.Max(list[Current], starCount);
            Scraps += Math.Max(0, scraps);
            Losses = 0;
            if (Current == Unlocked) Unlocked++;
        }

        public void Take(Prize prize)
        {
            AddScraps(prize.Scraps);
            Wallet.Add(prize);
        }

        public bool CanPay(Price price)
        {
            return Scraps >= price.Scraps && Wallet.Has(price);
        }

        // Nothing is taken when something is missing.
        public bool Pay(Price price)
        {
            if (!CanPay(price)) return false;
            Scraps -= price.Scraps;
            Wallet.Spend(price);
            return true;
        }

        // At the Craft Table. Gifts have no recipe.
        public bool Make(TownGood good)
        {
            return TownGoods.TierOf(good) != GoodTier.Gift && !Town.Owns(good) && Pay(TownGoods.RecipeOf(good)) && Town.Add(good);
        }

        public bool Buy(TownGood good)
        {
            return ContainsOffer(good) && !Town.Owns(good) && Pay(TownGoods.ShopPriceOf(good)) && Town.Add(good);
        }

        public bool BuyRareResident(ResidentId id)
        {
            return Town.HasFreePlot && !Town.Lives(id) && Residents.IsRare(id) && Pay(new Price(0, Residents.RareGems)) && Town.WelcomeRare(id);
        }

        // Makes what a resident wishes for. gift: what comes back at the fifth heart, or null.
        public bool GrantWish(Resident resident, out TownGood? gift)
        {
            gift = null;
            if (!resident.Wish.HasValue || !Pay(Town.WishPrice(resident))) return false;
            gift = Town.Grant(resident);
            return true;
        }

        private bool ContainsOffer(TownGood good)
        {
            foreach (TownGood offer in Shop.Today)
            {
                if (offer == good) return true;
            }
            return false;
        }

        public void TakeLeftover()
        {
            AddScraps(Missions.TakeLeftover(Wallet));
        }

        // Hands out the prizes an old save could not have, and only once.
        public void GiveMissedPrizes(IEnumerable<Prize> prizes)
        {
            if (!MissesPrizes) return;
            MissesPrizes = false;
            foreach (Prize prize in prizes) Wallet.Add(prize);
        }

        public void FindTools(IEnumerable<ToolId> tools)
        {
            MissesAlbum = false;
            foreach (ToolId tool in tools) Album.Find(tool);
        }

        // The gift for a full page of the album.
        public bool TakePage(int page)
        {
            if (!Album.TakePage(page)) return false;
            Wallet.AddGems(ToolAlbum.PageGems);
            Town.Add(ToolAlbum.GoodOf(page));
            return true;
        }

        // Pays with paper scraps. Nothing changes when there are not enough, or when the item is already there.
        public bool Craft(string item, int price)
        {
            if (price < 0 || Scraps < price || !Crafts.Add(item)) return false;
            Scraps -= price;
            return true;
        }

        // Returns true for a new best score.
        public bool RecordEndless(int score, int wavesDone)
        {
            EndlessWaves = Math.Max(EndlessWaves, wavesDone);
            if (score <= EndlessScore) return false;
            EndlessScore = score;
            return true;
        }

        public void AddScraps(int count)
        {
            Scraps += Math.Max(0, count);
        }

        public void SkipTutorial()
        {
            tutorialState = Math.Max(tutorialState, TutorialSkipped);
        }

        // Returns the paper scraps for finishing the tutorial. They only come once.
        public int FinishTutorial()
        {
            if (tutorialState == TutorialFinished) return 0;
            tutorialState = TutorialFinished;
            Scraps += TutorialScraps;
            return TutorialScraps;
        }

        // One level can be bought from the start, and one more after every sleeping boss.
        public bool CanRaisePower(int bossesBeaten)
        {
            return PowerBought <= bossesBeaten;
        }

        public bool UpgradePower(int bossesBeaten)
        {
            if (!CanRaisePower(bossesBeaten) || Scraps < PowerCost) return false;
            Scraps -= PowerCost;
            PowerBought++;
            return true;
        }

        // Raises the level of an owned card for paper scraps. The first copy always comes from winning a level.
        public bool UpgradeCard(CardId card)
        {
            int cost = Cards.UpgradeCost(card);
            if (cost == 0 || Scraps < cost) return false;
            Scraps -= cost;
            Cards.Add(card);
            return true;
        }

        // True when the magnet or a card in use can be upgraded now, or when a spare card fits into a free slot.
        public bool HasUpgrade(int bossesBeaten)
        {
            if (CanRaisePower(bossesBeaten) && Scraps >= PowerCost) return true;
            if (Cards.HasSpare && Cards.InUse.Count < Cards.Slots) return true;
            foreach (CardId card in Cards.InUse)
            {
                int cost = Cards.UpgradeCost(card);
                if (cost > 0 && cost <= Scraps) return true;
            }
            return false;
        }

        public void Lose()
        {
            Losses++;
        }

        public string ToText()
        {
            var cards = new int[CardBook.Kinds];
            for (int i = 0; i < cards.Length; i++) cards[i] = Cards.Level((CardId)i);
            var inUse = new List<int>();
            foreach (CardId card in Cards.InUse) inUse.Add((int)card);
            return string.Join(PartSeparator.ToString(), Version, Join(new[] { Unlocked, Current, Losses, Scraps, PowerBought, EndlessScore, EndlessWaves, tutorialState, Tips.Seen }), Join(cards), Join(stars[0]), Crafts.ToText(), Join(inUse), Join(people),
                ((int)Difficulty).ToString(CultureInfo.InvariantCulture), Join(Wallet.ToNumbers()), Join(stars[1]), Join(stars[2]), Join(Missions.ToNumbers()),
                Join(Town.ToNumbers()), Join(Town.OwnedNumbers()), Join(Shop.ToNumbers()),
                Join(Album.ToNumbers()), Join(Album.PageNumbers()),
                Demos.Seen.ToString(CultureInfo.InvariantCulture));
        }

        // An empty or broken save gives a fresh start.
        public static Campaign FromText(string text)
        {
            string[] parts = (text ?? "").Split(PartSeparator);
            if (parts.Length < 4 || parts[0] != Version) return FromOldText(text);

            var campaign = new Campaign();
            int[] numbers = ReadNumbers(parts[1]);
            campaign.Unlocked = At(numbers, 0);
            campaign.Current = Math.Min(At(numbers, 1), campaign.Unlocked);
            campaign.Losses = At(numbers, 2);
            campaign.Scraps = At(numbers, 3);
            campaign.PowerBought = At(numbers, 4);
            campaign.EndlessScore = At(numbers, 5);
            campaign.EndlessWaves = At(numbers, 6);
            campaign.tutorialState = At(numbers, 7);
            campaign.Tips.Load(At(numbers, 8));
            campaign.AddCards(ReadNumbers(parts[2]), 0);
            campaign.AddStars(Difficulty.Normal, parts[3]);
            if (parts.Length > 4) campaign.Crafts.Load(parts[4]);
            if (parts.Length > 5) campaign.Cards.LoadInUse(ReadNumbers(parts[5]));
            if (parts.Length > 6) campaign.people.AddRange(ReadNumbers(parts[6]));
            campaign.MissesPrizes = parts.Length <= 8;
            if (parts.Length > 7) campaign.Difficulty = (Difficulty)Math.Min(DifficultyRules.Count - 1, At(ReadNumbers(parts[7]), 0));
            if (parts.Length > 8) campaign.Wallet.Load(ReadNumbers(parts[8]), 0);
            if (parts.Length > 9) campaign.AddStars(Difficulty.Hard, parts[9]);
            if (parts.Length > 10) campaign.AddStars(Difficulty.VeryHard, parts[10]);
            if (parts.Length > 11) campaign.Missions.Load(ReadNumbers(parts[11]));
            if (parts.Length > 13) campaign.Town.Load(ReadNumbers(parts[12]), ReadNumbers(parts[13]));
            if (parts.Length > 14) campaign.Shop.Load(ReadNumbers(parts[14]));
            campaign.MissesAlbum = parts.Length <= 16;
            if (parts.Length > 16) campaign.Album.Load(ReadNumbers(parts[15]), ReadNumbers(parts[16]));
            if (parts.Length > 17) campaign.Demos.Load(At(ReadNumbers(parts[17]), 0));
            return campaign;
        }

        // Old saves hold the level, the losses, and then the stickers, which are cards now. Won levels get one star each.
        private static Campaign FromOldText(string text)
        {
            var campaign = new Campaign();
            int[] numbers = ReadNumbers(text);
            campaign.Unlocked = Math.Min(OldLevelCount, At(numbers, 0));
            campaign.Current = campaign.Unlocked;
            for (int i = 0; i < campaign.Unlocked; i++) campaign.stars[0].Add(1);
            campaign.MissesPrizes = campaign.Unlocked > 0;
            campaign.MissesAlbum = campaign.Unlocked > 0;
            campaign.AddCards(numbers, 2);
            return campaign;
        }

        private void AddStars(Difficulty difficulty, string text)
        {
            foreach (int count in ReadNumbers(text)) stars[(int)difficulty].Add(Math.Min(LevelStars.Max, count));
        }

        private void AddCards(int[] counts, int start)
        {
            for (int i = 0; i < CardBook.Kinds; i++)
            {
                var card = (CardId)i;
                int count = At(counts, start + i);
                for (int n = 0; n < count && !Cards.IsFull(card); n++) Cards.Add(card);
            }
        }

        private static string Join(IEnumerable<int> numbers)
        {
            var parts = new List<string>();
            foreach (int number in numbers) parts.Add(number.ToString(CultureInfo.InvariantCulture));
            return string.Join(NumberSeparator.ToString(), parts);
        }

        private static int[] ReadNumbers(string text)
        {
            if (string.IsNullOrEmpty(text)) return new int[0];
            string[] parts = text.Split(NumberSeparator);
            var numbers = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                bool isNumber = int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int number);
                numbers[i] = isNumber ? Math.Max(0, number) : 0;
            }
            return numbers;
        }

        private static int At(int[] numbers, int index)
        {
            return index < numbers.Length ? numbers[index] : 0;
        }
    }
}

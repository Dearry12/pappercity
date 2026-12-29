using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // The order is used in the save file. New missions go at the end.
    public enum MissionId
    {
        SleepHostiles,
        PickUpMetal,
        WinLevels,
        UsePulse,
        CraftThing,
        BigBall,
        SavePeople,
        SwingThrows,
        StartSuper,
        ThreeStars,
        WinHard,
        NoPulseWin,
        WholeCity,
        OneCardWin,
        ReachWave
    }

    // What the player can do right now, so there are only missions that are possible.
    public struct MissionNeeds
    {
        public int OpenWorlds;
        public bool CanCraft;
        public bool HasPeople;
        public bool HasCards;
        public bool HasHard;
        public bool HasEndless;
    }

    public sealed class Mission
    {
        public Mission(MissionId id, int progress, bool isTaken, Prize prize)
        {
            Id = id;
            Progress = progress;
            IsTaken = isTaken;
            Prize = prize;
        }

        public MissionId Id { get; }
        public int Progress { get; internal set; }

        // True when the player has taken the gift.
        public bool IsTaken { get; internal set; }
        public Prize Prize { get; }
        public int Goal => DailyMissions.GoalOf(Id);
        public bool IsDone => Progress >= Goal;
    }

    // Three missions a day: one easy, one medium and one hard. All three together bring gems and a stamp, and a full
    // stamp card brings more gems. Nothing is ever lost: gifts nobody took wait in Leftover, and the stamp card has no end.
    public sealed class DailyMissions
    {
        public const int PerDay = 3;
        public const int StampsNeeded = 5;
        public const int BonusGems = 2;
        public const int StampGems = 5;

        private const int EasyScraps = 30;
        private const int MaterialsEach = 3;
        private const int KindsPerPart = 5;

        private static readonly int[] Goals = { 60, 80, 2, 3, 1, 3, 5, 10, 2, 1, 1, 1, 1, 1, 8 };

        private readonly List<Mission> today = new List<Mission>();
        private readonly Wallet leftover = new Wallet();
        private int day;
        private bool isBonusTaken;

        // The easy, the medium and the hard mission. Empty before the first day.
        public IReadOnlyList<Mission> Today => today;
        public bool CanSwap { get; private set; }
        public int Stamps { get; private set; }

        // Gifts from earlier days.
        public int LeftoverScraps { get; private set; }
        public Wallet Leftover => leftover;
        public bool HasLeftover => LeftoverScraps > 0 || !leftover.IsEmpty;

        public int DoneCount
        {
            get
            {
                int count = 0;
                foreach (Mission mission in today) count += mission.IsDone ? 1 : 0;
                return count;
            }
        }

        public bool IsBonusTaken => isBonusTaken;
        public bool IsBonusReady => today.Count == PerDay && DoneCount == PerDay && !isBonusTaken;
        public bool IsCardFull => Stamps >= StampsNeeded;

        // True when there is something to take.
        public bool HasGift
        {
            get
            {
                foreach (Mission mission in today)
                {
                    if (mission.IsDone && !mission.IsTaken) return true;
                }
                return IsBonusReady || IsCardFull || HasLeftover;
            }
        }

        public static int GoalOf(MissionId id)
        {
            return Goals[(int)id];
        }

        // dayNumber: counts the days of the phone's calendar. Returns true when there are new missions.
        public bool StartDay(int dayNumber, MissionNeeds needs)
        {
            if (today.Count == PerDay && dayNumber == day) return false;
            KeepGifts();
            var old = new List<MissionId>();
            foreach (Mission mission in today) old.Add(mission.Id);
            today.Clear();
            day = dayNumber;
            isBonusTaken = false;
            CanSwap = true;
            var random = new Random(dayNumber);
            for (int part = 0; part < PerDay; part++) today.Add(Create(part, old, needs, random));
            return true;
        }

        // Trades one unfinished mission for another of the same kind. This works once a day.
        public bool Swap(int index, MissionNeeds needs)
        {
            if (!CanSwap || today[index].IsDone) return false;
            MissionId old = today[index].Id;
            Mission next = Create(index, new[] { old }, needs, new Random(day + PerDay));
            if (next.Id == old) return false;
            today[index] = next;
            CanSwap = false;
            return true;
        }

        // Returns true when this finishes the mission.
        public bool Count(MissionId id, int amount = 1)
        {
            foreach (Mission mission in today)
            {
                if (mission.Id == id && !mission.IsDone) return Reach(mission, mission.Progress + amount);
            }
            return false;
        }

        // For missions about one best result instead of a sum.
        public bool CountBest(MissionId id, int result)
        {
            foreach (Mission mission in today)
            {
                if (mission.Id == id && !mission.IsDone) return Reach(mission, Math.Max(mission.Progress, result));
            }
            return false;
        }

        // Returns an empty prize when there is nothing to take.
        public Prize Take(int index)
        {
            Mission mission = today[index];
            if (!mission.IsDone || mission.IsTaken) return default;
            mission.IsTaken = true;
            return mission.Prize;
        }

        // The gift for all three missions. It also puts a stamp on the card.
        public Prize TakeBonus()
        {
            if (!IsBonusReady) return default;
            isBonusTaken = true;
            AddStamp();
            return new Prize(0, BonusGems);
        }

        public Prize TakeStampGift()
        {
            if (!IsCardFull) return default;
            Stamps = 0;
            return new Prize(0, StampGems);
        }

        // Pours the old gifts into the player's wallet, and returns the paper scraps among them.
        public int TakeLeftover(Wallet wallet)
        {
            leftover.MoveTo(wallet);
            int scraps = LeftoverScraps;
            LeftoverScraps = 0;
            return scraps;
        }

        public List<int> ToNumbers()
        {
            var numbers = new List<int>();
            if (today.Count < PerDay) return numbers;
            numbers.AddRange(new[] { day, CanSwap ? 1 : 0, Stamps, isBonusTaken ? 1 : 0, LeftoverScraps });
            foreach (Mission mission in today) numbers.AddRange(new[] { (int)mission.Id, mission.Progress, mission.IsTaken ? 1 : 0, (int)mission.Prize.Material });
            numbers.AddRange(leftover.ToNumbers());
            return numbers;
        }

        // A save that is not complete gives a fresh start.
        public void Load(int[] numbers)
        {
            const int head = 5;
            const int perMission = 4;
            if (numbers.Length < head + perMission * PerDay) return;
            day = numbers[0];
            CanSwap = numbers[1] == 1;
            Stamps = Math.Min(StampsNeeded, numbers[2]);
            isBonusTaken = numbers[3] == 1;
            LeftoverScraps = numbers[4];
            today.Clear();
            for (int part = 0; part < PerDay; part++)
            {
                int start = head + part * perMission;
                int kind = Math.Min(KindsPerPart - 1, numbers[start] % KindsPerPart);
                var id = (MissionId)(part * KindsPerPart + kind);
                today.Add(new Mission(id, Math.Min(GoalOf(id), numbers[start + 1]), numbers[start + 2] == 1, PrizeOf(part, Prize.MaterialOf(numbers[start + 3]))));
            }
            leftover.Load(numbers, head + perMission * PerDay);
        }

        private void KeepGifts()
        {
            for (int i = 0; i < today.Count; i++) Keep(Take(i));
            Keep(TakeBonus());
        }

        private void Keep(Prize prize)
        {
            LeftoverScraps += prize.Scraps;
            leftover.Add(prize);
        }

        // A full card that nobody emptied does not swallow the next stamp.
        private void AddStamp()
        {
            if (IsCardFull) Keep(TakeStampGift());
            Stamps++;
        }

        private static bool Reach(Mission mission, int progress)
        {
            mission.Progress = Math.Min(mission.Goal, progress);
            return mission.IsDone;
        }

        // An old mission only comes back when nothing else is possible.
        private static Mission Create(int part, ICollection<MissionId> old, MissionNeeds needs, Random random)
        {
            var fresh = new List<MissionId>();
            var possible = new List<MissionId>();
            for (int i = 0; i < KindsPerPart; i++)
            {
                var id = (MissionId)(part * KindsPerPart + i);
                if (!IsPossible(id, needs)) continue;
                possible.Add(id);
                if (!old.Contains(id)) fresh.Add(id);
            }
            List<MissionId> choices = fresh.Count > 0 ? fresh : possible;
            CraftMaterial material = Prize.MaterialOf(random.Next(Math.Max(1, needs.OpenWorlds)));
            return new Mission(choices[random.Next(choices.Count)], 0, false, PrizeOf(part, material));
        }

        private static Prize PrizeOf(int part, CraftMaterial material)
        {
            return part == 0 ? new Prize(EasyScraps, 0) : new Prize(0, 0, material, MaterialsEach);
        }

        private static bool IsPossible(MissionId id, MissionNeeds needs)
        {
            switch (id)
            {
                case MissionId.CraftThing: return needs.CanCraft;
                case MissionId.SavePeople: return needs.HasPeople;
                case MissionId.WinHard: return needs.HasHard;
                case MissionId.OneCardWin: return needs.HasCards;
                case MissionId.ReachWave: return needs.HasEndless;
                default: return true;
            }
        }
    }
}

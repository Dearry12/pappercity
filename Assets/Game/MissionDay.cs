using System;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // Connects the daily missions with the calendar of the phone, and with what the player can do.
    public static class MissionDay
    {
        private static readonly DateTime FirstDay = new DateTime(2026, 1, 1);

        // Counts the days of the phone's calendar.
        public static int Today => Math.Max(0, (int)(DateTime.Today - FirstDay).TotalDays);

        // The time until midnight, when the next missions come.
        public static TimeSpan Left => DateTime.Today.AddDays(1) - DateTime.Now;

        // Missions start after the first win. Returns true when there are new ones.
        public static bool Start(Campaign campaign, WorldList worlds, CraftList crafts)
        {
            if (campaign.Unlocked == 0) return false;
            if (!campaign.Missions.StartDay(Today, NeedsOf(campaign, worlds, crafts))) return false;
            CampaignStore.Save(campaign);
            return true;
        }

        public static MissionNeeds NeedsOf(Campaign campaign, WorldList worlds, CraftList crafts)
        {
            bool hasHard = worlds.HasHard(campaign);
            return new MissionNeeds
            {
                OpenWorlds = worlds.OpenWorlds(campaign),
                CanCraft = crafts.HasNewOffer || TownNews.CanMake(campaign),
                HasPeople = worlds.HasPeople(campaign),
                HasCards = campaign.Cards.Owned > 0,
                HasHard = hasHard,
                // The first boss opens Endless Panic too.
                HasEndless = hasHard
            };
        }
    }
}

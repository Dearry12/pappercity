using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What there is to do in the town, for the red dots on the bar.
    public static class TownNews
    {
        // Someone new can move in, or a wish can come true right now.
        public static bool HasWish(Campaign campaign)
        {
            if (campaign.Town.CanWelcome(campaign.TotalPeople)) return true;
            foreach (Resident resident in campaign.Town.Residents)
            {
                if (resident.Wish.HasValue && campaign.CanPay(campaign.Town.WishPrice(resident))) return true;
            }
            return false;
        }

        public static bool CanMake(Campaign campaign)
        {
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                if (TownGoods.TierOf(good) != GoodTier.Gift && !campaign.Town.Owns(good) && campaign.CanPay(TownGoods.RecipeOf(good))) return true;
            }
            return false;
        }

        // True until the player has seen the offers of today.
        public static bool HasNewOffers(Campaign campaign)
        {
            return campaign.Shop.Day != MissionDay.Today;
        }
    }
}

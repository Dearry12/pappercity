using System.Collections.Generic;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // Everything that can be crafted, together with what the player owns and uses.
    public sealed class CraftList
    {
        private readonly CraftItem[] items;
        private readonly Campaign campaign;
        private readonly MagnetLook plainMagnet;

        public CraftList(CraftItem[] items, Campaign campaign, MagnetLook plainMagnet)
        {
            this.items = items;
            this.campaign = campaign;
            this.plainMagnet = plainMagnet;
        }

        public MagnetLook Magnet
        {
            get
            {
                CraftItem costume = WornCostume();
                return costume != null ? costume.look : plainMagnet;
            }
        }

        // True when there is something new the player can pay for.
        public bool HasNewOffer
        {
            get
            {
                foreach (CraftItem item in items)
                {
                    if (!Owns(item) && !IsPrize(item) && item.price <= campaign.Scraps) return true;
                }
                return false;
            }
        }

        public List<CraftItem> Of(CraftKind kind)
        {
            var found = new List<CraftItem>();
            foreach (CraftItem item in items)
            {
                if (item.kind == kind) found.Add(item);
            }
            return found;
        }

        public bool Owns(CraftItem item)
        {
            return campaign.Crafts.Owns(item.name);
        }

        // A prize comes from a score in Endless Panic, not from paper scraps.
        public static bool IsPrize(CraftItem item)
        {
            return item.endlessScore > 0;
        }

        // Every prize, from the lowest score to the highest.
        public List<CraftItem> Prizes
        {
            get
            {
                var found = new List<CraftItem>();
                foreach (CraftItem item in items)
                {
                    if (IsPrize(item)) found.Add(item);
                }
                found.Sort((a, b) => a.endlessScore.CompareTo(b.endlessScore));
                return found;
            }
        }

        // Hands out every prize the record is high enough for, and returns the new ones.
        public List<CraftItem> TakePrizes()
        {
            var taken = new List<CraftItem>();
            foreach (CraftItem item in Prizes)
            {
                if (campaign.EndlessScore >= item.endlessScore && campaign.Craft(item.name, 0)) taken.Add(item);
            }
            return taken;
        }

        public bool IsInUse(CraftItem item)
        {
            return campaign.Crafts.IsInUse(item.name);
        }

        public bool Make(CraftItem item)
        {
            return campaign.Craft(item.name, item.price);
        }

        // The magnet wears one costume at a time. null puts on the plain magnet.
        public void Wear(CraftItem costume)
        {
            foreach (CraftItem other in Of(CraftKind.Costume)) campaign.Crafts.SetInUse(other.name, other == costume);
        }

        public void SetPlaced(CraftItem decoration, bool isPlaced)
        {
            campaign.Crafts.SetInUse(decoration.name, isPlaced);
        }

        public CraftItem WornCostume()
        {
            foreach (CraftItem item in Of(CraftKind.Costume))
            {
                if (IsInUse(item)) return item;
            }
            return null;
        }
    }
}

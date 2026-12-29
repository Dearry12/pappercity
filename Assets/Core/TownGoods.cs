using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // Everything that can be made for the town. The order is used in the save file and for the pictures. New goods go at the end.
    public enum TownGood
    {
        WallPink, WallSun, WallSky, WallLilac, WallMint, WallBrick, WallGingham, WallNight,
        RoofRed, RoofPlum, RoofBlue, RoofLeaf, RoofStraw, RoofTile, RoofSnow, RoofStar, RoofCandy,
        DoorBrown, DoorBlue, DoorRed, DoorGreen, DoorRound, DoorHeart,
        Bench, Lamp, Flowers, Tree, Pond, Swing, Hammock, Flags, Mailbox, Oven, Picnic, Pumpkin,
        Lighthouse, MoonLamp, HotSpring, Slide, Telescope, BirdHouse, Carousel, TreeHouse,
        HatCap, HatParty, HatBeanie, HatStraw, HatBow, HatFlowers, HatPirate, HatWizard, HatHeadphones, HatCrown,
        ClothesStripes, ClothesOveralls, ClothesScarf, ClothesRaincoat, ClothesCape, ClothesStars, ClothesGold,
        Bunting, IceCream, Clock, Statue, Kites, Train,

        // The gifts at the fifth heart. They cannot be made.
        BakerySign, RoofFlower, PaperPlane, HatCat, DoorPizza, WallLog, WallPatchwork, WallRainbow, RoofBoat, Song, RoofRocket, HatDragon,

        // For a full page in the album. They cannot be made either.
        PencilCup, CutleryTray, SewingTin, ToolBox,

        // Made of garden wood, from the fifth world.
        Wheelbarrow, Greenhouse, Windmill,

        // For the garden page in the album.
        GardenShed
    }

    public enum GoodKind { Wall, Roof, Door, Yard, Hat, Clothes, Town }

    public enum GoodTier { Common, Special, Rare, Gift }

    // What something costs. Any part can be zero.
    public readonly struct Price
    {
        public readonly int Scraps;
        public readonly int Gems;
        public readonly CraftMaterial Material;
        public readonly int MaterialCount;

        public Price(int scraps, int gems, CraftMaterial material = CraftMaterial.Cardboard, int materialCount = 0)
        {
            Scraps = scraps;
            Gems = gems;
            Material = material;
            MaterialCount = materialCount;
        }
    }

    // The recipes, and what the shop asks for the same things.
    public static class TownGoods
    {
        public static readonly int Count = Enum.GetValues(typeof(TownGood)).Length;

        // One more of something the player can already make, as a present for a resident.
        private const int AgainMaterials = 2;

        // Everything from before the garden is made of the materials of the first four worlds.
        private const int FirstMaterials = 4;

        private const TownGood FirstGift = TownGood.BakerySign;

        private static readonly HashSet<TownGood> Special = new HashSet<TownGood>
        {
            TownGood.WallBrick, TownGood.WallGingham, TownGood.RoofTile, TownGood.RoofSnow, TownGood.DoorRound,
            TownGood.Lighthouse, TownGood.MoonLamp, TownGood.HotSpring, TownGood.Slide, TownGood.Telescope, TownGood.BirdHouse,
            TownGood.HatPirate, TownGood.HatWizard, TownGood.HatHeadphones, TownGood.ClothesRaincoat, TownGood.ClothesCape,
            TownGood.IceCream, TownGood.Clock, TownGood.Greenhouse
        };

        private static readonly HashSet<TownGood> Rare = new HashSet<TownGood>
        {
            TownGood.WallNight, TownGood.RoofStar, TownGood.RoofCandy, TownGood.DoorHeart, TownGood.Carousel, TownGood.TreeHouse,
            TownGood.HatCrown, TownGood.ClothesStars, TownGood.ClothesGold, TownGood.Statue, TownGood.Kites, TownGood.Train, TownGood.Windmill
        };

        // Things made of something else than their place in the list would give them.
        private static readonly Dictionary<TownGood, CraftMaterial> MadeOf = new Dictionary<TownGood, CraftMaterial>
        {
            { TownGood.Bench, CraftMaterial.Cardboard }, { TownGood.Lamp, CraftMaterial.Foil }, { TownGood.Flowers, CraftMaterial.Buttons },
            { TownGood.Tree, CraftMaterial.Cardboard }, { TownGood.Pond, CraftMaterial.Foil }, { TownGood.Swing, CraftMaterial.Tape },
            { TownGood.Hammock, CraftMaterial.Buttons }, { TownGood.Flags, CraftMaterial.Tape }, { TownGood.Mailbox, CraftMaterial.Foil },
            { TownGood.Oven, CraftMaterial.Cardboard }, { TownGood.HotSpring, CraftMaterial.Foil }, { TownGood.MoonLamp, CraftMaterial.Foil },
            { TownGood.Lighthouse, CraftMaterial.Tape }, { TownGood.Wheelbarrow, CraftMaterial.Wood }, { TownGood.Greenhouse, CraftMaterial.Wood },
            { TownGood.Windmill, CraftMaterial.Wood }
        };

        public static GoodKind KindOf(TownGood good)
        {
            switch (good)
            {
                case TownGood.PencilCup:
                case TownGood.CutleryTray:
                case TownGood.SewingTin:
                case TownGood.ToolBox:
                case TownGood.Wheelbarrow:
                case TownGood.Greenhouse:
                case TownGood.Windmill:
                case TownGood.GardenShed:
                case TownGood.BakerySign: return GoodKind.Yard;
                case TownGood.RoofFlower:
                case TownGood.RoofBoat:
                case TownGood.RoofRocket: return GoodKind.Roof;
                case TownGood.HatCat:
                case TownGood.HatDragon: return GoodKind.Hat;
                case TownGood.DoorPizza: return GoodKind.Door;
                case TownGood.WallLog:
                case TownGood.WallPatchwork:
                case TownGood.WallRainbow: return GoodKind.Wall;
                case TownGood.PaperPlane:
                case TownGood.Song: return GoodKind.Town;
            }
            if (good <= TownGood.WallNight) return GoodKind.Wall;
            if (good <= TownGood.RoofCandy) return GoodKind.Roof;
            if (good <= TownGood.DoorHeart) return GoodKind.Door;
            if (good <= TownGood.TreeHouse) return GoodKind.Yard;
            if (good <= TownGood.HatCrown) return GoodKind.Hat;
            return good <= TownGood.ClothesGold ? GoodKind.Clothes : GoodKind.Town;
        }

        public static GoodTier TierOf(TownGood good)
        {
            if (Rare.Contains(good)) return GoodTier.Rare;
            if (Special.Contains(good)) return GoodTier.Special;
            return good < FirstGift || good == TownGood.Wheelbarrow ? GoodTier.Common : GoodTier.Gift;
        }

        // The recipe at the Craft Table. Gifts have none.
        public static Price RecipeOf(TownGood good)
        {
            CraftMaterial material = MaterialOf(good);
            switch (TierOf(good))
            {
                case GoodTier.Common: return new Price(60, 0, material, 5);
                case GoodTier.Special: return new Price(150, 0, material, 10);
                case GoodTier.Rare: return new Price(300, 5, material, 15);
                default: return default;
            }
        }

        // The shop needs no materials, but it asks for more of the rest.
        public static Price ShopPriceOf(TownGood good)
        {
            switch (TierOf(good))
            {
                case GoodTier.Common: return new Price(100, 0);
                case GoodTier.Special: return new Price(240, 0);
                case GoodTier.Rare: return new Price(0, 9);
                default: return default;
            }
        }

        public static Price AgainPriceOf(TownGood good)
        {
            return new Price(0, 0, MaterialOf(good), AgainMaterials);
        }

        // Everything of one kind that can be made, from the cheapest to the dearest.
        public static List<TownGood> MakeableOf(GoodKind kind)
        {
            var found = new List<TownGood>();
            for (GoodTier tier = GoodTier.Common; tier <= GoodTier.Rare; tier++)
            {
                for (TownGood good = 0; (int)good < Count; good++)
                {
                    if (KindOf(good) == kind && TierOf(good) == tier) found.Add(good);
                }
            }
            return found;
        }

        private static CraftMaterial MaterialOf(TownGood good)
        {
            return MadeOf.TryGetValue(good, out CraftMaterial material) ? material : (CraftMaterial)((int)good % FirstMaterials);
        }
    }
}

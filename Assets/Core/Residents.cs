using System;

namespace PaperCityPanic.Core
{
    // The order is used in the save file and for the pictures. New residents go at the end.
    public enum ResidentId { Bella, Flora, Postie, Miko, Koko, Bruno, Nana, Bun, Captain, Lala, Astro, Drago }

    // Who the residents are: the world they come from, the house they bring, their five wishes, and their gift at the fifth heart.
    public static class Residents
    {
        public const int Wishes = 5;
        public const int RareGems = 10;

        public static readonly int Count = Enum.GetValues(typeof(ResidentId)).Length;

        private static readonly Profile[] Profiles =
        {
            new Profile(1, TownGood.WallPink, TownGood.RoofPlum, TownGood.DoorBrown, TownGood.BakerySign, TownGood.Oven, TownGood.Bench, TownGood.Lamp, TownGood.Flowers, TownGood.Flags),
            new Profile(0, TownGood.WallSun, TownGood.RoofRed, TownGood.DoorBlue, TownGood.RoofFlower, TownGood.Flowers, TownGood.Pond, TownGood.Tree, TownGood.Swing, TownGood.Bench),
            new Profile(0, TownGood.WallSky, TownGood.RoofBlue, TownGood.DoorRed, TownGood.PaperPlane, TownGood.Mailbox, TownGood.Lamp, TownGood.Bench, TownGood.Tree, TownGood.Pond),
            new Profile(2, TownGood.WallLilac, TownGood.RoofLeaf, TownGood.DoorRed, TownGood.HatCat, TownGood.Hammock, TownGood.Pond, TownGood.Bench, TownGood.Tree, TownGood.Lamp),
            new Profile(1, TownGood.WallMint, TownGood.RoofStraw, TownGood.DoorGreen, TownGood.DoorPizza, TownGood.Oven, TownGood.Bench, TownGood.Flowers, TownGood.Lamp, TownGood.Flags),
            new Profile(3, TownGood.WallSun, TownGood.RoofLeaf, TownGood.DoorBrown, TownGood.WallLog, TownGood.Swing, TownGood.Bench, TownGood.Tree, TownGood.Hammock, TownGood.Pond),
            new Profile(2, TownGood.WallLilac, TownGood.RoofRed, TownGood.DoorBrown, TownGood.WallPatchwork, TownGood.Bench, TownGood.Flowers, TownGood.Lamp, TownGood.Hammock, TownGood.Tree),
            new Profile(0, TownGood.WallPink, TownGood.RoofLeaf, TownGood.DoorBlue, TownGood.WallRainbow, TownGood.Flowers, TownGood.Swing, TownGood.Pond, TownGood.Tree, TownGood.Bench),
            new Profile(3, TownGood.WallSky, TownGood.RoofStraw, TownGood.DoorBlue, TownGood.RoofBoat, TownGood.Pond, TownGood.Flags, TownGood.Hammock, TownGood.Lighthouse, TownGood.Bench),
            new Profile(1, TownGood.WallMint, TownGood.RoofPlum, TownGood.DoorRed, TownGood.Song, TownGood.Flags, TownGood.Lamp, TownGood.Bench, TownGood.Flowers, TownGood.Swing),
            new Profile(3, TownGood.WallNight, TownGood.RoofStar, TownGood.DoorRound, TownGood.RoofRocket, TownGood.MoonLamp, TownGood.Flags, TownGood.Bench, TownGood.Pond, TownGood.Swing),
            new Profile(2, TownGood.WallBrick, TownGood.RoofTile, TownGood.DoorGreen, TownGood.HatDragon, TownGood.HotSpring, TownGood.Lamp, TownGood.Hammock, TownGood.Tree, TownGood.Flags)
        };

        // Rare residents do not come by themselves. They move in for gems.
        public static bool IsRare(ResidentId id)
        {
            return id >= ResidentId.Astro;
        }

        public static int WorldOf(ResidentId id)
        {
            return Profiles[(int)id].World;
        }

        // The house a resident brings along. These looks belong to that resident, also when the player cannot make them.
        public static TownGood HomeOf(ResidentId id, GoodKind kind)
        {
            Profile profile = Profiles[(int)id];
            return kind == GoodKind.Wall ? profile.Wall : kind == GoodKind.Roof ? profile.Roof : profile.Door;
        }

        public static TownGood WishOf(ResidentId id, int number)
        {
            return Profiles[(int)id].Wishes[number];
        }

        public static TownGood GiftOf(ResidentId id)
        {
            return Profiles[(int)id].Gift;
        }

        private readonly struct Profile
        {
            public readonly int World;
            public readonly TownGood Wall;
            public readonly TownGood Roof;
            public readonly TownGood Door;
            public readonly TownGood Gift;
            public readonly TownGood[] Wishes;

            public Profile(int world, TownGood wall, TownGood roof, TownGood door, TownGood gift, params TownGood[] wishes)
            {
                World = world;
                Wall = wall;
                Roof = roof;
                Door = door;
                Gift = gift;
                Wishes = wishes;
            }
        }
    }
}

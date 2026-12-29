using System.Text;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What the player reads in the town, at the Craft Table and in the shop.
    public static class TownText
    {
        private static readonly string[] Jobs =
        {
            "Baker", "Florist", "Postman", "Sleepy cat", "Pizza cook", "Carpenter", "Tailor", "Painter bunny", "Sailor", "Singer", "Astronaut", "Dragon"
        };

        private static readonly string[] Greetings =
        {
            "Fresh bread!", "Smell this one!", "A letter for you!", "Zzz... oh, hi!", "Extra cheese?", "I can fix that!",
            "Sit up straight, dear.", "Hold still, please!", "Ahoy!", "La la la!", "I see stars!", "Rawr! Did I scare you?"
        };

        // Told with the gift at the fifth heart.
        private static readonly string[] Stories =
        {
            "I once baked a loaf as big as a shoebox. We ate it for a week!",
            "A seed fell on my roof, and I forgot about it. Now look!",
            "I folded a letter into a plane. It never came down again.",
            "I dreamed that everyone had ears like mine. So I made you some.",
            "My first pizza got stuck to the door. I kept it.",
            "I built this from boxes, all by myself. Well, the magnet held the nails.",
            "Every patch is a friend who gave me a piece of cloth.",
            "I could not choose one color, so I took them all.",
            "My boat was too small for the sea, but it is just right for a roof.",
            "I wrote a song about our town. Listen!",
            "This rocket has no fuel. But it is great for looking at the moon.",
            "I am not that scary. Now you can be a dragon too!"
        };

        private static readonly string[] StageNames = { "Small camp", "Little street", "Village", "Small town", "Festival" };

        private static readonly string[] StageNews =
        {
            "",
            "Street lamps light up in the evening",
            "A balloon and a rainbow in the sky",
            "A fountain and music for the town",
            "A stage, and everyone dances!"
        };

        public static string Name(ResidentId id)
        {
            return id.ToString();
        }

        public static string Job(ResidentId id)
        {
            return Jobs[(int)id];
        }

        public static string Story(ResidentId id)
        {
            return Stories[(int)id];
        }

        // Already in the language of the player. What a resident says: the wish, or how nice it is here.
        public static string Speech(Resident resident)
        {
            string greeting = Words.Of(Greetings[(int)resident.Id]) + " ";
            return greeting + (resident.Wish.HasValue ? Words.Fill("Could I have {0}?", Wish(resident.Id, resident.Wish.Value)) : Words.Of("I love it here!"));
        }

        public static string StageName(int stage)
        {
            return StageNames[stage - 1];
        }

        public static string News(int stage)
        {
            return StageNews[stage - 1];
        }

        // The name of a good without its kind: "WallNight" becomes "Night walls".
        public static string Name(TownGood good)
        {
            switch (good)
            {
                case TownGood.WallGingham: return "Picnic walls";
                case TownGood.RoofBlue: return "Flat roof";
                case TownGood.RoofTile: return "Tile roof";
                case TownGood.HatBow: return "Big bow";
                case TownGood.HatFlowers: return "Flower crown";
                case TownGood.HatHeadphones: return "Headphones";
                case TownGood.HatCrown: return "Crown";
                case TownGood.HatCap: return "Cap";
                case TownGood.HatBeanie: return "Beanie";
                case TownGood.HatCat: return "Cat ears";
                case TownGood.ClothesStripes: return "Striped dress";
                case TownGood.ClothesOveralls: return "Overalls";
                case TownGood.ClothesScarf: return "Scarf";
                case TownGood.ClothesRaincoat: return "Raincoat";
                case TownGood.ClothesCape: return "Cape";
                case TownGood.ClothesStars: return "Star dress";
                case TownGood.ClothesGold: return "Golden coat";
                case TownGood.IceCream: return "Ice cream cart";
                case TownGood.Statue: return "Magnet statue";
                case TownGood.Picnic: return "Picnic table";
                case TownGood.BirdHouse: return "Bird house";
                case TownGood.TreeHouse: return "Tree house";
                case TownGood.Song: return "Lala's song";
                case TownGood.ToolBox: return "Toolbox";
                case TownGood.GardenShed: return "Garden shed";
            }
            string name = good.ToString();
            switch (TownGoods.KindOf(good))
            {
                case GoodKind.Wall: return name.Substring(4) + " walls";
                case GoodKind.Roof: return name.Substring(4) + " roof";
                case GoodKind.Door: return name.Substring(4) + " door";
                case GoodKind.Hat: return name.Substring(3) + " hat";
                default: return Spaced(name);
            }
        }

        public static string Title(LookSpot spot)
        {
            return spot == LookSpot.Wall ? "Walls" : spot.ToString();
        }

        public static string Title(GoodKind kind)
        {
            switch (kind)
            {
                case GoodKind.Wall: return "Walls";
                case GoodKind.Roof: return "Roofs";
                case GoodKind.Door: return "Doors";
                case GoodKind.Hat: return "Hats";
                default: return kind.ToString();
            }
        }

        private static string Wish(ResidentId id, TownGood good)
        {
            switch (good)
            {
                case TownGood.Oven: return id == ResidentId.Koko ? "a pizza oven" : "a bread oven";
                case TownGood.Flowers: return id == ResidentId.Koko ? "basil flowers" : "flowers";
                case TownGood.Flags: return id == ResidentId.Astro ? "star flags" : "party flags";
                case TownGood.Pond: return id == ResidentId.Captain ? "a little sea" : id == ResidentId.Miko ? "a fish pond" : "a pond";
                case TownGood.Lamp: return id == ResidentId.Nana ? "a reading lamp" : id == ResidentId.Lala ? "a stage lamp" : id == ResidentId.Miko ? "a warm lamp" : "a lamp";
                default: return "a " + Name(good).ToLowerInvariant();
            }
        }

        private static string Spaced(string name)
        {
            var text = new StringBuilder();
            foreach (char letter in name)
            {
                if (char.IsUpper(letter) && text.Length > 0) text.Append(' ').Append(char.ToLowerInvariant(letter));
                else text.Append(letter);
            }
            return text.ToString();
        }
    }
}

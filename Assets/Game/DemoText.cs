using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What the player reads on the demo cards.
    public static class DemoText
    {
        public static string Title(DemoId demo)
        {
            switch (demo)
            {
                case DemoId.Album: return "Tool album";
                case DemoId.Fan: return "The fan";
                case DemoId.Steam: return "Warm steam";
                case DemoId.Buttons: return "Metal buttons";
                case DemoId.Tilt: return "Tilted box";
                case DemoId.Box: return "Box of pushpins";
                case DemoId.Twins: return "Twin scissors";
                case DemoId.Gift: return "Mystery gift";
                case DemoId.Boss: return "The boss";
                case DemoId.Claw: return "Garden claw";
                case DemoId.Shears: return "Pruning shears";
                case DemoId.Sunflowers: return "Sunflowers";
                case DemoId.PlantTag: return "Plant tag";
                default: return "Weak spot";
            }
        }

        public static string Lesson(DemoId demo)
        {
            switch (demo)
            {
                case DemoId.Album: return "Every tool you put to sleep goes in here.\nTap one to read about it.";
                case DemoId.Fan: return "Hostiles drift to one side.\nFollow them!";
                case DemoId.Steam: return "Hostiles fall slower for a moment.\nPick up lots of metal!";
                case DemoId.Buttons: return "Extra metal for you!\nEach button works once.";
                case DemoId.Tilt: return "The metal slides to one side.\nLook for it there!";
                case DemoId.Box: return "One piece lets the pushpins out.\nA ball puts all of them to sleep!";
                case DemoId.Twins: return "Put both to sleep\nbefore the clock runs out.";
                case DemoId.Gift: return "Hold it in your circle for 3 seconds.\nWhat is inside is always good!";
                case DemoId.Claw: return "It steals a piece of your metal.\nBreak the shield first, then throw again!";
                case DemoId.Shears: return "Closed, they feel only half.\nWait for the star, then let go!";
                case DemoId.Sunflowers: return "They throw every hostile back up, once.\nUse the time to pick up metal!";
                case DemoId.PlantTag: return "New metal! It is strong and light.\nPick these up first.";
                case DemoId.Boss: return "It cuts the city and jumps up again.\nEmpty all three colors!";
                default: return "The star is glowing? Throw now!\nIt hurts twice as much.";
            }
        }
    }
}

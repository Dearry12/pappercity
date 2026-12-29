using System.Globalization;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // The card names and descriptions the player reads.
    public static class CardText
    {
        public static string Title(CardId card)
        {
            switch (card)
            {
                case CardId.BigPull: return "Big Magnet";
                case CardId.ExtraClips: return "Wide Poles";
                case CardId.HeavyShot: return "Heavy Shot";
                case CardId.Ricochet: return "Ricochet";
                case CardId.PaperFan: return "Paper Fan";
                case CardId.PatchTape: return "Patch Tape";
                case CardId.QuickPulse: return "Little Battery";
                case CardId.Shield: return "Rubber Shield";
                case CardId.StickyAir: return "Sticky Air";
                case CardId.Boomerang: return "Boomerang";
                case CardId.PaperPopper: return "Paper Popper";
                case CardId.StaticSpark: return "Static Spark";
                default: return card.ToString();
            }
        }

        // What the card does, without numbers.
        public static string Description(CardId card)
        {
            switch (card)
            {
                case CardId.BigPull: return "Your circle gets bigger";
                case CardId.ExtraClips: return "You can hold more metal";
                case CardId.HeavyShot: return "The first shot hits harder";
                case CardId.Ricochet: return "Metal bounces to other hostiles";
                case CardId.PaperFan: return "Everything falls slower";
                case CardId.PatchTape: return "Sleepers repair the city";
                case CardId.QuickPulse: return "The pulse fills up faster";
                case CardId.Shield: return "Stings knock off no metal";
                case CardId.StickyAir: return "Hostiles in your circle slow down";
                case CardId.Boomerang: return "Thrown metal flies back";
                case CardId.PaperPopper: return "A ball bursts onto others";
                case CardId.StaticSpark: return "Hits send out sparks";
                default: return "";
            }
        }

        // For a card on offer: what picking it brings. level: the level the player has now, or 0.
        public static string NextTitle(CardId card, int level)
        {
            return Title(card) + (level > 0 ? "  Level " + level + " > " + (level + 1) : "  New!");
        }

        public static string NextEffect(CardId card, int level)
        {
            return level > 0 ? Effect(card, level) + "  >  " + Effect(card, level + 1) : Description(card);
        }

        // The exact effect at one level.
        public static string Effect(CardId card, int level)
        {
            switch (card)
            {
                case CardId.BigPull: return "Circle +" + CardBook.ReachPercent * level + "%";
                case CardId.ExtraClips: return "Holds " + CardBook.PiecesHeld * level + " more pieces";
                case CardId.HeavyShot: return "First shot +" + level + " power";
                case CardId.Ricochet: return level == 1 ? "Bounces 1 time" : "Bounces " + level + " times";
                case CardId.PaperFan: return CardBook.SlowFallPercent * level + "% slower";
                case CardId.PatchTape: return "City +" + (CardBook.RepairPercent * level).ToString("0.0", CultureInfo.InvariantCulture) + "% each";
                case CardId.QuickPulse: return CardBook.SleepersSaved * level + " sleepers fewer";
                case CardId.Shield: return "No metal lost";
                case CardId.StickyAir: return CardBook.CircleSlowPercent * level + "% slower inside";
                case CardId.Boomerang: return level == 1 ? "1 piece comes back" : level + " pieces come back";
                case CardId.PaperPopper: return CardBook.BurstAt(level) + " pieces fly on";
                case CardId.StaticSpark: return "Every " + CardBook.SparkAt(level) + (CardBook.SparkAt(level) == 3 ? "rd hit" : "th hit");
                default: return "";
            }
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // What the player reads and sees for every mission and every material.
    public static class MissionText
    {
        public static string Title(MissionId id)
        {
            int goal = DailyMissions.GoalOf(id);
            switch (id)
            {
                case MissionId.SleepHostiles: return "Put " + goal + " hostiles to sleep";
                case MissionId.PickUpMetal: return "Pick up " + goal + " pieces of metal";
                case MissionId.WinLevels: return "Win " + goal + " levels";
                case MissionId.UsePulse: return "Use the pulse " + goal + " times";
                case MissionId.CraftThing: return "Make 1 thing at the Craft Table";
                case MissionId.BigBall: return "Put " + goal + " hostiles to sleep with one ball";
                case MissionId.SavePeople: return "Save " + goal + " paper people";
                case MissionId.SwingThrows: return "Use the swing throw " + goal + " times";
                case MissionId.StartSuper: return "Start Super mode " + goal + " times";
                case MissionId.ThreeStars: return "Get three stars on a level";
                case MissionId.WinHard: return "Win a level on Hard";
                case MissionId.NoPulseWin: return "Win a level without the pulse";
                case MissionId.WholeCity: return "Win a level with the city at 100%";
                case MissionId.OneCardWin: return "Win a level with only one card";
                case MissionId.ReachWave: return "Reach wave " + goal + " in Endless Panic";
                default: return id.ToString();
            }
        }

        public static Sprite Picture(MissionId id, GameArt art)
        {
            switch (id)
            {
                case MissionId.SleepHostiles: return art.catAsleep;
                case MissionId.PickUpMetal: return art.magnet.pull;
                case MissionId.WinLevels: return art.resultWin;
                case MissionId.UsePulse: return art.stickers[(int)CardId.QuickPulse];
                case MissionId.CraftThing: return art.menuCraft;
                case MissionId.BigBall: return art.stickers[(int)CardId.HeavyShot];
                case MissionId.SavePeople: return art.personChute;
                case MissionId.SwingThrows: return art.stickers[(int)CardId.Boomerang];
                case MissionId.StartSuper: return art.superButton;
                case MissionId.WinHard: return art.challenges[(int)ChallengeCard.SmallCircle];
                case MissionId.NoPulseWin: return art.challenges[(int)ChallengeCard.NoPulse];
                case MissionId.WholeCity: return art.giftRepair;
                case MissionId.OneCardWin: return art.stickers[(int)CardId.BigPull];
                case MissionId.ReachWave: return art.menuEndless;
                default: return art.star;
            }
        }

        public static string Title(CraftMaterial material)
        {
            return material.ToString();
        }
    }
}

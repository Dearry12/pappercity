using UnityEngine;

namespace PaperCityPanic.Game
{
    // Every picture and font shared by all worlds. Swap them here without touching the code.
    [CreateAssetMenu(menuName = "Paper City Panic/Game Art")]
    public sealed class GameArt : ScriptableObject
    {
        [Header("World")]
        public Sprite cutEdge;
        public Sprite paw;
        public Sprite[] paperBands;

        [Header("Magnet")]
        public MagnetLook magnet;

        [Header("Effects")]
        public Sprite fxPow;
        public Sprite fxSting;
        public Sprite fxStar;
        public Sprite fxZ;
        public Sprite fxPuff;
        public Sprite[] fxBits;
        public Sprite fxDark;
        public Sprite fxBurst;
        public Sprite fxStrip;
        public Sprite fxGlint;
        public Sprite fxArc;
        public Sprite fxGlow;
        public Sprite fanStand;
        public Sprite sunflower;
        public Sprite fanBlades;

        [Header("Cat bar")]
        public Sprite timeBack;
        public Sprite timePanic;
        public Sprite crown;
        public Sprite catAwake;
        public Sprite catPanic;
        public Sprite catAsleep;

        [Header("Start menu")]
        public Sprite menuDesk;
        public Sprite menuRays;
        public Sprite menuCat;
        public Sprite menuPlay;
        public Sprite menuCards;
        public Sprite menuCraft;
        public Sprite menuHelp;
        public Sprite menuSettings;
        public Sprite menuEndless;

        // Paper patterns that repeat, and the washi tape behind the titles.
        [Header("Scrapbook")]
        public Sprite pageGrid;
        public Sprite pageLines;
        public Sprite pageKraft;
        public Sprite pageStars;
        public Sprite pageHole;
        public Sprite pageTape;
        public Sprite washiGreen;
        public Sprite washiBlue;
        public Sprite washiPurple;
        public Sprite washiRed;
        public Sprite navBar;
        public Sprite navHome;

        [Header("Paper people")]
        public Sprite personChute;
        public Sprite personClip;

        // The gem, one picture for every material, and one for every challenge card, in the order of their lists in Core.
        [Header("Prizes and missions")]
        public Sprite gem;
        public Sprite[] materials;
        public Sprite[] challenges;
        public Sprite stamp;
        public Sprite stampEmpty;
        public Sprite menuMissions;
        public Sprite menuAlbum;
        public Sprite washiOrange;
        public Sprite iconSwap;
        public Sprite iconNo;

        // The pictures and the music of the People town.
        public TownArt town;

        [Header("Super mode")]
        public Sprite superSky;
        public Sprite superSun;
        public Sprite superSunSmall;
        public Sprite superRing;
        public Sprite superButton;

        [Header("Endless Panic")]
        public Sprite gift;
        public Sprite giftRepair;
        public Sprite giftGolden;
        public Sprite trophyChampion;

        // ring and dot are white, so they can take any colour.
        [Header("Tutorial")]
        public Sprite hand;
        public Sprite ring;
        public Sprite dot;

        [Header("Screens")]
        public Font font;

        // One line for every text of the game.
        public TextAsset indonesian;
        public Sprite logo;
        public Sprite resultWin;
        public Sprite resultLose;
        public Sprite paper;
        public Sprite yellow;
        public Sprite red;
        public Sprite green;
        public Sprite blue;
        public Sprite purple;
        public Sprite barBack;
        public Sprite barFill;
        public Sprite roundPaper;
        public Sprite roundPurple;
        public Sprite roundYellow;
        public Sprite star;
        public Sprite starEmpty;
        public Sprite scrap;

        [Header("Icons")]
        public Sprite iconPause;
        public Sprite iconPlay;
        public Sprite iconRestart;
        public Sprite iconHome;
        public Sprite iconScores;
        public Sprite iconSoundOn;
        public Sprite iconSoundOff;
        public Sprite iconMusicOn;
        public Sprite iconMusicOff;
        public Sprite iconClose;
        public Sprite iconWave;
        public Sprite iconMap;
        public Sprite iconLock;
        public Sprite iconCheck;
        public Sprite iconCraft;
        public Sprite iconCards;
        public Sprite iconBack;
        public Sprite arrowUp;

        // The picture on every Magnet Card, in the same order as CardId.
        public Sprite[] stickers;
    }
}

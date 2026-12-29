using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The Home page: the logo and a living city at the top, and a desk with Play and Endless Panic at the bottom.
    public sealed class MenuScreen : MonoBehaviour
    {
        private const float DeskShare = 0.27f;
        private const float DeskDesignHeight = 380f;
        private const float LogoTilt = 1.6f;
        private const float LogoSpeed = 1.1f;
        private const float ExtraShare = 0.3f;
        private const float PlayTilt = 1.2f;
        private const float PlaySpeed = 2.4f;
        private const float CatSpeed = 0.5f;
        private const float CatRise = 210f;
        private const float CornerY = 0.62f;
        private const int MaxGuests = 5;
        private const float GuestStep = 132f;
        private const float GuestLean = 4f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color News = new Color(0.94f, 0.22f, 0.3f);
        private static readonly Color Closed = new Color(0.6f, 0.57f, 0.68f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private MenuStage stage;
        private Campaign campaign;
        private DemoCards demos;
        private RectTransform desk;
        private RectTransform buttons;
        private RectTransform cat;
        private Transform logo;
        private readonly System.Collections.Generic.List<Transform> guests = new System.Collections.Generic.List<Transform>();
        private Transform play;

        public static void Create(PaperUi ui, SoundPlayer sounds, MenuStage stage, CameraRig cameraRig, Campaign campaign, WorldList worlds, DemoCards demos)
        {
            RectTransform root = ui.Group("Menu");
            var menu = root.gameObject.AddComponent<MenuScreen>();
            menu.ui = ui;
            menu.sounds = sounds;
            menu.stage = stage;
            menu.campaign = campaign;
            menu.demos = demos;
            cameraRig.ShowAbovePanel(DeskShare);
            menu.Build(root, worlds);
        }

        private void Build(RectTransform root, WorldList worlds)
        {
            LevelPlace nextLevel = worlds.Find(campaign.Current);
            int bosses = worlds.BossesBeaten(campaign);
            GameArt art = ui.Art;
            AddMagnetArea(root);
            logo = ui.Picture(root, art.logo, TopCenter, new Vector2(0f, -330f), new Vector2(880f, 600f)).transform;
            cat = ui.Picture(root, art.menuCat, new Vector2(1f, DeskShare), Vector2.zero, new Vector2(250f, 226f)).rectTransform;

            desk = ui.Group("Desk");
            desk.SetParent(root, false);
            desk.anchorMax = new Vector2(1f, DeskShare);
            Image wood = ui.Picture(desk, art.menuDesk, TopCenter, new Vector2(0f, -550f), new Vector2(1300f, 1100f));
            wood.preserveAspect = false;
            PageKit.AddHoles(ui, root);
            AddCorner(art.menuHelp, 0f, 92f, OpenHelp);
            AddCorner(art.menuSettings, 1f, -92f, OpenSettings);
            if (campaign.Missions.Today.Count > 0) AddBoard(root, art.menuMissions, "Missions", 0f, 104f, campaign.Missions.HasGift, GameSession.OpenMissions);
            if (campaign.Album.FoundCount > 0) AddBoard(root, art.menuAlbum, "Album", 1f, -104f, campaign.Album.HasGift, GameSession.OpenAlbum);

            if (CampaignStore.IsGuest) ui.Button(root, art.green, "Back to my game", null, new Vector2(1f, CornerY), new Vector2(-164f, -396f), new Vector2(300f, 100f), LeaveGuest);
            AddResidents(campaign.Town);
            buttons = ui.Group("Buttons");
            buttons.SetParent(desk, false);
            buttons.offsetMin = new Vector2(0f, NavigationBar.Height);
            buttons.pivot = TopCenter;
            var playButton = (RectTransform)ui.Button(buttons, art.menuPlay, "", null, TopCenter, new Vector2(-142f, -150f), new Vector2(720f, 224f), GameSession.OpenMap).transform;
            play = playButton;
            ui.Label(playButton, "Play", 92, Center, new Vector2(70f, 24f), new Vector2(460f, 110f), PaperUi.Ink);
            ui.Label(playButton, nextLevel.Name + "  " + nextLevel.Level.title, 36, Center, new Vector2(70f, -46f), new Vector2(460f, 50f), PaperUi.Ink);
            AddEndless(bosses > 0);
        }

        // An invisible button over the magnet.
        private void AddMagnetArea(RectTransform root)
        {
            var area = new Vector2(0.5f, 0.627f);
            ui.Button(root, ui.Art.barFill, "", null, area, Vector2.zero, new Vector2(560f, 520f), stage.Laugh).GetComponent<Image>().color = Color.clear;
        }

        // Endless Panic opens after the first boss. Until then the button is grey and tells how to get there.
        private void AddEndless(bool isOpen)
        {
            var spot = new Vector2(382f, -150f);
            PaperButton button = ui.Button(buttons, ui.Art.menuEndless, "", null, TopCenter, spot, Vector2.one * 236f, isOpen ? GameSession.OpenEndless : OpenEndlessHint);
            RectTransform label = ui.Picture(buttons, ui.Art.yellow, TopCenter, spot + Vector2.down * 88f, new Vector2(236f, 74f)).rectTransform;
            ui.Label(label, "Endless", 42, Center, new Vector2(0f, 2f), label.sizeDelta - new Vector2(56f, 0f), PaperUi.Ink);
            if (isOpen) return;
            button.GetComponent<Image>().color = Closed;
            ui.Picture((RectTransform)button.transform, ui.Art.iconLock, Center, new Vector2(0f, 14f), Vector2.one * 96f);
        }

        private void OpenEndlessHint()
        {
            RectTransform sheet = Open("Endless Panic", 900f).Sheet;
            ui.Label(sheet, "How long can you hold out? Put the first boss to sleep to open this mode.", 50, Center, new Vector2(0f, 0f), new Vector2(760f, 320f), PaperUi.Ink);
        }

        // A few people from the player's town stand at the edge of the desk, dressed as they are at home.
        private void AddResidents(Town town)
        {
            int count = Mathf.Min(MaxGuests, town.Residents.Count);
            for (int i = 0; i < count; i++)
            {
                Resident resident = town.Residents[town.Residents.Count - 1 - i];
                RectTransform person = TownPictures.AddPerson(ui, desk, resident, TopCenter, new Vector2(-430f + i * GuestStep, -26f), 176f);
                guests.Add(person);
            }
        }

        // The clipboard with the missions of today, and the album of sleeping tools. A red dot means that a gift is waiting.
        private void AddBoard(RectTransform root, Sprite picture, string title, float side, float x, bool hasGift, System.Action onClick)
        {
            GameArt art = ui.Art;
            var board = (RectTransform)ui.Button(root, picture, "", null, new Vector2(side, CornerY), new Vector2(x, -210f), new Vector2(170f, 196f), onClick).transform;
            RectTransform label = ui.Picture(board, art.yellow, Center, new Vector2(0f, -100f), new Vector2(190f, 66f)).rectTransform;
            ui.Label(label, title, 36, Center, new Vector2(0f, 2f), label.sizeDelta, PaperUi.Ink);
            if (hasGift) ui.Picture(board, art.dot, Center, new Vector2(74f, 82f), Vector2.one * 46f).color = News;
        }

        // Help and Settings hang on both sides of the magnet.
        private void AddCorner(Sprite picture, float side, float x, System.Action onClick)
        {
            ui.Button((RectTransform)transform, picture, "", null, new Vector2(side, CornerY), new Vector2(x, 0f), Vector2.one * 158f, onClick);
        }

        private void Update()
        {
            logo.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * LogoSpeed) * LogoTilt);
            for (int i = 0; i < guests.Count; i++) guests[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 1.9f + i * 1.3f) * GuestLean);
            play.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * PlaySpeed) * PlayTilt);
            buttons.localScale = Vector3.one * Mathf.Min(1f, buttons.rect.height / DeskDesignHeight);

            float extra = Mathf.Max(0f, buttons.rect.height - DeskDesignHeight);
            buttons.anchoredPosition = Vector2.down * (extra * ExtraShare);

            // The cat looks over the edge of the desk now and then.
            float shown = Mathf.Clamp01(Mathf.Sin(Time.time * CatSpeed) * 2f + 0.6f);
            cat.anchoredPosition = new Vector2(-190f, -120f + CatRise * shown);
        }

        private Dialog Open(string title, float height)
        {
            Dialog dialog = ui.OpenDialog(title, new Vector2(960f, height));
            ui.Button(dialog.Sheet, ui.Art.roundYellow, "", ui.Art.iconClose, Vector2.one, new Vector2(-70f, -70f), Vector2.one * 140f, () => Close(dialog));
            return dialog;
        }

        private void Close(Dialog dialog)
        {
            dialog.Close();
        }

        private void OpenHelp()
        {
            GameArt art = ui.Art;
            RectTransform sheet = Open("How to play", campaign.Demos.Seen != 0 ? 1700f : 1640f).Sheet;
            AddHelp(sheet, art.magnet.pull, "Hold and drag to pick up metal from the roofs.", -290f);
            AddHelp(sheet, art.stickers[(int)CardId.HeavyShot], "Let go to throw. Tough ones get a ball of several pieces.", -475f);
            AddHelp(sheet, art.superButton, "A long fast swing hits twice as hard. A long combo opens SUPER.", -660f);
            AddHelp(sheet, art.magnet.hurt, "Keep away from sharp points. A smaller circle means less power.", -845f);
            AddHelp(sheet, art.stickers[(int)CardId.StickyAir], "Win levels to get cards and paper scraps. Use them to make your magnet stronger.", -1030f);
            AddHelp(sheet, art.resultWin, "Do the same at home: put scissors and pins away after use.", -1215f);
            ui.Button(sheet, art.yellow, "Play the tutorial", art.iconPlay, TopCenter, new Vector2(0f, -1390f), new Vector2(700f, 140f), GameSession.OpenTutorial);
            if (campaign.Demos.Seen != 0) ui.Button(sheet, art.blue, "Watch the demos", art.iconRestart, TopCenter, new Vector2(0f, -1546f), new Vector2(700f, 140f), () => demos.OpenList(campaign.Demos));
        }

        private void AddHelp(RectTransform sheet, Sprite picture, string text, float y)
        {
            ui.Picture(sheet, picture, TopCenter, new Vector2(-310f, y), new Vector2(170f, 170f));
            ui.Label(sheet, text, 44, TopCenter, new Vector2(110f, y), new Vector2(560f, 180f), PaperUi.Ink);
        }

        private void OpenSettings()
        {
            Dialog dialog = Open("Settings", 1660f);
            SettingsRow.Add(ui, dialog.Sheet, sounds, 450f);
            ui.Label(dialog.Sheet, "Sound and music", 44, Center, new Vector2(0f, 316f), new Vector2(700f, 60f), PaperUi.Ink);
            AddLanguage(dialog.Sheet, 160f);
            AddSwitch(dialog.Sheet, "Big moves", -10f, () => GameSettings.HasBigMoves, isOn => GameSettings.HasBigMoves = isOn);
            AddSwitch(dialog.Sheet, "Vibration", -180f, () => GameSettings.IsVibrationOn, isOn => GameSettings.IsVibrationOn = isOn);
            AddGuest(dialog.Sheet, -380f);
            ui.Button(dialog.Sheet, ui.Art.red, "Start over", null, Center, new Vector2(0f, -590f), new Vector2(620f, 140f), () =>
            {
                dialog.Close();
                ConfirmReset();
            });
        }

        // For a friend who wants to try the game: starts with the tutorial, on a progress of its own.
        private void AddGuest(RectTransform sheet, float y)
        {
            bool isGuest = CampaignStore.IsGuest;
            ui.Button(sheet, ui.Art.green, isGuest ? "Back to my game" : "New player", null, Center, new Vector2(0f, y), new Vector2(620f, 140f), isGuest ? LeaveGuest : AskGuest);
        }

        private void AskGuest()
        {
            Dialog dialog = ui.OpenDialog("New player", new Vector2(900f, 860f));
            ui.Label(dialog.Sheet, "Lend the game to a friend! It starts with the tutorial. Your own progress stays safe.", 48, Center, new Vector2(0f, 90f), new Vector2(740f, 260f), PaperUi.Ink);
            ui.Button(dialog.Sheet, ui.Art.yellow, "Cancel", null, Center, new Vector2(-200f, -210f), new Vector2(360f, 140f), () => Close(dialog));
            ui.Button(dialog.Sheet, ui.Art.green, "Start", null, Center, new Vector2(200f, -210f), new Vector2(360f, 140f), () =>
            {
                CampaignStore.StartGuest();
                GameSession.Restart();
            });
        }

        private static void LeaveGuest()
        {
            CampaignStore.EndGuest();
            GameSession.Restart();
        }

        // Shows the language that is used now. A tap goes on to the next one, and the game starts again with it.
        private void AddLanguage(RectTransform sheet, float y)
        {
            Language language = GameSettings.Language;
            int count = System.Enum.GetValues(typeof(Language)).Length;
            ui.Button(sheet, ui.Art.yellow, Words.NameOf(language), null, Center, new Vector2(0f, y), new Vector2(620f, 140f), () =>
            {
                GameSettings.Language = (Language)(((int)language + 1) % count);
                GameSession.Restart();
            });
        }

        // A button that says whether something is on or off, and changes it.
        private void AddSwitch(RectTransform sheet, string title, float y, System.Func<bool> isOn, System.Action<bool> change)
        {
            Text label = null;
            void Refresh() => label.text = Words.Of(title + ": " + (isOn() ? "on" : "off"));
            PaperButton button = ui.Button(sheet, ui.Art.blue, title, null, Center, new Vector2(0f, y), new Vector2(620f, 140f), () =>
            {
                change(!isOn());
                Refresh();
            });
            label = button.GetComponentInChildren<Text>();
            Refresh();
        }

        private void ConfirmReset()
        {
            Dialog dialog = ui.OpenDialog("Are you sure?", new Vector2(900f, 820f));
            ui.Label(dialog.Sheet, "Everything you have earned and made will be gone for good.", 48, Center, new Vector2(0f, 90f), new Vector2(740f, 220f), PaperUi.Ink);
            ui.Button(dialog.Sheet, ui.Art.green, "Cancel", null, Center, new Vector2(-200f, -190f), new Vector2(360f, 140f), () => Close(dialog));
            ui.Button(dialog.Sheet, ui.Art.red, "Delete", null, Center, new Vector2(200f, -190f), new Vector2(360f, 140f), () =>
            {
                CampaignStore.Clear();
                GameSession.Restart();
            });
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The world map: one card per box, with its levels and the stars earned so far.
    public sealed class MapScreen : MonoBehaviour
    {
        private const float HeaderHeight = 190f;
        private const float LevelSize = 138f;
        private const float LevelSpacing = 178f;
        private const float StarSize = 40f;
        private const float CardGap = 14f;

        // The next card peeks out below, so the player sees that there is more.
        private const float CardsInView = 3.7f;
        private const float BeatSpeed = 4f;
        private const float BeatSize = 0.07f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        // Levels won on Hard and Very Hard get their own paper colour.
        private static readonly Color[] SealColors = { Color.white, new Color(1f, 0.8f, 0.47f), new Color(1f, 0.6f, 0.58f) };
        private static readonly Vector2 CardSize = new Vector2(1010f, 500f);
        private static readonly Color Closed = new Color(0.45f, 0.42f, 0.55f);
        private static readonly Color Faded = new Color(1f, 1f, 1f, 0.45f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private WorldList worlds;
        private Transform newest;
        private RectTransform view;
        private RectTransform cards;
        private DragScroll scroll;
        private bool hasJumped;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds)
        {
            RectTransform root = PageKit.Create(ui, "Map", ui.Art.pageLines);
            var map = root.gameObject.AddComponent<MapScreen>();
            map.ui = ui;
            map.sounds = sounds;
            map.campaign = campaign;
            map.worlds = worlds;
            map.Build(root);
            if (GameSession.TakeWish(out int level, out Difficulty difficulty)) map.OpenChallenge(level, difficulty);
        }

        private void Build(RectTransform root)
        {
            PageKit.AddBack(ui, root);
            PageKit.AddTitle(ui, root, ui.Art.washiPurple, "Map", 190f);
            PageKit.AddCounter(ui, root, ui.Art.star, campaign.TotalStars, 404f, 210f);
            PageKit.AddCounter(ui, root, ui.Art.scrap, campaign.Scraps, 158f, 270f);

            view = ui.Group("Worlds");
            view.SetParent(root, false);
            view.offsetMin = new Vector2(0f, NavigationBar.HomeAbove - 24f);
            view.offsetMax = new Vector2(0f, -HeaderHeight);
            view.gameObject.AddComponent<RectMask2D>();
            scroll = view.gameObject.AddComponent<DragScroll>();

            float height = worlds.Count * (CardSize.y + CardGap);
            cards = ui.Group("Cards");
            cards.SetParent(view, false);
            cards.anchorMin = cards.anchorMax = cards.pivot = new Vector2(0.5f, 1f);
            cards.sizeDelta = new Vector2(CardSize.x, height);
            scroll.Setup(cards, view, height);
            for (int i = 0; i < worlds.Count; i++) AddWorld(i, new Vector2(0.5f, 1f - (i + 0.5f) / worlds.Count));
        }

        private void AddWorld(int index, Vector2 anchor)
        {
            GameArt art = ui.Art;
            WorldDefinition world = worlds[index];
            int first = worlds.FirstLevelOf(index);
            bool isReady = world.levels.Length > 0;
            bool isOpen = isReady && campaign.IsOpen(first);

            RectTransform card = ui.Picture(cards, world.mapBox, anchor, Vector2.zero, CardSize).rectTransform;
            Image picture = ui.Picture(card, world.mapPicture, Center, new Vector2(0f, 98f), new Vector2(910f, 212f));
            picture.preserveAspect = false;
            if (!isOpen) picture.color = Closed;

            RectTransform label = ui.Picture(card, isOpen ? art.yellow : art.paper, Center, new Vector2(0f, -12f), new Vector2(640f, 98f)).rectTransform;
            ui.Label(label, world.title, 52, Center, new Vector2(0f, 2f), new Vector2(600f, 80f), PaperUi.Ink);
            if (!isReady)
            {
                ui.Label(card, "Coming soon", 48, Center, new Vector2(0f, -126f), new Vector2(600f, 80f), PaperUi.Ink);
                return;
            }
            for (int i = 0; i < world.levels.Length; i++)
            {
                float x = (i - (world.levels.Length - 1) * 0.5f) * LevelSpacing;
                AddLevel(card, first + i, i == world.levels.Length - 1 ? "Boss" : (i + 1).ToString(), new Vector2(x, -122f));
            }
        }

        private void AddLevel(RectTransform card, int level, string label, Vector2 place)
        {
            GameArt art = ui.Art;
            Vector2 size = Vector2.one * LevelSize;
            if (!campaign.IsOpen(level))
            {
                ui.Picture(card, art.roundPurple, Center, place, size).color = Faded;
                ui.Picture(card, art.iconLock, Center, place, size * 0.42f).color = Faded;
                return;
            }

            bool isCleared = campaign.IsCleared(level);
            PaperButton button = ui.Button(card, isCleared ? art.roundPaper : art.roundYellow, "", null, Center, place, size, () => Play(level));
            var sheet = (RectTransform)button.transform;
            ui.Label(sheet, label, label.Length > 1 ? 42 : 64, Center, new Vector2(0f, 6f), size, PaperUi.Ink);
            if (!isCleared)
            {
                newest = sheet.GetChild(0);
                return;
            }
            Difficulty best = BestOf(level);
            sheet.GetComponent<Image>().color = SealColors[(int)best];
            for (int i = 0; i < LevelStars.Max; i++)
            {
                var starPlace = new Vector2((i - 1) * StarSize, -LevelSize * 0.46f);
                ui.Picture(sheet, i < campaign.StarsAt(level, best) ? art.star : art.starEmpty, Center, starPlace, Vector2.one * StarSize);
            }
        }

        // The highest difficulty this level was won on.
        private Difficulty BestOf(int level)
        {
            for (Difficulty best = Difficulty.VeryHard; best > Difficulty.Normal; best--)
            {
                if (campaign.IsCleared(level, best)) return best;
            }
            return Difficulty.Normal;
        }

        private void Play(int level)
        {
            if (worlds.IsOpen(campaign, level, Difficulty.Hard)) DifficultyDialog.Open(ui, campaign, worlds, level, difficulty => Choose(level, difficulty), () => Prepare(level));
            else if (campaign.Cards.Owned > 0) OpenLevel(level);
            else Start(level);
        }

        private void Choose(int level, Difficulty difficulty)
        {
            if (difficulty == Difficulty.Normal) Start(level);
            else OpenChallenge(level, difficulty);
        }

        private void Start(int level)
        {
            Select(level, Difficulty.Normal);
            GameSession.StartRound();
        }

        private void Prepare(int level)
        {
            Select(level, Difficulty.Normal);
            GameSession.PrepareLevel();
        }

        private void Select(int level, Difficulty difficulty)
        {
            campaign.Select(level, difficulty);
            CampaignStore.Save(campaign);
        }

        // The cards on offer only change after a round, not by closing the sheet.
        private void OpenChallenge(int level, Difficulty difficulty)
        {
            int losses = campaign.Current == level && campaign.Difficulty == difficulty ? campaign.Losses : 0;
            int seed = level * 97 + (int)difficulty * 31 + campaign.TotalStars * 7 + losses;
            ChallengeDialog.Open(ui, sounds, worlds.Find(level), difficulty, worlds.ExtraPower(campaign) + 1, seed, challenge =>
            {
                Select(level, difficulty);
                GameSession.StartChallenge(challenge);
            });
        }

        // Start right away, or look at the magnet first.
        private void OpenLevel(int level)
        {
            GameArt art = ui.Art;
            LevelPlace place = worlds.Find(level);
            Dialog dialog = ui.OpenDialog(place.Name + "  " + place.Level.title, new Vector2(940f, 760f));
            RectTransform sheet = dialog.Sheet;
            for (int i = 0; i < LevelStars.Max; i++)
            {
                ui.Picture(sheet, i < campaign.StarsAt(level) ? art.star : art.starEmpty, TopCenter, new Vector2((i - 1) * 130f, -258f), Vector2.one * 118f);
            }
            var size = new Vector2(620f, 150f);
            ui.Button(sheet, art.yellow, "Start", art.iconPlay, TopCenter, new Vector2(0f, -424f), size, () => Start(level));
            ui.Button(sheet, art.blue, "Upgrade", art.iconCards, TopCenter, new Vector2(0f, -594f), size, () => Prepare(level));
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-40f, -40f), Vector2.one * 130f, dialog.Close);
        }

        // The cards shrink a little on short screens. The newest level beats gently, so the player sees where to go.
        private void Update()
        {
            float step = CardSize.y + CardGap;
            float scale = Mathf.Min(1f, view.rect.height / CardsInView / step);
            cards.localScale = Vector3.one * scale;
            if (!hasJumped)
            {
                // Opens at the world the player is in.
                hasJumped = true;
                float middle = (worlds.Find(campaign.Current).WorldIndex + 0.5f) * step * scale;
                scroll.JumpTo(middle - view.rect.height * 0.5f);
            }
            Vector3 beat = Vector3.one * (1f + BeatSize * Mathf.Sin(Time.time * BeatSpeed));
            if (newest != null) newest.localScale = beat;
        }
    }
}

using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Before a run of Endless Panic: the record, the prizes for a high score, and the one card to start with.
    public sealed class EndlessScreen : MonoBehaviour
    {
        private const float DesignHeight = 1850f;
        private const float ExtraShare = 0.5f;
        private const float PrizeWidth = 252f;
        private const float PrizeY = -730f;
        private const float CardsTop = -1120f;
        private const float CardSize = 156f;
        private const float CardStep = 168f;
        private const int Columns = 6;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Cream = new Color(1f, 0.97f, 0.92f);
        private static readonly Color Purple = new Color(0.42f, 0.27f, 0.72f);
        private static readonly Color Faded = new Color(1f, 1f, 1f, 0.35f);
        private static readonly Color Shadow = new Color(0.16f, 0.11f, 0.25f, 0.4f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private CraftList crafts;
        private float comboTime;
        private RectTransform root;
        private RectTransform content;
        private CardId? firstCard;
        private bool hasScores;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, CraftList crafts, float comboTime)
        {
            RectTransform group = PageKit.Create(ui, "Endless Panic", ui.Art.pageStars);
            var screen = group.gameObject.AddComponent<EndlessScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.crafts = crafts;
            screen.comboTime = comboTime;
            screen.root = group;
            if (campaign.Cards.InUse.Count > 0) screen.firstCard = campaign.Cards.InUse[0];
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddBack(ui, root);
            PageKit.AddTitle(ui, root, art.washiRed, "Endless Panic", 430f);
            ui.Button(root, art.yellow, "Start", art.iconPlay, new Vector2(0.5f, 0f), new Vector2(0f, 142f), new Vector2(640f, 160f), StartRun);
            Refresh();
            OnlineScores.SignIn();
        }

        // Builds the middle of the screen again after every change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(root, false);
            content.pivot = TopCenter;
            AddRecord();
            AddPrizes();
            AddCards();
        }

        private void AddRecord()
        {
            GameArt art = ui.Art;
            RectTransform sheet = ui.Picture(content, art.paper, TopCenter, new Vector2(0f, -330f), new Vector2(1010f, 270f)).rectTransform;
            ui.Picture(sheet, art.pageTape, TopCenter, new Vector2(0f, 2f), new Vector2(190f, 54f));
            ui.Picture(sheet, art.trophyChampion, Center, new Vector2(-370f, 4f), new Vector2(210f, 220f));
            ui.Label(sheet, "Best score", 40, Center, new Vector2(-90f, 68f), new Vector2(330f, 60f), Purple);
            ui.Label(sheet, EndlessText.Thousands(campaign.EndlessScore), 92, Center, new Vector2(-90f, -8f), new Vector2(360f, 110f), PaperUi.Ink);
            ui.Label(sheet, "Best wave", 40, Center, new Vector2(270f, 68f), new Vector2(330f, 60f), Purple);
            ui.Label(sheet, campaign.EndlessWaves.ToString(), 92, Center, new Vector2(270f, -8f), new Vector2(330f, 110f), PaperUi.Ink);
            ui.Label(sheet, "Everyone starts equal. Pick skills as you go!", 38, Center, new Vector2(90f, -86f), new Vector2(760f, 56f), PaperUi.Ink);
        }

        private void AddPrizes()
        {
            GameArt art = ui.Art;
            ui.Label(content, "Prizes to keep", 48, TopCenter, new Vector2(0f, PrizeY + 210f), new Vector2(900f, 66f), Cream);
            List<CraftItem> prizes = crafts.Prizes;
            for (int i = 0; i < prizes.Count; i++)
            {
                bool isWon = crafts.Owns(prizes[i]);
                var place = new Vector2((i - (prizes.Count - 1) * 0.5f) * PrizeWidth, PrizeY);
                RectTransform sheet = ui.Picture(content, isWon ? art.yellow : art.paper, TopCenter, place, new Vector2(242f, 320f)).rectTransform;
                Image picture = ui.Picture(sheet, prizes[i].picture, Center, new Vector2(0f, 50f), new Vector2(176f, 176f));
                if (!isWon) picture.color = Shadow;
                ui.Label(sheet, prizes[i].title, 32, Center, new Vector2(0f, -66f), new Vector2(232f, 44f), PaperUi.Ink);
                ui.Label(sheet, EndlessText.Thousands(prizes[i].endlessScore), 42, Center, new Vector2(0f, -112f), new Vector2(220f, 56f), Purple);
                if (isWon) ui.Picture(sheet, art.iconCheck, Center, new Vector2(86f, 118f), Vector2.one * 64f);
            }
        }

        private void AddCards()
        {
            GameArt art = ui.Art;
            ui.Label(content, "Pick the card you start with", 48, TopCenter, new Vector2(0f, CardsTop + 150f), new Vector2(900f, 66f), Cream);
            for (int i = 0; i < CardBook.Kinds; i++)
            {
                var card = (CardId)i;
                var place = new Vector2((i % Columns - (Columns - 1) * 0.5f) * CardStep, CardsTop - i / Columns * CardStep);
                if (campaign.Cards.Level(card) == 0)
                {
                    ui.Picture(content, art.roundPaper, TopCenter, place, Vector2.one * CardSize).color = Faded;
                    ui.Label(content, "?", 70, TopCenter, place, Vector2.one * CardSize, Shadow);
                    continue;
                }
                if (firstCard == card) ui.Picture(content, art.roundYellow, TopCenter, place, Vector2.one * (CardSize + 26f));
                ui.Button(content, art.stickers[i], "", null, TopCenter, place, Vector2.one * (CardSize - 16f), () => Pick(card));
            }

            RectTransform text = ui.Picture(content, art.paper, TopCenter, new Vector2(0f, CardsTop - CardStep * 1.5f - 84f), new Vector2(1010f, 126f)).rectTransform;
            string line = firstCard.HasValue ? CardText.Title(firstCard.Value) + ":  " + CardText.Effect(firstCard.Value, 1) : "Win cards on the map first";
            ui.Label(text, line, 46, Center, new Vector2(0f, 2f), new Vector2(960f, 80f), PaperUi.Ink);
        }

        private void Pick(CardId card)
        {
            firstCard = card;
            sounds.Play(SoundId.Sticker);
            Refresh();
        }

        private void StartRun()
        {
            GameSession.StartEndless(new EndlessRun(firstCard, comboTime, campaign.EndlessScore));
        }

        // Game Center answers whenever it is ready. A record that was set without a connection is sent then too.
        private void AddScores()
        {
            hasScores = true;
            OnlineScores.Send(campaign);
            ui.Button(root, ui.Art.yellow, "Scores", ui.Art.iconScores, Vector2.one, new Vector2(-146f, PageKit.HeaderY), new Vector2(250f, 116f), OnlineScores.Show);
        }

        // Everything shrinks a little on short screens, and moves down a little on tall ones.
        private void Update()
        {
            if (!hasScores && OnlineScores.IsReady) AddScores();
            float height = root.rect.height;
            content.localScale = Vector3.one * Mathf.Min(1f, height / DesignHeight);
            content.anchoredPosition = Vector2.down * (Mathf.Max(0f, height - DesignHeight) * ExtraShare);
        }
    }
}

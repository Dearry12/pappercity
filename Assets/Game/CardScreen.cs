using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The Upgrade page: the magnet's power, the slots and every card. When it is opened for a level, it also has a button to start.
    // A tap on a card opens its details, where it can be upgraded and put into a slot.
    public sealed class CardScreen : MonoBehaviour
    {
        private const int Columns = 4;
        private const float DesignHeight = 1850f;
        private const float ExtraShare = 0.35f;
        private const float SlotsWidth = 1010f;
        private const float MaxSlotSize = 190f;
        private const float SlotY = -455f;
        private const float GridTop = -770f;
        private const float ColumnWidth = 256f;
        private const float RowHeight = 326f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 CardSize = new Vector2(246f, 316f);
        private static readonly Color Locked = new Color(0.2f, 0.18f, 0.3f, 0.3f);
        private static readonly Color Faded = new Color(1f, 1f, 1f, 0.5f);
        private static readonly Color LevelColor = new Color(0.42f, 0.27f, 0.72f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private RectTransform root;
        private RectTransform content;
        private LevelPlace place;
        private WorldList worlds;
        private int bosses;
        private bool hasNextBoss;
        private Dialog detail;
        private Text scraps;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds)
        {
            RectTransform group = PageKit.Create(ui, "Cards", ui.Art.pageGrid);
            var screen = group.gameObject.AddComponent<CardScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.root = group;
            screen.place = worlds.Find(campaign.Current);
            screen.worlds = worlds;
            screen.bosses = worlds.BossesBeaten(campaign);
            screen.hasNextBoss = screen.bosses < worlds.PlayableCount;
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            bool isPreparing = GameSession.BackTarget.HasValue;
            string level = place.Name + "  " + (campaign.Difficulty == Difficulty.Normal ? place.Level.title : DifficultyText.Title(campaign.Difficulty));
            PageKit.AddBack(ui, root);
            PageKit.AddTitle(ui, root, art.washiGreen, isPreparing ? level : "Upgrade", isPreparing ? 470f : 380f);
            scraps = PageKit.AddCounter(ui, root, art.scrap, campaign.Scraps, 158f, 270f);
            Refresh();
            if (isPreparing) ui.Button(root, art.yellow, "Start", art.iconPlay, new Vector2(0.5f, 0f), new Vector2(0f, 142f), new Vector2(640f, 160f), GameSession.StartRound);
        }

        // Builds the cards again after every change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            scraps.text = campaign.Scraps.ToString();
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(root, false);
            content.pivot = TopCenter;

            AddPower();
            AddSlots();
            for (int i = 0; i < CardBook.Kinds; i++) AddCard((CardId)i, i);
        }

        // The base damage of the magnet. It is bought with scraps, and every boss opens one more level.
        private void AddPower()
        {
            GameArt art = ui.Art;
            int extra = worlds.ExtraPower(campaign);
            RectTransform row = ui.Picture(content, art.paper, TopCenter, new Vector2(0f, -258f), new Vector2(1010f, 172f)).rectTransform;
            ui.Picture(row, art.pageTape, TopCenter, new Vector2(0f, 2f), new Vector2(190f, 54f));
            ui.Picture(row, art.magnet.strain, Center, new Vector2(-418f, 4f), Vector2.one * 130f);
            ui.Label(row, "Magnet power " + (extra + 1), 50, Center, new Vector2(-165f, 26f), new Vector2(370f, 70f), PaperUi.Ink).alignment = TextAnchor.MiddleLeft;
            ui.Label(row, extra == 0 ? "Upgrade it to hit harder" : "All metal hits " + extra + " harder", 34, Center, new Vector2(-165f, -30f), new Vector2(370f, 50f), LevelColor).alignment = TextAnchor.MiddleLeft;

            var place = new Vector2(270f, 2f);
            var size = new Vector2(420f, 124f);
            if (!campaign.CanRaisePower(bosses))
            {
                ui.Label(row, hasNextBoss ? "Next level after\nthe next boss" : "Highest level", 36, Center, place, size, PaperUi.Ink);
                return;
            }
            if (campaign.Scraps < campaign.PowerCost)
            {
                ui.Label(row, "Next level for\n" + campaign.PowerCost + " scraps", 36, Center, place, size, PaperUi.Ink);
                return;
            }
            var button = (RectTransform)ui.Button(row, art.green, "", null, Center, place, size, UpgradePower).transform;
            ui.Label(button, "Upgrade  " + campaign.PowerCost, 46, Center, new Vector2(-36f, 2f), new Vector2(250f, 80f), PaperUi.Ink);
            ui.Picture(button, art.scrap, Center, new Vector2(146f, 2f), Vector2.one * 68f);
        }

        private void UpgradePower()
        {
            campaign.UpgradePower(bosses);
            sounds.Play(SoundId.PulseReady);
            Keep();
        }

        // The last one is locked until the next boss sleeps.
        private void AddSlots()
        {
            GameArt art = ui.Art;
            CardBook cards = campaign.Cards;
            int shown = cards.Slots + (hasNextBoss ? 1 : 0);
            float step = Mathf.Min(MaxSlotSize + 14f, SlotsWidth / shown);
            Vector2 size = Vector2.one * (step - 14f);
            for (int i = 0; i < shown; i++)
            {
                var spot = new Vector2((i - (shown - 1) * 0.5f) * step, SlotY);
                if (i >= cards.Slots)
                {
                    ui.Picture(content, art.roundPurple, TopCenter, spot, size).color = Faded;
                    ui.Picture(content, art.iconLock, TopCenter, spot, size * 0.4f).color = Faded;
                    ui.Label(content, "Next boss", 30, TopCenter, spot + Vector2.down * (size.y * 0.5f + 22f), new Vector2(step + 40f, 40f), PaperUi.Ink);
                }
                else if (i >= cards.InUse.Count) ui.Picture(content, art.roundPaper, TopCenter, spot, size).color = Faded;
                else
                {
                    CardId card = cards.InUse[i];
                    ui.Button(content, art.stickers[(int)card], "", null, TopCenter, spot, size, () => OpenDetail(card));
                }
            }
        }

        private void AddCard(CardId card, int index)
        {
            GameArt art = ui.Art;
            int level = campaign.Cards.Level(card);
            var spot = new Vector2((index % Columns - (Columns - 1) * 0.5f) * ColumnWidth, GridTop - index / Columns * RowHeight);
            if (level == 0)
            {
                RectTransform empty = ui.Picture(content, art.paper, TopCenter, spot, CardSize).rectTransform;
                empty.GetComponent<Image>().color = Faded;
                ui.Label(empty, "?", 110, Center, new Vector2(0f, 6f), CardSize, Locked);
                return;
            }

            bool isInUse = campaign.Cards.IsInUse(card);
            var sheet = (RectTransform)ui.Button(content, isInUse ? art.yellow : art.paper, "", null, TopCenter, spot, CardSize, () => OpenDetail(card)).transform;
            ui.Picture(sheet, art.stickers[(int)card], Center, new Vector2(0f, 82f), Vector2.one * 120f);
            ui.Label(sheet, CardText.Title(card), 35, Center, new Vector2(0f, 4f), new Vector2(230f, 46f), PaperUi.Ink);
            ui.Label(sheet, CardText.Effect(card, level), 28, Center, new Vector2(0f, -53f), new Vector2(218f, 80f), PaperUi.Ink).lineSpacing = 0.9f;
            ui.Label(sheet, campaign.Cards.IsFull(card) ? "Max level" : "Level " + level, 30, Center, new Vector2(0f, -114f), new Vector2(200f, 40f), LevelColor);
            int cost = campaign.Cards.UpgradeCost(card);
            if (cost > 0 && cost <= campaign.Scraps) ui.Picture(sheet, art.arrowUp, Center, new Vector2(88f, 122f), Vector2.one * 76f);
        }

        private void OpenDetail(CardId card)
        {
            bool canUse = campaign.Cards.IsInUse(card) || campaign.Cards.InUse.Count < campaign.Cards.Slots;
            detail = CardDetail.Open(ui, campaign, card, () => Upgrade(card), canUse ? () => ToggleUse(card) : null, CloseDetail);
        }

        private void CloseDetail()
        {
            detail.Close();
        }

        // Stays on the card, so the player sees the new level.
        private void Upgrade(CardId card)
        {
            campaign.UpgradeCard(card);
            sounds.Play(SoundId.Star);
            Keep();
            detail.Close();
            OpenDetail(card);
        }

        private void ToggleUse(CardId card)
        {
            campaign.Cards.SetInUse(card, !campaign.Cards.IsInUse(card));
            sounds.Play(SoundId.Sticker);
            Keep();
            CloseDetail();
        }

        private void Keep()
        {
            CampaignStore.Save(campaign);
            Refresh();
        }

        // Everything shrinks a little on short screens, and moves down a little on tall ones.
        private void Update()
        {
            float height = root.rect.height;
            content.localScale = Vector3.one * Mathf.Min(1f, height / DesignHeight);
            content.anchoredPosition = Vector2.down * (Mathf.Max(0f, height - DesignHeight) * ExtraShare);
        }
    }
}

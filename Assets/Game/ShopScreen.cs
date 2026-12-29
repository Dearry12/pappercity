using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The shop: three new things every day, a table to trade materials, and the two rare residents.
    // Everything is paid with things that are earned by playing.
    public sealed class ShopScreen : MonoBehaviour
    {
        private const float DesignHeight = 1600f;
        private const float ExtraShare = 0.3f;
        private const float OfferStep = 338f;
        private const float TradeLeft = -414f;
        private const float TradeStep = 114f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Quiet = new Color(0.36f, 0.27f, 0.2f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private RectTransform root;
        private RectTransform content;
        private Text gems;
        private Text scraps;
        private CraftMaterial give;
        private CraftMaterial get;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign)
        {
            RectTransform group = PageKit.Create(ui, "Shop", ui.Art.pageKraft);
            var screen = group.gameObject.AddComponent<ShopScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.root = group;
            screen.ChooseTrade();
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddTitle(ui, root, art.washiRed, "Shop", 230f);
            gems = PageKit.AddCounter(ui, root, art.gem, 0, 404f, 210f);
            scraps = PageKit.AddCounter(ui, root, art.scrap, 0, 158f, 270f);
            if (campaign.Shop.StartDay(MissionDay.Today, campaign.Town) || campaign.Shop.Day == MissionDay.Today) CampaignStore.Save(campaign);
            Refresh();
        }

        // Starts with the material there is most of, for the one there is least of.
        private void ChooseTrade()
        {
            for (int i = 1; i < Wallet.Materials; i++)
            {
                var material = (CraftMaterial)i;
                if (campaign.Wallet.Count(material) > campaign.Wallet.Count(give)) give = material;
                if (campaign.Wallet.Count(material) <= campaign.Wallet.Count(get)) get = material;
            }
            if (give == get) get = give == CraftMaterial.Tape ? CraftMaterial.Cardboard : CraftMaterial.Tape;
        }

        // Builds the page again after every change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            gems.text = campaign.Wallet.Gems.ToString();
            scraps.text = campaign.Scraps.ToString();
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(root, false);
            content.pivot = TopCenter;

            ui.Label(content, "New things every day", 44, TopCenter, new Vector2(0f, -204f), new Vector2(900f, 60f), Quiet);
            for (int i = 0; i < campaign.Shop.Today.Count; i++) AddOffer(campaign.Shop.Today[i], (i - (campaign.Shop.Today.Count - 1) * 0.5f) * OfferStep);
            if (campaign.Shop.Today.Count == 0) ui.Label(content, "You have everything!", 60, TopCenter, new Vector2(0f, -470f), new Vector2(900f, 90f), Quiet);
            AddTrade(-960f);
            AddRare(ResidentId.Astro, -254f);
            AddRare(ResidentId.Drago, 254f);
            ui.Label(content, "Everything here is paid with things you earn by playing.", 34, TopCenter, new Vector2(0f, -1578f), new Vector2(1000f, 50f), Quiet);
        }

        private void AddOffer(TownGood good, float x)
        {
            GameArt art = ui.Art;
            RectTransform card = ui.Picture(content, art.paper, TopCenter, new Vector2(x, -462f), new Vector2(326f, 440f)).rectTransform;
            ui.Picture(card, art.pageTape, TopCenter, new Vector2(0f, 2f), new Vector2(150f, 48f));
            GoodPicture.Add(ui, card, good, new Vector2(0f, 74f), new Vector2(236f, 186f));
            ui.Label(card, TownText.Name(good), 38, Center, new Vector2(0f, -66f), new Vector2(310f, 60f), PaperUi.Ink);
            var place = new Vector2(0f, -148f);
            var size = new Vector2(270f, 116f);
            if (campaign.Town.Owns(good))
            {
                ui.Label(card, "Yours!", 46, Center, place, size, Quiet);
                return;
            }
            Price price = TownGoods.ShopPriceOf(good);
            PaperButton button = ui.Button(card, campaign.CanPay(price) ? art.yellow : art.paper, "", null, Center, place, size, () => Buy(good));
            PriceTag.Add(ui, (RectTransform)button.transform, campaign, price, new Vector2(0f, 2f), 190f, false, 46);
        }

        private void Buy(TownGood good)
        {
            if (!campaign.Buy(good)) return;
            PaperRain.Burst(ui);
            Keep(SoundId.Star);
        }

        // Top row: what the player gives. Bottom row: what comes back.
        private void AddTrade(float y)
        {
            GameArt art = ui.Art;
            RectTransform sheet = ui.Picture(content, art.paper, TopCenter, new Vector2(0f, y), new Vector2(1016f, 500f)).rectTransform;
            ui.Label(sheet, "Trade materials", 48, Center, new Vector2(0f, 196f), new Vector2(800f, 70f), PaperUi.Ink);
            for (int i = 0; i < Wallet.Materials; i++)
            {
                var material = (CraftMaterial)i;
                AddMaterial(sheet, material, new Vector2(TradeLeft + i * TradeStep, 70f), material == give, true);
                AddMaterial(sheet, material, new Vector2(TradeLeft + i * TradeStep, -132f), material == get, false);
            }
            ui.Label(sheet, "for", 38, Center, new Vector2(-170f, -36f), new Vector2(200f, 50f), Quiet);
            ui.Picture(sheet, art.materials[(int)give], Center, new Vector2(300f, 74f), Vector2.one * 96f);
            ui.Label(sheet, Wallet.TradeRate.ToString(), 60, Center, new Vector2(214f, 74f), new Vector2(80f, 80f), PaperUi.Ink);
            ui.Label(sheet, "for 1", 44, Center, new Vector2(226f, -26f), new Vector2(140f, 60f), PaperUi.Ink);
            ui.Picture(sheet, art.materials[(int)get], Center, new Vector2(330f, -26f), Vector2.one * 96f);
            bool canTrade = give != get && campaign.Wallet.Count(give) >= Wallet.TradeRate;
            if (canTrade) ui.Button(sheet, art.green, "Trade", null, Center, new Vector2(280f, -152f), new Vector2(320f, 126f), Trade);
            else ui.Label(sheet, "Not enough yet", 38, Center, new Vector2(280f, -152f), new Vector2(340f, 60f), PaperUi.Ink);
        }

        private void AddMaterial(RectTransform sheet, CraftMaterial material, Vector2 place, bool isPicked, bool isGiven)
        {
            var button = (RectTransform)ui.Button(sheet, isPicked ? ui.Art.yellow : ui.Art.paper, "", null, Center, place, new Vector2(TradeStep - 4f, 150f), () => Pick(material, isGiven)).transform;
            ui.Picture(button, ui.Art.materials[(int)material], Center, new Vector2(0f, 22f), Vector2.one * 78f);
            ui.Label(button, campaign.Wallet.Count(material).ToString(), 38, Center, new Vector2(0f, -42f), new Vector2(100f, 50f), PaperUi.Ink);
        }

        // Picking the same material on both sides swaps them.
        private void Pick(CraftMaterial material, bool isGiven)
        {
            if (isGiven)
            {
                if (material == get) get = give;
                give = material;
            }
            else
            {
                if (material == give) give = get;
                get = material;
            }
            Refresh();
        }

        private void Trade()
        {
            if (campaign.Wallet.Trade(give, get)) Keep(SoundId.Sticker);
        }

        private void AddRare(ResidentId id, float x)
        {
            GameArt art = ui.Art;
            Town town = campaign.Town;
            RectTransform card = ui.Picture(content, art.purple, TopCenter, new Vector2(x, -1386f), new Vector2(500f, 310f)).rectTransform;
            ui.Picture(card, art.town.Of(id), Center, new Vector2(-142f, 4f), new Vector2(200f, 248f));
            ui.Label(card, TownText.Name(id), 54, Center, new Vector2(100f, 92f), new Vector2(270f, 70f), Color.white);
            ui.Label(card, TownText.Job(id), 36, Center, new Vector2(100f, 38f), new Vector2(270f, 50f), Color.white);
            var place = new Vector2(100f, -64f);
            var size = new Vector2(250f, 116f);
            if (town.Lives(id)) ui.Label(card, "Lives in\nyour town", 38, Center, place, size, Color.white);
            else if (!town.HasFreePlot) ui.Label(card, "Needs a\nfree plot", 38, Center, place, size, Color.white);
            else
            {
                var price = new Price(0, Residents.RareGems);
                PaperButton button = ui.Button(card, campaign.CanPay(price) ? art.yellow : art.paper, "", null, Center, place, size, () => Invite(id));
                PriceTag.Add(ui, (RectTransform)button.transform, campaign, price, new Vector2(0f, 2f), 180f, false, 46);
            }
        }

        private void Invite(ResidentId id)
        {
            if (!campaign.BuyRareResident(id)) return;
            PaperRain.Burst(ui);
            Keep(SoundId.Win);
        }

        private void Keep(SoundId sound)
        {
            sounds.Play(sound);
            CampaignStore.Save(campaign);
            Refresh();
        }

        // Everything shrinks a little on short screens, and moves down a little on tall ones.
        private void Update()
        {
            float height = root.rect.height - NavigationBar.HomeAbove + 30f;
            content.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(height / DesignHeight, root.rect.width / 1030f));
            content.anchoredPosition = Vector2.down * (Mathf.Max(0f, height - DesignHeight) * ExtraShare);
        }
    }
}

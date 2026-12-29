using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The Craft Table for the town: recipes for houses, yards and residents. A tap shows the recipe at the bottom.
    // Things for the city in the box and for the magnet are on the older half of the table, one button away.
    public sealed class TownCraftScreen : MonoBehaviour
    {
        private const float DesignHeight = 1640f;
        private const float ExtraShare = 0.3f;
        private const float GridTop = -712f;
        private const float CellWidth = 254f;
        private const float CellHeight = 218f;
        private const float DetailY = -1480f;
        private const float MaterialRoom = 1016f;
        private const int Columns = 4;
        private const int PerPage = 12;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color RareColor = new Color(0.93f, 0.86f, 1f);
        private static readonly GoodKind[] Kinds = { GoodKind.Yard, GoodKind.Wall, GoodKind.Roof, GoodKind.Door, GoodKind.Hat, GoodKind.Clothes, GoodKind.Town };

        // The last kind stays open while the player looks at other pages.
        private static GoodKind kind = GoodKind.Yard;

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private RectTransform root;
        private RectTransform content;
        private Text gems;
        private Text scraps;
        private TownGood shown;
        private int page;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign)
        {
            RectTransform group = PageKit.Create(ui, "Craft Table", ui.Art.pageKraft);
            var screen = group.gameObject.AddComponent<TownCraftScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.root = group;
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddTitle(ui, root, art.washiBlue, "Craft", 230f);
            gems = PageKit.AddCounter(ui, root, art.gem, 0, 404f, 210f);
            scraps = PageKit.AddCounter(ui, root, art.scrap, 0, 158f, 270f);
            Open(kind);
        }

        private void Open(GoodKind next)
        {
            kind = next;
            page = 0;
            shown = TownGoods.MakeableOf(kind)[0];
            foreach (TownGood good in TownGoods.MakeableOf(kind))
            {
                if (campaign.Town.Owns(good) || !campaign.CanPay(TownGoods.RecipeOf(good))) continue;
                shown = good;
                break;
            }
            page = TownGoods.MakeableOf(kind).IndexOf(shown) / PerPage;
            Refresh();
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

            CraftSwitch.Add(ui, content, false, -224f);
            AddMaterials(-346f);
            for (int i = 0; i < Kinds.Length; i++) AddTab(i);
            List<TownGood> goods = TownGoods.MakeableOf(kind);
            for (int i = page * PerPage; i < goods.Count && i < (page + 1) * PerPage; i++) AddGood(goods[i], i - page * PerPage);
            AddPages(goods.Count);
            AddDetail();
        }

        private void AddMaterials(float y)
        {
            float step = MaterialRoom / Wallet.Materials;
            for (int i = 0; i < Wallet.Materials; i++)
            {
                var place = new Vector2((i - (Wallet.Materials - 1) * 0.5f) * step, y);
                RectTransform chip = ui.Picture(content, ui.Art.paper, TopCenter, place, new Vector2(step - 10f, 104f)).rectTransform;
                ui.Picture(chip, ui.Art.materials[i], Center, new Vector2(-46f, 2f), Vector2.one * 70f);
                ui.Label(chip, campaign.Wallet.Count((CraftMaterial)i).ToString(), 46, Center, new Vector2(38f, 2f), new Vector2(92f, 70f), PaperUi.Ink);
            }
        }

        private void AddTab(int index)
        {
            GoodKind tab = Kinds[index];
            const float width = 145f;
            var place = new Vector2((index - (Kinds.Length - 1) * 0.5f) * width, -474f);
            var button = (RectTransform)ui.Button(content, tab == kind ? ui.Art.yellow : ui.Art.paper, "", null, TopCenter, place, new Vector2(width - 6f, 106f), () => Open(tab)).transform;
            ui.Label(button, TownText.Title(tab), 34, Center, new Vector2(0f, 2f), new Vector2(width - 40f, 60f), PaperUi.Ink);
        }

        private void AddGood(TownGood good, int slot)
        {
            GameArt art = ui.Art;
            var place = new Vector2((slot % Columns - (Columns - 1) * 0.5f) * CellWidth, GridTop + 60f - slot / Columns * CellHeight);
            bool isOwned = campaign.Town.Owns(good);
            PaperButton button = ui.Button(content, good == shown ? art.yellow : art.paper, "", null, TopCenter, place, new Vector2(CellWidth - 10f, CellHeight - 10f), () =>
            {
                shown = good;
                Refresh();
            });
            var card = (RectTransform)button.transform;
            if (good != shown && TownGoods.TierOf(good) == GoodTier.Rare) card.GetComponent<Image>().color = RareColor;
            GoodPicture.Add(ui, card, good, new Vector2(0f, 6f), new Vector2(182f, 146f));
            if (isOwned) ui.Picture(card, art.iconCheck, Center, new Vector2(86f, 66f), Vector2.one * 58f);
            else if (campaign.CanPay(TownGoods.RecipeOf(good))) ui.Picture(card, art.arrowUp, Center, new Vector2(86f, 66f), Vector2.one * 58f);
        }

        private void AddPages(int count)
        {
            int pages = (count + PerPage - 1) / PerPage;
            if (pages < 2) return;
            float y = GridTop + 60f - CellHeight * 3f + 38f;
            ui.Label(content, "Page " + (page + 1) + " / " + pages, 40, TopCenter, new Vector2(220f, y), new Vector2(220f, 60f), PaperUi.Ink);
            ui.Button(content, ui.Art.roundPaper, "", ui.Art.iconPlay, TopCenter, new Vector2(400f, y), Vector2.one * 112f, () =>
            {
                page = (page + 1) % pages;
                Refresh();
            });
        }

        private void AddDetail()
        {
            GameArt art = ui.Art;
            RectTransform sheet = ui.Picture(content, art.paper, TopCenter, new Vector2(0f, DetailY), new Vector2(1016f, 256f)).rectTransform;
            GoodPicture.Add(ui, sheet, shown, new Vector2(-386f, 4f), new Vector2(190f, 160f));
            Text title = ui.Label(sheet, TownText.Name(shown), 52, Center, new Vector2(-40f, 62f), new Vector2(460f, 80f), PaperUi.Ink);
            title.alignment = TextAnchor.MiddleLeft;
            var place = new Vector2(352f, 0f);
            var size = new Vector2(250f, 140f);
            if (campaign.Town.Owns(shown))
            {
                Text note = ui.Label(sheet, TownGoods.KindOf(shown) == GoodKind.Town ? "It stands in your town" : "Yours. Use it in the town\nwith Decorate", 36, Center, new Vector2(-40f, -34f), new Vector2(460f, 100f), PaperUi.Ink);
                note.alignment = TextAnchor.MiddleLeft;
                ui.Picture(sheet, art.iconCheck, Center, place, Vector2.one * 120f);
                return;
            }
            Price price = TownGoods.RecipeOf(shown);
            bool isRare = price.Gems > 0;
            PriceTag.Add(ui, sheet, campaign, price, new Vector2(-22f, -40f), isRare ? 176f : 210f, true, isRare ? 34 : 38);
            if (campaign.CanPay(price)) ui.Button(sheet, art.green, "Make", null, Center, place, size, Make);
            else ui.Label(sheet, "Not enough\nyet", 38, Center, place, size, PaperUi.Ink);
        }

        private void Make()
        {
            if (!campaign.Make(shown)) return;
            campaign.Missions.Count(MissionId.CraftThing);
            CampaignStore.Save(campaign);
            sounds.Play(SoundId.Star);
            PaperRain.Burst(ui);
            Refresh();
        }

        // Everything shrinks a little on short screens, and moves down a little on tall ones.
        private void Update()
        {
            float height = root.rect.height - NavigationBar.HomeAbove + 40f;
            content.localScale = Vector3.one * Mathf.Min(1f, Mathf.Min(height / DesignHeight, root.rect.width / 1030f));
            content.anchoredPosition = Vector2.down * (Mathf.Max(0f, height - DesignHeight) * ExtraShare);
        }
    }
}

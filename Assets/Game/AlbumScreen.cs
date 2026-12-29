using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The album of sleeping tools: one page for every world, and a card with a safety tip for every tool.
    public sealed class AlbumScreen : MonoBehaviour
    {
        private const float DesignHeight = 1740f;
        private const float ExtraShare = 0.3f;
        private const float TabRoom = 1018f;
        private const float TabGap = 6f;
        private const float BoxTop = -306f;
        private const float BoxHeight = 1220f;
        private const float BoxWidth = 1010f;
        private const float BoxEdge = 24f;
        private const float RowHeight = 404f;
        private const float Gap = 14f;
        private const float StarSize = 54f;
        private const int MostInRow = 3;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Wood = new Color(0.72f, 0.5f, 0.31f);
        private static readonly Color Unknown = new Color(0.16f, 0.11f, 0.25f, 0.22f);
        private static readonly Color BossColor = new Color(1f, 0.82f, 0.4f);
        private static readonly Color Quiet = new Color(0.36f, 0.27f, 0.5f);
        private static readonly Color News = new Color(0.94f, 0.22f, 0.3f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private ToolAlbum album;
        private Dictionary<ToolId, ItemDefinition> tools;
        private RectTransform root;
        private RectTransform content;
        private Text gems;
        private Text found;
        private int page;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds)
        {
            RectTransform group = PageKit.Create(ui, "Album", ui.Art.pageLines);
            var screen = group.gameObject.AddComponent<AlbumScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.album = campaign.Album;
            screen.tools = worlds.Tools();
            screen.root = group;
            screen.page = screen.FirstPage(worlds.Find(campaign.Current).WorldIndex);
            screen.Build();
        }

        // A page with a gift, or the one of the world the player is in.
        private int FirstPage(int world)
        {
            for (int i = 0; i < ToolAlbum.PageCount; i++)
            {
                if (album.HasGiftOn(i)) return i;
            }
            return Mathf.Min(world, ToolAlbum.PageCount - 1);
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddBack(ui, root);
            PageKit.AddTitle(ui, root, art.washiBlue, "Album", 246f);
            gems = PageKit.AddCounter(ui, root, art.gem, 0, 366f, 176f);
            found = PageKit.AddCounter(ui, root, art.iconCheck, 0, 148f, 252f);
            Refresh();
        }

        private void Refresh()
        {
            gems.text = campaign.Wallet.Gems.ToString();
            found.text = album.FoundCount + " / " + ToolAlbum.ToolCount;
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(root, false);
            content.pivot = TopCenter;
            for (int i = 0; i < ToolAlbum.PageCount; i++) AddTab(i);
            AddBox();
            AddPageGift(BoxTop - BoxHeight - 106f);
        }

        private void AddTab(int index)
        {
            float step = TabRoom / ToolAlbum.PageCount;
            float width = step - TabGap;
            float x = (index - (ToolAlbum.PageCount - 1) * 0.5f) * step;
            Sprite paper = index == page ? ui.Art.yellow : ui.Art.paper;
            var tab = (RectTransform)ui.Button(content, paper, ToolText.PageName(index), null, TopCenter, new Vector2(x, -226f), new Vector2(width, 116f), () => Show(index)).transform;
            if (album.HasGiftOn(index)) AddDot(tab, new Vector2(width * 0.5f - 18f, 46f));
        }

        private void Show(int index)
        {
            page = index;
            Refresh();
        }

        private void AddDot(RectTransform parent, Vector2 place)
        {
            ui.Picture(parent, ui.Art.dot, Center, place, Vector2.one * 44f).color = News;
        }

        // An open box with the tools in rows. The boss gets the room below them.
        private void AddBox()
        {
            Image wood = ui.Picture(content, ui.Art.paper, TopCenter, new Vector2(0f, BoxTop - BoxHeight * 0.5f), new Vector2(BoxWidth, BoxHeight));
            wood.color = Wood;
            IReadOnlyList<ToolId> list = ToolAlbum.PageOf(page);
            int small = list.Count - 1;
            int rows = small > MostInRow ? 2 : 1;
            int perRow = Mathf.CeilToInt(small / (float)rows);
            float inside = BoxWidth - BoxEdge * 2f;
            float top = BoxHeight * 0.5f - BoxEdge;
            for (int i = 0; i < small; i++)
            {
                int row = i / perRow;
                int inRow = Mathf.Min(perRow, small - row * perRow);
                float width = (inside - Gap * (inRow - 1)) / inRow;
                float x = (i % perRow - (inRow - 1) * 0.5f) * (width + Gap);
                AddTool(wood.rectTransform, list[i], new Vector2(x, top - RowHeight * 0.5f - row * (RowHeight + Gap)), new Vector2(width, RowHeight));
            }
            float used = rows * (RowHeight + Gap);
            float left = BoxHeight - BoxEdge * 2f - used;
            AddBoss(wood.rectTransform, list[small], new Vector2(0f, top - used - left * 0.5f), new Vector2(inside, left));
        }

        private void AddTool(RectTransform parent, ToolId tool, Vector2 place, Vector2 size)
        {
            RectTransform card = AddCard(parent, ui.Art.paper, tool, place, size);
            AddPicture(card, tool, new Vector2(0f, 52f), new Vector2(size.x - 90f, 210f));
            ui.Label(card, NameOf(tool), 44, Center, new Vector2(0f, -88f), new Vector2(size.x - 50f, 60f), PaperUi.Ink);
            AddStars(card, tool, new Vector2(0f, -144f), StarSize);
        }

        private void AddBoss(RectTransform parent, ToolId tool, Vector2 place, Vector2 size)
        {
            RectTransform card = AddCard(parent, ui.Art.purple, tool, place, size);
            AddPicture(card, tool, new Vector2(-size.x * 0.25f, 0f), new Vector2(size.x * 0.4f, size.y - 90f));
            float x = size.x * 0.2f;
            ui.Label(card, "Boss", 42, Center, new Vector2(x, 92f), new Vector2(300f, 60f), BossColor);
            ui.Label(card, NameOf(tool), 60, Center, new Vector2(x, 14f), new Vector2(size.x * 0.52f, 80f), Color.white);
            AddStars(card, tool, new Vector2(x, -76f), StarSize * 1.4f);
        }

        private RectTransform AddCard(RectTransform parent, Sprite paper, ToolId tool, Vector2 place, Vector2 size)
        {
            var card = (RectTransform)ui.Button(parent, paper, "", null, Center, place, size, () => Open(tool)).transform;
            if (album.HasStarGift(tool)) AddDot(card, size * 0.5f - Vector2.one * 34f);
            return card;
        }

        private string NameOf(ToolId tool)
        {
            return album.IsFound(tool) ? ToolText.Name(tool) : "?";
        }

        // A tool nobody has met yet is only a shadow.
        private void AddPicture(RectTransform parent, ToolId tool, Vector2 place, Vector2 size)
        {
            Image picture = ui.Picture(parent, tools[tool].asleepPicture, Center, place, size);
            if (!album.IsFound(tool)) picture.color = Unknown;
        }

        private void AddStars(RectTransform parent, ToolId tool, Vector2 place, float size)
        {
            int stars = album.StarsOf(tool);
            for (int i = 0; i < ToolAlbum.StarsPerTool; i++)
            {
                ui.Picture(parent, i < stars ? ui.Art.star : ui.Art.starEmpty, Center, place + Vector2.right * ((i - 1) * size * 1.1f), Vector2.one * size);
            }
        }

        private void AddPageGift(float y)
        {
            GameArt art = ui.Art;
            bool isReady = album.HasPageGift(page);
            TownGood good = ToolAlbum.GoodOf(page);
            RectTransform row = ui.Picture(content, isReady ? art.green : art.paper, TopCenter, new Vector2(0f, y), new Vector2(BoxWidth, 196f)).rectTransform;
            ui.Picture(row, art.town.Of(good), Center, new Vector2(-404f, 4f), Vector2.one * 146f);
            Text title = ui.Label(row, "A full page brings this\nfor your town, and gems", 42, Center, new Vector2(-86f, 0f), new Vector2(460f, 130f), PaperUi.Ink);
            title.alignment = TextAnchor.MiddleLeft;
            ui.Picture(row, art.gem, Center, new Vector2(196f, 0f), Vector2.one * 80f);
            ui.Label(row, "+" + ToolAlbum.PageGems, 48, Center, new Vector2(264f, 0f), new Vector2(90f, 70f), PaperUi.Ink);
            var place = new Vector2(396f, 0f);
            if (album.IsPageTaken(page)) ui.Picture(row, art.iconCheck, Center, place, Vector2.one * 104f);
            else if (isReady) ui.Button(row, art.yellow, "Take", null, Center, place, new Vector2(180f, 112f), TakePage);
            else ui.Label(row, album.FoundOn(page) + " / " + ToolAlbum.PageOf(page).Count, 52, Center, place, new Vector2(160f, 80f), Quiet);
        }

        private void TakePage()
        {
            campaign.TakePage(page);
            Keep();
        }

        private void Keep()
        {
            sounds.Play(SoundId.Star);
            CampaignStore.Save(campaign);
            Refresh();
        }

        // The card of one tool: asleep next to its bed, a safety tip, and the prizes for its stars.
        private void Open(ToolId tool)
        {
            GameArt art = ui.Art;
            bool isFound = album.IsFound(tool);
            Dialog dialog = ui.OpenDialog(NameOf(tool), new Vector2(960f, 1540f));
            RectTransform sheet = dialog.Sheet;
            RectTransform scene = ui.Picture(sheet, art.blue, TopCenter, new Vector2(0f, -430f), new Vector2(820f, 470f)).rectTransform;
            AddPicture(scene, tool, new Vector2(-170f, 0f), new Vector2(360f, 380f));
            ui.Picture(scene, art.town.Of(ToolAlbum.GoodOf(page)), Center, new Vector2(220f, -70f), new Vector2(270f, 250f));
            if (isFound)
            {
                ui.Picture(scene, art.fxZ, Center, new Vector2(20f, 90f), Vector2.one * 80f);
                ui.Picture(scene, art.fxZ, Center, new Vector2(94f, 156f), Vector2.one * 110f);
            }
            string text = isFound ? ToolText.Tip(tool) : "Nobody has seen this one asleep yet. Put it to sleep once to read about it.";
            ui.Label(sheet, text, 48, TopCenter, new Vector2(0f, -776f), new Vector2(800f, 190f), PaperUi.Ink);
            ui.Label(sheet, "Asleep so far: " + album.Count(tool), 46, TopCenter, new Vector2(0f, -912f), new Vector2(800f, 60f), Quiet);
            for (int i = 0; i < ToolAlbum.StarsPerTool; i++) AddPrize(sheet, tool, i, new Vector2((i - 1) * 276f, -1100f));

            bool hasGift = album.HasStarGift(tool);
            ui.Button(sheet, hasGift ? art.green : art.yellow, hasGift ? "Take" : "OK", null, TopCenter, new Vector2(0f, -1372f), new Vector2(460f, 146f), () =>
            {
                dialog.Close();
                if (hasGift) TakeStars(tool);
            });
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-60f, -60f), Vector2.one * 130f, dialog.Close);
        }

        private void AddPrize(RectTransform sheet, ToolId tool, int star, Vector2 place)
        {
            GameArt art = ui.Art;
            bool hasStar = star < album.StarsOf(tool);
            bool isTaken = star < album.StarsTaken(tool);
            RectTransform box = ui.Picture(sheet, hasStar && !isTaken ? art.green : art.paper, TopCenter, place, new Vector2(262f, 290f)).rectTransform;
            ui.Picture(box, hasStar ? art.star : art.starEmpty, Center, new Vector2(0f, 82f), Vector2.one * 78f);
            ui.Label(box, ToolAlbum.GoalOf(tool, star) + "x", 44, Center, new Vector2(0f, 8f), new Vector2(220f, 60f), PaperUi.Ink);
            if (isTaken)
            {
                ui.Picture(box, art.iconCheck, Center, new Vector2(0f, -74f), Vector2.one * 80f);
                return;
            }
            Prize prize = ToolAlbum.PrizeOf(tool, star);
            Sprite picture = prize.Scraps > 0 ? art.scrap : prize.Gems > 0 ? art.gem : art.materials[(int)prize.Material];
            ui.Picture(box, picture, Center, new Vector2(-46f, -74f), Vector2.one * 78f);
            ui.Label(box, "+" + Mathf.Max(prize.Scraps, prize.Gems, prize.MaterialCount), 46, Center, new Vector2(42f, -74f), new Vector2(110f, 64f), PaperUi.Ink);
        }

        // All stars that are ready, in one go.
        private void TakeStars(ToolId tool)
        {
            while (album.HasStarGift(tool)) campaign.Take(album.TakeStar(tool));
            Keep();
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

using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The Craft Table: paper scraps become decorations and costumes, with the real city above the panel.
    // The third tab is the trophy shelf with every boss that fell asleep.
    public sealed class CraftScreen : MonoBehaviour
    {
        private enum Tab { City, Magnet, Trophies }

        private const float PanelShare = 0.49f;
        private const float DesignHeight = 910f;
        private const float TabY = -100f;
        private const float GridTop = -345f;
        private const float RowHeight = 372f;
        private const float ColumnWidth = 252f;
        private const float ShelfWidth = 1010f;
        private const float ShelfY = -346f;
        private const float MessageTime = 1.6f;
        private const float MagnetSpeed = 1.6f;
        private const float MagnetBob = 0.15f * PlayArea.Scale;
        private const int UsualColumns = 4;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 MagnetHome = new Vector2(0f, -1.7f) * PlayArea.Scale;
        private static readonly Vector2 CardSize = new Vector2(240f, 356f);
        private static readonly Color Shadow = new Color(0.16f, 0.11f, 0.25f, 0.4f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private WorldList worlds;
        private CraftList crafts;
        private Decorations decorations;
        private RectTransform root;
        private RectTransform panel;
        private RectTransform content;
        private RectTransform grid;
        private int columns;
        private int shownTrophy = -1;
        private Text scraps;
        private Text message;
        private SpriteRenderer magnet;
        private Tab tab;
        private float messageLeft;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds, CraftList crafts, Decorations decorations, CameraRig cameraRig, Shapes shapes)
        {
            RectTransform group = ui.Group("Craft Table");
            var screen = group.gameObject.AddComponent<CraftScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.worlds = worlds;
            screen.crafts = crafts;
            screen.decorations = decorations;
            screen.root = group;
            screen.magnet = shapes.Picture(null, "Magnet", crafts.Magnet.normal, MagnetHome, 20);
            screen.magnet.transform.localScale = Vector3.one * PlayArea.Scale;
            cameraRig.ShowAbovePanel(PanelShare);
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddHoles(ui, root);
            PageKit.AddTitle(ui, root, art.washiBlue, "Craft", 300f);
            scraps = PageKit.AddCounter(ui, root, art.scrap, campaign.Scraps, 158f, 270f);
            CraftSwitch.Add(ui, root, true, -224f);

            panel = ui.Group("Panel");
            panel.SetParent(root, false);
            panel.anchorMax = new Vector2(1f, PanelShare);
            panel.offsetMin = new Vector2(0f, NavigationBar.Height);
            Image table = ui.Picture(panel, art.pageKraft, TopCenter, new Vector2(0f, -2000f), Vector2.one * 4000f);
            table.type = Image.Type.Tiled;
            table.preserveAspect = false;
            PageKit.AddHoles(ui, panel);
            message = ui.Label(panel, "", 46, TopCenter, new Vector2(0f, 50f), new Vector2(1000f, 70f), PaperUi.Ink);
            Open(Tab.City);
        }

        private void Open(Tab next)
        {
            tab = next;
            Refresh();
        }

        // Builds the panel again after every change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            scraps.text = campaign.Scraps.ToString();
            magnet.sprite = crafts.Magnet.normal;
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(panel, false);
            content.pivot = new Vector2(0.5f, 1f);

            AddTab(Tab.City, "City", -330f);
            AddTab(Tab.Magnet, "Magnet", 0f);
            AddTab(Tab.Trophies, "Trophies", 330f);
            if (tab == Tab.City)
            {
                List<CraftItem> decorationItems = crafts.Of(CraftKind.Decoration);
                StartGrid(decorationItems.Count);
                AddItems(decorationItems, 0);
            }
            else if (tab == Tab.Magnet) AddCostumes();
            else AddTrophies();
        }

        private void AddTab(Tab target, string label, float x)
        {
            ui.Button(content, tab == target ? ui.Art.yellow : ui.Art.paper, label, null, TopCenter, new Vector2(x, TabY), new Vector2(310f, 124f), () => Open(target));
        }

        // With more things than fit into two rows, everything gets a little smaller and one more column.
        private void StartGrid(int count)
        {
            columns = count > UsualColumns * 2 ? UsualColumns + 1 : UsualColumns;
            grid = ui.Group("Grid");
            grid.SetParent(content, false);
            grid.pivot = new Vector2(0.5f, 1f);
            float scale = (float)UsualColumns / columns;
            grid.localScale = Vector3.one * scale;
            grid.anchoredPosition = Vector2.up * ((GridTop + CardSize.y * 0.5f) * (1f - scale));
        }

        private void AddItems(List<CraftItem> items, int firstSlot)
        {
            for (int i = 0; i < items.Count; i++)
            {
                CraftItem item = items[i];
                bool isOwned = crafts.Owns(item);
                bool isPrize = CraftList.IsPrize(item);
                string state = isOwned ? crafts.IsInUse(item) ? "On" : "Off" : isPrize ? EndlessText.Thousands(item.endlessScore) : item.price.ToString();
                AddCard(firstSlot + i, item.picture, item.title, state, isOwned, crafts.IsInUse(item), isPrize, () => Tap(item));
            }
        }

        private void AddCostumes()
        {
            List<CraftItem> costumes = crafts.Of(CraftKind.Costume);
            StartGrid(costumes.Count + 1);
            bool isPlain = crafts.WornCostume() == null;
            AddCard(0, ui.Art.magnet.normal, "Classic", isPlain ? "On" : "Off", true, isPlain, false, () => Wear(null));
            AddItems(costumes, 1);
        }

        // A locked prize shows the score it needs, everything else shows its price.
        private void AddCard(int slot, Sprite picture, string title, string state, bool isOwned, bool isInUse, bool isPrize, Action onTap)
        {
            GameArt art = ui.Art;
            var place = new Vector2((slot % columns - (columns - 1) * 0.5f) * ColumnWidth, GridTop - slot / columns * RowHeight);
            var card = (RectTransform)ui.Button(grid, isInUse ? art.yellow : art.paper, "", null, TopCenter, place, CardSize, onTap).transform;
            ui.Picture(card, picture, Center, new Vector2(0f, 66f), new Vector2(170f, 170f));
            ui.Label(card, title, 36, Center, new Vector2(0f, -54f), new Vector2(CardSize.x - 34f, 50f), PaperUi.Ink);
            if (isOwned)
            {
                ui.Label(card, state, 42, Center, new Vector2(0f, -116f), new Vector2(200f, 60f), PaperUi.Ink);
                return;
            }
            RectTransform price = ui.Picture(card, isPrize ? art.purple : art.green, Center, new Vector2(0f, -114f), new Vector2(isPrize ? 220f : 180f, 84f)).rectTransform;
            ui.Picture(price, isPrize ? art.star : art.scrap, Center, new Vector2(isPrize ? -70f : -42f, 2f), Vector2.one * 54f);
            ui.Label(price, state, 42, Center, new Vector2(26f, 2f), new Vector2(130f, 60f), isPrize ? Color.white : PaperUi.Ink);
        }

        // One shelf with the sleeping bosses and the prize trophies. A tap shows what a trophy says.
        private void AddTrophies()
        {
            List<Trophy> trophies = FindTrophies();
            if (shownTrophy < 0) shownTrophy = Mathf.Max(0, trophies.FindLastIndex(trophy => trophy.IsWon));
            float step = Mathf.Min(ColumnWidth, ShelfWidth / trophies.Count);
            for (int i = 0; i < trophies.Count; i++)
            {
                int index = i;
                var place = new Vector2((i - (trophies.Count - 1) * 0.5f) * step, ShelfY);
                var card = (RectTransform)ui.Button(content, i == shownTrophy ? ui.Art.yellow : ui.Art.paper, "", null, TopCenter, place, new Vector2(step - 10f, 340f), () => ShowTrophy(index)).transform;
                Image picture = ui.Picture(card, trophies[i].Picture, Center, new Vector2(0f, 4f), new Vector2(step - 46f, 276f));
                if (!trophies[i].IsWon) picture.color = Shadow;
            }

            Trophy shown = trophies[shownTrophy];
            RectTransform sheet = ui.Picture(content, ui.Art.paper, TopCenter, new Vector2(0f, -680f), new Vector2(1010f, 300f)).rectTransform;
            ui.Label(sheet, shown.IsWon ? shown.Title : "Not yet", 58, Center, new Vector2(0f, 84f), new Vector2(900f, 80f), PaperUi.Ink);
            ui.Label(sheet, shown.Text, 46, Center, new Vector2(0f, -36f), new Vector2(880f, 150f), PaperUi.Ink);
        }

        private List<Trophy> FindTrophies()
        {
            var found = new List<Trophy>();
            for (int i = 0; i < worlds.Count; i++)
            {
                WorldDefinition world = worlds[i];
                if (world.trophy == null || world.levels.Length == 0) continue;
                bool isWon = campaign.IsCleared(worlds.FirstLevelOf(i) + world.levels.Length - 1);
                found.Add(new Trophy(world.trophy, world.trophyTitle, isWon ? world.trophyMessage : Words.Fill("Put the boss of {0} to sleep.", world.title), isWon));
            }
            foreach (CraftItem item in crafts.Of(CraftKind.Trophy))
            {
                bool isWon = crafts.Owns(item);
                string goal = EndlessText.Thousands(item.endlessScore) + " points in Endless Panic";
                found.Add(new Trophy(item.picture, item.title, isWon ? "Won with " + goal + "!" : "Score " + goal + ".", isWon));
            }
            return found;
        }

        private void ShowTrophy(int index)
        {
            shownTrophy = index;
            Refresh();
        }

        // The first tap pays for an item and puts it in place. After that, a tap takes it away or brings it back.
        private void Tap(CraftItem item)
        {
            if (!crafts.Owns(item) && CraftList.IsPrize(item))
            {
                Say("Score " + EndlessText.Thousands(item.endlessScore) + " in Endless Panic to win it");
                return;
            }
            if (!crafts.Owns(item))
            {
                if (!crafts.Make(item))
                {
                    Say("You need " + (item.price - campaign.Scraps) + " more paper scraps");
                    return;
                }
                campaign.Missions.Count(MissionId.CraftThing);
            }
            if (item.kind == CraftKind.Costume)
            {
                Wear(item);
                return;
            }
            crafts.SetPlaced(item, !crafts.IsInUse(item));
            decorations.Refresh();
            Keep();
        }

        private void Wear(CraftItem costume)
        {
            crafts.Wear(costume);
            Keep();
        }

        private void Keep()
        {
            sounds.Play(SoundId.Sticker);
            CampaignStore.Save(campaign);
            Refresh();
        }

        private void Say(string text)
        {
            message.text = Words.Of(text);
            messageLeft = MessageTime;
        }

        // The magnet belongs to the world and not to the page.
        private void OnDestroy()
        {
            if (magnet != null) Destroy(magnet.gameObject);
        }

        private void Update()
        {
            content.localScale = Vector3.one * Mathf.Min(1f, panel.rect.height / DesignHeight);
            magnet.transform.position = MagnetHome + Vector2.up * (Mathf.Sin(Time.time * MagnetSpeed) * MagnetBob);
            messageLeft -= Time.deltaTime;
            if (messageLeft <= 0f) message.text = "";
        }

        private readonly struct Trophy
        {
            public readonly Sprite Picture;
            public readonly string Title;
            public readonly string Text;
            public readonly bool IsWon;

            public Trophy(Sprite picture, string title, string text, bool isWon)
            {
                Picture = picture;
                Title = title;
                Text = text;
                IsWon = isWon;
            }
        }
    }
}

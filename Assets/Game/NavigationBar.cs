using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The strip of paper at the bottom of every page: Upgrade and Town on the left, a big Home button in the middle, Craft and Shop on the right.
    // It stays in place while the pages turn below it.
    public sealed class NavigationBar : MonoBehaviour
    {
        public const float Height = 196f;

        private const int OrderOverPages = 20;
        private const float TornEdge = 20f;
        private const float StripHeight = 260f;
        private const float WidestScreen = 4320f;
        private const float InnerTab = 222f;
        private const float OuterTab = 410f;
        private const float TabWidth = 188f;
        // How far the Home button stands above the bar. Nothing to tap may lie there.
        public const float HomeAbove = 78f;

        private const float RaiseSpeed = 12f;
        private const float NewsCheckTime = 0.5f;

        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color Paper = new Color(1f, 0.98f, 0.933f);
        private static readonly Color Quiet = new Color(0.48f, 0.43f, 0.59f);
        private static readonly Color News = new Color(0.94f, 0.22f, 0.3f);

        private PaperUi ui;
        private Canvas layer;
        private Image magnet;
        private Tab cards;
        private Tab home;
        private Tab craft;
        private Tab town;
        private Tab shop;
        private Func<bool> hasCardNews;
        private Func<bool> hasCraftNews;
        private Func<bool> hasHomeNews;
        private Func<bool> hasTownNews;
        private Func<bool> hasShopNews;
        private float nextNewsCheck;

        // The news functions tell whether there is something to do behind a tab right now. Then it gets a red dot.
        public static NavigationBar Create(PaperUi ui, Func<bool> hasCardNews, Func<bool> hasCraftNews, Func<bool> hasHomeNews, Func<bool> hasTownNews, Func<bool> hasShopNews)
        {
            RectTransform root = ui.Group("Navigation bar");
            root.anchorMax = new Vector2(1f, 0f);
            root.sizeDelta = new Vector2(0f, Height);
            root.pivot = BottomCenter;
            root.anchoredPosition = Vector2.zero;
            var bar = root.gameObject.AddComponent<NavigationBar>();
            bar.ui = ui;
            bar.hasCardNews = hasCardNews;
            bar.hasCraftNews = hasCraftNews;
            bar.hasHomeNews = hasHomeNews;
            bar.hasTownNews = hasTownNews;
            bar.hasShopNews = hasShopNews;
            bar.layer = root.gameObject.AddComponent<Canvas>();
            bar.Build(root);
            return bar;
        }

        private void Build(RectTransform root)
        {
            GameArt art = ui.Art;
            Image below = ui.Picture(root, art.barFill, BottomCenter, new Vector2(0f, -400f), new Vector2(WidestScreen, 900f));
            below.color = Paper;
            below.preserveAspect = false;
            Image strip = ui.Picture(root, art.navBar, BottomCenter, new Vector2(0f, Height + TornEdge - StripHeight * 0.5f), new Vector2(WidestScreen, StripHeight));
            strip.preserveAspect = false;
            strip.type = Image.Type.Tiled;

            cards = AddTab(root, art.menuCards, "Upgrade", -OuterTab, GameSession.OpenCards);
            town = AddTab(root, art.town.tabTown, "Town", -InnerTab, GameSession.OpenTown);
            craft = AddTab(root, art.menuCraft, "Craft", InnerTab, GameSession.OpenCraftTable);
            shop = AddTab(root, art.town.tabShop, "Shop", OuterTab, GameSession.OpenShop);
            var button = (RectTransform)ui.Button(root, art.navHome, "", null, BottomCenter, new Vector2(0f, 138f), new Vector2(256f, 260f), GameSession.OpenMenu).transform;
            magnet = ui.Picture(button, art.magnet.happy, Center, Vector2.zero, new Vector2(140f, 146f));
            home = new Tab(magnet.rectTransform, ui.Label(button, "Home", 38, Center, new Vector2(0f, -72f), new Vector2(180f, 50f), PaperUi.Ink), AddDot(magnet.rectTransform, new Vector2(66f, 58f)));
        }

        private Tab AddTab(RectTransform root, Sprite icon, string label, float x, Action onClick)
        {
            PaperButton button = ui.Button(root, ui.Art.barFill, "", null, BottomCenter, new Vector2(x, 100f), new Vector2(TabWidth, 190f), onClick);
            button.GetComponent<Image>().color = Color.clear;
            var area = (RectTransform)button.transform;
            RectTransform picture = ui.Picture(area, icon, Center, Vector2.zero, Vector2.one * 112f).rectTransform;
            return new Tab(picture, ui.Label(area, label, 38, Center, new Vector2(0f, -68f), new Vector2(TabWidth, 50f), Quiet), AddDot(picture, new Vector2(50f, 44f)));
        }

        private GameObject AddDot(RectTransform picture, Vector2 place)
        {
            Image dot = ui.Picture(picture, ui.Art.dot, Center, place, Vector2.one * 40f);
            dot.color = News;
            return dot.gameObject;
        }

        // The Home button wears the costume of the magnet, which can change on the Craft page.
        public void Show(GameScreen page, Sprite costume)
        {
            magnet.sprite = costume;
            GameScreen tab = ScrapbookRules.TabOf(page);
            cards.IsOn = tab == GameScreen.Cards;
            craft.IsOn = tab == GameScreen.Craft;
            town.IsOn = tab == GameScreen.Town;
            shop.IsOn = tab == GameScreen.Shop;
            home.IsOn = tab == GameScreen.Menu;
            nextNewsCheck = 0f;
            transform.SetAsLastSibling();
        }

        // While a page turns, the bar has to lie above the turning paper.
        public void LieOnTop(bool isOnTop)
        {
            layer.overrideSorting = isOnTop;
            if (isOnTop) layer.sortingOrder = OrderOverPages;
        }

        private void Update()
        {
            float step = 1f - Mathf.Exp(-RaiseSpeed * Time.unscaledDeltaTime);
            cards.Move(step, 24f, 1.16f);
            craft.Move(step, 24f, 1.16f);
            town.Move(step, 24f, 1.16f);
            shop.Move(step, 24f, 1.16f);
            home.Move(step, 12f, 1.06f);
            if (Time.unscaledTime < nextNewsCheck) return;
            nextNewsCheck = Time.unscaledTime + NewsCheckTime;
            cards.Dot.SetActive(hasCardNews());
            craft.Dot.SetActive(hasCraftNews());
            home.Dot.SetActive(hasHomeNews());
            town.Dot.SetActive(hasTownNews());
            shop.Dot.SetActive(hasShopNews());
        }

        private sealed class Tab
        {
            public readonly GameObject Dot;
            private readonly RectTransform picture;
            private readonly Text label;
            private readonly Color quiet;
            private float raised;

            public Tab(RectTransform picture, Text label, GameObject dot)
            {
                this.picture = picture;
                this.label = label;
                quiet = label.color;
                Dot = dot;
            }

            public bool IsOn { get; set; }

            // The open tab stands a little higher and is a little bigger.
            public void Move(float step, float height, float size)
            {
                raised = Mathf.Lerp(raised, IsOn ? 1f : 0f, step);
                picture.anchoredPosition = new Vector2(0f, 12f + height * raised);
                picture.localScale = Vector3.one * Mathf.Lerp(1f, size, raised);
                label.color = Color.Lerp(quiet, PaperUi.Ink, raised);
            }
        }
    }
}

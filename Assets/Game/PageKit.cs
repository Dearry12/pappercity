using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The parts every page of the scrapbook shares: patterned paper, ring holes, a washi tape title, counters and Back.
    public static class PageKit
    {
        public const float HeaderY = -95f;
        public const float BackWidth = 236f;

        private const float HoleSize = 40f;
        private const float HoleX = 20f;
        private const float FirstHole = 210f;
        private const float HoleGap = 290f;
        private const float LongestScreen = 2600f;
        private const float CounterHeight = 112f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 LeftCenter = new Vector2(0f, 0.5f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        // A page that ends above the navigation bar.
        public static RectTransform Create(PaperUi ui, string name, Sprite paper)
        {
            RectTransform page = ui.Group(name);
            page.offsetMin = new Vector2(0f, NavigationBar.Height);
            ui.Pattern(page, paper);
            AddHoles(ui, page);
            return page;
        }

        // A page in one color, for a landscape that brings its own ground. The holes come later, on top of it.
        public static RectTransform CreatePlain(PaperUi ui, string name, Color color)
        {
            RectTransform page = ui.Group(name);
            page.offsetMin = new Vector2(0f, NavigationBar.Height);
            Image ground = ui.Picture(page, ui.Art.barFill, Center, Vector2.zero, Vector2.one * LongestScreen * 2f);
            ground.type = Image.Type.Simple;
            ground.preserveAspect = false;
            ground.color = color;
            return page;
        }

        public static void AddHoles(PaperUi ui, RectTransform page)
        {
            for (float y = FirstHole; y < LongestScreen; y += HoleGap)
            {
                ui.Picture(page, ui.Art.pageHole, TopLeft, new Vector2(HoleX, -y), Vector2.one * HoleSize);
            }
        }

        // The title moves aside when the page has a way back.
        public static void AddTitle(PaperUi ui, RectTransform page, Sprite washi, string text, float width)
        {
            float left = GameSession.BackTarget.HasValue ? BackWidth + 30f : 52f;
            RectTransform tape = ui.Picture(page, washi, TopLeft, new Vector2(left + width * 0.5f, HeaderY), new Vector2(width, 112f)).rectTransform;
            tape.localRotation = Quaternion.Euler(0f, 0f, 1.5f);
            ui.Label(tape, text, 56, Center, new Vector2(0f, 4f), new Vector2(width - 50f, 90f), Color.white);
        }

        // Names the place it leads to, so it is never a surprise.
        public static void AddBack(PaperUi ui, RectTransform page)
        {
            if (!GameSession.BackTarget.HasValue) return;
            string place = GameSession.BackTarget.Value == Core.GameScreen.Map ? "Map" : "Home";
            ui.Button(page, ui.Art.paper, place, ui.Art.iconBack, TopLeft, new Vector2(BackWidth * 0.5f + 14f, HeaderY), new Vector2(BackWidth, 116f), GameSession.GoBack);
        }

        // fromRight: the distance between the right edge of the page and the middle of the counter.
        public static Text AddCounter(PaperUi ui, RectTransform page, Sprite icon, int amount, float fromRight, float width)
        {
            RectTransform sheet = ui.Picture(page, ui.Art.paper, Vector2.one, new Vector2(-fromRight, HeaderY), new Vector2(width, CounterHeight)).rectTransform;
            ui.Picture(sheet, icon, LeftCenter, new Vector2(66f, 2f), Vector2.one * 72f);
            return ui.Label(sheet, amount.ToString(), 50, Center, new Vector2(34f, 2f), new Vector2(width - 100f, 90f), PaperUi.Ink);
        }
    }
}

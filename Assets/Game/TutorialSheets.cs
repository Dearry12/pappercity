using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The paper sheets of the tutorial: the welcome, the lessons with a moving picture, the pointers and the end.
    public static class TutorialSheets
    {
        private const float SheetWidth = 960f;
        private const float Far = 6000f;
        private const float PointerRoom = 18f;
        private const float FrameWidth = 10f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Vector2 ButtonSize = new Vector2(600f, 160f);
        private static readonly Color Dim = new Color(0.1f, 0.07f, 0.2f, 0.72f);
        private static readonly Color Frame = new Color(1f, 0.82f, 0.4f);
        private static readonly Color DotOn = new Color(0.94f, 0.22f, 0.3f);
        private static readonly Color DotOff = new Color(0.16f, 0.11f, 0.25f, 0.2f);

        public static Dialog OpenWelcome(PaperUi ui, TutorialMode mode, Action onNext)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("Save Paper City!", new Vector2(SheetWidth, 1190f));
            RectTransform sheet = dialog.Sheet;
            AddText(ui, sheet, "The cat knocks sharp things into the box.\nYou are the magnet. Protect the city!", 48, -268f);
            AddGroup(ui, sheet, art.red, -212f, "Angry eyes:\ndanger!", mode.EasyHostile.pictures[0], mode.ToughHostile.pictures[0]);
            AddGroup(ui, sheet, art.green, 212f, "No eyes:\nyour ammo", mode.Metal.pictures[1], mode.Metal.pictures[2]);
            ui.Button(sheet, art.yellow, "Let's go!", null, BottomCenter, new Vector2(0f, 150f), ButtonSize, onNext);
            return dialog;
        }

        public static Dialog OpenLesson(PaperUi ui, TutorialMode mode, TutorialStep step, Action onNext)
        {
            Dialog dialog = ui.OpenDialog(TutorialText.Title(step), new Vector2(SheetWidth, 1400f));
            RectTransform sheet = dialog.Sheet;
            TutorialDemo.Create(ui, sheet, new Vector2(0f, -530f), mode, step);
            AddText(ui, sheet, TutorialText.Lesson(step), 52, -970f);
            AddDots(ui, sheet, step - TutorialStep.PickUp, 306f);
            ui.Button(sheet, ui.Art.yellow, "Try it!", null, BottomCenter, new Vector2(0f, 170f), ButtonSize, onNext);
            return dialog;
        }

        // scraps: 0 when the tutorial was finished before.
        public static Dialog OpenReady(PaperUi ui, int scraps, Action onPlay)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("You're ready!", new Vector2(SheetWidth, 1230f));
            RectTransform sheet = dialog.Sheet;
            ui.Picture(sheet, art.resultWin, TopCenter, new Vector2(0f, -430f), new Vector2(560f, 400f));
            if (scraps > 0)
            {
                ui.Picture(sheet, art.scrap, TopCenter, new Vector2(-250f, -730f), Vector2.one * 110f);
                ui.Label(sheet, "+" + scraps + " paper scraps", 64, TopCenter, new Vector2(70f, -730f), new Vector2(560f, 90f), PaperUi.Ink);
            }
            AddText(ui, sheet, "Forgot something?\nTap Help in the menu.", 44, -870f);
            ui.Button(sheet, art.yellow, "Play", art.iconPlay, BottomCenter, new Vector2(0f, 160f), ButtonSize, onPlay);
            return dialog;
        }

        // Darkens everything except one part of the screen, with a small sheet next to it.
        public static GameObject PointAt(PaperUi ui, RectTransform target, string text, string button, Action onNext)
        {
            RectTransform group = ui.Group("Pointer");
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            Vector2 low = (Vector2)group.InverseTransformPoint(corners[0]) - Vector2.one * PointerRoom;
            Vector2 high = (Vector2)group.InverseTransformPoint(corners[2]) + Vector2.one * PointerRoom;
            float middle = (low.y + high.y) * 0.5f;
            float height = high.y - low.y;

            AddBox(ui, group, Dim, new Vector2(0f, high.y + Far * 0.5f), new Vector2(Far, Far));
            AddBox(ui, group, Dim, new Vector2(0f, low.y - Far * 0.5f), new Vector2(Far, Far));
            AddBox(ui, group, Dim, new Vector2(low.x - Far * 0.5f, middle), new Vector2(Far, height));
            AddBox(ui, group, Dim, new Vector2(high.x + Far * 0.5f, middle), new Vector2(Far, height));
            float centerX = (low.x + high.x) * 0.5f;
            AddBox(ui, group, Frame, new Vector2(centerX, high.y), new Vector2(high.x - low.x + FrameWidth, FrameWidth));
            AddBox(ui, group, Frame, new Vector2(centerX, low.y), new Vector2(high.x - low.x + FrameWidth, FrameWidth));
            AddBox(ui, group, Frame, new Vector2(low.x, middle), new Vector2(FrameWidth, height));
            AddBox(ui, group, Frame, new Vector2(high.x, middle), new Vector2(FrameWidth, height));

            const float sheetHeight = 560f;
            float y = middle > 0f ? low.y - sheetHeight * 0.5f - 40f : high.y + sheetHeight * 0.5f + 40f;
            RectTransform sheet = ui.Picture(group, ui.Art.paper, Center, new Vector2(0f, y), new Vector2(900f, sheetHeight)).rectTransform;
            ui.Label(sheet, text, 52, Center, new Vector2(0f, 120f), new Vector2(800f, 260f), PaperUi.Ink);
            ui.Button(sheet, ui.Art.yellow, button, null, BottomCenter, new Vector2(0f, 140f), ButtonSize, onNext);
            sheet.gameObject.AddComponent<PopIn>().Setup(sheet);
            return group.gameObject;
        }

        private static void AddBox(PaperUi ui, RectTransform parent, Color color, Vector2 place, Vector2 size)
        {
            Image box = ui.Picture(parent, ui.Art.barFill, Center, place, size);
            box.preserveAspect = false;
            box.color = color;
        }

        private static void AddGroup(PaperUi ui, RectTransform sheet, Sprite paper, float x, string text, Sprite first, Sprite second)
        {
            RectTransform box = ui.Picture(sheet, paper, TopCenter, new Vector2(x, -620f), new Vector2(410f, 480f)).rectTransform;
            RectTransform inside = ui.Picture(box, ui.Art.paper, Center, new Vector2(0f, 70f), new Vector2(350f, 250f)).rectTransform;
            ui.Picture(inside, first, Center, new Vector2(-72f, 0f), new Vector2(150f, 210f));
            ui.Picture(inside, second, Center, new Vector2(72f, 0f), new Vector2(150f, 210f));
            ui.Label(box, text, 48, Center, new Vector2(0f, -130f), new Vector2(380f, 140f), Color.white);
        }

        private static void AddDots(PaperUi ui, RectTransform sheet, int current, float y)
        {
            const int count = TutorialStep.Practice - TutorialStep.PickUp + 1;
            for (int i = 0; i < count; i++)
            {
                ui.Picture(sheet, ui.Art.dot, BottomCenter, new Vector2((i - (count - 1) * 0.5f) * 58f, y), Vector2.one * 34f).color = i <= current ? DotOn : DotOff;
            }
        }

        private static void AddText(PaperUi ui, RectTransform sheet, string text, int size, float y)
        {
            ui.Label(sheet, text, size, TopCenter, new Vector2(0f, y), new Vector2(SheetWidth - 80f, 150f), PaperUi.Ink);
        }
    }
}

using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Opens the card that shows how a new feature works: a moving picture, two short lines, and a button to try it.
    public sealed class DemoCards
    {
        private const float SheetWidth = 960f;
        private const float RowHeight = 128f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);

        private readonly PaperUi ui;
        private readonly WorldList worlds;
        private readonly Dictionary<ToolId, ItemDefinition> tools;

        public DemoCards(PaperUi ui, WorldList worlds)
        {
            this.ui = ui;
            this.worlds = worlds;
            tools = worlds.Tools();
        }

        // isNew: the feature shows up for the first time, and the player tries it right after.
        public void Open(DemoId demo, bool isNew, Action onDone = null)
        {
            Dialog dialog = ui.OpenDialog(DemoText.Title(demo), new Vector2(SheetWidth, 1400f));
            RectTransform sheet = dialog.Sheet;
            DemoPicture.Create(ui, sheet, new Vector2(0f, -530f), demo, worlds, tools);
            ui.Label(sheet, DemoText.Lesson(demo), 50, TopCenter, new Vector2(0f, -970f), new Vector2(SheetWidth - 80f, 170f), PaperUi.Ink);
            if (isNew)
            {
                RectTransform tag = ui.Picture(sheet, ui.Art.red, TopLeft, new Vector2(150f, -10f), new Vector2(290f, 124f)).rectTransform;
                tag.localRotation = Quaternion.Euler(0f, 0f, 6f);
                ui.Label(tag, "NEW!", 66, Center, new Vector2(0f, 2f), tag.sizeDelta - Vector2.right * 40f, Color.white);
            }
            ui.Button(sheet, ui.Art.yellow, isNew ? "Try it!" : "OK", null, BottomCenter, new Vector2(0f, 170f), new Vector2(600f, 160f), () =>
            {
                dialog.Close();
                onDone?.Invoke();
            });
        }

        // All demos in two rows of five. The ones that have not come up yet stay a surprise.
        public void OpenList(DemoBook seen)
        {
            Array all = Enum.GetValues(typeof(DemoId));
            int rows = (all.Length + 1) / 2;
            Dialog dialog = ui.OpenDialog("Demos", new Vector2(SheetWidth, 380f + rows * (RowHeight + 14f)));
            ui.Button(dialog.Sheet, ui.Art.roundYellow, "", ui.Art.iconClose, Vector2.one, new Vector2(-70f, -70f), Vector2.one * 140f, dialog.Close);
            for (int i = 0; i < all.Length; i++)
            {
                var demo = (DemoId)all.GetValue(i);
                bool isKnown = seen.HasSeen(demo);
                var place = new Vector2(i % 2 == 0 ? -216f : 216f, -290f - i / 2 * (RowHeight + 14f));
                var size = new Vector2(414f, RowHeight);
                PaperButton button = ui.Button(dialog.Sheet, isKnown ? ui.Art.blue : ui.Art.paper, "", null, TopCenter, place, size, () =>
                {
                    if (isKnown) Open(demo, false);
                });
                ui.Label((RectTransform)button.transform, isKnown ? DemoText.Title(demo) : "?", 44, Center, new Vector2(0f, 2f), size - Vector2.right * 50f, PaperUi.Ink);
            }
        }
    }
}

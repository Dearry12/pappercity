using System;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // A wide button with a picture, a title and one line of text, for picking one of a few things.
    public static class ChoiceButton
    {
        public const float Height = 180f;
        public const float Gap = 12f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 LeftCenter = new Vector2(0f, 0.5f);

        public static void Add(PaperUi ui, RectTransform sheet, Sprite picture, string title, string text, float y, Action onPick)
        {
            var place = (RectTransform)ui.Button(sheet, ui.Art.yellow, "", null, TopCenter, new Vector2(0f, y), new Vector2(840f, Height), onPick).transform;
            ui.Picture(place, picture, LeftCenter, new Vector2(116f, 2f), Vector2.one * 150f);
            ui.Label(place, title, 56, Center, new Vector2(80f, 32f), new Vector2(620f, 80f), PaperUi.Ink);
            ui.Label(place, text, 36, Center, new Vector2(80f, -34f), new Vector2(640f, 60f), PaperUi.Ink);
        }
    }
}

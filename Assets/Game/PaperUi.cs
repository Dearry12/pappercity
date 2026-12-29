using System;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Makes screen parts out of paper: sheets, text, icons, buttons and dialogs.
    // Sizes are based on a width of 1080.
    public sealed class PaperUi
    {
        private const float IconShare = 0.62f;
        private const float PatternMargin = 1600f;
        private const float SmallestText = 0.55f;
        private const float LineHeight = 1.3f;

        public static readonly Color Ink = new Color(0.16f, 0.11f, 0.25f);
        private static readonly Color Dim = new Color(0.1f, 0.07f, 0.2f, 0.65f);

        private readonly SoundPlayer sounds;
        private RectTransform root;

        private PaperUi(GameArt art, SoundPlayer sounds)
        {
            Art = art;
            this.sounds = sounds;
        }

        public GameArt Art { get; }
        public Canvas Canvas { get; private set; }
        public RectTransform Frame { get; private set; }

        public static PaperUi Create(GameArt art, SoundPlayer sounds)
        {
            var ui = new PaperUi(art, sounds);
            ui.CreateCanvas();
            return ui;
        }

        private void CreateCanvas()
        {
            var canvas = new GameObject("Screen").AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            root = (RectTransform)canvas.transform;
            Canvas = canvas;

            var scaler = canvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            Frame = CreateRect(root, "Frame");
            canvas.gameObject.AddComponent<ScreenFit>().Setup(scaler, Frame);
        }

        public RectTransform Group(string name)
        {
            RectTransform group = CreateRect(Frame, name);
            group.anchorMin = Vector2.zero;
            group.anchorMax = Vector2.one;
            group.sizeDelta = Vector2.zero;
            return group;
        }

        public Image Picture(RectTransform parent, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size)
        {
            RectTransform place = CreateRect(parent, sprite.name);
            Place(place, anchor, position, size);
            var image = place.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.preserveAspect = sprite.border == Vector4.zero;
            image.type = sprite.border == Vector4.zero ? Image.Type.Simple : Image.Type.Sliced;
            return image;
        }

        // Paper with a repeating pattern that covers `parent`, and everything around it that lies outside the safe area.
        public Image Pattern(RectTransform parent, Sprite tile)
        {
            RectTransform place = CreateRect(parent, tile.name);
            place.anchorMin = Vector2.zero;
            place.anchorMax = Vector2.one;
            place.sizeDelta = Vector2.one * PatternMargin * 2f;
            var image = place.gameObject.AddComponent<Image>();
            image.sprite = tile;
            image.type = Image.Type.Tiled;
            image.raycastTarget = false;
            return image;
        }

        // content: in English. It is translated here, so every screen speaks the language of the player.
        // A text that is too long for its place gets smaller. Translations are often longer than the English text.
        public Text Label(RectTransform parent, string content, int fontSize, Vector2 anchor, Vector2 position, Vector2 size, Color color)
        {
            RectTransform place = CreateRect(parent, "Text");
            Place(place, anchor, position, size);
            var text = place.gameObject.AddComponent<Text>();
            text.font = Art.font;
            text.fontSize = fontSize;
            text.color = color;
            text.text = Words.Of(content);
            text.alignment = TextAnchor.MiddleCenter;
            text.raycastTarget = false;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            if (IsOneLine(text.text, fontSize, size.y))
            {
                text.horizontalOverflow = HorizontalWrapMode.Overflow;
                float share = size.x / Mathf.Max(1f, text.preferredWidth);
                if (share < 1f) text.fontSize = Mathf.FloorToInt(fontSize * Mathf.Max(SmallestText, share));
                return text;
            }
            if (!Words.IsTranslated) return text;
            place.sizeDelta = new Vector2(size.x, Mathf.Max(size.y, fontSize * LineHeight));
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = Mathf.RoundToInt(fontSize * SmallestText);
            text.resizeTextMaxSize = fontSize;
            return text;
        }

        // An empty label gets its text later, so nobody knows yet how long that will be.
        private static bool IsOneLine(string text, int fontSize, float height)
        {
            return text.Length > 0 && text.IndexOf('\n') < 0 && height < fontSize * LineHeight * 2f;
        }

        public PaperButton Button(RectTransform parent, Sprite sheet, string label, Sprite icon, Vector2 anchor, Vector2 position, Vector2 size, Action onClick)
        {
            Image image = Picture(parent, sheet, anchor, position, size);
            RectTransform place = image.rectTransform;
            var center = new Vector2(0.5f, 0.5f);
            float iconSize = size.y * IconShare;
            bool hasLabel = !string.IsNullOrEmpty(label);
            if (icon != null)
            {
                var iconPlace = new Vector2(hasLabel ? -size.x * 0.5f + iconSize * 0.95f : 0f, 2f);
                Picture(place, icon, center, iconPlace, Vector2.one * iconSize);
            }
            if (hasLabel)
            {
                float shift = icon != null ? iconSize * 0.45f : 0f;
                // The label stays clear of the icon on its left, and of the right edge.
                float room = icon != null ? Mathf.Min(size.x - shift * 2f - 40f, size.x - iconSize * 2f - 10f) : size.x - 40f;
                Label(place, label, Mathf.RoundToInt(size.y * 0.4f), center, new Vector2(shift, 2f), new Vector2(room, size.y), Ink);
            }

            var button = image.gameObject.AddComponent<PaperButton>();
            button.Setup(() =>
            {
                sounds.Play(SoundId.Tap);
                onClick();
            });
            return button;
        }

        // A paper sheet in the middle of a darkened screen. Close the dialog to remove it.
        public Dialog OpenDialog(string title, Vector2 size)
        {
            sounds.Play(SoundId.Open);
            RectTransform shade = CreateRect(root, "Dialog");
            shade.anchorMin = Vector2.zero;
            shade.anchorMax = Vector2.one;
            shade.sizeDelta = Vector2.zero;
            var dim = shade.gameObject.AddComponent<Image>();
            dim.color = Dim;
            dim.raycastTarget = false;

            var center = new Vector2(0.5f, 0.5f);
            RectTransform sheet = Picture(shade, Art.paper, center, Vector2.zero, size).rectTransform;
            Label(sheet, title, 92, new Vector2(0.5f, 1f), new Vector2(0f, -120f), new Vector2(size.x - 80f, 120f), Ink);
            shade.gameObject.AddComponent<PopIn>().Setup(sheet);
            return new Dialog(shade.gameObject, sheet);
        }

        // Dialogs lie next to the frame.
        public void CloseDialogs()
        {
            foreach (Transform part in root)
            {
                if (part == Frame) continue;
                part.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(part.gameObject);
            }
        }

        private static RectTransform CreateRect(RectTransform parent, string name)
        {
            var place = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            place.SetParent(parent, false);
            return place;
        }

        private static void Place(RectTransform place, Vector2 anchor, Vector2 position, Vector2 size)
        {
            place.anchorMin = anchor;
            place.anchorMax = anchor;
            place.anchoredPosition = position;
            place.sizeDelta = size;
        }
    }

    public readonly struct Dialog
    {
        private readonly GameObject root;

        public Dialog(GameObject root, RectTransform sheet)
        {
            this.root = root;
            Sheet = sheet;
        }

        public RectTransform Sheet { get; }

        public void Close()
        {
            if (root != null) UnityEngine.Object.Destroy(root);
        }
    }
}

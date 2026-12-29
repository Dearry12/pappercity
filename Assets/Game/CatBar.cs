using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The time left, shown as the cat's energy. The cat's head sits at the end of the bar and moves left while it gets tired.
    // Red stripes mark the panic, and a crown marks the moment the boss comes.
    public sealed class CatBar : MonoBehaviour
    {
        private const float Width = 570f;
        private const float Height = 86f;
        private const float InnerWidth = 524f;
        private const float InnerHeight = 42f;
        private const float HeadSize = 138f;
        private const float SleepyFrom = 0.1f;
        private const float BeatSpeed = 14f;
        private const float BeatSize = 0.1f;
        private const float LabelShift = 26f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color Fresh = new Color(1f, 0.71f, 0.3f);
        private static readonly Color Tired = new Color(0.56f, 0.83f, 1f);
        private static readonly Color Panic = new Color(0.94f, 0.22f, 0.3f);

        private GameArt art;
        private RectTransform fill;
        private Image fillImage;
        private Image head;
        private Image crown;
        private Text label;
        private float bossShare;

        // bossShare: how far the round is when the boss comes, or 0 without a boss.
        public static CatBar Create(PaperUi ui, RectTransform parent, Vector2 anchor, Vector2 position, RoundState round, float bossShare)
        {
            Image sheet = ui.Picture(parent, ui.Art.timeBack, anchor, position, new Vector2(Width, Height));
            sheet.preserveAspect = false;
            var bar = sheet.gameObject.AddComponent<CatBar>();
            bar.art = ui.Art;
            bar.bossShare = bossShare;
            bar.Build(ui, sheet.rectTransform, round);
            return bar;
        }

        private void Build(PaperUi ui, RectTransform sheet, RoundState round)
        {
            fillImage = AddPart(ui, sheet, art.barFill, 0f, 1f);
            fill = fillImage.rectTransform;
            if (round.PanicTo > 0f)
            {
                AddPart(ui, sheet, art.barFill, 1f - round.PanicTo, 1f - round.PanicFrom).color = new Color(Panic.r, Panic.g, Panic.b, 0.85f);
                AddPart(ui, sheet, art.timePanic, 1f - round.PanicTo, 1f - round.PanicFrom);
            }
            label = ui.Label(sheet, "", 36, Center, new Vector2(0f, 1f), new Vector2(Width, Height), Color.white);
            crown = ui.Picture(sheet, art.crown, Center, new Vector2(PlaceOf(1f - bossShare), 44f), new Vector2(68f, 56f));
            crown.enabled = bossShare > 0f;
            head = ui.Picture(sheet, art.catAwake, Center, Vector2.zero, Vector2.one * HeadSize);
        }

        private static Image AddPart(PaperUi ui, RectTransform sheet, Sprite picture, float from, float to)
        {
            Image part = ui.Picture(sheet, picture, Center, Vector2.zero, Vector2.zero);
            part.preserveAspect = false;
            part.rectTransform.pivot = new Vector2(0f, 0.5f);
            part.rectTransform.anchoredPosition = new Vector2(PlaceOf(from), 0f);
            part.rectTransform.sizeDelta = new Vector2(InnerWidth * (to - from), InnerHeight);
            return part;
        }

        // share: 0 is the left end of the bar, 1 the right end.
        private static float PlaceOf(float share)
        {
            return (share - 0.5f) * InnerWidth;
        }

        public void Show(RoundState round)
        {
            float left = 1f - round.Progress;
            fill.sizeDelta = new Vector2(InnerWidth * left, InnerHeight);
            fillImage.color = round.IsPanic ? Panic : Color.Lerp(Tired, Fresh, left);
            crown.enabled = bossShare > 0f && round.Progress < bossShare;

            head.sprite = round.IsPanic ? art.catPanic : left < SleepyFrom ? art.catAsleep : art.catAwake;
            head.rectTransform.anchoredPosition = new Vector2(PlaceOf(left), 2f);
            float beat = round.IsPanic ? 1f + BeatSize * Mathf.Sin(Time.unscaledTime * BeatSpeed) : 1f;
            head.rectTransform.localScale = Vector3.one * beat;
            // The text sits in the longer part of the bar, so the head never covers it.
            float middle = left > 0.5f ? left * 0.5f : (1f + left) * 0.5f;
            label.rectTransform.anchoredPosition = new Vector2(PlaceOf(middle) + (left > 0.5f ? -LabelShift : LabelShift), 1f);
            label.text = Words.Of(round.IsPanic ? "PANIC!" : round.IsCatTired ? "Clean up!" : "");
        }
    }
}

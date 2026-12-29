using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // What Endless Panic adds to the screen: the wave number, the way to the next gift, and the double score.
    public sealed class EndlessHud : MonoBehaviour
    {
        private const float BarWidth = 440f;
        private const float BarHeight = 44f;
        private const float BeatSpeed = 9f;
        private const float BeatSize = 0.12f;

        // The title of the wave hangs here first.
        private const float GoldenFrom = 2.2f;
        private const float GoldenTop = -290f;
        private const float GoldenBelowSuper = -326f;

        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color GiftColor = new Color(1f, 0.56f, 0.67f);
        private static readonly Color ReadyColor = new Color(1f, 0.82f, 0.4f);

        private EndlessRun run;
        private SuperMeter super;
        private GameObject giftBar;
        private RectTransform fill;
        private Image fillImage;
        private Text goal;
        private Transform gift;
        private RectTransform golden;
        private Text goldenTime;
        private Action giftEarned;
        private bool wasWaiting;

        // onGiftEarned: called when the score reaches the next gift. The gift itself is opened after the wave.
        public void Setup(PaperUi ui, EndlessRun endlessRun, SuperMeter superMeter, Action onGiftEarned)
        {
            run = endlessRun;
            super = superMeter;
            giftEarned = onGiftEarned;
            GameArt art = ui.Art;
            var root = (RectTransform)transform;

            RectTransform wave = ui.Picture(root, art.purple, Vector2.one, new Vector2(-116f, -196f), new Vector2(196f, 80f)).rectTransform;
            ui.Label(wave, "Wave " + (run.Wave + 1), 38, Center, new Vector2(0f, 2f), wave.sizeDelta - new Vector2(64f, 0f), Color.white);

            RectTransform bar = ui.Picture(root, art.paper, Top, new Vector2(20f, -186f), new Vector2(BarWidth + 50f, BarHeight + 44f)).rectTransform;
            giftBar = bar.gameObject;
            ui.Picture(bar, art.barBack, Center, Vector2.zero, new Vector2(BarWidth, BarHeight)).preserveAspect = false;
            fillImage = ui.Picture(bar, art.barFill, Center, Vector2.zero, new Vector2(BarWidth, BarHeight - 10f));
            fillImage.preserveAspect = false;
            fill = fillImage.rectTransform;
            fill.pivot = new Vector2(0f, 0.5f);
            fill.anchoredPosition = new Vector2(-BarWidth * 0.5f + 6f, 0f);
            goal = ui.Label(bar, "", 34, Center, new Vector2(-20f, 1f), new Vector2(BarWidth, BarHeight), PaperUi.Ink);
            gift = ui.Picture(bar, art.gift, Center, new Vector2(BarWidth * 0.5f, 4f), Vector2.one * 92f).transform;

            golden = ui.Picture(root, art.yellow, Top, new Vector2(20f, GoldenTop), new Vector2(350f, 100f)).rectTransform;
            goldenTime = ui.Label(golden, "", 40, Center, new Vector2(0f, 2f), golden.sizeDelta, PaperUi.Ink);
            wasWaiting = run.HasGiftWaiting;
        }

        private void Update()
        {
            bool isWaiting = run.HasGiftWaiting;
            if (isWaiting && !wasWaiting) giftEarned();
            wasWaiting = isWaiting;

            // The time of Super mode takes the place of the gift bar, so nothing hangs in front of the magnet.
            giftBar.SetActive(!super.IsActive);
            golden.anchoredPosition = new Vector2(golden.anchoredPosition.x, super.IsActive ? GoldenBelowSuper : GoldenTop);

            fill.sizeDelta = new Vector2((BarWidth - 12f) * run.GiftProgress, BarHeight - 10f);
            fillImage.color = isWaiting ? ReadyColor : GiftColor;
            goal.text = Words.Of(isWaiting ? "Gift after this wave!" : "Gift at " + EndlessText.Thousands(run.NextGiftAt));
            gift.localScale = Vector3.one * (isWaiting ? 1f + BeatSize * Mathf.Sin(Time.unscaledTime * BeatSpeed) : 1f);

            golden.gameObject.SetActive(run.Score.IsDouble && Time.timeSinceLevelLoad >= GoldenFrom);
            if (run.Score.IsDouble) goldenTime.text = Words.Of("Score x2  " + Mathf.CeilToInt(run.Score.DoubleLeft) + " s");
        }
    }
}

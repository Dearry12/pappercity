using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // What the player sees during a round: score, the energy of the cat, combo, city, the pause button and the pulse button.
    public sealed class Hud : MonoBehaviour
    {
        private const float PulseSize = 190f;
        private const float SuperSize = 236f;
        private const float SuperBeat = 0.07f;
        private const float SuperBar = 360f;
        private const float SuperTop = -196f;
        private const float SuperBelowGifts = -410f;
        private const float StarSize = 92f;
        private const float BarWidth = 560f;
        private const float BarHeight = 46f;
        private const float PunchSize = 0.25f;
        private const float PunchFade = 6f;
        private const float FpsSmoothing = 0.05f;
        private const float FlashFade = 1.1f;

        private static readonly Vector2 BadgeSize = new Vector2(92f, 114f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 TopRight = Vector2.one;
        private static readonly Vector2 BottomLeft = Vector2.zero;
        private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        private static readonly Color Healthy = new Color(0.24f, 0.79f, 0.61f);
        private static readonly Color Damaged = new Color(1f, 0.71f, 0.18f);
        private static readonly Color Critical = new Color(0.94f, 0.22f, 0.3f);

        private PaperUi ui;
        private Text score;
        private Text combo;
        private Text city;
        private Text banner;
        private Text fps;
        private Image cityFill;
        private Image flash;
        private Image comboSheet;
        private Image bannerSheet;
        private Image pulseReady;
        private CatBar catBar;
        private Image comboStar;
        private GameObject superReady;
        private GameObject superSheet;
        private RectTransform superTime;
        private HudWord lastWord;
        private PaperButton pulse;
        private PaperButton pause;
        private PaperButton extra;
        private float frameTime = 1f / 60f;
        private int lastCombo;
        private float comboPunch;
        private float cityPunch;
        private float lastCity = 100f;

        public static Hud Create(PaperUi ui, RoundState round, float bossShare, bool showFps, bool isEndless, Action onPause, Action onPulse)
        {
            RectTransform root = ui.Group("Hud");
            var hud = root.gameObject.AddComponent<Hud>();
            hud.ui = ui;
            hud.Build(root, round, bossShare, showFps, isEndless, onPause, onPulse);
            return hud;
        }

        private void Build(RectTransform root, RoundState round, float bossShare, bool showFps, bool isEndless, Action onPause, Action onPulse)
        {
            GameArt art = ui.Art;
            flash = ui.Picture(root, art.barFill, Center, Vector2.zero, Vector2.one * 4000f);
            flash.preserveAspect = false;
            flash.color = Color.clear;
            RectTransform scoreSheet = ui.Picture(root, art.paper, TopLeft, new Vector2(150f, -78f), new Vector2(270f, 116f)).rectTransform;
            score = ui.Label(scoreSheet, "0", 60, Center, Vector2.zero, scoreSheet.sizeDelta, PaperUi.Ink);

            catBar = CatBar.Create(ui, root, Top, new Vector2(42f, -78f), round, bossShare);

            comboSheet = ui.Picture(root, art.red, TopLeft, new Vector2(110f, -178f), new Vector2(150f, 90f));
            combo = ui.Label(comboSheet.rectTransform, "", 48, Center, Vector2.zero, new Vector2(150f, 90f), Color.white);
            // The star next to the combo fills up until Super mode is ready.
            Image starBack = ui.Picture(root, art.starEmpty, TopLeft, new Vector2(226f, -178f), Vector2.one * StarSize);
            comboStar = ui.Picture(starBack.rectTransform, art.star, Center, Vector2.zero, Vector2.one * StarSize);
            comboStar.type = Image.Type.Filled;
            comboStar.fillMethod = Image.FillMethod.Vertical;
            pause = ui.Button(root, art.roundPaper, "", art.iconPause, TopRight, new Vector2(-82f, -80f), Vector2.one * 136f, onPause);

            RectTransform bar = ui.Picture(root, art.paper, BottomLeft, new Vector2(BarWidth * 0.5f + 50f, 66f), new Vector2(BarWidth + 60f, BarHeight + 50f)).rectTransform;
            ui.Picture(bar, art.barBack, Center, Vector2.zero, new Vector2(BarWidth, BarHeight)).preserveAspect = false;
            cityFill = ui.Picture(bar, art.barFill, Center, Vector2.zero, new Vector2(BarWidth, BarHeight - 14f));
            cityFill.preserveAspect = false;
            cityFill.rectTransform.pivot = new Vector2(0f, 0.5f);
            cityFill.rectTransform.anchoredPosition = new Vector2(-BarWidth * 0.5f + 8f, 0f);
            city = ui.Label(bar, "", 36, Center, Vector2.zero, new Vector2(BarWidth, BarHeight), PaperUi.Ink);

            pulse = ui.Button(root, art.roundPurple, "", art.iconWave, BottomRight, new Vector2(-116f, 122f), Vector2.one * PulseSize, onPulse);
            var pulsePlace = (RectTransform)pulse.transform;
            pulseReady = ui.Picture(pulsePlace, art.roundYellow, Center, Vector2.zero, Vector2.one * PulseSize);
            pulseReady.type = Image.Type.Filled;
            pulseReady.fillMethod = Image.FillMethod.Vertical;
            pulseReady.transform.SetAsFirstSibling();
            superReady = ui.Picture(pulsePlace, art.superButton, Center, Vector2.zero, Vector2.one * SuperSize).gameObject;
            AddSuperSheet(root, art, isEndless ? SuperBelowGifts : SuperTop);

            bannerSheet = ui.Picture(root, art.paper, Top, new Vector2(0f, -330f), new Vector2(760f, 200f));
            banner = ui.Label(bannerSheet.rectTransform, "", 54, Center, Vector2.zero, new Vector2(700f, 180f), PaperUi.Ink);
            ShowBanner("");
            if (showFps) fps = ui.Label(root, "", 28, BottomLeft, new Vector2(90f, 142f), new Vector2(160f, 40f), Color.white);
        }

        // Shown while Super mode runs: its name, and the time that is left.
        private void AddSuperSheet(RectTransform root, GameArt art, float y)
        {
            RectTransform sheet = ui.Picture(root, art.red, Top, new Vector2(20f, y), new Vector2(460f, 130f)).rectTransform;
            ui.Label(sheet, "SUPER!", 68, Center, new Vector2(0f, 14f), new Vector2(460f, 100f), Color.white);
            ui.Picture(sheet, art.barBack, Center, new Vector2(0f, -36f), new Vector2(SuperBar, 26f)).preserveAspect = false;
            Image left = ui.Picture(sheet, art.barFill, Center, Vector2.zero, new Vector2(SuperBar, 18f));
            left.preserveAspect = false;
            left.color = Damaged;
            superTime = left.rectTransform;
            superTime.pivot = new Vector2(0f, 0.5f);
            superTime.anchoredPosition = new Vector2(-SuperBar * 0.5f + 4f, -36f);
            superSheet = sheet.gameObject;
        }

        // A big word for a moment. A new one replaces the last one.
        public void Shout(string word, Color color)
        {
            if (lastWord != null) Destroy(lastWord.gameObject);
            lastWord = HudWord.Show(ui, (RectTransform)transform, word, color);
        }

        public bool IsOverButton(Vector2 screen)
        {
            return pulse.Contains(screen) || pause.Contains(screen) || extra != null && extra.Contains(screen);
        }

        // For the tutorial, which points at them.
        public RectTransform CatPlace => (RectTransform)catBar.transform;
        public RectTransform CityPlace => (RectTransform)cityFill.transform.parent;

        // One more button, under the pause button.
        public void AddButton(string label, Action onClick)
        {
            extra = ui.Button((RectTransform)transform, ui.Art.paper, label, null, TopRight, new Vector2(-112f, -206f), new Vector2(196f, 104f), onClick);
        }

        // The cards picked for Hard or Very Hard, small and under the pause button.
        public void ShowChallenge(ChallengeSet challenge)
        {
            for (int i = 0; i < challenge.Cards.Count; i++)
            {
                var place = new Vector2(-82f - i * (BadgeSize.x + 8f), -212f);
                ui.Picture((RectTransform)transform, ui.Art.challenges[(int)challenge.Cards[i]], TopRight, place, BadgeSize);
            }
            if (!challenge.HasPulse) ui.Picture((RectTransform)pulse.transform, ui.Art.iconNo, Center, Vector2.zero, Vector2.one * PulseSize * 0.8f).transform.SetSiblingIndex(superReady.transform.GetSiblingIndex());
        }

        // An empty text hides the sheet.
        public void ShowBanner(string text)
        {
            banner.text = Words.Of(text);
            bannerSheet.gameObject.SetActive(text.Length > 0);
        }

        public void Show(ScoreKeeper keeper, RoundState round, CityState cityState, PulseMeter meter, SuperMeter super)
        {
            score.text = keeper.Score.ToString();
            catBar.Show(round);
            ShowCombo(keeper);
            ShowCity(cityState.Integrity);
            ShowSuper(super);

            pulseReady.fillAmount = meter.Fill;
            float beat = meter.IsReady ? 1f + 0.05f * Mathf.Sin(Time.unscaledTime * 7f) : 1f;
            pulseReady.transform.localScale = Vector3.one * beat;
        }

        private void ShowCombo(ScoreKeeper keeper)
        {
            if (keeper.Combo > lastCombo) comboPunch = 1f;
            lastCombo = keeper.Combo;
            comboPunch = Mathf.MoveTowards(comboPunch, 0f, PunchFade * Time.unscaledDeltaTime);
            comboSheet.gameObject.SetActive(keeper.Combo > 1);
            comboSheet.transform.localScale = Vector3.one * (1f + PunchSize * comboPunch);
            combo.text = "x" + keeper.Multiplier;
        }

        private void ShowSuper(SuperMeter super)
        {
            comboStar.fillAmount = super.Fill;
            comboStar.transform.parent.gameObject.SetActive(super.Charge > 0);
            superReady.SetActive(super.IsReady);
            superReady.transform.localScale = Vector3.one * (1f + SuperBeat * Mathf.Sin(Time.unscaledTime * 7f));
            superSheet.SetActive(super.IsActive);
            superTime.sizeDelta = new Vector2((SuperBar - 8f) * super.TimeLeft / SuperMeter.Duration, 18f);
        }

        private void ShowCity(float integrity)
        {
            if (integrity < lastCity) cityPunch = 1f;
            lastCity = integrity;
            cityPunch = Mathf.MoveTowards(cityPunch, 0f, PunchFade * Time.unscaledDeltaTime);
            cityFill.rectTransform.sizeDelta = new Vector2((BarWidth - 16f) * integrity / 100f, BarHeight - 14f);
            cityFill.color = integrity > 60f ? Healthy : integrity > 30f ? Damaged : Critical;
            cityFill.transform.parent.localScale = Vector3.one * (1f + PunchSize * 0.3f * cityPunch);
            city.text = Words.Of("City " + Mathf.CeilToInt(integrity) + "%");
        }

        // A short red flash over the whole screen, for a sting or a cut.
        public void Flash(float strength)
        {
            flash.color = new Color(Critical.r, Critical.g, Critical.b, strength);
        }

        private void Update()
        {
            Color color = flash.color;
            color.a = Mathf.MoveTowards(color.a, 0f, FlashFade * Time.unscaledDeltaTime);
            flash.color = color;
            if (fps == null) return;
            frameTime = Mathf.Lerp(frameTime, Time.unscaledDeltaTime, FpsSmoothing);
            fps.text = Mathf.RoundToInt(1f / frameTime) + " FPS";
        }
    }
}

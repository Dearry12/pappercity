using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The moving picture on a lesson sheet. A hand plays the move over and over, so the player sees it before trying it.
    // Uses unscaled time, because the game stands still while a sheet is open.
    public sealed class TutorialDemo : MonoBehaviour
    {
        private const float MetalSize = 86f;
        private const int MetalCount = 3;

        private static readonly Vector2 Size = new Vector2(820f, 620f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 Hostile = new Vector2(200f, 130f);
        private static readonly Vector2[] Poles = { new Vector2(-58f, 92f), new Vector2(58f, 92f), new Vector2(0f, 124f) };
        private static readonly float[] Roofs = { -250f, 0f, 250f };
        private static readonly Color Back = new Color(0.4f, 0.35f, 0.81f);
        private static readonly Color Wall = new Color(1f, 0.79f, 0.38f);
        private static readonly Color Circle = new Color(0.56f, 0.94f, 1f);
        private static readonly Color Target = new Color(1f, 0.6f, 0.24f);
        private static readonly Color Good = new Color(1f, 0.82f, 0.4f);
        private static readonly Color Bad = new Color(1f, 0.82f, 0.8f);

        private readonly RectTransform[] metal = new RectTransform[MetalCount];
        private readonly Image[] bands = new Image[2];
        private PaperUi ui;
        private GameArt art;
        private RectTransform panel;
        private RectTransform magnet;
        private RectTransform circle;
        private RectTransform target;
        private RectTransform hostile;
        private RectTransform pow;
        private RectTransform hand;
        private Image magnetPicture;
        private Image hostilePicture;
        private Text word;
        private ItemDefinition enemy;
        private TutorialStep step;
        private float age;

        public static void Create(PaperUi ui, RectTransform sheet, Vector2 place, TutorialMode mode, TutorialStep step)
        {
            Image back = ui.Picture(sheet, ui.Art.barFill, new Vector2(0.5f, 1f), place, Size);
            back.preserveAspect = false;
            back.color = Back;
            back.gameObject.AddComponent<RectMask2D>();
            var demo = back.gameObject.AddComponent<TutorialDemo>();
            demo.ui = ui;
            demo.art = ui.Art;
            demo.panel = back.rectTransform;
            demo.step = step;
            demo.enemy = step == TutorialStep.Tough ? mode.ToughHostile : mode.EasyHostile;
            demo.Build(mode);
            demo.Play(0f);
        }

        private void Build(TutorialMode mode)
        {
            if (step == TutorialStep.PickUp || step == TutorialStep.Practice) AddRoofs(mode.World);
            circle = Add(art.ring, 340f);
            circle.GetComponent<Image>().color = Circle;
            target = Add(art.ring, 230f);
            target.GetComponent<Image>().color = Target;
            hostile = Add(enemy.pictures[0], step == TutorialStep.Tough ? 230f : 190f);
            hostilePicture = hostile.GetComponent<Image>();
            for (int i = 0; i < bands.Length; i++)
            {
                bands[i] = ui.Picture(hostile, art.paperBands[i], Center, new Vector2(0f, -36f - i * 46f), new Vector2(130f, 60f));
                bands[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, i == 0 ? -6f : 5f);
            }
            magnet = Add(art.magnet.pull, 270f);
            magnetPicture = magnet.GetComponent<Image>();
            for (int i = 0; i < MetalCount; i++) metal[i] = Add(mode.Metal.pictures[i], MetalSize);
            pow = Add(art.fxPow, 200f);
            hand = TutorialHand.AddHand(ui, panel, 170f);
            word = ui.Label(panel, "", 58, new Vector2(0.5f, 1f), new Vector2(-130f, -56f), new Vector2(Size.x - 260f, 80f), Good);
        }

        private void AddRoofs(WorldDefinition world)
        {
            for (int i = 0; i < Roofs.Length; i++)
            {
                Image wall = ui.Picture(panel, art.barFill, Center, new Vector2(Roofs[i], -290f), new Vector2(150f, 150f));
                wall.preserveAspect = false;
                wall.color = Wall;
                ui.Picture(panel, world.roofs[i * 2], Center, new Vector2(Roofs[i], -210f), new Vector2(210f, 120f));
            }
        }

        private RectTransform Add(Sprite sprite, float size)
        {
            return ui.Picture(panel, sprite, Center, Vector2.zero, Vector2.one * size).rectTransform;
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            Play(age);
        }

        private void Play(float time)
        {
            circle.localRotation = Quaternion.Euler(0f, 0f, -time * 20f);
            switch (step)
            {
                case TutorialStep.PickUp:
                    PlayPickUp(Mathf.Repeat(time, 3.8f));
                    break;
                case TutorialStep.Shoot:
                    PlayShot(Mathf.Repeat(time, 3.6f), 1, true, Hostile);
                    break;
                case TutorialStep.Tough:
                    float part = Mathf.Repeat(time, 6.4f);
                    if (part < 2.8f) PlayShot(part, 1, false, Hostile);
                    else PlayShot(part - 2.8f, MetalCount, true, Hostile);
                    if (part < 2.8f) Say("1 piece: too weak", Bad);
                    else Say("3 pieces: a ball!", Good);
                    break;
                default:
                    PlayPractice(Mathf.Repeat(time, 4.4f));
                    break;
            }
        }

        // The magnet drags over the roofs, and the pieces jump onto it one after another.
        private void PlayPickUp(float time)
        {
            float x = Ease(0f, -190f, time, 0.8f, 1.6f) + Ease(0f, 380f, time, 1.6f, 2.8f);
            float y = Ease(110f, -50f, time, 0.8f, 1.6f);
            bool isDown = time > 0.35f && time < 3.4f;
            PlaceMagnet(new Vector2(x, y), time > 2.8f ? art.magnet.happy : art.magnet.pull, Ease(110f, 350f, time, 0.35f, 1f));
            for (int i = 0; i < MetalCount; i++)
            {
                float catchAt = 1.35f + i * 0.55f;
                float share = Mathf.Clamp01((time - catchAt) / 0.18f);
                metal[i].anchoredPosition = Vector2.Lerp(new Vector2(Roofs[i], -140f), magnet.anchoredPosition + Poles[i], share);
            }
            HideHostile();
            PlaceHand(isDown, Vector2.zero);
            Say(!isDown ? "" : time < 1f ? "HOLD" : "DRAG", Good);
        }

        // The magnet comes close, the finger lifts, and the metal flies.
        private void PlayShot(float time, int pieces, bool isEnough, Vector2 enemyPlace)
        {
            const float letGo = 1.5f;
            const float hit = 1.72f;
            bool isGone = time > letGo;
            bool isHit = time > hit;
            Vector2 place = Vector2.Lerp(new Vector2(-250f, -50f), new Vector2(-100f, -10f), Mathf.SmoothStep(0f, 1f, (time - 0.3f) / 0.9f));
            Sprite mood = !isGone ? art.magnet.strain : !isHit ? art.magnet.shout : isEnough ? art.magnet.happy : art.magnet.scared;
            PlaceMagnet(place, mood, isGone ? 150f : Ease(130f, 420f, time, 0.1f, 0.8f));

            bool isAsleep = isHit && isEnough;
            hostile.gameObject.SetActive(true);
            hostilePicture.sprite = isAsleep ? enemy.asleepPicture : isHit && time < hit + 0.5f ? enemy.hurtPicture : enemy.pictures[0];
            hostile.anchoredPosition = enemyPlace + (isAsleep ? Vector2.down * (time - hit) * 40f : Vector2.zero);
            bool hasBands = enemy.bands.Length > 0 && !isAsleep;
            bands[0].enabled = hasBands;
            bands[1].enabled = hasBands && !isHit;
            target.gameObject.SetActive(!isGone && time > 0.9f);
            target.anchoredPosition = enemyPlace;
            target.localScale = Vector3.one * (isEnough ? 1f : 0.6f);

            float flight = Mathf.Clamp01((time - letGo) / (hit - letGo));
            for (int i = 0; i < MetalCount; i++)
            {
                bool isShown = i < pieces && (!isHit || !isEnough);
                metal[i].gameObject.SetActive(isShown);
                Vector2 fallen = isHit ? new Vector2(-90f, -500f * (time - hit)) * (time - hit) : Vector2.zero;
                metal[i].anchoredPosition = Vector2.Lerp(place + Poles[i], enemyPlace, flight) + fallen;
            }
            float burst = (time - hit) / 0.35f;
            pow.gameObject.SetActive(burst > 0f && burst < 1f);
            pow.anchoredPosition = enemyPlace;
            pow.localScale = Vector3.one * (isEnough ? 0.7f + burst : 0.4f + burst * 0.3f);

            PlaceHand(!isGone, isGone ? new Vector2(60f, -30f) : Vector2.zero);
            if (step != TutorialStep.Tough) Say(time < 0.35f ? "" : isGone ? "LET GO!" : "HOLD", Good);
        }

        // The pushpin falls towards the roofs, and the shot comes just in time.
        private void PlayPractice(float time)
        {
            const float fallTime = 1.72f;
            PlayShot(time, 1, true, new Vector2(Hostile.x, Mathf.Lerp(380f, 20f, time / fallTime)));
            Say(time < fallTime ? "LOOK OUT!" : "SAFE!", time < fallTime ? Bad : Good);
        }

        private void PlaceMagnet(Vector2 place, Sprite mood, float circleSize)
        {
            magnet.anchoredPosition = place;
            magnetPicture.sprite = mood;
            circle.anchoredPosition = place;
            circle.sizeDelta = Vector2.one * circleSize;
        }

        private void PlaceHand(bool isDown, Vector2 shift)
        {
            hand.anchoredPosition = magnet.anchoredPosition + new Vector2(34f, -100f) + shift;
            hand.localScale = Vector3.one * (isDown ? 0.92f : 1.1f);
        }

        private void HideHostile()
        {
            hostile.gameObject.SetActive(false);
            target.gameObject.SetActive(false);
            pow.gameObject.SetActive(false);
        }

        private void Say(string text, Color color)
        {
            word.text = Words.Of(text);
            word.color = color;
        }

        private static float Ease(float from, float to, float time, float start, float end)
        {
            return Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, (time - start) / (end - start)));
        }
    }
}

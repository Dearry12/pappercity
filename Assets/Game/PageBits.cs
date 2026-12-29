using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Little scraps that shake loose from a turning page and sail down over the new one.
    // They have a canvas of their own, never catch a touch, and use the same objects for every turn.
    public sealed class PageBits : MonoBehaviour
    {
        private const int Count = 26;
        private const int Order = 11;
        private const float ReferenceWidth = 1080f;
        private const float Gravity = 1500f;
        private const float Drag = 2.2f;
        private const float FlipSpeed = 10f;
        private const float SwingSpeed = 5f;
        private const float SwingWidth = 130f;
        private const float LongestFrame = 0.034f;

        private static readonly Color[] Colors =
        {
            new Color(1f, 0.97f, 0.92f), new Color(1f, 0.82f, 0.4f), new Color(0.94f, 0.22f, 0.3f),
            new Color(0.24f, 0.79f, 0.61f), new Color(0.23f, 0.63f, 1f), new Color(0.56f, 0.48f, 0.9f)
        };

        private readonly Bit[] bits = new Bit[Count];
        private Canvas canvas;
        private RectTransform root;

        public static PageBits Create(GameArt art)
        {
            var bits = new GameObject("Page bits").AddComponent<PageBits>();
            bits.Build(art);
            return bits;
        }

        private void Build(GameArt art)
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = Order;
            var scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceWidth);
            scaler.matchWidthOrHeight = 0f;
            root = (RectTransform)transform;
            for (int i = 0; i < Count; i++)
            {
                var picture = new GameObject("Bit", typeof(RectTransform)).AddComponent<Image>();
                picture.transform.SetParent(transform, false);
                // Every fourth one is a torn strip, the others are small scraps.
                bool isStrip = i % 4 == 0;
                picture.sprite = isStrip ? art.fxStrip : art.fxBits[i % art.fxBits.Length];
                picture.rectTransform.sizeDelta = isStrip ? new Vector2(48f, 72f) : Vector2.one * Random.Range(28f, 46f);
                picture.color = Colors[i % Colors.Length];
                picture.raycastTarget = false;
                bits[i] = new Bit { Picture = picture };
            }
            canvas.enabled = false;
            enabled = false;
        }

        // Forward: the page is pulled off from the right. Back: it lands there.
        public void Throw(bool isForward)
        {
            Rect area = root.rect;
            for (int i = 0; i < Count; i++)
            {
                Bit bit = bits[i];
                float share = (i + Random.value) / Count;
                float side = isForward ? Mathf.Lerp(0.5f, -0.2f, share) : Mathf.Lerp(-0.2f, 0.5f, share);
                bit.Picture.rectTransform.anchoredPosition = new Vector2(side * area.width, Random.Range(-0.5f, 0.5f) * area.height);
                bit.Velocity = new Vector2((isForward ? -1f : 1f) * Random.Range(200f, 700f), Random.Range(300f, 900f));
                bit.Spin = Random.Range(-220f, 220f);
                bit.Age = -0.08f - share * 0.34f;
                bit.Life = Random.Range(0.8f, 1.25f);
                bit.Picture.enabled = false;
            }
            canvas.enabled = true;
            enabled = true;
        }

        private void Update()
        {
            float step = Mathf.Min(Time.unscaledDeltaTime, LongestFrame);
            bool isBusy = false;
            foreach (Bit bit in bits) isBusy |= Move(bit, step);
            if (isBusy) return;
            canvas.enabled = false;
            enabled = false;
        }

        private static bool Move(Bit bit, float step)
        {
            bit.Age += step;
            if (bit.Age < 0f) return true;
            float left = 1f - bit.Age / bit.Life;
            bit.Picture.enabled = left > 0f;
            if (left <= 0f) return false;
            bit.Velocity += Vector2.down * (Gravity * step);
            bit.Velocity *= Mathf.Exp(-Drag * step);
            RectTransform place = bit.Picture.rectTransform;
            place.anchoredPosition += (bit.Velocity + Vector2.right * (Mathf.Cos(bit.Age * SwingSpeed + bit.Spin) * SwingWidth)) * step;
            place.Rotate(0f, 0f, bit.Spin * step);
            float size = Mathf.Clamp01(left * 4f);
            place.localScale = new Vector3(Mathf.Cos(bit.Age * FlipSpeed + bit.Spin) * size, size, 1f);
            return true;
        }

        private sealed class Bit
        {
            public Image Picture;
            public Vector2 Velocity;
            public float Spin;
            public float Age;
            public float Life;
        }
    }
}

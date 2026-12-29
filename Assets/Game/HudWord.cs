using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // One big word that jumps onto the screen, floats up and is gone again.
    public sealed class HudWord : MonoBehaviour
    {
        private const float Life = 0.9f;
        private const float Rise = 90f;
        private const float PopTime = 0.12f;
        private const float OutlineWidth = 6f;
        private const float Tilt = -4f;

        private static readonly Vector2 Place = new Vector2(0.5f, 0.62f);

        private Text label;
        private float age;

        public static HudWord Show(PaperUi ui, RectTransform parent, string word, Color color)
        {
            Text label = ui.Label(parent, word, 120, Place, Vector2.zero, new Vector2(1000f, 180f), color);
            label.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Tilt);
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = PaperUi.Ink;
            outline.effectDistance = Vector2.one * OutlineWidth;
            var shown = label.gameObject.AddComponent<HudWord>();
            shown.label = label;
            return shown;
        }

        private void Start()
        {
            Update();
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            float progress = age / Life;
            label.rectTransform.anchoredPosition = Vector2.up * (Rise * progress);
            transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.5f, 1f, Mathf.Min(1f, age / PopTime));
            label.canvasRenderer.SetAlpha(1f - progress * progress * progress);
            if (progress >= 1f) Destroy(gameObject);
        }
    }
}

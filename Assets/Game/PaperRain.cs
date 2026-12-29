using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Paper confetti over the menus, for a wish that came true. It is left out when big moves are off.
    public sealed class PaperRain : MonoBehaviour
    {
        private const int Count = 34;
        private const float LifeTime = 1.7f;
        private const float Gravity = 2100f;

        private static readonly Color[] Colors =
        {
            new Color(1f, 0.82f, 0.4f), new Color(0.94f, 0.22f, 0.3f), new Color(0.24f, 0.79f, 0.61f),
            new Color(0.36f, 0.75f, 0.88f), new Color(1f, 0.56f, 0.67f), new Color(0.78f, 0.49f, 1f)
        };

        private readonly RectTransform[] pieces = new RectTransform[Count];
        private readonly Vector2[] speeds = new Vector2[Count];
        private float age;

        // It lies in the page, so it does not count as an open dialog.
        public static void Burst(PaperUi ui)
        {
            if (!GameSettings.HasBigMoves) return;
            RectTransform root = ui.Group("Confetti");
            var rain = root.gameObject.AddComponent<PaperRain>();
            for (int i = 0; i < Count; i++)
            {
                Image piece = ui.Picture(root, ui.Art.barFill, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(30f, 42f));
                piece.preserveAspect = false;
                piece.color = Colors[i % Colors.Length];
                rain.pieces[i] = piece.rectTransform;
                float angle = Random.Range(0f, Mathf.PI * 2f);
                rain.speeds[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(300f, 1000f) + Vector2.up * 650f;
            }
        }

        private void Update()
        {
            float step = Time.unscaledDeltaTime;
            age += step;
            for (int i = 0; i < Count; i++)
            {
                speeds[i] += Vector2.down * (Gravity * step);
                pieces[i].anchoredPosition += speeds[i] * step;
                pieces[i].Rotate(0f, 0f, (i % 2 == 0 ? 1f : -1f) * 420f * step);
                pieces[i].localScale = new Vector3(Mathf.Cos(age * 9f + i), 1f, 1f) * Mathf.Clamp01((LifeTime - age) * 3f);
            }
            if (age >= LifeTime) Destroy(gameObject);
        }
    }
}

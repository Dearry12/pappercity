using UnityEngine;

namespace PaperCityPanic.Game
{
    // A quick ring that shows the area hit by a metal ball.
    public sealed class BlastRing : MonoBehaviour
    {
        private const float Duration = 0.25f;
        private const float StartShare = 0.3f;
        private const float WaveGap = 0.08f;

        private static readonly Color BlastColor = new Color(1f, 0.8f, 0.4f);
        private static readonly Color[] WaveColors = { new Color(1f, 0.97f, 0.92f), BlastColor, new Color(0.56f, 0.94f, 1f) };

        private SpriteRenderer line;
        private float diameter;
        private Color color;
        private float age;

        public static void Create(Vector2 position, float radius, Shapes shapes)
        {
            Add(position, radius, shapes, BlastColor, 0f);
        }

        // Three rings right after each other, for the pulse of the magnet.
        public static void CreateWave(Vector2 position, float radius, Shapes shapes)
        {
            for (int i = 0; i < WaveColors.Length; i++) Add(position, radius * (1f - 0.12f * i), shapes, WaveColors[i], i * WaveGap);
        }

        private static void Add(Vector2 position, float radius, Shapes shapes, Color color, float delay)
        {
            SpriteRenderer line = shapes.AimRing(null, "Blast", radius * 2f, Color.clear, 16);
            line.transform.position = position;
            var ring = line.gameObject.AddComponent<BlastRing>();
            ring.line = line;
            ring.diameter = radius * 2f;
            ring.color = color;
            ring.age = -delay;
        }

        private void Update()
        {
            age += Time.deltaTime;
            if (age < 0f) return;
            float progress = Mathf.Clamp01(age / Duration);
            float size = diameter * Mathf.Lerp(StartShare, 1f, progress);
            transform.localScale = new Vector3(size, size, 1f);
            line.color = new Color(color.r, color.g, color.b, 1f - progress);
            if (progress >= 1f) Destroy(gameObject);
        }
    }
}

using UnityEngine;

namespace PaperCityPanic.Game
{
    // A short zigzag of yellow paper between two hostiles, for the Static Spark card.
    public sealed class SparkLine : MonoBehaviour
    {
        private const int Parts = 5;
        private const float Duration = 0.28f;
        private const float Width = 0.12f;
        private const float Zigzag = 0.22f;
        private const float Overlap = 0.06f;

        private static readonly Color SparkColor = new Color(1f, 0.85f, 0.3f);

        private readonly SpriteRenderer[] parts = new SpriteRenderer[Parts];
        private float age;

        public static void Create(Vector2 from, Vector2 to, Shapes shapes)
        {
            var root = new GameObject("Spark");
            var spark = root.AddComponent<SparkLine>();
            Vector2 side = Vector2.Perpendicular(to - from).normalized * Zigzag;
            Vector2 start = from;
            for (int i = 0; i < Parts; i++)
            {
                bool isLast = i == Parts - 1;
                Vector2 end = Vector2.Lerp(from, to, (i + 1f) / Parts) + (isLast ? Vector2.zero : i % 2 == 0 ? side : -side);
                Vector2 line = end - start;
                SpriteRenderer part = shapes.Box(root.transform, "Part", (start + end) * 0.5f, new Vector2(line.magnitude + Overlap, Width), SparkColor, 17);
                part.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg);
                spark.parts[i] = part;
                start = end;
            }
        }

        private void Update()
        {
            age += Time.deltaTime;
            foreach (SpriteRenderer part in parts) part.color = new Color(SparkColor.r, SparkColor.g, SparkColor.b, 1f - age / Duration);
            if (age >= Duration) Destroy(gameObject);
        }
    }
}

using UnityEngine;

namespace PaperCityPanic.Game
{
    // A row of dots above the magnet, clear of the thumb and behind the hostiles: one for every piece of metal it can hold.
    // Green dots are metal, and the last one turns red.
    public sealed class AmmoDots : MonoBehaviour
    {
        private const float Height = 2.05f;
        private const float Top = PlayArea.HalfHeight - 1.75f;
        private const float Size = 0.25f;
        private const float Step = 0.33f;
        private const float Edge = 0.16f;
        private const float BackHeight = 0.42f;
        private const float RedBeat = 10f;

        private static readonly Color Back = new Color(0.16f, 0.11f, 0.25f, 0.72f);
        private static readonly Color Full = new Color(0.36f, 0.92f, 0.62f);
        private static readonly Color Last = new Color(1f, 0.32f, 0.38f);
        private static readonly Color Missing = new Color(1f, 1f, 1f, 0.25f);

        private readonly System.Collections.Generic.List<SpriteRenderer> dots = new System.Collections.Generic.List<SpriteRenderer>();
        private Shapes shapes;
        private SpriteRenderer back;

        public static AmmoDots Create(Transform magnet, Shapes shapes)
        {
            var root = new GameObject("Ammo dots").AddComponent<AmmoDots>();
            root.transform.SetParent(magnet, false);
            root.shapes = shapes;
            root.back = shapes.Box(root.transform, "Back", Vector2.zero, Vector2.one, Back, 6);
            return root;
        }

        public void Show(int count, int capacity)
        {
            gameObject.SetActive(true);
            while (dots.Count < capacity) dots.Add(shapes.Circle(transform, "Dot", Vector2.zero, Vector2.one * Size, Missing, 7));
            float width = capacity * Step + Edge;
            back.transform.localScale = new Vector3(width, BackHeight, 1f);

            // It slides along the edge of the screen, so every dot stays in view.
            float limit = PlayArea.HalfWidth - width * 0.5f;
            Vector3 place = transform.parent.position + Vector3.up * Height;
            place.x = Mathf.Clamp(place.x, -limit, limit);
            place.y = Mathf.Min(place.y, Top);
            transform.position = place;
            for (int i = 0; i < dots.Count; i++)
            {
                SpriteRenderer dot = dots[i];
                dot.enabled = i < capacity;
                dot.transform.localPosition = new Vector3((i - (capacity - 1) * 0.5f) * Step, 0f, 0f);
                dot.color = i >= count ? Missing : count == 1 ? Last : Full;
                float beat = count == 1 && i == 0 ? 1.15f + 0.2f * Mathf.Sin(Time.time * RedBeat) : 1f;
                dot.transform.localScale = new Vector3(Size * beat, Size * beat, 1f);
            }
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}

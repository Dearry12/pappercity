using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // While the magnet is empty, dots flow from it to the nearest ammo as a reminder to pick some up.
    public sealed class AmmoHint : MonoBehaviour
    {
        private const int DotCount = 4;
        private const float DotSize = 0.2f;
        private const float FlowSpeed = 1.4f;
        private const float StartGap = 0.8f;
        private const float Length = 1.6f;

        private static readonly Color HintColor = new Color(0.45f, 1f, 0.6f);

        private readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();

        public static AmmoHint Create(Shapes shapes)
        {
            var hint = new GameObject("Ammo hint").AddComponent<AmmoHint>();
            for (int i = 0; i < DotCount; i++)
            {
                hint.dots.Add(shapes.Circle(hint.transform, "Dot", Vector2.zero, Vector2.one * DotSize, HintColor, 25));
            }
            hint.Hide();
            return hint;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void PointToNearest(Vector2 from, IReadOnlyList<FallingItem> items)
        {
            FallingItem nearest = null;
            float best = float.MaxValue;
            foreach (FallingItem item in items)
            {
                if (!item.IsActiveAmmo) continue;
                float distance = Vector2.Distance(item.Position, from);
                if (distance >= best) continue;
                best = distance;
                nearest = item;
            }

            gameObject.SetActive(nearest != null);
            if (nearest == null) return;
            Vector2 direction = (nearest.Position - from).normalized;
            for (int i = 0; i < dots.Count; i++)
            {
                float flow = Mathf.Repeat(Time.time * FlowSpeed + (float)i / DotCount, 1f);
                dots[i].transform.position = from + direction * (StartGap + Length * flow);
                dots[i].color = new Color(HintColor.r, HintColor.g, HintColor.b, 1f - flow);
            }
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // What an aim mark means.
    // Single: one piece is enough. Ball: several pieces merge. Wound: all the metal goes, but it only hurts.
    // Waiting: hold a little longer. Danger: the magnet is empty, stay away.
    public enum AimState { Single, Ball, Wound, Waiting, Danger }

    // Aim marks on every hostile near the magnet. Only real targets get a dotted line, and the ball ring is larger.
    public sealed class AimMarkers : MonoBehaviour
    {
        private const int DotCount = 6;
        private const float DotSize = 0.13f;
        private const float RingSize = 1.1f;
        private const float BallDotSize = 0.22f;
        private const float BallRingSize = 1.8f;

        private static readonly Color SingleColor = new Color(1f, 0.85f, 0.3f);
        private static readonly Color BallColor = new Color(1f, 0.55f, 0.2f);
        private static readonly Color WoundColor = Color.white;
        private static readonly Color WaitingColor = new Color(1f, 1f, 1f, 0.45f);
        private static readonly Color DangerColor = new Color(1f, 0.3f, 0.3f);

        private readonly List<SpriteRenderer> rings = new List<SpriteRenderer>();
        private readonly List<SpriteRenderer> dots = new List<SpriteRenderer>();
        private Shapes shapes;
        private int usedRings;
        private int usedDots;

        public static AimMarkers Create(Shapes shapes)
        {
            var markers = new GameObject("Aim markers").AddComponent<AimMarkers>();
            markers.shapes = shapes;
            return markers;
        }

        public void Clear()
        {
            for (int i = 0; i < usedRings; i++) rings[i].enabled = false;
            for (int i = 0; i < usedDots; i++) dots[i].enabled = false;
            usedRings = 0;
            usedDots = 0;
        }

        public void Add(Vector2 from, Vector2 to, AimState state)
        {
            if (usedRings == rings.Count) rings.Add(shapes.AimRing(transform, "Ring", RingSize, WaitingColor, 15));
            Color color = ColorOf(state);
            bool isBall = state == AimState.Ball || state == AimState.Wound;
            Place(rings[usedRings++], to, color, isBall ? BallRingSize : RingSize);
            if (state == AimState.Waiting || state == AimState.Danger) return;

            for (int i = 1; i <= DotCount; i++)
            {
                if (usedDots == dots.Count) dots.Add(shapes.Circle(transform, "Dot", Vector2.zero, Vector2.one * DotSize, SingleColor, 15));
                Place(dots[usedDots++], Vector2.Lerp(from, to, i / (DotCount + 1f)), color, isBall ? BallDotSize : DotSize);
            }
        }

        private static Color ColorOf(AimState state)
        {
            switch (state)
            {
                case AimState.Single: return SingleColor;
                case AimState.Ball: return BallColor;
                case AimState.Wound: return WoundColor;
                case AimState.Danger: return DangerColor;
                default: return WaitingColor;
            }
        }

        private static void Place(SpriteRenderer mark, Vector2 position, Color color, float size)
        {
            mark.enabled = true;
            mark.transform.position = position;
            mark.color = color;
            mark.transform.localScale = new Vector3(size, size, 1f);
        }
    }
}

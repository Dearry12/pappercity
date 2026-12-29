using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // What a swing looks like: a meter under the magnet that fills up, a warm ring that spins fast when it is ready,
    // and pale copies of the magnet along its way.
    public sealed class SwingShow : MonoBehaviour
    {
        private const float BarWidth = 1.7f;
        private const float BarHeight = 0.17f;
        private const float BarEdge = 0.08f;
        private const float BarY = -1.05f;
        private const float ShownFrom = 0.12f;
        private const float GhostFrom = 0.25f;
        private const float GhostGap = 0.045f;
        private const float RingTurn = 200f;
        private const float RingGrow = 1.04f;

        private static readonly Color Back = new Color(0.16f, 0.11f, 0.25f, 0.7f);
        private static readonly Color Filling = new Color(0.56f, 0.94f, 1f);
        private static readonly Color Ready = new Color(1f, 0.62f, 0.2f);

        private SpriteRenderer back;
        private SpriteRenderer fill;
        private SpriteRenderer mark;
        private SpriteRenderer ring;
        private float nextGhostAt;

        public static SwingShow Create(Transform magnet, Shapes shapes)
        {
            var root = new GameObject("Swing");
            root.transform.SetParent(magnet, false);
            var show = root.AddComponent<SwingShow>();
            float markX = (SwingMeter.ReadyFrom - 0.5f) * BarWidth;
            show.back = shapes.Box(root.transform, "Back", new Vector2(0f, BarY), new Vector2(BarWidth + BarEdge, BarHeight + BarEdge), Back, 22);
            show.fill = shapes.Box(root.transform, "Fill", new Vector2(0f, BarY), Vector2.one, Filling, 23);
            show.mark = shapes.Box(root.transform, "Mark", new Vector2(markX, BarY), new Vector2(0.05f, BarHeight + BarEdge * 2f), Color.white, 24);
            show.ring = shapes.ReachRing(root.transform, "Ready", 1f, Ready, 7);
            show.Hide();
            return show;
        }

        public void Hide()
        {
            back.enabled = false;
            fill.enabled = false;
            mark.enabled = false;
            ring.enabled = false;
        }

        public void Show(SwingMeter swing, float reach, MagnetBody looks, PaperEffects effects)
        {
            bool isShown = swing.Charge > ShownFrom;
            back.enabled = isShown;
            fill.enabled = isShown;
            mark.enabled = isShown;
            fill.transform.localScale = new Vector3(BarWidth * swing.Charge, BarHeight, 1f);
            fill.transform.localPosition = new Vector3(BarWidth * (swing.Charge - 1f) * 0.5f, BarY, 0f);
            fill.color = swing.IsReady ? Ready : Filling;

            ring.enabled = swing.IsReady;
            ring.transform.localScale = new Vector3(reach * 2f * RingGrow, reach * 2f * RingGrow, 1f);
            ring.transform.Rotate(0f, 0f, -RingTurn * Time.deltaTime);

            if (swing.Charge < GhostFrom || Time.time < nextGhostAt) return;
            nextGhostAt = Time.time + GhostGap;
            effects.Ghost(looks.Picture, transform.position);
        }
    }
}

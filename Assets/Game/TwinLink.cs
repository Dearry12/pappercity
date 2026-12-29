using UnityEngine;

namespace PaperCityPanic.Game
{
    // The ribbon between two twin hostiles. When one falls asleep, the other one wakes it up again after a few seconds,
    // so both have to be asleep in that time. A small clock shows how long that still takes.
    public sealed class TwinLink : MonoBehaviour
    {
        // How far each twin hangs from the middle of the pair.
        public const float HalfGap = 0.95f * PlayArea.Scale;

        private const float DozeTime = 4f;
        private const int Parts = 9;
        private const float RibbonWidth = 0.14f;
        private const float RibbonEdge = 0.08f;
        private const float RibbonHang = 0.7f;
        private const float PartOverlap = 0.05f;
        private const float ClockHeight = 1.35f;
        private const float ClockSize = 0.62f;
        private const float HandLength = 0.24f;
        private const float HurryTime = 1.2f;

        private static readonly Color Ribbon = new Color(1f, 0.44f, 0.51f);
        private static readonly Color Edge = new Color(0.66f, 0.12f, 0.21f);
        private static readonly Color Face = new Color(1f, 0.97f, 0.92f);
        private static readonly Color Hurry = new Color(1f, 0.55f, 0.5f);
        private static readonly Color Ink = new Color(0.16f, 0.11f, 0.25f);

        private readonly SpriteRenderer[] ribbon = new SpriteRenderer[Parts];
        private readonly SpriteRenderer[] edges = new SpriteRenderer[Parts];
        private FallingItem first;
        private FallingItem second;
        private FallingItem dozing;
        private Transform clock;
        private Transform hand;
        private SpriteRenderer clockFace;
        private float left;

        public static void Tie(FallingItem first, FallingItem second, Shapes shapes)
        {
            var link = new GameObject("Twin link").AddComponent<TwinLink>();
            link.first = first;
            link.second = second;
            first.Twin = link;
            second.Twin = link;
            link.Build(shapes);
        }

        private void Build(Shapes shapes)
        {
            for (int i = 0; i < Parts; i++)
            {
                edges[i] = shapes.Box(transform, "Edge", Vector2.zero, Vector2.one, Edge, 8);
                ribbon[i] = shapes.Box(transform, "Ribbon", Vector2.zero, Vector2.one, Ribbon, 9);
            }
            clock = new GameObject("Clock").transform;
            clock.SetParent(transform, false);
            shapes.Circle(clock, "Rim", Vector2.zero, Vector2.one * (ClockSize + 0.12f), Ink, 14);
            clockFace = shapes.Circle(clock, "Face", Vector2.zero, Vector2.one * ClockSize, Face, 15);
            hand = new GameObject("Hand").transform;
            hand.SetParent(clock, false);
            shapes.Box(hand, "Line", new Vector2(0f, HandLength * 0.5f), new Vector2(0.07f, HandLength), Ink, 16);
            clock.gameObject.SetActive(false);
            Draw();
        }

        // Returns true when this twin only dozes, because the other one is still awake.
        public bool TryDoze(FallingItem twin)
        {
            FallingItem other = twin == first ? second : first;
            if (dozing != null || other == null || !other.IsActiveHostile) return false;
            dozing = twin;
            left = DozeTime;
            clock.gameObject.SetActive(true);
            return true;
        }

        // The other twin sleeps too, or it is gone. Nobody is left to wake the dozing one.
        public void Release()
        {
            FallingItem sleeper = dozing;
            dozing = null;
            first = null;
            second = null;
            Destroy(gameObject);
            if (sleeper != null) sleeper.SleepForGood();
        }

        private void Update()
        {
            if (first == null || second == null) return;
            if (dozing != null) CountDown();
            Draw();
        }

        private void CountDown()
        {
            left -= Time.deltaTime;
            clock.position = dozing.Position + Vector2.up * ClockHeight;
            hand.localRotation = Quaternion.Euler(0f, 0f, 360f * left / DozeTime);
            clockFace.color = left < HurryTime ? Hurry : Face;
            if (left > 0f) return;
            clock.gameObject.SetActive(false);
            FallingItem sleeper = dozing;
            dozing = null;
            sleeper.WakeUp();
        }

        // A hanging curve made of short straight pieces.
        private void Draw()
        {
            Vector2 from = first.Position;
            Vector2 to = second.Position;
            Vector2 low = (from + to) * 0.5f + Vector2.down * RibbonHang;
            Vector2 start = from;
            for (int i = 0; i < Parts; i++)
            {
                float t = (i + 1f) / Parts;
                Vector2 end = Vector2.Lerp(Vector2.Lerp(from, low, t), Vector2.Lerp(low, to, t), t);
                Place(edges[i].transform, start, end, RibbonWidth + RibbonEdge);
                Place(ribbon[i].transform, start, end, RibbonWidth);
                start = end;
            }
        }

        private static void Place(Transform part, Vector2 from, Vector2 to, float width)
        {
            Vector2 line = to - from;
            part.position = (from + to) * 0.5f;
            part.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg);
            part.localScale = new Vector3(line.magnitude + PartOverlap, width, 1f);
        }
    }
}

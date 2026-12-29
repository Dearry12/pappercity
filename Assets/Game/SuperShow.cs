using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The look of Super mode: a paper sunrise with slow rays covers the box, two paper suns turn behind the magnet,
    // a ring of coloured strips shows its reach, and the buildings bounce to the beat.
    // The colours change slowly and never flash. It cleans itself up when it is over.
    public sealed class SuperShow : MonoBehaviour
    {
        private const int SkyOrder = -19;
        private const int RayOrder = -18;
        private const int SunOrder = 6;
        private const int RingOrder = 8;
        private const float FadeIn = 5f;
        private const float FadeOut = 2.2f;
        private const int RayCount = 14;
        private const float RayAlpha = 0.32f;
        private const float RaySpeed = 0.16f;
        private const float Tiny = 0.0001f;
        private const float SunSpeed = 46f;
        private const float SmallSunSpeed = -34f;
        private const float RingSpeed = 52f;
        private const float BeatSpeed = 9f;
        private const float BeatSize = 0.045f;
        private const float BreathSpeed = 8f;
        private const float BreathSize = 0.03f;
        private const float WarningTime = 1.3f;
        private const float WarningSpeed = 9f;
        private const float DotGap = 0.05f;
        private const float DotFrom = 0.25f;

        // The ring picture is this many units wide.
        private const float RingPictureSize = 10f;

        private RoundController round;
        private SpriteRenderer sky;
        private Mesh rays;
        private SpriteRenderer sun;
        private SpriteRenderer smallSun;
        private SpriteRenderer ring;
        private static readonly int[] RayTriangles = { 0, 1, 2, 0, 2, 3 };

        private readonly List<Vector3> corners = new List<Vector3>();
        private readonly List<Color> colors = new List<Color>();
        private readonly List<int> triangles = new List<int>();
        private CityPart[] city;
        private Vector2 lastDot;
        private float nextDotAt;
        private float rayTurn;
        private float shown;

        public static void Create(RoundController round, GameArt art, Shapes shapes)
        {
            var show = new GameObject("Super show").AddComponent<SuperShow>();
            show.Build(round, art, shapes);
        }

        private void Build(RoundController owner, GameArt art, Shapes shapes)
        {
            round = owner;
            city = FindObjectsByType<CityPart>();
            sky = shapes.Picture(transform, "Sky", art.superSky, Vector2.zero, SkyOrder);
            sky.transform.localScale = Vector3.one * PlayArea.Scale;
            rays = new Mesh();
            shapes.Mesh(transform, "Rays", rays, RayOrder);
            sun = shapes.Picture(transform, "Sun", art.superSun, Vector2.zero, SunOrder);
            smallSun = shapes.Picture(transform, "Small sun", art.superSunSmall, Vector2.zero, SunOrder + 1);
            ring = shapes.Picture(transform, "Ring", art.superRing, Vector2.zero, RingOrder);
            lastDot = round.MagnetPosition;
            LateUpdate();
        }

        // Long paper strips that all start behind the magnet. They end at the edge of the box, so the room stays as it is.
        private void ShowRays(Vector2 at)
        {
            corners.Clear();
            colors.Clear();
            triangles.Clear();
            var color = new Color(1f, 0.85f, 0.45f, RayAlpha * shown);
            for (int i = 0; i < RayCount; i++)
            {
                float from = rayTurn + Mathf.PI * 2f * i / RayCount;
                float to = from + Mathf.PI / RayCount;
                float bend = NextCorner(at, from, to, out bool hasCorner);
                AddPoint(at, color);
                AddPoint(EdgeOfBox(at, from), color);
                AddPoint(EdgeOfBox(at, hasCorner ? bend : to), color);
                AddPoint(EdgeOfBox(at, to), color);
                int first = corners.Count - 4;
                foreach (int corner in RayTriangles) triangles.Add(first + corner);
            }
            rays.Clear();
            rays.SetVertices(corners);
            rays.SetColors(colors);
            rays.SetUVs(0, corners);
            rays.SetTriangles(triangles, 0);
        }

        private void AddPoint(Vector2 point, Color color)
        {
            corners.Add(point);
            colors.Add(color);
        }

        // Where a line from `at` leaves the box.
        private static Vector2 EdgeOfBox(Vector2 at, float angle)
        {
            var way = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            float across = Mathf.Abs(way.x) < Tiny ? float.MaxValue : (Mathf.Sign(way.x) * PlayArea.HalfWidth - at.x) / way.x;
            float up = Mathf.Abs(way.y) < Tiny ? float.MaxValue : (Mathf.Sign(way.y) * PlayArea.HalfHeight - at.y) / way.y;
            return at + way * Mathf.Min(across, up);
        }

        // A ray that covers a corner of the box needs that corner too, or it would end in a straight cut.
        private static float NextCorner(Vector2 at, float from, float to, out bool hasCorner)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = i < 2 ? PlayArea.HalfWidth : -PlayArea.HalfWidth;
                float y = i % 2 == 0 ? PlayArea.HalfHeight : -PlayArea.HalfHeight;
                float angle = Mathf.Atan2(y - at.y, x - at.x);
                float after = Mathf.Repeat(angle - from, Mathf.PI * 2f);
                if (after >= to - from) continue;
                hasCorner = true;
                return from + after;
            }
            hasCorner = false;
            return to;
        }

        private void LateUpdate()
        {
            if (round.IsPaused) return;
            SuperMeter super = round.Super;
            bool isOn = super.IsActive;
            shown = Mathf.MoveTowards(shown, isOn ? 1f : 0f, (isOn ? FadeIn : FadeOut) * Time.unscaledDeltaTime);
            if (!isOn && shown <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            float time = Time.unscaledTime;
            float motion = GameSettings.HasBigMoves ? 1f : 0f;
            Vector2 at = round.MagnetPosition;
            float turn = Time.unscaledDeltaTime * motion;
            sky.color = new Color(1f, 1f, 1f, shown);
            rayTurn += RaySpeed * turn;
            ShowRays(at);

            float breath = 1f + BreathSize * Mathf.Sin(time * BreathSpeed);
            ShowSun(sun, at, SunSpeed * turn, breath);
            ShowSun(smallSun, at, SmallSunSpeed * turn, breath);

            // In the last second, the ring fades in and out as a warning.
            float warning = isOn && super.TimeLeft < WarningTime ? 0.6f + 0.4f * Mathf.Cos((WarningTime - super.TimeLeft) * WarningSpeed) : 1f;
            ring.color = new Color(1f, 1f, 1f, shown * warning);
            ring.transform.position = at;
            ring.transform.localScale = Vector3.one * (round.SuperReach * 2f / RingPictureSize * Mathf.Lerp(0.6f, 1f, shown));
            ring.transform.Rotate(0f, 0f, RingSpeed * turn);

            for (int i = 0; i < city.Length; i++) city[i].Stretch(1f + BeatSize * shown * motion * Mathf.Sin(time * BeatSpeed + i * 1.1f));
            if (isOn) LeaveDots(at);
        }

        private void ShowSun(SpriteRenderer picture, Vector2 at, float turn, float breath)
        {
            picture.color = new Color(1f, 1f, 1f, shown);
            picture.transform.position = at;
            picture.transform.localScale = Vector3.one * (breath * shown);
            picture.transform.Rotate(0f, 0f, turn);
        }

        // Coloured paper dots stay behind when the magnet moves.
        private void LeaveDots(Vector2 at)
        {
            if (Time.time < nextDotAt || Vector2.Distance(at, lastDot) < DotFrom) return;
            nextDotAt = Time.time + DotGap;
            round.Effects.PartyDot(lastDot);
            lastDot = at;
        }

        private void OnDestroy()
        {
            Destroy(rays);
            foreach (CityPart part in city)
            {
                if (part != null) part.Stretch(1f);
            }
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // A boss on the screen: how it moves, its weak spot, its shield of needles, and its hit points in three colours.
    // The rules of the fight are in BossPlan.
    public sealed class BossActs : MonoBehaviour
    {
        // The highest place, where the whole boss and its bar fit below the cat bar.
        private const float TopRoom = 1.95f;
        private const float EnterSpeed = 2.4f;
        private const float TopSlack = 0.15f;
        private const float ReturnSpeed = 1.6f;
        private const float WallGap = 0.1f;
        private const float AimSoftness = 2f;
        private const float RingSize = 1.25f;
        private const float RingTurn = 80f;
        private const float RingBeat = 7f;
        private const int Needles = 6;
        private const float ShieldRadius = 1.75f;
        private const float ShieldTurn = 110f;
        private const float ShieldSpeed = 6f;
        private const float BarWidth = 2.4f;
        private const float BarHeight = 0.18f;
        private const float BarEdge = 0.08f;
        private const float BarAbove = 0.2f;
        private const float BarTop = PlayArea.HalfHeight - 1.75f;
        private const float StretchSpeed = 5f;
        private const float OpenWidth = 1.28f;
        private const float DizzyTurn = 220f;
        private const float SweepSlide = 2.6f;
        private const float SweepGap = 0.09f;
        private const float FallenTurn = 74f;
        private const float FallenSpeed = 420f;

        private static readonly Color Gold = new Color(1f, 0.82f, 0.4f);
        private static readonly Color GoldLight = new Color(1f, 0.82f, 0.4f, 0.35f);
        private static readonly Color BarBack = new Color(0.16f, 0.11f, 0.25f, 0.8f);

        // The first part is green, the last one red.
        private static readonly Color[] PartColors = { new Color(0.24f, 0.79f, 0.61f), new Color(1f, 0.82f, 0.4f), new Color(0.94f, 0.22f, 0.3f) };

        private readonly SpriteRenderer[] parts = new SpriteRenderer[BossPlan.Parts];
        private readonly Transform[] stars = new Transform[3];
        private RoundController round;
        private ItemDefinition definition;
        private GameArt art;
        private BossPlan plan;
        private Transform ring;
        private Transform light;
        private Transform shield;
        private Transform bar;
        private float direction;
        private float shieldSize;
        private float height;
        private float top;
        private bool hasEntered;
        private Transform star;
        private int fullHitPoints;
        private float nextDustAt;

        // How much wider the picture gets, for scissors that open.
        public float Stretch { get; private set; } = 1f;
        public bool IsWeak => plan.IsWeak;

        // The rake gets hit by its own handle, and tips over.
        public float Turn { get; private set; }

        // It shows its hurt face while it is stuck or dizzy.
        public bool IsDazed => plan.IsWeak && plan.Move != BossMove.Open;
        public bool DropsMinions => plan.DropsMinions;

        public static BossActs Create(FallingItem item, int fullHitPoints, RoundController round, GameArt art, Shapes shapes)
        {
            var acts = item.gameObject.AddComponent<BossActs>();
            acts.round = round;
            acts.art = art;
            acts.definition = item.Definition;
            acts.fullHitPoints = fullHitPoints;
            acts.plan = new BossPlan(item.Definition.boss, fullHitPoints);
            acts.direction = Random.value < 0.5f ? -1f : 1f;
            acts.height = item.Definition.pictures[0].bounds.extents.y;
            acts.top = PlayArea.HalfHeight - TopRoom - acts.height;
            acts.Build(shapes);
            return acts;
        }

        private void Build(Shapes shapes)
        {
            light = shapes.Circle(transform, "Weak light", definition.weakSpot, Vector2.one * RingSize, GoldLight, 14).transform;
            ring = shapes.AimRing(transform, "Weak spot", RingSize, Gold, 15).transform;
            ring.localPosition = definition.weakSpot;
            star = shapes.Picture(transform, "Weak star", art.fxStar, definition.weakSpot, 16).transform;
            for (int i = 0; i < stars.Length; i++) stars[i] = shapes.Picture(transform, "Dizzy star", art.fxStar, Vector2.zero, 15).transform;

            shield = new GameObject("Shield").transform;
            shield.SetParent(transform, false);
            if (definition.boss == BossKind.Cushion)
            {
                for (int i = 0; i < Needles; i++)
                {
                    float angle = 360f * i / Needles;
                    Vector2 place = Quaternion.Euler(0f, 0f, angle) * Vector2.up * ShieldRadius;
                    Transform needle = shapes.Picture(shield, "Needle", definition.minion.pictures[0], place, 11).transform;
                    needle.localRotation = Quaternion.Euler(0f, 0f, angle + 180f);
                    needle.localScale = Vector3.one * 0.8f;
                }
            }
            bar = new GameObject("Boss hit points").transform;
            bar.SetParent(transform, false);
            shapes.Box(bar, "Back", Vector2.zero, new Vector2(BarWidth + BarEdge, BarHeight + BarEdge), BarBack, 12);
            for (int i = 0; i < parts.Length; i++) parts[i] = shapes.Box(bar, "Part", Vector2.zero, Vector2.one, PartColors[i], 13);
            ShowHitPoints(fullHitPoints);
            Show();
        }

        public int Strength(int power)
        {
            return plan.Strength(power);
        }

        public int HitPointsAfter(int hitPoints, int damage)
        {
            return plan.HitPointsAfter(hitPoints, damage);
        }

        // The green third empties first, from its right end.
        public void ShowHitPoints(int hitPoints)
        {
            float width = BarWidth / BossPlan.Parts;
            for (int i = 0; i < parts.Length; i++)
            {
                int below = BossPlan.Parts - 1 - i;
                float fill = Mathf.Clamp01((float)hitPoints * BossPlan.Parts / fullHitPoints - below);
                float left = (below - BossPlan.Parts * 0.5f) * width;
                float shown = (width - BarEdge * 0.5f) * fill;
                parts[i].transform.localPosition = new Vector3(left + BarEdge * 0.25f + shown * 0.5f, 0f, 0f);
                parts[i].transform.localScale = new Vector3(shown, BarHeight, 1f);
            }
            if (plan.ShowHitPoints(hitPoints)) round.BossChangedPart(transform.position);
        }

        // Returns false when it is on its way up already, so one landing counts once.
        public bool TryLand()
        {
            return plan.TryLand();
        }

        public void Push()
        {
            plan.Push();
        }

        // The speed for the next step of the physics. fallSpeed: after everything that slows it down.
        public Vector2 Steer(Vector2 position, float fallSpeed)
        {
            // It comes in from the top at a normal pace. Only then the fight starts.
            hasEntered |= position.y <= top;
            if (!hasEntered) return Vector2.down * EnterSpeed;
            if (plan.Tick(Time.fixedDeltaTime, position.y >= top))
            {
                if (plan.IsWeak) round.BossIsWeak();
                else if (plan.Move == BossMove.Dive) round.Play(SoundId.Dive);
                else if (plan.Move == BossMove.Sweep) round.BossSweeps();
                if (plan.IsWeak && definition.boss == BossKind.Rake) round.Play(SoundId.BallHit);
            }
            float limit = PlayArea.HalfWidth - definition.size.x * 0.5f - WallGap;
            if (plan.Move == BossMove.Aim) direction = Mathf.Clamp((round.MagnetPosition.x - position.x) * AimSoftness, -1f, 1f);
            else if (Mathf.Abs(position.x) >= limit) direction = -Mathf.Sign(position.x);
            else if (Mathf.Abs(direction) < 1f) direction = direction < 0f ? -1f : 1f;
            Sweep();
            plan.Velocity(fallSpeed, direction, out float sideways, out float down);
            if (position.y >= top && down < 0f) down = 0f;
            // A hard hit can push it up behind the cat bar. It comes back right away.
            if (position.y > top + TopSlack) down = Mathf.Max(down, ReturnSpeed);
            return new Vector2(sideways + round.Drift / PlayArea.Scale, -down) * PlayArea.Scale;
        }

        // The metal on the roofs slides along with the rake, in a cloud of dust.
        private void Sweep()
        {
            bool isSweeping = plan.Move == BossMove.Sweep;
            round.BossSlide = isSweeping ? direction * SweepSlide : 0f;
            if (!isSweeping || Time.time < nextDustAt) return;
            nextDustAt = Time.time + SweepGap;
            round.Effects.Dust(new Vector2(Random.Range(-1f, 1f) * PlayArea.AmmoHalfWidth, PlayArea.RoofHeight), direction);
        }

        private void Update()
        {
            Show();
        }

        private void Show()
        {
            bool isWeak = plan.IsWeak;
            ring.gameObject.SetActive(isWeak);
            light.gameObject.SetActive(isWeak);
            star.gameObject.SetActive(isWeak);
            float beat = 1f + 0.12f * Mathf.Sin(Time.time * RingBeat);
            ring.Rotate(0f, 0f, RingTurn * Time.deltaTime);
            light.localScale = Vector3.one * (RingSize * beat);
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i].gameObject.SetActive(IsDazed);
                float angle = (Time.time * DizzyTurn + 360f * i / stars.Length) * Mathf.Deg2Rad;
                stars[i].localPosition = new Vector3(Mathf.Cos(angle) * 0.8f, height * 0.75f + Mathf.Sin(angle) * 0.22f, 0f);
            }
            float wanted = plan.Move == BossMove.Open ? OpenWidth : 1f;
            Stretch = Mathf.MoveTowards(Stretch, wanted, StretchSpeed * Time.deltaTime);
            shieldSize = Mathf.MoveTowards(shieldSize, plan.IsShielded ? 1f : 0f, ShieldSpeed * Time.deltaTime);
            shield.localScale = Vector3.one * shieldSize;
            shield.Rotate(0f, 0f, ShieldTurn * Time.deltaTime);
            Turn = Mathf.MoveTowards(Turn, IsDazed && definition.boss == BossKind.Rake ? FallenTurn : 0f, FallenSpeed * Time.deltaTime);
        }

        // The bar stays level, and never slips behind the top of the screen.
        private void LateUpdate()
        {
            Vector3 place = transform.position + Vector3.up * (height + BarAbove);
            place.y = Mathf.Min(place.y, BarTop);
            bar.SetPositionAndRotation(place, Quaternion.identity);
        }

        // Asleep: only the picture stays for a moment.
        public void Hide()
        {
            round.BossSlide = 0f;
            foreach (Transform part in stars) Destroy(part.gameObject);
            Destroy(star.gameObject);
            Destroy(ring.gameObject);
            Destroy(light.gameObject);
            Destroy(shield.gameObject);
            Destroy(bar.gameObject);
            Destroy(this);
        }
    }
}

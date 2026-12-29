using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PaperCityPanic.Game
{
    // Hold and drag: the magnet follows the thumb, its circle grows, and the metal inside sticks to both poles.
    // Let go: thin hostiles get one piece, thick ones get a ball of several. A sting on the magnet's body costs power.
    public sealed class Magnet : MonoBehaviour
    {
        private const float BodyRadius = 0.5f;
        private const float ThrowKick = 0.22f;
        private const float HurtTime = 0.5f;
        private const float StickPitchStep = 0.07f;
        private const float StickKick = 0.1f;
        private const float ShoutTime = 0.25f;
        private const float FearDistance = 1.25f;
        private const float PullDotGap = 0.05f;
        private const float DizzyGap = 0.05f;
        private const float CircleTurn = 150f;
        private const float SuperShoutTime = 0.9f;

        private readonly List<FallingItem> targets = new List<FallingItem>();
        private readonly List<int> powers = new List<int>();
        private readonly List<int> hitPoints = new List<int>();
        private readonly Queue<(FallingItem Target, int AmmoCount)> volley = new Queue<(FallingItem, int)>();
        private readonly List<FallingItem> passengers = new List<FallingItem>();

        private RoundController round;
        private GameTuning tuning;
        private CardBook cards;
        private Camera view;
        private Rigidbody2D body;
        private AimMarkers markers;
        private AmmoHint hint;
        private ReachRing ring;
        private MagnetBody looks;
        private AmmoClump clump;
        private MagnetPower power;
        private SwingMeter swing;
        private SwingShow swingShow;
        private AmmoDots dots;
        private Vector2 target;
        private bool isPulling;
        private bool isPressOnButton;
        private bool isFirstShot;
        private bool isSwingThrow;
        private bool wasSuper;
        private int returnsLeft;
        private float nextShotAt;
        private float nextStickAt;
        private float charge;
        private float hurtUntil;
        private float shoutUntil;
        private float nextEffectAt;

        public static Magnet Create(Vector2 position, RoundController round, GameTuning tuning, CardBook cards, MagnetLook look, Shapes shapes, Camera view)
        {
            var root = new GameObject("Magnet") { layer = GameLayers.Magnet };
            root.transform.position = position;
            var magnet = root.AddComponent<Magnet>();
            magnet.Setup(position, round, tuning, cards, look, shapes, view);
            return magnet;
        }

        private void Setup(Vector2 position, RoundController owner, GameTuning gameTuning, CardBook cardBook, MagnetLook look, Shapes shapes, Camera camera)
        {
            round = owner;
            tuning = gameTuning;
            cards = cardBook;
            view = camera;
            target = position;
            swing = new SwingMeter(PlayArea.Scale);
            power = new MagnetPower(gameTuning.safeTime, gameTuning.recoverTime, gameTuning.stunTime);
            markers = AimMarkers.Create(shapes);
            hint = AmmoHint.Create(shapes);
            ring = ReachRing.Create(transform, FullReach, shapes);
            clump = new AmmoClump(transform, gameTuning);

            body = gameObject.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            var touchArea = gameObject.AddComponent<CircleCollider2D>();
            touchArea.isTrigger = true;
            touchArea.radius = BodyRadius;
            swingShow = SwingShow.Create(transform, shapes);
            dots = AmmoDots.Create(transform, shapes);
            looks = MagnetBody.Create(transform, look, shapes);
        }

        private bool IsSuper => round.Super.IsActive;

        // A swing reaches a little further.
        private float FullReach => IsSuper ? round.SuperReach : tuning.reach * cards.ReachScale * round.Challenge.ReachScale * power.ReachScale * (swing.IsReady ? SwingMeter.ReachScale : 1f);
        private float Reach => IsSuper ? FullReach : MagnetRules.ChargedReach(FullReach, tuning.tapShare, charge);
        private int Capacity => round.Challenge.Capacity(tuning.capacity + cards.ExtraCapacity);

        private void Update()
        {
            if (round.IsPaused) return;
            power.Tick(Time.deltaTime);
            if (IsSuper != wasSuper) SwitchSuper();
            round.MetalHeld = clump.Count;
            round.MagnetPosition = body.position;
            round.MagnetReach = isPulling ? Reach : 0f;
            if (!IsSuper && !cards.HasShield && clump.IsCutBy(round.Items)) clump.Drop(tuning.dropOnHit);
            if (!IsSuper && !cards.HasShield && clump.IsRobbed(round.Items)) round.MetalWasStolen(clump.Point);

            bool isPressed = ReadPress() && !power.IsStunned;
            if (IsSuper)
            {
                PlaySuper();
                return;
            }
            swing.Tick(Time.deltaTime, body.position.x, body.position.y, isPulling && isPressed && clump.Count > 0);
            FindTargets();
            List<Throw> plan = PlanThrows();
            round.Guide.Tick(isPulling && isPressed, HasShot(plan), clump.Count);
            if (isPulling && !isPressed && !power.IsStunned) QueueThrows(plan);
            isPulling = isPressed;
            charge = isPulling ? Mathf.Min(1f, charge + Time.deltaTime / tuning.chargeTime) : 0f;

            swingShow.Show(swing, Reach, looks, round.Effects);
            ring.Show(power, FullReach, Reach, isPulling, clump.Count == 0, round.Guide.IsReleaseTime);
            if (power.IsStunned) dots.Hide();
            else dots.Show(clump.Count, Capacity);
            ShowAim(plan);
            ShowHint();
            ShowLooks();
        }

        // Nothing is thrown in Super mode: the magnet catches metal all by itself, and the circle does the rest.
        private void PlaySuper()
        {
            isPulling = true;
            charge = 1f;
            round.Guide.Tick(false, false, clump.Count);
            clump.Circle(Time.time * CircleTurn);
            markers.Clear();
            hint.Hide();
            dots.Hide();
            looks.Show(MoodNow(), false);
        }

        private void SwitchSuper()
        {
            wasSuper = IsSuper;
            volley.Clear();
            swing.Reset();
            swingShow.Hide();
            ring.gameObject.SetActive(!wasSuper);
            isPulling = false;
            charge = 0f;
            if (wasSuper)
            {
                power.Restore();
                looks.Jump();
                shoutUntil = Time.time + SuperShoutTime;
                return;
            }
            clump.Settle();
            power.MakeSafe(tuning.superSafeTime);
        }

        // A touch that starts on a button does not move the magnet.
        private bool ReadPress()
        {
            Pointer pointer = Pointer.current;
            if (pointer == null || !round.IsPlaying || !pointer.press.isPressed) return false;

            Vector2 screen = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame) isPressOnButton = round.IsOverButton(screen);
            if (isPressOnButton) return false;
            if (power.IsStunned) return true;

            Vector2 position = view.ScreenToWorldPoint(screen);
            // On a touch screen the magnet sits above the thumb, so it stays visible.
            if (pointer is Touchscreen) position.y += tuning.fingerOffset;
            target = PlayArea.ClampMagnet(position);
            return true;
        }

        // Hostiles inside the circle in any direction, nearest to the city first.
        // aimGrace: a hostile whose edge is almost inside still counts, so the timing is not too tight.
        private void FindTargets()
        {
            targets.Clear();
            foreach (FallingItem item in round.Items)
            {
                if (!item.IsActiveHostile || item.HitPointsAfterShots <= 0) continue;
                if (item.DistanceFrom(body.position) <= Reach + tuning.aimGrace) targets.Add(item);
            }
            targets.Sort((a, b) => a.Position.y.CompareTo(b.Position.y));
        }

        private void ShowAim(List<Throw> plan)
        {
            markers.Clear();
            if (!isPulling) return;

            Vector2 from = transform.position;
            foreach (FallingItem item in round.Items)
            {
                if (!item.IsActiveHostile || item.HitPointsAfterShots <= 0) continue;
                if (item.DistanceFrom(from) > FullReach + tuning.aimGrace) continue;
                markers.Add(from, item.transform.TransformPoint(item.AimOffset(from)), AimStateOf(targets.IndexOf(item), plan));
            }
        }

        private AimState AimStateOf(int target, List<Throw> plan)
        {
            if (clump.Count == 0) return AimState.Danger;
            foreach (Throw next in plan)
            {
                if (next.Target != target) continue;
                if (!next.IsEnough) return AimState.Wound;
                return next.IsBall ? AimState.Ball : AimState.Single;
            }
            return AimState.Waiting;
        }

        private void ShowHint()
        {
            if (clump.Count == 0 && round.IsPlaying && !power.IsStunned) hint.PointToNearest(transform.position, round.Items);
            else hint.Hide();
        }

        private List<Throw> PlanThrows()
        {
            clump.ReadPowers(powers);
            if (swing.IsReady)
            {
                for (int i = 0; i < powers.Count; i++) powers[i] *= SwingMeter.Strength;
            }
            hitPoints.Clear();
            foreach (FallingItem hostile in targets) hitPoints.Add(EffectiveHitPoints(hostile));
            return VolleyPlanner.Plan(powers, hitPoints, cards.FirstShotBonus);
        }

        // Letting go now puts something to sleep, or the magnet cannot carry more for a tough one.
        private bool HasShot(List<Throw> plan)
        {
            foreach (Throw next in plan)
            {
                if (next.IsEnough) return true;
            }
            return plan.Count > 0 && clump.Count >= Capacity;
        }

        private void QueueThrows(List<Throw> plan)
        {
            if (plan.Count > 0) round.Guide.Thrown();
            volley.Clear();
            isFirstShot = true;
            isSwingThrow = swing.IsReady && plan.Count > 0;
            swing.Reset();
            if (isSwingThrow) round.SwingThrown();
            returnsLeft = cards.ReturningPieces;
            foreach (Throw next in plan) volley.Enqueue((targets[next.Target], next.AmmoCount));
        }

        // A ruler aimed at its end needs only half the metal, and closed shears need twice as much.
        // One piece is enough to knock a stolen one out of the way.
        private int EffectiveHitPoints(FallingItem hostile)
        {
            if (hostile.IsShielded) return 1;
            return HitRules.PowerNeeded(hostile.HitPointsAfterShots, hostile.DamageFrom(100, hostile.AimOffset(body.position).x));
        }

        private void ShowLooks()
        {
            looks.Show(MoodNow(), power.IsSafe);
            if (Time.time < nextEffectAt) return;
            if (power.IsStunned)
            {
                nextEffectAt = Time.time + DizzyGap;
                round.Effects.Dizzy(clump.Point);
            }
            else if (isPulling && clump.Count < Capacity)
            {
                nextEffectAt = Time.time + PullDotGap;
                round.Effects.Pull(transform, clump.Point, Reach);
            }
        }

        // The most urgent feeling wins.
        private MagnetMood MoodNow()
        {
            if (round.IsOver) return round.IsWon ? MagnetMood.Happy : MagnetMood.Hurt;
            if (IsSuper) return Time.time < shoutUntil ? MagnetMood.Shout : MagnetMood.Happy;
            if (power.IsStunned) return MagnetMood.Stunned;
            if (Time.time < hurtUntil) return MagnetMood.Hurt;
            if (Time.time < shoutUntil) return MagnetMood.Shout;
            if (round.IsCheering) return MagnetMood.Happy;
            if (IsHostileClose()) return MagnetMood.Scared;
            if (clump.Count == 0) return MagnetMood.Empty;
            if (!isPulling) return MagnetMood.Normal;
            return clump.Count >= Capacity ? MagnetMood.Strain : MagnetMood.Pull;
        }

        private bool IsHostileClose()
        {
            foreach (FallingItem item in round.Items)
            {
                if (item.IsActiveHostile && item.DistanceFrom(body.position) < FearDistance) return true;
            }
            return false;
        }

        private void FixedUpdate()
        {
            if (power.IsStunned) return;
            float speed = MagnetRules.FollowSpeed(tuning.followSpeed, clump.Weight, tuning.slowPerWeight);
            body.MovePosition(Vector2.MoveTowards(body.position, target, speed * Time.fixedDeltaTime));
            FireNext();
            if (isPulling) PullAmmo();
        }

        // One throw per hostile, one after another, so it feels like a volley.
        private void FireNext()
        {
            if (Time.time < nextShotAt) return;
            while (volley.Count > 0 && clump.Count > 0)
            {
                (FallingItem hostile, int ammoCount) = volley.Dequeue();
                if (hostile == null || !hostile.IsActiveHostile) continue;

                FallingItem ammo = clump.TakeOuter();
                passengers.Clear();
                while (passengers.Count < ammoCount - 1 && clump.Count > 0) passengers.Add(clump.TakeOuter());
                int bonus = isFirstShot ? cards.FirstShotBonus : 0;
                isFirstShot = false;
                ammo.ShootAt(hostile, body.position, passengers, isSwingThrow ? SwingMeter.Strength : 1, bonus, cards.Bounces, returnsLeft > 0);
                returnsLeft--;
                nextShotAt = Time.time + tuning.shotInterval;
                round.Play(SoundId.Throw);
                looks.Kick(ThrowKick);
                shoutUntil = Time.time + ShoutTime;
                round.Effects.Thrown(clump.Point);
                return;
            }
            volley.Clear();
        }

        // Metal sticks one piece at a time, so a quick tap only gives a small clump.
        private void PullAmmo()
        {
            Vector2 point = clump.Point;
            foreach (FallingItem item in round.Items)
            {
                if (clump.Count >= Capacity) return;
                if (!item.CanBeGrabbed) continue;

                float distance = Vector2.Distance(item.Position, body.position);
                if (clump.IsNear(item.Position))
                {
                    if (Time.time < nextStickAt) continue;
                    clump.Add(item);
                    round.MetalPickedUp();
                    looks.Kick(StickKick);
                    round.Effects.Stick(item.transform.position);
                    round.Play(SoundId.Stick, 1f + clump.Count * StickPitchStep);
                    nextStickAt = Time.time + tuning.stickInterval;
                }
                else if (item.IsCalled) item.ReturnTo(point);
                else if (distance < Reach) item.PullTowards(point, MagnetRules.PullStrength(distance, Reach));
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (IsSuper || !round.IsPlaying || !other.TryGetComponent(out FallingItem hostile) || !hostile.IsActiveHostile) return;
            if (!power.TryHit()) return;

            round.MagnetWasHit(power.IsStunned, other.ClosestPoint(body.position));
            hurtUntil = Time.time + HurtTime;
            volley.Clear();
            if (power.IsStunned) clump.Drop(clump.Count);
            else if (!cards.HasShield) clump.Drop(tuning.dropOnHit);
        }
    }
}

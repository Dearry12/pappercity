using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // One thing dropped by the cat or placed by the city, ammo or hostile.
    public sealed class FallingItem : MonoBehaviour
    {
        private enum State { Falling, Held, Flying, Carried, Dozing, Leaving }

        private const float LeaveTime = 0.8f;
        private const float PunchTime = 0.24f;
        private const float PunchSize = 0.24f;
        private const float PainTime = 0.55f;
        private const float PainShake = 13f;
        private const float PainShakeSpeed = 48f;
        private const float StickSpeed = 22f;
        private const float RegrabDelay = 1f;
        private const float ScatterCenter = 0.4f;
        private const float BallSpacing = 0.22f;
        private const float SlowFall = 0.4f;
        private const float LeverReach = 0.85f;
        private const float BarHeight = 0.1f;
        private const float BarEdge = 0.06f;
        private const float BarTopMargin = 1.5f * PlayArea.Scale;
        private const float MinBarWidth = 0.7f;
        private const float MaxBarWidth = 1.4f;
        private const float LeanPerSpeed = 9f / PlayArea.Scale;
        private const float LeanFollow = 10f;
        private const float DiveShake = 0.05f;
        private const float DiveShakeSpeed = 60f;
        private const float WallGap = 0.1f;
        private const float AimSoftness = 2f;
        private const float NormalTrail = 0.34f;
        private const float SwingTrail = 0.75f;
        private const float FlyAwaySpeed = 8f;
        private const float FlyAwaySpin = 520f;
        private const float MagicStay = 10f;
        private const float MagicWarning = 2.5f;
        private const float MagicGlow = 1.25f;
        private const float MagicGlowTurn = 70f;
        private const int SpringBounces = 5;
        private const float SpringRange = 7f;
        private const float VanishTime = 0.12f;
        private const float DrowsyGap = 0.7f;
        private const float RipPitch = 1.6f;
        private const int BarFrom = 20;
        private const float DozeFall = 0.9f * PlayArea.Scale;
        private const float LooseSize = 1.28f;
        private const float LooseGrow = 4f;
        private const float GlowSize = 1.25f;
        private const float GlowBeat = 0.18f;
        private const float GlowSpeed = 5f;
        private const float DriftChange = 7f;
        private const float SlideChange = 16f;

        private const float OpenStarSize = 0.75f;
        private const float OpenBeat = 9f;

        private static readonly Vector2 OpenSpot = new Vector2(0f, 0.75f);
        private static readonly Color MagicColor = new Color(1f, 0.82f, 0.4f);
        private static readonly Color HurtColor = new Color(1f, 0.6f, 0.6f);
        private static readonly Color BarBackColor = new Color(0.16f, 0.11f, 0.25f, 0.7f);
        private static readonly Color BarColor = new Color(0.4f, 1f, 0.55f);

        private RoundController round;
        private GameTuning tuning;
        private Rigidbody2D body;
        private Collider2D shapeCollider;
        private SpriteRenderer visual;
        private TrailRenderer trail;
        private Sprite calmPicture;
        private Transform bar;
        private Transform barBack;
        private PaperBands bands;
        private BossActs boss;
        private ClawLoot claw;
        private SpriteRenderer openStar;
        private State state;
        private int hitPoints;
        private int fullHitPoints;
        private int reservedDamage;
        private float bornAt;
        private float direction;
        private float lean;
        private bool isDiving;
        private float grabbableAt;
        private float calledUntil;
        private float touchableAt;
        private float returningUntil;
        private float slowUntil;
        private float drowsyUntil;
        private float nextDrowsyAt;
        private float flashUntil;
        private float painUntil;
        private float leaveLeft;
        private float nextMinionAt;

        private Vector2 slot;
        private Quaternion slotRotation;

        // Only used by flying ammo. passengers: the other pieces merged with it into a ball.
        private readonly List<FallingItem> passengers = new List<FallingItem>();
        private FallingItem target;
        private Vector2 aimOffset;
        private float shotFromX;
        private int shotPower;
        private int promisedDamage;
        private int bouncesLeft;
        private int springsLeft;
        private SpriteRenderer glow;
        private SpriteRenderer rim;
        private SpriteRenderer shine;
        private float looseSize = 1f;
        private float leavesAt;
        private bool isSpent;
        private bool comesBack;
        private bool isSwing;
        private FallingItem justHit;
        private float flyingUntil;
        private bool isDrifting;
        private bool hasBouncedUp;

        public ItemDefinition Definition { get; private set; }

        // The power of this piece of metal. Magnet power makes all metal stronger.
        public int Power => Definition.power + round.ExtraPower;
        public int FullHitPoints => fullHitPoints;
        public bool IsCalled => Time.time < calledUntil;
        public Vector2 Position => body.position;
        public float HalfWidth => Definition.size.x * 0.5f;

        // The distance to the nearest edge of this item, not to its middle.
        public float DistanceFrom(Vector2 point)
        {
            return Vector2.Distance(shapeCollider.ClosestPoint(point), point);
        }

        // The hit points left once every shot already on its way has landed.
        public int HitPointsAfterShots => hitPoints - reservedDamage;
        public bool IsActiveHostile => Definition.IsHostile && state != State.Leaving && state != State.Dozing;

        // The ribbon to its twin, or null.
        public TwinLink Twin { get; set; }

        // A garden claw that has not had its turn yet.
        public bool CanSteal => claw != null && claw.CanSteal && IsActiveHostile;

        // The stolen metal stops the next throw, whatever its size.
        public bool IsShielded => claw != null && claw.IsShielded;
        private bool IsOpen => Definition.openPicture != null && ShearsBeat.IsOpen(Time.time - bornAt);
        public bool IsMagic => Definition.magic != MagicKind.None;
        public bool IsActiveAmmo => !Definition.IsHostile && state != State.Leaving;
        public bool CanBeGrabbed => !Definition.IsHostile && state == State.Falling && Time.time >= grabbableAt;

        public static FallingItem Create(ItemDefinition definition, Vector2 position, Vector2 velocity, RoundController round, GameTuning tuning, Shapes shapes)
        {
            var root = new GameObject(definition.name);
            root.transform.position = position;
            var item = root.AddComponent<FallingItem>();
            item.Setup(definition, round, tuning, shapes);
            item.body.linearVelocity = velocity;
            return item;
        }

        private void Setup(ItemDefinition definition, RoundController owner, GameTuning gameTuning, Shapes shapes)
        {
            Definition = definition;
            round = owner;
            tuning = gameTuning;
            fullHitPoints = round.HitPointsOf(definition);
            hitPoints = fullHitPoints;
            bornAt = Time.time;
            direction = Random.value < 0.5f ? -1f : 1f;

            int look = Random.Range(0, definition.pictures.Length);
            calmPicture = definition.pictures[look];
            visual = shapes.Picture(transform, "Picture", calmPicture, Vector2.zero, 10);
            if (!definition.IsHostile) trail = shapes.Trail(transform);
            if (definition.rims.Length > look) AddShine(definition.rims[look], shapes);
            if (IsMagic) glow = shapes.AimRing(transform, "Glow", MagicGlow, MagicColor, 9);
            leavesAt = Time.time + MagicStay;
            if (definition.shape == ItemShape.Circle)
            {
                var circle = gameObject.AddComponent<CircleCollider2D>();
                circle.radius = definition.size.x * 0.5f;
                shapeCollider = circle;
            }
            else
            {
                var box = gameObject.AddComponent<BoxCollider2D>();
                box.size = definition.size;
                shapeCollider = box;
            }

            if (definition.isThief) claw = ClawLoot.Create(this, shapes);
            if (definition.openPicture != null) openStar = shapes.Picture(transform, "Open star", round.Art.fxStar, OpenSpot, 16);
            nextMinionAt = Time.time + definition.minionInterval;
            if (definition.boss != BossKind.None) boss = BossActs.Create(this, fullHitPoints, round, round.Art, shapes);
            else if (definition.bands.Length > 0) bands = new PaperBands(visual.transform, definition.bands, round.PaperBandPictures, hitPoints, shapes);
            else if (definition.IsHostile && fullHitPoints >= BarFrom)
            {
                barBack = shapes.Box(transform, "Hit points back", Vector2.zero, Vector2.one, BarBackColor, 12).transform;
                bar = shapes.Box(transform, "Hit points", Vector2.zero, Vector2.one, BarColor, 13).transform;
            }

            body = gameObject.AddComponent<Rigidbody2D>();
            body.mass = definition.weight;
            body.gravityScale = PlayArea.Scale;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.angularVelocity = Random.Range(-definition.maxSpin, definition.maxSpin);
            body.freezeRotation = definition.maxSpin <= 0f;
            gameObject.layer = definition.IsHostile ? GameLayers.Hostile : GameLayers.LooseAmmo;
        }

        private void Update()
        {
            if (state == State.Held || state == State.Carried) MoveToSlot();
            if (state == State.Leaving) UpdateLeaving();
            else if (state == State.Dozing) ShowDrowsy();
            else
            {
                ShowOpen();
                ShowHurt();
                ShowLoose();
                ShowPattern();
                ShowMagic();
                ShowDrowsy();
            }
        }

        // Metal that can be picked up is larger, with a white edge and a warm glow.
        private void AddShine(Sprite edge, Shapes shapes)
        {
            rim = shapes.Picture(visual.transform, "Edge", edge, Vector2.zero, 9);
            shine = shapes.Picture(transform, "Glow", round.Art.fxGlow, Vector2.zero, 8);
        }

        private void ShowLoose()
        {
            if (rim == null) return;
            bool isLoose = state == State.Falling;
            rim.enabled = isLoose;
            shine.enabled = isLoose;
            looseSize = Mathf.MoveTowards(looseSize, isLoose ? LooseSize : 1f, LooseGrow * Time.deltaTime);
            visual.transform.localScale = Vector3.one * looseSize;
            shine.transform.localScale = Vector3.one * (GlowSize + GlowBeat * Mathf.Sin((Time.time - bornAt) * GlowSpeed));
        }

        // Shears that open show a star: now metal hits twice as hard.
        private void ShowOpen()
        {
            if (openStar == null) return;
            bool isOpen = IsOpen;
            calmPicture = isOpen ? Definition.openPicture : Definition.pictures[0];
            openStar.enabled = isOpen;
            openStar.transform.localScale = Vector3.one * (OpenStarSize + GlowBeat * Mathf.Sin(Time.time * OpenBeat));
        }

        // A hit makes a hostile wince: a painful face and a shake, with a red squash at the start.
        private void ShowHurt()
        {
            if (!Definition.IsHostile) return;
            float punch = Mathf.Clamp01((flashUntil - Time.time) / PunchTime);
            float pain = Mathf.Clamp01((painUntil - Time.time) / PainTime);
            visual.sprite = pain > 0f || boss != null && boss.IsDazed ? Definition.hurtPicture : calmPicture;
            visual.color = Color.Lerp(Color.white, HurtColor, punch);
            visual.transform.localScale = new Vector3((1f + PunchSize * punch) * (boss != null ? boss.Stretch : 1f), 1f - PunchSize * punch * 0.7f, 1f);
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * PainShakeSpeed) * PainShake * pain + (boss != null ? boss.Turn : 0f));
        }

        // A golden ring makes magic ammo easy to find. Everything that leaves by itself blinks first.
        private void ShowMagic()
        {
            if (!Definition.IsExtra) return;
            bool isLoose = state == State.Falling;
            float left = leavesAt - Time.time;
            if (IsMagic)
            {
                glow.enabled = isLoose;
                glow.transform.Rotate(0f, 0f, MagicGlowTurn * Time.deltaTime);
            }
            bool isPale = isLoose && left < MagicWarning && Mathf.Repeat(left * 5f, 1f) < 0.5f;
            visual.color = new Color(1f, 1f, 1f, isPale ? 0.35f : 1f);
            if (isLoose && left <= 0f) Vanish();
        }

        private void Vanish()
        {
            state = State.Leaving;
            leaveLeft = VanishTime;
            shapeCollider.enabled = false;
            trail.emitting = false;
            if (IsMagic) glow.enabled = false;
            if (rim != null) rim.enabled = shine.enabled = false;
            round.Effects.Sparkle(transform.position);
        }

        // The bell: falls slower for a while, with sleepy letters.
        public void MakeDrowsy(float seconds)
        {
            slowUntil = Mathf.Max(slowUntil, Time.time + seconds);
            drowsyUntil = Time.time + seconds;
        }

        private void ShowDrowsy()
        {
            if (state != State.Dozing && Time.time >= drowsyUntil || Time.time < nextDrowsyAt) return;
            nextDrowsyAt = Time.time + DrowsyGap;
            round.Effects.Drowsy(body.position);
        }

        // The bar stays level above the item, even when the item is tilted, and never slips behind the top of the screen.
        private void LateUpdate()
        {
            if (bar == null) return;
            float height = calmPicture.bounds.extents.y + BarHeight;
            float fill = Mathf.Clamp01((float)hitPoints / fullHitPoints);
            Vector3 center = transform.position + Vector3.up * height;
            center.y = Mathf.Min(center.y, PlayArea.HalfHeight - BarTopMargin);
            float width = Mathf.Clamp(Definition.size.x, MinBarWidth, MaxBarWidth);
            barBack.SetPositionAndRotation(center, Quaternion.identity);
            barBack.localScale = new Vector3(width + BarEdge, BarHeight + BarEdge, 1f);
            bar.SetPositionAndRotation(center + Vector3.left * (width * (1f - fill) * 0.5f), Quaternion.identity);
            bar.localScale = new Vector3(width * fill, BarHeight, 1f);
        }

        private void FixedUpdate()
        {
            if (state == State.Held || state == State.Carried) return;
            if (state == State.Flying)
            {
                Fly();
                return;
            }
            if (state == State.Falling)
            {
                Fall();
                DropMinion();
            }
            else if (state == State.Dozing) body.linearVelocity = Vector2.down * DozeFall;
            if (body.position.y < PlayArea.LostBelow) round.Remove(this);
        }

        private void Fall()
        {
            if (gameObject.layer == GameLayers.ReturningAmmo)
            {
                if (Time.time <= returningUntil) return;
                gameObject.layer = GameLayers.LooseAmmo;
            }

            Vector2 velocity = body.linearVelocity;
            if (!Definition.IsHostile)
            {
                velocity.y = Mathf.Max(velocity.y, -Definition.fallSpeed * PlayArea.Scale);
                if (round.Slide != 0f) velocity.x = Mathf.MoveTowards(velocity.x, round.Slide, SlideChange * Time.fixedDeltaTime);
                body.linearVelocity = velocity;
                return;
            }

            float speed = Definition.fallSpeed * round.FallScale * (Time.time < slowUntil ? SlowFall : 1f);
            if (boss != null)
            {
                body.gravityScale = 0f;
                if (round.MagnetReach > 0f && DistanceFrom(round.MagnetPosition) <= round.MagnetReach) speed *= round.CircleFallScale;
                body.linearVelocity = boss.Steer(body.position, speed);
                return;
            }
            // In a lesson, a hostile can hang still in the air.
            body.gravityScale = speed > 0f ? PlayArea.Scale : 0f;
            if (round.MagnetReach > 0f && DistanceFrom(round.MagnetPosition) <= round.MagnetReach) speed *= round.CircleFallScale;
            if (Definition.pattern == FallPattern.Roll) TurnAtWall();
            else if (Definition.pattern == FallPattern.Dive) direction = Mathf.Clamp((round.MagnetPosition.x - body.position.x) * AimSoftness, -1f, 1f);
            FallRules.Velocity(Definition.pattern, Definition.patternAmount, speed, Time.time - bornAt, direction, out float sideways, out float down);
            velocity.y = Mathf.Max(velocity.y, -down * PlayArea.Scale);
            if (Definition.pattern != FallPattern.Straight) velocity.x = sideways * PlayArea.Scale + round.Drift;
            else velocity.x = Blow(velocity.x);
            body.linearVelocity = velocity;
        }

        // The wind of a fan takes hostiles along that fall straight down. Afterwards they fall straight again.
        private float Blow(float speed)
        {
            float drift = round.Drift;
            if (drift != 0f) isDrifting = true;
            if (!isDrifting) return speed;
            speed = Mathf.MoveTowards(speed, drift, DriftChange * Time.fixedDeltaTime);
            isDrifting = drift != 0f || speed != 0f;
            return speed;
        }

        private void DropMinion()
        {
            if (Definition.minion == null || Time.time < nextMinionAt || boss != null && !boss.DropsMinions) return;
            nextMinionAt = Time.time + Definition.minionInterval;
            float limit = PlayArea.HalfWidth - Definition.minion.size.x * 0.5f - WallGap;
            float x = Mathf.Clamp(body.position.x + Random.Range(-HalfWidth, HalfWidth), -limit, limit);
            float y = body.position.y - (Definition.size.y + Definition.minion.size.y) * 0.5f;
            round.Spawn(Definition.minion, new Vector2(x, y), Vector2.zero);
        }

        private void TurnAtWall()
        {
            float limit = PlayArea.HalfWidth - HalfWidth - WallGap;
            if (Mathf.Abs(body.position.x) >= limit) direction = -Mathf.Sign(body.position.x);
        }

        // Walking and rolling hostiles lean into their move. A diving one shakes first, so the player sees it coming.
        private void ShowPattern()
        {
            if (!Definition.IsHostile || !body.freezeRotation || Time.time < painUntil) return;
            float wantedLean = -body.linearVelocity.x * LeanPerSpeed;
            lean = Mathf.Lerp(lean, wantedLean, 1f - Mathf.Exp(-LeanFollow * Time.deltaTime));
            visual.transform.localRotation = Quaternion.Euler(0f, 0f, lean + (boss != null ? boss.Turn : 0f));
            if (Definition.pattern != FallPattern.Dive || isDiving) return;

            isDiving = Time.time - bornAt >= FallRules.DiveDelay;
            float shake = isDiving ? 0f : Mathf.Sin(Time.time * DiveShakeSpeed) * DiveShake;
            visual.transform.localPosition = new Vector3(shake, 0f, 0f);
            if (isDiving) round.Play(SoundId.Dive);
        }

        // ---- Ammo: pulled in, stuck to a pole, thrown, back to the city ----

        public void PullTowards(Vector2 clump, float strength)
        {
            IgnoreCollisionsBriefly();
            Vector2 wanted = (clump - body.position).normalized * tuning.pullSpeed;
            float change = tuning.pullAcceleration * strength * Time.fixedDeltaTime;
            body.linearVelocity = Vector2.MoveTowards(body.linearVelocity, wanted, change);
        }

        // The Magnet Pulse calls ammo from anywhere, as long as the thumb is down.
        public void Call()
        {
            if (Definition.IsHostile || state != State.Falling) return;
            calledUntil = Time.time + tuning.pulseCallTime;
        }

        public void ReturnTo(Vector2 clump)
        {
            IgnoreCollisionsBriefly();
            body.linearVelocity = (clump - body.position).normalized * tuning.returnSpeed;
        }

        // While it is pulled, ammo passes through buildings so it never gets stuck between roofs.
        private void IgnoreCollisionsBriefly()
        {
            gameObject.layer = GameLayers.ReturningAmmo;
            returningUntil = Time.time + Time.fixedDeltaTime * 2f;
        }

        public void Stick(Transform magnet, Vector2 newSlot, float angle)
        {
            state = State.Held;
            calledUntil = 0f;
            AttachTo(magnet, newSlot, angle);
        }

        // A new place on the magnet.
        public void MoveTo(Vector2 newSlot, float angle)
        {
            slot = newSlot;
            slotRotation = Quaternion.Euler(0f, 0f, angle);
        }

        private void AttachTo(Transform parent, Vector2 newSlot, float angle)
        {
            body.simulated = false;
            transform.SetParent(parent, true);
            MoveTo(newSlot, angle);
        }

        // Sits firmly in its place, without swinging along with the magnet.
        private void MoveToSlot()
        {
            float follow = 1f - Mathf.Exp(-StickSpeed * Time.deltaTime);
            transform.localPosition = Vector2.Lerp(transform.localPosition, slot, follow);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, slotRotation, follow);
        }

        // Stolen by a claw.
        public void HangFrom(Transform thief, Vector2 place)
        {
            state = State.Carried;
            AttachTo(thief, place, 90f);
        }

        // Back to the magnet, without the usual pause before it can stick again.
        public void ComeBack()
        {
            grabbableAt = Time.time;
            Call();
        }

        public void Steal(FallingItem metal)
        {
            claw.Take(metal);
        }

        public void Drop(Vector2 velocity)
        {
            Release();
            body.linearVelocity = velocity;
            BecomeLoose();
        }

        // The extra metal merges with this piece and flies as one ball.
        // strength: how many times harder all the metal hits. More than once is a swing throw.
        // returns: after its last hit, this piece flies back to the magnet.
        public void ShootAt(FallingItem hostile, Vector2 from, IReadOnlyList<FallingItem> others, int strength, int bonus, int bounces, bool returns)
        {
            Release();
            isSwing = strength > 1;
            trail.startWidth = isSwing ? SwingTrail : NormalTrail;
            shotPower = Power * strength + bonus;
            for (int i = 0; i < others.Count; i++)
            {
                float angle = 360f * i / others.Count;
                Vector2 offset = Quaternion.Euler(0f, 0f, angle) * Vector2.right * BallSpacing;
                others[i].state = State.Carried;
                others[i].AttachTo(transform, offset, angle);
                shotPower += others[i].Power * strength;
                passengers.Add(others[i]);
            }
            bouncesLeft = bounces;
            springsLeft = 0;
            comesBack = returns;
            justHit = null;
            shotFromX = from.x;
            gameObject.layer = GameLayers.FlyingAmmo;
            state = State.Flying;
            FlyTo(hostile, from);
        }

        private void FlyTo(FallingItem hostile, Vector2 from)
        {
            trail.Clear();
            trail.emitting = true;
            target = hostile;
            aimOffset = hostile.AimOffset(from);
            promisedDamage = hostile.DamageFrom(shotPower, aimOffset.x);
            hostile.reservedDamage += promisedDamage;
            flyingUntil = Time.time + tuning.shotTime;
        }

        // Chases the target. If the target is gone, the ammo falls back to the city.
        private void Fly()
        {
            if (target == null || !target.IsActiveHostile || Time.time >= flyingUntil)
            {
                Land();
                return;
            }
            Vector2 point = target.transform.TransformPoint(aimOffset);
            body.linearVelocity = (point - body.position).normalized * tuning.shotSpeed;
        }

        // Bounces away from the magnet, so picking it up again means moving.
        private void Land()
        {
            isSwing = false;
            CancelPromise();
            BreakBall();
            if (isSpent)
            {
                Vanish();
                return;
            }
            BecomeLoose();
            if (comesBack)
            {
                comesBack = false;
                grabbableAt = Time.time;
                Call();
                return;
            }
            float away = body.position.x - shotFromX;
            float side = Mathf.Abs(away) < ScatterCenter ? (Random.value < 0.5f ? -1f : 1f) : Mathf.Sign(away);
            body.linearVelocity = Vector2.right * (side * Random.Range(tuning.scatterMin, tuning.scatterMax));
        }

        private void BreakBall()
        {
            foreach (FallingItem passenger in passengers)
            {
                passenger.Release();
                passenger.shotFromX = shotFromX;
                passenger.Land();
            }
            passengers.Clear();
        }

        // With the Paper Popper card, some pieces of a ball fly on to other hostiles by themselves.
        private void Burst(FallingItem center)
        {
            int flying = 0;
            for (int i = passengers.Count - 1; i >= 0 && flying < round.BurstPieces; i--)
            {
                FallingItem next = FindNext(center);
                if (next == null) return;
                FallingItem piece = passengers[i];
                passengers.RemoveAt(i);
                piece.FlyOn(next, center, shotFromX);
                flying++;
            }
        }

        private void FlyOn(FallingItem hostile, FallingItem from, float magnetX)
        {
            Release();
            shotPower = Power;
            bouncesLeft = 0;
            springsLeft = 0;
            comesBack = false;
            isSwing = false;
            justHit = from;
            shotFromX = magnetX;
            gameObject.layer = GameLayers.FlyingAmmo;
            state = State.Flying;
            FlyTo(hostile, body.position);
        }

        // A ball also hurts other hostiles around the hit.
        private void Splash(FallingItem center)
        {
            for (int i = round.Items.Count - 1; i >= 0; i--)
            {
                FallingItem item = round.Items[i];
                if (item == center || !item.IsActiveHostile) continue;
                if (item.DistanceFrom(body.position) > tuning.splashRadius) continue;
                item.Bounce();
                item.TakeDamage(tuning.splashDamage + round.ExtraPower);
            }
            round.BallHit(body.position);
        }

        private void CancelPromise()
        {
            if (target != null) target.reservedDamage -= promisedDamage;
            target = null;
        }

        private void Release()
        {
            transform.SetParent(null, true);
            body.simulated = true;
            body.position = transform.position;
        }

        private void BecomeLoose()
        {
            state = State.Falling;
            trail.emitting = false;
            gameObject.layer = GameLayers.LooseAmmo;
            grabbableAt = Time.time + RegrabDelay;
            leavesAt = Time.time + MagicStay;
        }

        // Called when this ammo hits a hostile. With the Ricochet card it goes on to the nearest one.
        private void FinishHit(FallingItem hostile)
        {
            CancelPromise();
            UseMagic(hostile);
            if (passengers.Count > 0)
            {
                Splash(hostile);
                Burst(hostile);
                BreakBall();
                shotPower = Power;
            }
            if (isSwing)
            {
                isSwing = false;
                round.SwingHit(body.position);
            }
            FallingItem next = bouncesLeft + springsLeft > 0 ? FindNext(hostile) : null;
            if (next == null)
            {
                Land();
                return;
            }
            if (springsLeft > 0) springsLeft--;
            else bouncesLeft--;
            FlyTo(next, body.position);
        }

        // Magic in a ball works too. A spring makes the piece in front bounce on.
        private void UseMagic(FallingItem hostile)
        {
            Spend(this, hostile);
            foreach (FallingItem passenger in passengers) Spend(passenger, hostile);
        }

        private void Spend(FallingItem piece, FallingItem hostile)
        {
            if (!piece.Definition.IsExtra || piece.isSpent) return;
            piece.isSpent = true;
            if (!piece.IsMagic) return;
            if (piece.Definition.magic == MagicKind.Spring) springsLeft += SpringBounces;
            round.MagicUsed(piece.Definition.magic, hostile);
        }

        private FallingItem FindNext(FallingItem justHit)
        {
            FallingItem nearest = null;
            float best = springsLeft > 0 ? SpringRange : tuning.bounceRange;
            foreach (FallingItem item in round.Items)
            {
                if (item == justHit || !item.IsActiveHostile || item.HitPointsAfterShots <= 0) continue;
                float distance = Vector2.Distance(item.Position, body.position);
                if (distance >= best) continue;
                best = distance;
                nearest = item;
            }
            return nearest;
        }

        // ---- Hostile: aimed at, hit, asleep ----

        // The spot to aim at. The ruler is aimed at the part nearest to the magnet.
        public Vector2 AimOffset(Vector2 from)
        {
            if (boss != null && boss.IsWeak) return Definition.weakSpot;
            if (!Definition.isLever) return Vector2.zero;
            float limit = HalfWidth * LeverReach;
            return new Vector2(Mathf.Clamp(transform.InverseTransformPoint(from).x, -limit, limit), 0f);
        }

        public int DamageFrom(int power, float offsetX)
        {
            if (boss != null) power = boss.Strength(power);
            if (Definition.openPicture != null) power = ShearsBeat.Strength(power, IsOpen);
            return HitRules.Damage(power, Definition.isLever, offsetX / HalfWidth);
        }

        // Counted once per pause, so one touch does not knock everything off.
        public bool TryTouch(Vector2 point)
        {
            if (Time.time < touchableAt || DistanceFrom(point) > tuning.clumpRadius) return false;
            touchableAt = Time.time + tuning.touchDelay;
            return true;
        }

        private void Bounce()
        {
            body.linearVelocity = new Vector2(body.linearVelocity.x, tuning.knockback / Definition.weight);
            round.HostileWasHit(this);
        }

        // Pushed up by the Magnet Pulse, then falls slower for a while.
        public void Shove()
        {
            body.linearVelocity = Vector2.up * tuning.pulseLift;
            if (boss != null) boss.Push();
            slowUntil = Time.time + tuning.pulseSlowTime;
            TakeDamage(1 + round.ExtraPower);
        }

        // A sunflower throws it back up, once.
        public bool TryBounceUp(float height)
        {
            if (hasBouncedUp || boss != null || !IsActiveHostile || body.position.y - Definition.size.y * 0.5f > height) return false;
            hasBouncedUp = true;
            body.linearVelocity = Vector2.up * tuning.pulseLift;
            slowUntil = Mathf.Max(slowUntil, Time.time + tuning.pulseSlowTime);
            return true;
        }

        // Super mode: asleep at once, and off through the air.
        public void FlyAway(Vector2 from)
        {
            if (claw != null) claw.TryBlock();
            TakeDamage(hitPoints, true);
            if (state == State.Dozing) return;
            Vector2 away = (body.position - from).normalized;
            body.freezeRotation = false;
            body.linearVelocity = away * FlyAwaySpeed + Vector2.up * (FlyAwaySpeed * 0.3f);
            body.angularVelocity = away.x > 0f ? -FlyAwaySpin : FlyAwaySpin;
        }

        // Hit by a spark that jumped over from another hostile.
        public void Zap(int damage)
        {
            TakeDamage(damage);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!IsActiveHostile) return;

            if (collision.gameObject.TryGetComponent(out FallingItem ammo) && ammo.state == State.Flying)
            {
                // A piece that burst out of a ball starts right on top of the hostile it just hit.
                if (ammo.justHit == this && ammo.target != this) return;
                float offsetX = transform.InverseTransformPoint(collision.GetContact(0).point).x;
                int damage = ammo.target == this ? ammo.promisedDamage : DamageFrom(ammo.shotPower, offsetX);
                bool isBall = ammo.passengers.Count > 0;
                bool isHard = isBall || ammo.isSwing;
                int sleepers = round.AsleepCount;
                ammo.FinishHit(this);
                Bounce();
                TakeDamage(damage, isHard);
                round.MetalLanded(this);
                if (isBall) round.BallLanded(round.AsleepCount - sleepers);
            }
            else if (collision.gameObject.TryGetComponent(out CityPart part))
            {
                if (boss != null && !boss.TryLand()) return;
                part.Cut();
                round.CityWasHit(this);
                // A boss jumps up again, and the fight goes on.
                if (boss != null) return;
                Leave();
                if (Twin != null) Twin.Release();
            }
        }

        // isHard: hit by a ball, a swing throw or Super mode.
        private void TakeDamage(int damage, bool isHard = false)
        {
            if (claw != null && claw.TryBlock())
            {
                flashUntil = Time.time + PunchTime;
                round.HitWasBlocked(body.position);
                return;
            }
            hitPoints = boss != null ? boss.HitPointsAfter(hitPoints, damage) : hitPoints - damage;
            flashUntil = Time.time + PunchTime;
            painUntil = Time.time + PainTime;
            if (bands != null && bands.Show(hitPoints)) round.Play(SoundId.Rip, RipPitch);
            if (boss != null) boss.ShowHitPoints(hitPoints);
            if (hitPoints > 0) return;
            if (Twin != null && Twin.TryDoze(this))
            {
                Doze();
                return;
            }
            SleepForGood();
            if (Definition.splitInto != null) round.OpenBox(this, isHard);
        }

        // Asleep, but its twin can still wake it up. Until then it is harmless and cannot be hit.
        private void Doze()
        {
            state = State.Dozing;
            shapeCollider.enabled = false;
            round.Play(SoundId.Sleep);
            ShowAsleep();
        }

        public void WakeUp()
        {
            state = State.Falling;
            shapeCollider.enabled = true;
            hitPoints = Mathf.CeilToInt(fullHitPoints * 0.5f);
            nextMinionAt = Time.time + Definition.minionInterval;
            round.Play(SoundId.Warning);
        }

        public void SleepForGood()
        {
            round.HostileFellAsleep(this);
            ShowAsleep();
            Leave();
            if (Twin != null) Twin.Release();
        }

        private void ShowAsleep()
        {
            visual.color = Color.white;
            visual.sprite = Definition.asleepPicture;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;
        }

        private void Leave()
        {
            state = State.Leaving;
            leaveLeft = LeaveTime;
            shapeCollider.enabled = false;
            visual.color = Color.white;
            if (boss != null) boss.Hide();
            boss = null;
            if (claw != null) claw.GiveBack();
            if (openStar != null) openStar.enabled = false;
            if (bar == null) return;
            Destroy(bar.gameObject);
            Destroy(barBack.gameObject);
            bar = null;
        }

        private void UpdateLeaving()
        {
            leaveLeft -= Time.deltaTime;
            // Shown asleep for a moment before it shrinks.
            transform.localScale = Vector3.one * Mathf.Clamp01(leaveLeft / LeaveTime * 2f);
            if (leaveLeft <= 0f) round.Remove(this);
        }
    }
}

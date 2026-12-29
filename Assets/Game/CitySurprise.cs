using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Once in some levels, something happens to the whole city for a few seconds: a fan, warm steam, metal buttons, a box that tips over, or sunflowers.
    // It only changes how things move. The moment comes from SurprisePlan.
    public sealed class CitySurprise : MonoBehaviour
    {
        private const float FanDrift = 1.05f * PlayArea.Scale;
        private const float TiltDrift = 0.55f * PlayArea.Scale;
        private const float TiltSlide = 3.2f;
        private const float TiltAngle = 5f;
        private const float SteamFall = 0.5f;
        private const int ButtonCount = 6;
        private const float ButtonGap = 0.3f;
        private const float ButtonTop = PlayArea.HalfHeight - 1.6f;
        private const float WindGap = 0.09f;
        private const float SteamGap = 0.12f;
        private const float FanInside = 0.6f;
        private const float FanOutside = 1.6f;
        private const float FanHeight = 1.6f;
        private const float FanSpeed = 5f;
        private const float BladeSpeed = 900f;
        private const float BladeHeight = 0.3f;
        private const int FlowerCount = 5;
        private const float FlowerHeight = PlayArea.RoofHeight + 0.9f;
        private const float FlowerHidden = PlayArea.GroundTop - 2.2f;
        private const float FlowerSpeed = 9f;
        private const float FlowerNod = 5f;
        private const float FlowerNodSpeed = 3f;
        private const float FlowerFace = 0.95f;
        private const float FlowerBump = 0.35f;
        private const float BumpFade = 1.6f;

        private RoundController round;
        private CameraRig cameraRig;
        private GameArt art;
        private Shapes shapes;
        private ItemDefinition gift;
        private SurprisePlan plan;
        private float side;
        private float nextAt;
        private int buttonsLeft;
        private Transform fan;
        private Transform blades;
        private readonly List<Transform> flowers = new List<Transform>();
        private readonly float[] bumps = new float[FlowerCount];

        private bool IsRunning => plan.Phase == SurprisePhase.Running && round.IsPlaying;

        // Side speed of the hostiles, and of the metal that lies around.
        public float Drift => !IsRunning ? 0f : plan.Surprise == Surprise.Fan ? side * FanDrift : plan.Surprise == Surprise.Tilt ? side * TiltDrift : 0f;
        public float Slide => IsRunning && plan.Surprise == Surprise.Tilt ? side * TiltSlide : 0f;
        public float FallScale => IsRunning && plan.Surprise == Surprise.Steam ? SteamFall : 1f;

        // What the player reads while it is coming, or nothing.
        public string Banner => plan.Phase == SurprisePhase.Warning ? TitleOf(plan.Surprise) : "";

        public static CitySurprise Create(GameObject host, LevelDefinition level, WorldDefinition world, RoundController round, CameraRig cameraRig, GameTuning tuning, GameArt art, Shapes shapes)
        {
            var surprise = host.AddComponent<CitySurprise>();
            surprise.round = round;
            surprise.cameraRig = cameraRig;
            surprise.art = art;
            surprise.shapes = shapes;
            surprise.gift = world.surpriseItem;
            int seed = tuning.PickSeed() + 2;
            surprise.side = seed % 2 == 0 ? 1f : -1f;
            surprise.plan = new SurprisePlan(level.hasSurprise ? world.surprise : Surprise.None, level.duration, level.hasPanic, seed);
            return surprise;
        }

        private static string TitleOf(Surprise surprise)
        {
            switch (surprise)
            {
                case Surprise.Fan: return "Here comes the fan!";
                case Surprise.Steam: return "Warm steam!\nEverything falls slower";
                case Surprise.Buttons: return "Metal buttons!\nPick them up";
                case Surprise.Sunflowers: return "Sunflowers!\nThey throw hostiles back up";
                default: return "Hold on!\nThe box tips over";
            }
        }

        private static DemoId DemoOf(Surprise surprise)
        {
            switch (surprise)
            {
                case Surprise.Fan: return DemoId.Fan;
                case Surprise.Steam: return DemoId.Steam;
                case Surprise.Buttons: return DemoId.Buttons;
                case Surprise.Sunflowers: return DemoId.Sunflowers;
                default: return DemoId.Tilt;
            }
        }

        public void Tick(RoundState state)
        {
            if (plan.Tick(Time.deltaTime, state.Elapsed, state.IsPanic)) StartPhase();
            if (plan.Phase == SurprisePhase.Running && plan.Surprise == Surprise.Sunflowers) BounceHostiles();
            if (plan.Phase != SurprisePhase.Running || Time.time < nextAt) return;
            switch (plan.Surprise)
            {
                case Surprise.Fan:
                    nextAt = Time.time + WindGap;
                    round.Effects.Wind(side);
                    break;
                case Surprise.Steam:
                    nextAt = Time.time + SteamGap;
                    round.Effects.Steam(new Vector2(Random.Range(-1f, 1f) * PlayArea.AmmoHalfWidth, PlayArea.RoofHeight));
                    break;
                case Surprise.Buttons when buttonsLeft > 0:
                    nextAt = Time.time + ButtonGap;
                    buttonsLeft--;
                    var place = new Vector2(Random.Range(-1f, 1f) * PlayArea.AmmoHalfWidth, ButtonTop);
                    round.Spawn(gift, place, Vector2.zero);
                    round.Effects.Sparkle(place);
                    break;
            }
        }

        private void StartPhase()
        {
            bool isWarning = plan.Phase == SurprisePhase.Warning;
            if (isWarning) round.Play(SoundId.Open);
            if (isWarning) round.ShowDemo(DemoOf(plan.Surprise));
            switch (plan.Surprise)
            {
                case Surprise.Fan when isWarning:
                    AddFan();
                    break;
                case Surprise.Buttons when isWarning:
                    buttonsLeft = ButtonCount;
                    break;
                case Surprise.Sunflowers when isWarning:
                    AddFlowers();
                    break;
                case Surprise.Tilt when !isWarning:
                    cameraRig.Tilt(plan.Phase == SurprisePhase.Running ? side * TiltAngle : 0f);
                    break;
            }
            if (plan.Phase == SurprisePhase.Running && plan.Surprise != Surprise.Steam) round.Play(SoundId.Dive);
        }

        // The fan leans into the box from one wall, and blows to the other one.
        private void AddFan()
        {
            fan = shapes.Picture(transform, "Fan", art.fanStand, new Vector2(-side * (PlayArea.HalfWidth + FanOutside), FanHeight), 7).transform;
            blades = shapes.Picture(fan, "Blades", art.fanBlades, Vector2.up * BladeHeight, 8).transform;
        }

        // They grow from behind the houses, over the whole city.
        private void AddFlowers()
        {
            for (int i = 0; i < FlowerCount; i++)
            {
                float x = (i - (FlowerCount - 1) * 0.5f) * (PlayArea.AmmoHalfWidth * 2f / (FlowerCount - 1));
                flowers.Add(shapes.Picture(transform, "Sunflower", art.sunflower, new Vector2(x, FlowerHidden), 7).transform);
            }
        }

        // The nearest flower gives every hostile a push, once.
        private void BounceHostiles()
        {
            foreach (FallingItem item in round.Items)
            {
                if (!item.TryBounceUp(FlowerHeight + FlowerFace)) continue;
                int nearest = 0;
                for (int i = 1; i < flowers.Count; i++)
                {
                    if (Mathf.Abs(flowers[i].position.x - item.Position.x) < Mathf.Abs(flowers[nearest].position.x - item.Position.x)) nearest = i;
                }
                bumps[nearest] = 1f;
                round.Play(SoundId.Open);
                round.Effects.Sparkle(item.Position);
            }
        }

        private void ShowFlowers()
        {
            bool isGone = plan.Phase == SurprisePhase.Over;
            for (int i = 0; i < flowers.Count; i++)
            {
                bumps[i] = Mathf.MoveTowards(bumps[i], 0f, BumpFade * Time.deltaTime);
                Vector3 place = flowers[i].position;
                place.y = Mathf.MoveTowards(place.y, isGone ? FlowerHidden : FlowerHeight + (i % 2) * 0.3f, FlowerSpeed * Time.deltaTime);
                flowers[i].position = place;
                flowers[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * FlowerNodSpeed + i) * FlowerNod);
                flowers[i].localScale = new Vector3(1f + FlowerBump * bumps[i], 1f - FlowerBump * bumps[i], 1f);
            }
        }

        private void Update()
        {
            ShowFlowers();
            if (fan == null) return;
            bool isGone = plan.Phase == SurprisePhase.Over;
            float x = -side * (PlayArea.HalfWidth + (isGone ? FanOutside : -FanInside));
            Vector3 place = fan.position;
            place.x = Mathf.MoveTowards(place.x, x, FanSpeed * Time.deltaTime);
            fan.position = place;
            blades.Rotate(0f, 0f, (IsRunning ? BladeSpeed : BladeSpeed * 0.25f) * Time.deltaTime);
            if (isGone && Mathf.Approximately(place.x, x)) Destroy(fan.gameObject);
        }
    }
}

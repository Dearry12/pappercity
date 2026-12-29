using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Connects the rules (Core) with the things on screen. Every change to the score and the city goes through here.
    public sealed class RoundController : MonoBehaviour
    {
        private const float EndDelay = 1.1f;
        private const float TitleTime = 1.8f;
        private const float HitStopScale = 0.05f;
        private const float CheerTime = 0.65f;
        private const float ConfettiTime = 2.5f;
        private const float StingFlash = 0.38f;
        private const float CutFlash = 0.25f;
        private static readonly Color MissionColor = new Color(0.55f, 0.95f, 0.75f);
        private static readonly Color SweepColor = new Color(1f, 0.62f, 0.5f);
        private const float PulseRing = 5f * PlayArea.Scale;
        private const float SparkPitch = 1.6f;
        private const float StealPitch = 1.7f;
        private const float BlockPitch = 2f;
        private const float TipTime = 4f;
        private const float SuperSlow = 0.12f;
        private const float SwingPitch = 0.75f;
        private const float BellPitch = 0.7f;
        private const float SpringPitch = 1.5f;
        private const float CatchPitch = 1.35f;

        // Swings right after each other show the word only once.
        private const float SwingWordGap = 1.5f;

        private const float SuperEndRing = 7f * PlayArea.Scale;
        private const float GentleTime = 9f;
        private const float GuideSlow = 0.35f;
        private const float GentleFall = 0.55f;
        private const float BoxSpread = 0.75f;
        private const float BoxJump = 5f;
        private const int StartPaper = 34;
        private const int FlyPaper = 8;

        private static readonly Color SavedColor = new Color(0.55f, 0.95f, 0.75f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.4f);

        private readonly List<FallingItem> items = new List<FallingItem>();

        private GameTuning tuning;
        private Shapes shapes;
        private CatDropper cat;
        private AmmoSupply supply;
        private Visitors visitors;
        private CitySurprise surprise;
        private DemoCards demos;
        private float gentleUntil;
        private CameraRig cameraRig;
        private PaperUi ui;
        private SoundPlayer sounds;
        private Hud hud;
        private RoundMode mode;
        private CityState city;
        private ScoreKeeper score;
        private RoundState round;
        private PulseMeter pulse;
        private Dialog pauseDialog;
        private int asleepCount;
        private int peopleSaved;
        private int pulsesUsed;
        private int hitsSinceSpark;
        private float cheerUntil;
        private float titleLeft = TitleTime;
        private float tipLeft;
        private string tipText;
        private float hitStopLeft;
        private float superSlowLeft;
        private float nextBossTickAt;
        private float nextSwingWordAt;
        private float endedAt;
        private bool isPaused;
        private bool isResultShown;
        private bool wasPanic;
        private bool wasStunned;

        public IReadOnlyList<FallingItem> Items => items;
        public bool IsPlaying => round.Result == RoundResult.Playing && !IsPaused;
        public bool IsPaused => isPaused || IsWaiting;

        // The tutorial stops everything while it explains something.
        public bool IsWaiting { get; set; }

        // What the tutorial says at the top of the screen.
        public string Notice { get; set; } = "";
        public Hud Hud => hud;
        public int AsleepCount => asleepCount;

        // Counts the stings and the cuts, so the tutorial can react to them.
        public int StingCount { get; private set; }
        public int CutCount { get; private set; }
        public bool IsOver => round.Result != RoundResult.Playing;
        public bool IsWon => round.Result == RoundResult.Won;

        // For a moment after a hostile falls asleep, the magnet is happy.
        public bool IsCheering => Time.time < cheerUntil;
        public PaperEffects Effects { get; private set; }
        public SuperMeter Super { get; private set; }
        public float SuperReach => tuning.reach * mode.Cards.ReachScale * Challenge.ReachScale * tuning.superReach;
        public ChallengeSet Challenge => mode.Challenge;

        // The first try after a demo is slow, and nothing in it hurts the city.
        private bool IsGentle => Time.time < gentleUntil;
        public float FallScale => mode.FallScale * surprise.FallScale * (IsGentle ? GentleFall : 1f);

        // Side speed of the hostiles and of loose metal, while a fan blows or the box tips over.
        public float Drift => surprise.Drift;
        public float Slide => surprise.Slide + BossSlide;

        // Set by a rake that sweeps: the metal on the roofs goes along.
        public float BossSlide { get; set; }
        public int ExtraPower { get; private set; }
        public float CircleFallScale => mode.Cards.CircleFallScale;
        public int BurstPieces => mode.Cards.BurstPieces;
        public GameArt Art => ui.Art;
        public Sprite[] PaperBandPictures => ui.Art.paperBands;

        // Help at the magnet: when to let go, and when it is empty.
        public ThrowGuide Guide { get; set; }

        // Set by the magnet, for the lesson in the first level.
        public int MetalHeld { get; set; }

        // Set by the magnet, so diving hostiles can line up with it.
        public Vector2 MagnetPosition { get; set; }

        // Set by the magnet: how far its circle reaches right now, or zero while it lets go.
        public float MagnetReach { get; set; }

        public void Setup(RoundMode roundMode, GameTuning gameTuning, Shapes gameShapes, CatDropper dropper, AmmoSupply ammoSupply, CameraRig rig, PaperUi paperUi, SoundPlayer player, DemoCards demoCards)
        {
            mode = roundMode;
            tuning = gameTuning;
            shapes = gameShapes;
            cat = dropper;
            supply = ammoSupply;
            cameraRig = rig;
            ui = paperUi;
            sounds = player;
            demos = demoCards;
            city = mode.City;
            score = mode.Score;
            ExtraPower = mode.ExtraPower;
            LevelDefinition level = mode.Level;
            visitors = gameObject.AddComponent<Visitors>();
            visitors.Setup(level, mode.World, this, tuning, paperUi.Art, gameShapes);
            surprise = CitySurprise.Create(gameObject, level, mode.World, this, rig, tuning, paperUi.Art, gameShapes);
            round = new RoundState(level.duration, level.hasPanic, mode.Twist == Twist.FullPanic || Challenge.IsAllPanic);
            pulse = new PulseMeter(gameTuning.pulseCost - mode.Cards.PulseDiscount, mode.PulseCharge);
            Super = new SuperMeter(mode.SuperNeed, mode.SuperCharge);
            Effects = PaperEffects.Create(paperUi.Art, gameShapes);
            float bossShare = level.boss != null ? level.bossTime / level.duration : 0f;
            hud = Hud.Create(paperUi, round, bossShare, gameTuning.showFps, mode.Run != null, Pause, UseSkill);
            hud.ShowChallenge(Challenge);
            if (mode.Run != null) hud.gameObject.AddComponent<EndlessHud>().Setup(paperUi, mode.Run, () => Play(SoundId.Star));
            if (mode.Twist == Twist.Blackout || Challenge.IsDark) Blackout.Create(this, paperUi.Art, gameShapes);
        }

        public int HitPointsOf(ItemDefinition item)
        {
            return mode.HitPointsOf(item);
        }

        public void Play(SoundId id, float pitch = 1f)
        {
            sounds.Play(id, pitch);
            Haptics.PlayFor(id);
        }

        private void Update()
        {
            UpdateTimeScale();
            if (IsPlaying) PlayRound();
            else if (!IsPaused && !isResultShown && Time.unscaledTime >= endedAt + EndDelay) ShowResult();
            hud.Show(score, round, city, pulse, Super);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }

        // The game pauses by itself when the player switches to another app.
        private void OnApplicationPause(bool isAway)
        {
            if (isAway && round != null) Pause();
        }

        private void UpdateTimeScale()
        {
            hitStopLeft -= Time.unscaledDeltaTime;
            if (!IsPaused) superSlowLeft -= Time.unscaledDeltaTime;
            Time.timeScale = IsPaused ? 0f : superSlowLeft > 0f ? SuperSlow : hitStopLeft > 0f ? HitStopScale : IsPlaying && Guide.IsSlow ? GuideSlow : 1f;
        }

        private void PlayRound()
        {
            CountItems(out int ammo, out int hostiles);
            supply.Tick(Time.deltaTime, round, ammo);
            hud.ShowBanner(BannerText());
            if (mode.IsLesson) return;
            cat.Tick(Time.deltaTime, round);
            visitors.Tick(round);
            surprise.Tick(round);
            score.Tick(Time.deltaTime);
            if (score.Combo == 0) Super.Break();
            PlaySuper();
            round.Tick(Time.deltaTime, city.IsDestroyed, hostiles + cat.PendingHostiles);
            UpdatePanic();
            if (round.Result != RoundResult.Playing) End();
        }

        private string BannerText()
        {
            if (mode.IsLesson) return Guide.IsTalking ? "" : Notice;
            titleLeft -= Time.deltaTime;
            if (Super.IsActive) return "";
            if (titleLeft > 0f) return mode.Title;
            if (surprise.Banner != "") return surprise.Banner;
            if (Guide.IsTalking) return "";
            if (Guide.ShowsFirstMove) return "Hold and drag over the roofs.\nMetal sticks to you.";
            tipLeft -= Time.deltaTime;
            return tipLeft > 0f ? tipText : "";
        }

        // Shows a tip the first time something happens, and never again. While another tip is on the screen it waits for the next time.
        private void ShowTip(Tip tip, string text)
        {
            if (tipLeft > 0f || mode.Tips == null || !mode.Tips.TryShow(tip)) return;
            tipText = text;
            tipLeft = TipTime;
        }

        private void UpdatePanic()
        {
            if (round.IsPanic == wasPanic) return;
            wasPanic = round.IsPanic;
            sounds.SetPanic(wasPanic || Super.IsActive);
            if (!wasPanic) return;
            Play(SoundId.Panic);
            ShowTip(Tip.Panic, "Panic! Lots of small ones.\nIt is over soon");
        }

        private void CountItems(out int ammo, out int hostiles)
        {
            ammo = 0;
            hostiles = 0;
            foreach (FallingItem item in items)
            {
                if (item.IsActiveAmmo && !item.Definition.IsExtra) ammo++;
                else if (item.IsActiveHostile) hostiles++;
            }
        }

        private void End()
        {
            Super.Stop();
            endedAt = Time.unscaledTime;
            hud.ShowBanner("");
            sounds.SetPanic(false);
            if (round.Result == RoundResult.Lost)
            {
                Play(SoundId.Lose);
                mode.Lose();
                return;
            }
            Play(SoundId.Win);
            Effects.Celebrate(ConfettiTime);
        }

        private void ShowResult()
        {
            isResultShown = true;
            hud.gameObject.SetActive(false);
            var report = new RoundReport(asleepCount, wasStunned, pulse.Charge, Super.Charge, peopleSaved, pulsesUsed);
            if (round.Result == RoundResult.Won) mode.ShowWon(report);
            else mode.ShowLost(report);
        }

        private void Pause()
        {
            if (!IsPlaying) return;
            isPaused = true;
            mode.Keep();
            hud.gameObject.SetActive(false);
            pauseDialog = mode.OpenPause(Resume);
        }

        private void Resume()
        {
            pauseDialog.Close();
            hud.gameObject.SetActive(true);
            isPaused = false;
        }

        // A touch that starts on a button does not move the magnet.
        public bool IsOverButton(Vector2 screen)
        {
            return hud.IsOverButton(screen);
        }

        // One button for both: Super mode when a combo has made it ready, or else the pulse.
        private void UseSkill()
        {
            if (!IsPlaying) return;
            if (Super.TryStart()) StartSuper();
            else UsePulse();
        }

        private void StartSuper()
        {
            CountMission(MissionId.StartSuper);
            superSlowLeft = tuning.superSlowTime;
            nextBossTickAt = 0f;
            tipLeft = 0f;
            Play(SoundId.Pulse);
            Play(SoundId.PulseReady);
            sounds.SetPanic(true);
            SuperShow.Create(this, ui.Art, shapes);
            Effects.Burst(MagnetPosition, StartPaper);
            Effects.Celebrate(SuperMeter.Duration);
            hud.Shout("SUPER!", Gold);
        }

        // Everything the big circle touches falls asleep and flies off. A boss is too heavy, and only loses a little at a time.
        private void PlaySuper()
        {
            if (!Super.IsActive) return;
            bool isOver = Super.Tick(Time.deltaTime);
            bool isBossTick = Time.time >= nextBossTickAt;
            if (isBossTick) nextBossTickAt = Time.time + SuperMeter.BossTick;
            for (int i = 0; i < items.Count; i++)
            {
                FallingItem item = items[i];
                if (!item.IsActiveHostile) continue;
                bool isInCircle = item.DistanceFrom(MagnetPosition) <= SuperReach;
                if (item.Definition == mode.Level.boss)
                {
                    if (isInCircle && isBossTick) item.Zap(SuperMeter.BossDamage(item.FullHitPoints));
                }
                else if (isInCircle || isOver)
                {
                    Effects.Burst(item.Position, FlyPaper);
                    item.FlyAway(MagnetPosition);
                }
            }
            if (!isOver) return;
            Play(SoundId.Pulse);
            sounds.SetPanic(round.IsPanic);
            cameraRig.Shake(tuning.pulseShake);
            Effects.Pulse(MagnetPosition);
            BlastRing.CreateWave(MagnetPosition, SuperEndRing, shapes);
        }

        // Every hostile is pushed up and hurt, and all ammo in the city jumps to the magnet.
        private void UsePulse()
        {
            if (!pulse.TryUse()) return;
            pulsesUsed++;
            CountMission(MissionId.UsePulse);
            Play(SoundId.Pulse);
            cameraRig.Shake(tuning.pulseShake);
            Effects.Pulse(MagnetPosition);
            BlastRing.CreateWave(MagnetPosition, PulseRing, shapes);
            // What falls out of a box now is not pushed any more.
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i].IsActiveHostile) items[i].Shove();
                else items[i].Call();
            }
        }

        // amount: how many times it happened.
        public void CountMission(MissionId id, int amount = 1)
        {
            if (mode.Missions != null && mode.Missions.Count(id, amount)) CheerMission();
        }

        private void CheerMission()
        {
            Play(SoundId.Star);
            hud.Shout("MISSION DONE!", MissionColor);
        }

        // For the magnet: one more piece of metal sticks to it.
        public void MetalPickedUp()
        {
            CountMission(MissionId.PickUpMetal);
        }

        // sleepers: how many hostiles fell asleep because of this one ball.
        public void BallLanded(int sleepers)
        {
            if (mode.Missions != null && mode.Missions.CountBest(MissionId.BigBall, sleepers)) CheerMission();
        }

        public FallingItem Spawn(ItemDefinition definition, Vector2 position, Vector2 velocity)
        {
            if (definition == mode.Level.boss) ShowDemo(DemoId.Boss);
            if (definition.hasDemo) ShowDemo(definition.demo);
            FallingItem item = FallingItem.Create(definition, position, velocity, this, tuning, shapes);
            items.Add(item);
            return item;
        }

        // A new feature: the game stops, and a card shows how it works. It opens only once.
        public void ShowDemo(DemoId demo)
        {
            if (IsWaiting || mode.Demos == null || !mode.Demos.TryShow(demo)) return;
            IsWaiting = true;
            mode.Keep();
            demos.Open(demo, true, () =>
            {
                IsWaiting = false;
                gentleUntil = Time.time + GentleTime;
            });
        }

        // The boss lost a third of its hit points.
        public void BossChangedPart(Vector2 at)
        {
            Play(SoundId.Rip);
            Effects.Burst(at, StartPaper);
            cameraRig.Shake(tuning.pulseShake);
        }

        // The rake starts to comb the roofs.
        public void BossSweeps()
        {
            Play(SoundId.Dive);
            hud.Shout("SWEEP!", SweepColor);
        }

        // A garden claw took a piece of metal.
        public void MetalWasStolen(Vector2 at)
        {
            Play(SoundId.Tear, StealPitch);
            Effects.Stick(at);
            hud.Shout("HEY!", SweepColor);
        }

        // Stolen metal stopped a throw.
        public void HitWasBlocked(Vector2 at)
        {
            Play(SoundId.Stick, BlockPitch);
            Effects.Glint(at, 1.1f);
            cameraRig.Shake(tuning.hitShake);
            hud.Shout("CLINK!", Color.white);
        }

        public void BossIsWeak()
        {
            Play(SoundId.Star);
            hud.Shout("NOW!", Gold);
            ShowDemo(DemoId.WeakSpot);
        }

        public void GiftAppeared()
        {
            Play(SoundId.Open);
            ShowDemo(DemoId.Gift);
        }

        public void GiftOpened(Vector2 at)
        {
            Play(SoundId.Star);
            Effects.Saved(at);
            bool canFillPulse = Challenge.HasPulse && !pulse.IsReady;
            switch (MysteryGift.Pick(city.Integrity, mode.Level.magic.Length > 0, canFillPulse, Random.Range(0, int.MaxValue)))
            {
                case Treat.Magic:
                    visitors.DropMagic(at);
                    break;
                case Treat.Repair:
                    city.Repair(MysteryGift.Repair);
                    hud.Shout("CITY REPAIR!", SavedColor);
                    break;
                case Treat.Pulse:
                    pulse.FillUp();
                    Play(SoundId.PulseReady);
                    hud.Shout("FULL PULSE!", Gold);
                    break;
                default:
                    mode.AddScraps(MysteryGift.Scraps);
                    hud.Shout("+" + MysteryGift.Scraps + " SCRAPS!", Gold);
                    break;
            }
        }

        public void SpawnTwins(ItemDefinition definition, Vector2 middle)
        {
            ShowDemo(DemoId.Twins);
            FallingItem left = Spawn(definition, middle + Vector2.left * TwinLink.HalfGap, Vector2.zero);
            FallingItem right = Spawn(definition, middle + Vector2.right * TwinLink.HalfGap, Vector2.zero);
            TwinLink.Tie(left, right, shapes);
        }

        // isAsleep: the hit was so hard that everything inside sleeps as well.
        public void OpenBox(FallingItem box, bool isAsleep)
        {
            ItemDefinition inside = box.Definition.splitInto;
            int last = box.Definition.splitCount - 1;
            float limit = PlayArea.HalfWidth - inside.size.x;
            Play(SoundId.Rip);
            Effects.Burst(box.Position, FlyPaper);
            for (int i = 0; i <= last; i++)
            {
                float place = last > 0 ? 2f * i / last - 1f : 0f;
                var at = new Vector2(Mathf.Clamp(box.Position.x + place * BoxSpread, -limit, limit), box.Position.y);
                FallingItem item = Spawn(inside, at, new Vector2(place, 1f) * BoxJump);
                if (isAsleep) item.SleepForGood();
            }
        }

        public void Remove(FallingItem item)
        {
            items.Remove(item);
            Destroy(item.gameObject);
        }

        public void HostileWasHit(FallingItem hostile)
        {
            Effects.Hit(hostile.Position, hostile.Definition.paperColor);
            Play(SoundId.Hit);
            cameraRig.Shake(tuning.hitShake);
        }

        // With the Static Spark card, every few hits jump over to the nearest other hostiles.
        public void MetalLanded(FallingItem hostile)
        {
            int needed = mode.Cards.HitsPerSpark;
            if (needed == 0 || ++hitsSinceSpark < needed) return;
            hitsSinceSpark = 0;

            ZapAround(hostile, tuning.sparkRange, tuning.sparkTargets, 1 + ExtraPower);
        }

        // Sparks jump from one hostile to the nearest others.
        private void ZapAround(FallingItem hostile, float range, int targets, int damage)
        {
            Vector2 from = hostile.Position;
            List<FallingItem> near = HostilesAround(from, range);
            near.Remove(hostile);
            if (near.Count == 0) return;
            Play(SoundId.Spark, SparkPitch);
            for (int i = 0; i < near.Count && i < targets; i++)
            {
                SparkLine.Create(from, near[i].Position, shapes);
                near[i].Zap(damage);
            }
        }

        // Nearest first.
        private List<FallingItem> HostilesAround(Vector2 place, float range)
        {
            var near = new List<FallingItem>();
            foreach (FallingItem item in items)
            {
                if (item.IsActiveHostile && Vector2.Distance(item.Position, place) <= range) near.Add(item);
            }
            near.Sort((a, b) => Vector2.Distance(a.Position, place).CompareTo(Vector2.Distance(b.Position, place)));
            return near;
        }

        public void MagicAppeared(FallingItem magic)
        {
            Effects.Sparkle(magic.Position);
            Play(SoundId.Star);
            switch (magic.Definition.magic)
            {
                case MagicKind.Battery: ShowTip(Tip.Battery, "A battery! Throw it, and\nit zaps several at once"); break;
                case MagicKind.Spring: ShowTip(Tip.Spring, "A spring! Throw it, and\nit jumps from one to the next"); break;
                case MagicKind.Bell: ShowTip(Tip.Bell, "A bell! Throw it, and\neverything gets sleepy and slow"); break;
            }
        }

        // hostile: the one that was hit.
        public void MagicUsed(MagicKind kind, FallingItem hostile)
        {
            if (kind == MagicKind.Battery)
            {
                ZapAround(hostile, tuning.batteryRange, tuning.batteryTargets, tuning.batteryPower * (1 + ExtraPower));
                return;
            }
            Play(kind == MagicKind.Bell ? SoundId.PulseReady : SoundId.Dive, kind == MagicKind.Bell ? BellPitch : SpringPitch);
            if (kind != MagicKind.Bell) return;
            BlastRing.Create(hostile.Position, tuning.bellRange, shapes);
            foreach (FallingItem item in HostilesAround(hostile.Position, tuning.bellRange)) item.MakeDrowsy(tuning.bellTime);
        }

        public void PersonAppeared()
        {
            Play(SoundId.Open);
            ShowTip(Tip.People, "A paper person! Catch them,\nand bring them to a roof");
        }

        public void PersonCaught(Vector2 at)
        {
            Play(SoundId.Stick, CatchPitch);
            Effects.Stick(at);
        }

        public void PersonSaved(Vector2 at)
        {
            Play(SoundId.Star);
            Effects.Saved(at);
            if (!IsPlaying) return;
            peopleSaved++;
            score.AddBonus(tuning.personScore);
            city.Repair(tuning.personRepair);
            hud.Shout("SAVED!", SavedColor);
            CountMission(MissionId.SavePeople);
        }

        public void BallHit(Vector2 position)
        {
            Play(SoundId.BallHit);
            hitStopLeft = tuning.ballHitStop;
            Effects.BallHit(position);
            cameraRig.Shake(tuning.ballShake);
            BlastRing.Create(position, tuning.splashRadius, shapes);
        }

        // The player let go right after a long, fast move.
        public void SwingThrown()
        {
            Play(SoundId.Dive, SwingPitch);
            if (Time.time >= nextSwingWordAt) hud.Shout("SWING!", Gold);
            nextSwingWordAt = Time.time + SwingWordGap;
            CountMission(MissionId.SwingThrows);
            // One thing at a time: first the plain throw.
            if (Guide.HasLearned) ShowTip(Tip.Swing, "Swing throw! After a long, fast\nmove, metal hits twice as hard");
        }

        public void SwingHit(Vector2 position)
        {
            Effects.SwingHit(position);
            cameraRig.Shake(tuning.swingShake);
        }

        public void MagnetWasHit(bool isStunned, Vector2 at)
        {
            Effects.Sting(at);
            StingCount++;
            ShowTip(Tip.Stung, "Ouch! Sharp points make\nyour circle smaller");
            hud.Flash(StingFlash);
            wasStunned |= isStunned;
            Play(isStunned ? SoundId.Stun : SoundId.Hurt);
            hitStopLeft = tuning.hurtHitStop;
            cameraRig.Shake(tuning.magnetShake);
        }

        public void HostileFellAsleep(FallingItem hostile)
        {
            if (!IsPlaying) return;
            asleepCount++;
            cheerUntil = Time.time + CheerTime;
            Effects.Asleep(hostile.Position);
            score.HostileSlept(hostile.Definition.score);
            city.Repair(mode.Cards.RepairPerHostile);
            Play(SoundId.Sleep, ComboPitch());

            CountMission(MissionId.SleepHostiles);
            if (mode.Album != null && mode.Album.Add(hostile.Definition.tool)) hud.Shout("NEW TOOL!", Gold);
            AddToSuper();
            if (!Challenge.HasPulse) return;
            bool wasReady = pulse.IsReady;
            pulse.Add();
            if (!pulse.IsReady || wasReady) return;
            Play(SoundId.PulseReady);
            ShowTip(Tip.PulseReady, "The pulse is full! Tap the\nbutton at the bottom right");
        }

        private void AddToSuper()
        {
            bool wasReady = Super.IsReady;
            Super.Add();
            if (!Super.IsReady || wasReady) return;
            Play(SoundId.PulseReady);
            ShowTip(Tip.Super, "What a combo! Tap the\nstar for SUPER mode");
        }

        // The note goes up with the combo.
        private float ComboPitch()
        {
            return 1f + (score.Multiplier - 1) * 0.06f;
        }

        public void CityWasHit(FallingItem hostile)
        {
            Play(SoundId.Tear);
            CutCount++;
            cameraRig.Shake(tuning.cityShake);
            Effects.CityTorn(hostile.Position);
            hud.Flash(CutFlash);
            if (!IsPlaying) return;
            if (IsGentle) return;
            city.TakeDamage(hostile.Definition.cityDamage * mode.CityDamageScale);
            score.BreakCombo();
        }
    }
}

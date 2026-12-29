using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The moving picture on a demo card. It plays a small scene over and over, with a hand that shows the move.
    // Uses unscaled time, because the game stands still while a card is open.
    public sealed class DemoPicture : MonoBehaviour
    {
        private const int Pieces = 3;
        private const int GiftDots = 12;
        private const float FlightTime = 0.2f;
        private const float RoofY = -214f;

        private static readonly Vector2 Size = new Vector2(820f, 620f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2[] Poles = { new Vector2(-50f, 80f), new Vector2(50f, 80f), new Vector2(0f, 108f) };
        private static readonly float[] Roofs = { -300f, -100f, 100f, 300f };
        private static readonly Vector2 Away = new Vector2(0f, 2000f);

        private static readonly Color Circle = new Color(0.56f, 0.94f, 1f);
        private static readonly Color Good = new Color(1f, 0.82f, 0.4f);
        private static readonly Color Bad = new Color(1f, 0.82f, 0.8f);
        private static readonly Color Pale = new Color(1f, 1f, 1f, 0.55f);
        private static readonly Color DotOff = new Color(1f, 0.97f, 0.92f, 0.45f);
        private static readonly Color DotOn = new Color(0.4f, 1f, 0.55f);
        private static readonly Color Ribbon = new Color(1f, 0.44f, 0.51f);

        // The colors of the five boxes, in the order of the worlds.
        private static readonly Color[] Backs = { new Color(0.4f, 0.35f, 0.81f), new Color(0.76f, 0.42f, 0.27f), new Color(0.17f, 0.45f, 0.47f), new Color(0.74f, 0.53f, 0.31f), new Color(0.2f, 0.47f, 0.33f) };
        private static readonly Color[] Walls = { new Color(1f, 0.79f, 0.38f), new Color(1f, 0.85f, 0.6f), new Color(1f, 0.62f, 0.74f), new Color(0.93f, 0.79f, 0.6f), new Color(0.87f, 0.5f, 0.31f) };
        private static readonly Color[] PartColors = { new Color(0.94f, 0.22f, 0.3f), new Color(1f, 0.82f, 0.4f), new Color(0.24f, 0.79f, 0.61f) };

        private readonly Image[] metal = new Image[Pieces];
        private readonly Image[] foes = new Image[Pieces];
        private readonly List<Image> bits = new List<Image>();
        private PaperUi ui;
        private GameArt art;
        private RectTransform panel;
        private RectTransform city;
        private Image magnet;
        private RectTransform circle;
        private RectTransform hand;
        private Image main;
        private Image second;
        private RectTransform pow;
        private Text word;
        private ItemDefinition foe;
        private Sprite treat;
        private Sprite tagPicture;
        private DemoId demo;
        private float age;

        public static void Create(PaperUi ui, RectTransform sheet, Vector2 place, DemoId demo, WorldList worlds, Dictionary<ToolId, ItemDefinition> tools)
        {
            int world = WorldOf(demo);
            Image back = ui.Picture(sheet, ui.Art.barFill, new Vector2(0.5f, 1f), place, Size);
            back.preserveAspect = false;
            back.color = Backs[world];
            back.gameObject.AddComponent<RectMask2D>();
            var picture = back.gameObject.AddComponent<DemoPicture>();
            picture.ui = ui;
            picture.art = ui.Art;
            picture.panel = back.rectTransform;
            picture.demo = demo;
            picture.foe = tools[FoeOf(demo)];
            picture.tagPicture = TagOf(worlds[world]);
            picture.Build(worlds[world], Walls[world], tools);
            picture.Play(0f);
        }

        // The metal that has its own demo, if this world has one.
        private static Sprite TagOf(WorldDefinition world)
        {
            foreach (LevelDrop drop in world.levels[0].drops)
            {
                if (!drop.item.IsHostile && drop.item.hasDemo) return drop.item.pictures[0];
            }
            return null;
        }

        private static int WorldOf(DemoId demo)
        {
            switch (demo)
            {
                case DemoId.Steam:
                case DemoId.Box: return 1;
                case DemoId.Buttons:
                case DemoId.Twins: return 2;
                case DemoId.Tilt: return 3;
                case DemoId.Claw:
                case DemoId.Shears:
                case DemoId.Sunflowers:
                case DemoId.PlantTag: return 4;
                default: return 0;
            }
        }

        private static ToolId FoeOf(DemoId demo)
        {
            switch (demo)
            {
                case DemoId.Steam: return ToolId.Fork;
                case DemoId.Twins: return ToolId.TwinScissors;
                case DemoId.Boss:
                case DemoId.WeakSpot: return ToolId.GiantScissors;
                case DemoId.Claw: return ToolId.Claw;
                case DemoId.Shears: return ToolId.Shears;
                case DemoId.Sunflowers:
                case DemoId.PlantTag: return ToolId.Rose;
                default: return ToolId.Pushpin;
            }
        }

        private void Build(WorldDefinition world, Color wall, Dictionary<ToolId, ItemDefinition> tools)
        {
            city = ui.Group("City");
            city.SetParent(panel, false);
            if (demo != DemoId.Album) AddCity(world, wall);
            BuildParts(world, tools);
            float foeSize = foe.boss != BossKind.None ? 330f : demo == DemoId.Twins || demo == DemoId.Claw || demo == DemoId.Shears ? 230f : 170f;
            for (int i = 0; i < Pieces; i++) foes[i] = Add(foe.pictures[0], foeSize);
            circle = Add(art.ring, 340f).rectTransform;
            circle.GetComponent<Image>().color = Circle;
            magnet = Add(art.magnet.pull, 240f);
            for (int i = 0; i < Pieces; i++) metal[i] = Add(MetalPicture(world, i), 80f);
            pow = Add(art.fxPow, 220f).rectTransform;
            hand = TutorialHand.AddHand(ui, panel, 160f);
            word = ui.Label(panel, "", 56, new Vector2(0.5f, 1f), new Vector2(0f, -52f), new Vector2(Size.x - 60f, 80f), Good);
            if (demo == DemoId.WeakSpot)
            {
                main.transform.SetSiblingIndex(pow.GetSiblingIndex());
                second.transform.SetSiblingIndex(pow.GetSiblingIndex());
            }
            foreach (Image image in foes) Hide(image);
            foreach (Image image in metal) Hide(image);
            Hide(magnet);
            circle.anchoredPosition = Away;
            hand.anchoredPosition = Away;
            pow.anchoredPosition = Away;
        }

        // The picture parts that only one scene has.
        private void BuildParts(WorldDefinition world, Dictionary<ToolId, ItemDefinition> tools)
        {
            switch (demo)
            {
                case DemoId.Album:
                    main = Add(art.menuAlbum, 380f);
                    second = Add(art.star, 130f);
                    break;
                case DemoId.Fan:
                    for (int i = 0; i < 6; i++) bits.Add(Add(art.fxArc, 110f, Pale));
                    main = Add(art.fanStand, 330f);
                    second = ui.Picture(main.rectTransform, art.fanBlades, Center, new Vector2(0f, 42f), Vector2.one * 176f);
                    break;
                case DemoId.Steam:
                    for (int i = 0; i < 9; i++) bits.Add(Add(art.fxPuff, 130f, Pale));
                    break;
                case DemoId.Box:
                    main = Add(tools[ToolId.PushpinBox].pictures[0], 230f);
                    break;
                case DemoId.Twins:
                    main = Add(art.barFill, 100f, Ribbon);
                    main.preserveAspect = false;
                    second = Add(art.dot, 96f);
                    bits.Add(ui.Picture(second.rectTransform, art.barFill, Center, Vector2.zero, new Vector2(9f, 38f)));
                    bits[0].preserveAspect = false;
                    bits[0].color = PaperUi.Ink;
                    bits[0].rectTransform.pivot = new Vector2(0.5f, 0f);
                    break;
                case DemoId.Gift:
                    second = Add(art.personChute, 250f);
                    main = Add(art.gift, 170f);
                    treat = world.levels[world.levels.Length - 1].magic[0].pictures[0];
                    for (int i = 0; i < GiftDots; i++) bits.Add(Add(art.dot, 26f));
                    break;
                case DemoId.Boss:
                    AddBar(PaperUi.Ink, 324f, 0f, 50f);
                    for (int i = 0; i < BossPlan.Parts; i++) AddBar(PartColors[i], 98f, (i - 1) * 104f, 30f);
                    break;
                case DemoId.Claw:
                    main = Add(art.ring, 120f, Circle);
                    break;
                case DemoId.Shears:
                    main = Add(art.star, 90f);
                    break;
                case DemoId.Sunflowers:
                    for (int i = 0; i < 3; i++) bits.Add(Add(art.sunflower, 300f));
                    break;
                case DemoId.PlantTag:
                    main = Add(art.fxGlow, 420f);
                    treat = tagPicture;
                    second = Add(treat, 190f);
                    break;
                case DemoId.WeakSpot:
                    main = Add(art.ring, 190f, Good);
                    second = Add(art.star, 74f);
                    break;
            }
        }

        private void AddBar(Color color, float width, float x, float height)
        {
            Image part = ui.Picture(panel, art.barFill, Center, new Vector2(x, 0f), new Vector2(width, height));
            part.preserveAspect = false;
            part.color = color;
            bits.Add(part);
        }

        private void AddCity(WorldDefinition world, Color wall)
        {
            for (int i = 0; i < Roofs.Length; i++)
            {
                Image house = ui.Picture(city, art.barFill, Center, new Vector2(Roofs[i], -310f), new Vector2(136f, 180f));
                house.preserveAspect = false;
                house.color = wall;
                ui.Picture(city, world.roofs[i], Center, new Vector2(Roofs[i], RoofY), new Vector2(186f, 110f));
            }
        }

        private Sprite MetalPicture(WorldDefinition world, int index)
        {
            if (demo == DemoId.Buttons) return world.surpriseItem.pictures[0];
            if (demo == DemoId.PlantTag) return treat;
            Sprite[] clips = System.Array.Find(world.levels[0].drops, drop => !drop.item.IsHostile).item.pictures;
            return clips[index % clips.Length];
        }

        private Image Add(Sprite sprite, float size)
        {
            return Add(sprite, size, Color.white);
        }

        private Image Add(Sprite sprite, float size, Color color)
        {
            Image image = ui.Picture(panel, sprite, Center, Vector2.zero, Vector2.one * size);
            image.color = color;
            return image;
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            Play(age);
        }

        private void Play(float time)
        {
            circle.localRotation = Quaternion.Euler(0f, 0f, -time * 20f);
            switch (demo)
            {
                case DemoId.Album: PlayAlbum(Mathf.Repeat(time, 3.6f)); break;
                case DemoId.Fan: PlayFan(Mathf.Repeat(time, 4.6f), time); break;
                case DemoId.Steam: PlaySteam(Mathf.Repeat(time, 5f), time); break;
                case DemoId.Buttons: PlayButtons(Mathf.Repeat(time, 4.4f)); break;
                case DemoId.Tilt: PlayTilt(Mathf.Repeat(time, 5f)); break;
                case DemoId.Box: PlayBox(Mathf.Repeat(time, 3.4f), Mathf.Repeat(time, 6.8f) > 3.4f); break;
                case DemoId.Twins: PlayTwins(Mathf.Repeat(time, 5.4f)); break;
                case DemoId.Gift: PlayGift(Mathf.Repeat(time, 5.6f), time); break;
                case DemoId.Boss: PlayBoss(Mathf.Repeat(time, 7f)); break;
                case DemoId.Claw: PlayClaw(Mathf.Repeat(time, 6.4f)); break;
                case DemoId.Shears: PlayShears(Mathf.Repeat(time, 6.2f), time); break;
                case DemoId.Sunflowers: PlaySunflowers(Mathf.Repeat(time, 5.2f), time); break;
                case DemoId.PlantTag: PlayPlantTag(Mathf.Repeat(time, 5f), time); break;
                default: PlayWeakSpot(Mathf.Repeat(time, 4.6f), time); break;
            }
        }

        // A sleeping pushpin jumps into the album, and a star pops up.
        private void PlayAlbum(float time)
        {
            Put(main, new Vector2(170f, -10f), 1f + Pop(time, 1.5f) * 0.08f);
            Put(foes[0], foe.asleepPicture, Vector2.Lerp(new Vector2(-230f, -10f), new Vector2(170f, 10f), Ease(time, 0.8f, 1.5f)) + Vector2.up * Arc(time, 0.8f, 1.5f, 130f), 1.3f - Ease(time, 0.8f, 1.5f) * 0.9f);
            if (time > 1.5f) Hide(foes[0]);
            Put(second, new Vector2(170f, 210f), time > 1.5f ? Mathf.Min(1f, (time - 1.5f) / 0.2f) + Pop(time, 1.5f) * 0.4f : 0f);
            Say(time > 1.5f ? "FOUND!" : "ZZZ...", Good);
        }

        // The pushpin drifts away, and the magnet goes along.
        private void PlayFan(float time, float total)
        {
            Put(main, new Vector2(-330f, 40f), 1f);
            second.rectTransform.localRotation = Quaternion.Euler(0f, 0f, total * 700f);
            for (int i = 0; i < bits.Count; i++)
            {
                float x = Mathf.Repeat(total * 520f + i * 170f, 900f) - 420f;
                Put(bits[i], new Vector2(x, 200f - i * 62f), 1f);
            }
            const float letGo = 2.7f;
            Vector2 place = FanPath(Mathf.Min(time, letGo + FlightTime));
            Vector2 stand = Vector2.Lerp(new Vector2(-150f, -70f), FanPath(letGo) + new Vector2(-60f, -210f), Ease(time, 0.6f, 2.4f));
            bool isHit = Throw(time, letGo, stand, place, 1);
            ShowFoe(0, place, isHit, time - letGo);
            Say(isHit ? "GOOD!" : "FOLLOW IT", Good);
        }

        private static Vector2 FanPath(float time)
        {
            return new Vector2(-170f + 130f * time, 270f - 72f * time);
        }

        private void PlaySteam(float time, float total)
        {
            for (int i = 0; i < bits.Count; i++)
            {
                float rise = Mathf.Repeat(total * 0.45f + i * 0.37f, 1f);
                Put(bits[i], new Vector2(-340f + i * 85f + Mathf.Sin(total + i) * 14f, -200f + rise * 480f), 0.5f + rise);
                bits[i].color = new Color(1f, 1f, 1f, 0.5f * (1f - rise));
            }
            const float letGo = 3.4f;
            var place = new Vector2(230f, 210f - 34f * Mathf.Min(time, letGo));
            Vector2 stand = Vector2.Lerp(new Vector2(-250f, -70f), new Vector2(40f, -90f), Ease(time, 0.6f, 2.4f));
            bool isHit = Throw(time, letGo, stand, place, Pieces);
            ShowFoe(0, place, isHit, time - letGo);
            Say(isHit ? "GOOD!" : "SLOW...", Good);
        }

        // The buttons land on the roofs, and the magnet picks them up.
        private void PlayButtons(float time)
        {
            float x = Mathf.Lerp(-230f, 210f, Ease(time, 1.8f, 3.2f));
            var stand = new Vector2(x, -20f);
            PlaceMagnet(stand, time > 3.3f ? art.magnet.happy : art.magnet.pull, 340f, true);
            for (int i = 0; i < Pieces; i++)
            {
                float roof = -200f + i * 200f;
                var place = new Vector2(roof, Mathf.Max(-140f, 360f - 620f * Mathf.Max(0f, time - i * 0.25f)));
                float share = Ease(time, 1.8f + i * 0.5f, 2f + i * 0.5f);
                Put(metal[i], Vector2.Lerp(place, stand + Poles[i], share), 1f);
            }
            Say(time < 1.6f ? "LOOK!" : "PICK UP", Good);
        }

        private void PlayTilt(float time)
        {
            float angle = 7f * (Ease(time, 0.6f, 1.2f) - Ease(time, 3.8f, 4.4f));
            city.localRotation = Quaternion.Euler(0f, 0f, angle);
            float slide = Ease(time, 0.9f, 1.9f);
            Vector2 stand = Vector2.Lerp(new Vector2(170f, 60f), new Vector2(-230f, 0f), Ease(time, 1.9f, 2.7f));
            PlaceMagnet(stand, time > 3.2f ? art.magnet.happy : art.magnet.pull, 340f, true);
            for (int i = 0; i < Pieces; i++)
            {
                var from = new Vector2(-140f + i * 180f, -140f);
                var to = new Vector2(-340f + i * 78f, -170f);
                float share = Ease(time, 2.7f + i * 0.15f, 2.9f + i * 0.15f);
                Put(metal[i], Vector2.Lerp(Vector2.Lerp(from, to, slide), stand + Poles[i], share), 1f);
            }
            Say(time < 1.9f ? "IT SLIDES" : "OVER THERE!", Good);
        }

        // First with one piece, then with a ball.
        private void PlayBox(float time, bool isBall)
        {
            const float letGo = 1.3f;
            var place = new Vector2(170f, 110f);
            bool isHit = Throw(time, letGo, new Vector2(-120f, -30f), place, isBall ? Pieces : 1);
            float since = Mathf.Max(0f, time - letGo - FlightTime);
            Put(main, place, isHit ? 0f : 1f);
            for (int i = 0; i < Pieces; i++)
            {
                if (!isHit)
                {
                    Hide(foes[i]);
                    continue;
                }
                float spread = Mathf.Min(1f, since / 0.25f);
                Vector2 pin = place + new Vector2((i - 1) * 130f * spread, 40f * spread - (isBall ? 24f : 130f) * since);
                Put(foes[i], isBall ? foe.asleepPicture : foe.pictures[0], pin, 1f);
            }
            if (isHit) Say(isBall ? "ALL ASLEEP!" : "OH NO, THREE!", isBall ? Good : Bad);
            else Say(isBall ? "3 pieces: a ball!" : "1 piece", Good);
        }

        // One dozes under its clock until the other one sleeps too.
        private void PlayTwins(float time)
        {
            const float first = 1.1f;
            const float other = 3.2f;
            var left = new Vector2(20f, 60f);
            var right = new Vector2(280f, 60f - 16f * Mathf.Min(time, other));
            bool isSecond = time > 1.9f;
            Vector2 stand = Vector2.Lerp(new Vector2(-190f, -60f), new Vector2(60f, -130f), Ease(time, 1.9f, 2.9f));
            bool isHit = Throw(time, isSecond ? other : first, stand, isSecond ? right : left, 1);
            bool isLeftAsleep = isSecond || isHit;
            bool isRightAsleep = isSecond && isHit;
            Put(foes[0], isLeftAsleep ? foe.asleepPicture : foe.pictures[0], left, 1f);
            Put(foes[1], isRightAsleep ? foe.asleepPicture : foe.pictures[0], right, 1f);
            Vector2 line = right - left;
            Put(main, (left + right) * 0.5f + Vector2.down * 16f, 1f);
            main.rectTransform.sizeDelta = new Vector2(line.magnitude, 16f);
            main.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg);
            Put(second, left + Vector2.up * 138f, isLeftAsleep && !isRightAsleep ? 1f : 0f);
            bits[0].rectTransform.localRotation = Quaternion.Euler(0f, 0f, -360f * (time - first) / 4f);
            Say(isRightAsleep ? "BOTH ASLEEP!" : isLeftAsleep ? "QUICK!" : "ONE...", Good);
        }

        // Three seconds in the circle, and out comes a battery.
        private void PlayGift(float time, float total)
        {
            const float start = 0.9f;
            float held = Mathf.Clamp01((time - start) / MysteryGift.OpenTime);
            bool isOpen = held >= 1f;
            var place = new Vector2(90f, 0f);
            PlaceMagnet(Vector2.Lerp(new Vector2(-280f, -90f), new Vector2(-70f, -60f), Ease(time, 0.2f, 0.9f)), isOpen ? art.magnet.happy : art.magnet.strain, 480f, !isOpen);
            main.sprite = isOpen ? treat : art.gift;
            Put(main, place, isOpen ? 1f + Pop(time, start + MysteryGift.OpenTime) * 0.4f : 1f);
            main.rectTransform.localRotation = Quaternion.Euler(0f, 0f, held > 0f && !isOpen ? Mathf.Sin(total * 40f) * 6f : 0f);
            Put(second, place + Vector2.up * 146f, isOpen ? 0f : 1f);
            for (int i = 0; i < GiftDots; i++)
            {
                Vector2 dot = Quaternion.Euler(0f, 0f, -360f * i / GiftDots) * Vector2.up * 128f;
                Put(bits[i], place + dot, isOpen ? 0f : 1f);
                bits[i].color = i < held * GiftDots ? DotOn : DotOff;
            }
            ShowPow(time, start + MysteryGift.OpenTime, place);
            Say(isOpen ? "YOURS!" : held > 0f ? "HOLD... " + Mathf.CeilToInt((1f - held) * MysteryGift.OpenTime) : "", Good);
        }

        // The boss cuts the city, jumps up again, and loses one color after the other.
        private void PlayBoss(float time)
        {
            const float land = 1.3f;
            const float round = 1.15f;
            const float fight = 2.5f;
            float y = Mathf.Lerp(130f, -40f, Mathf.Clamp01(time / land)) + 170f * Ease(time, land, 2f);
            var place = new Vector2(190f, y);
            int turn = Mathf.Clamp(Mathf.FloorToInt((time - fight) / round), 0, 2);
            float letGo = fight + turn * round + 0.5f;
            bool isHit = Throw(time, letGo, new Vector2(-190f, -70f), place, Pieces);
            int lost = turn + (isHit ? 1 : 0);
            bool isAsleep = lost == BossPlan.Parts;
            Put(foes[0], isAsleep ? foe.asleepPicture : isHit ? foe.hurtPicture : foe.pictures[0], place, 1f);
            var bar = new Vector2(-190f, 170f);
            Put(bits[0], bar, 1f);
            for (int i = 0; i < BossPlan.Parts; i++) Put(bits[i + 1], bar + Vector2.right * (i - 1) * 104f, i < BossPlan.Parts - lost ? 1f : 0f);
            if (time < fight) ShowPow(time, land, new Vector2(190f, -170f));
            Say(time < land ? "LOOK OUT!" : time < fight ? "IT JUMPS UP" : isAsleep ? "ASLEEP!" : "KEEP GOING!", time < land ? Bad : Good);
        }

        private void PlayWeakSpot(float time, float total)
        {
            const float open = 1.4f;
            const float letGo = 2.3f;
            var place = new Vector2(180f, 60f);
            bool isHit = Throw(time, letGo, new Vector2(-170f, -60f), place, Pieces);
            Put(foes[0], isHit ? foe.hurtPicture : foe.pictures[0], place, 1f);
            foes[0].rectTransform.localScale = new Vector3(time > open ? 1.25f : 1f, 1f, 1f);
            bool isGlowing = time > open && time < 3.6f;
            Put(main, place + Vector2.down * 26f, isGlowing ? 1f + Mathf.Sin(total * 7f) * 0.1f : 0f);
            Put(second, place + Vector2.down * 26f, isGlowing && !isHit ? 1f : 0f);
            Say(time < open ? "WAIT..." : isHit ? "x2" : "NOW!", time < open ? Bad : Good);
        }

        // The claw takes a clip, the first throw only knocks off the shield, and the second one works.
        private void PlayClaw(float time)
        {
            const float steal = 1f;
            const float first = 2.4f;
            const float other = 4.2f;
            Vector2 place = Vector2.Lerp(new Vector2(250f, 190f), new Vector2(130f, 70f), Ease(time, 0.2f, steal)) + Vector2.up * 60f * Ease(time, 1.4f, 2f);
            Vector2 stand = Vector2.Lerp(new Vector2(-60f, -90f), new Vector2(-150f, -90f), Ease(time, 1.3f, 2f));
            Vector2 teeth = place + Vector2.down * 60f;
            bool isSecond = time > 3.3f;
            bool isHit = Throw(time, isSecond ? other : first, stand, place, isSecond ? Pieces : 1);
            bool isAsleep = isSecond && isHit;
            bool hasShield = time > steal + FlightTime && !isSecond && !isHit;
            Put(foes[0], isAsleep ? foe.asleepPicture : foe.pictures[0], place, 1f);
            Put(main, teeth, hasShield ? 1f : 0f);
            // The stolen clip, on its way there and back.
            if (time > steal && time < first || isAsleep) Put(metal[2], Vector2.Lerp(isAsleep ? teeth : stand + Poles[2], isAsleep ? stand + Poles[2] : teeth, (time - (isAsleep ? other + FlightTime : steal)) / FlightTime), 1f);
            Say(time < steal ? "WATCH OUT!" : time < first ? "STOLEN!" : isAsleep ? "BACK AGAIN!" : isSecond ? "NOW!" : isHit ? "CLINK!" : "STOLEN!", time < first && time > steal ? Bad : Good);
        }

        private void PlayShears(float time, float total)
        {
            const float open = 2.9f;
            const float first = 1.3f;
            const float other = 3.8f;
            var place = new Vector2(180f, 60f);
            bool isSecond = time > 2.4f;
            bool isHit = Throw(time, isSecond ? other : first, new Vector2(-170f, -60f), place, Pieces);
            bool isAsleep = isSecond && isHit;
            bool isOpen = time > open && !isAsleep;
            Put(foes[0], isAsleep ? foe.asleepPicture : isOpen ? foe.openPicture : foe.pictures[0], place, 1f);
            Put(main, place + Vector2.up * 96f, isOpen ? 1f + Mathf.Sin(total * 8f) * 0.15f : 0f);
            Say(isAsleep ? "x2" : isOpen ? "OPEN: NOW!" : isHit ? "ONLY HALF" : "CLOSED...", isOpen || isAsleep ? Good : Bad);
        }

        // A rose falls onto the flowers, and flies back up.
        private void PlaySunflowers(float time, float total)
        {
            const float touch = 1.9f;
            float grown = Ease(time, 0.2f, 0.9f) - Ease(time, 4.6f, 5.1f);
            for (int i = 0; i < bits.Count; i++)
            {
                Put(bits[i], new Vector2((i - 1) * 260f, -480f + 300f * grown), 1f + (i == 1 ? 0.14f * Pop(time, touch) : 0f));
                bits[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(total * 3f + i) * 5f);
            }
            float y = time < touch ? Mathf.Lerp(270f, 10f, time / touch) : 10f + 230f * Mathf.Sin(Mathf.Clamp01((time - touch) / 1.8f) * Mathf.PI * 0.5f);
            Put(foes[0], foe.pictures[0], new Vector2(0f, y), 1f);
            foes[0].rectTransform.localRotation = Quaternion.Euler(0f, 0f, time > touch ? Mathf.Sin(total * 14f) * 8f : 0f);
            Say(time < touch ? "HERE IT COMES" : "BOING!", Good);
        }

        // The tag shines, and then one of them does the work of three clips.
        private void PlayPlantTag(float time, float total)
        {
            const float letGo = 3.2f;
            bool isShown = time < 1.7f;
            Put(main, Vector2.zero, isShown ? 1f + Mathf.Sin(total * 5f) * 0.12f : 0f);
            Put(second, Vector2.zero, isShown ? Mathf.Min(1f, time / 0.25f) + Pop(time, 0.25f) * 0.2f : 0f);
            if (isShown)
            {
                Hide(foes[0]);
                Hide(magnet);
                foreach (Image image in metal) Hide(image);
                circle.anchoredPosition = Away;
                hand.anchoredPosition = Away;
                pow.anchoredPosition = Away;
                Say("POWER 3!", Good);
                return;
            }
            var place = new Vector2(190f, 130f - 24f * (Mathf.Min(time, letGo) - 1.7f));
            bool isHit = Throw(time, letGo, new Vector2(-150f, -60f), place, 1);
            ShowFoe(0, place, isHit, time - letGo);
            Say(isHit ? "GOOD!" : "JUST ONE", Good);
        }

        // ---- Shared moves ----

        // The magnet holds, lets go, and the metal flies to its goal. Returns true once it has hit.
        private bool Throw(float time, float letGo, Vector2 stand, Vector2 goal, int count)
        {
            bool isGone = time > letGo;
            bool isHit = time > letGo + FlightTime;
            Sprite mood = isHit ? art.magnet.happy : isGone ? art.magnet.shout : art.magnet.strain;
            PlaceMagnet(stand, mood, isGone ? 150f : Mathf.Lerp(150f, 420f, Ease(time, 0.1f, 0.8f)), !isGone);
            for (int i = 0; i < Pieces; i++)
            {
                if (i >= count || isHit) Hide(metal[i]);
                else Put(metal[i], Vector2.Lerp(stand + Poles[i], goal, (time - letGo) / FlightTime), 1f);
            }
            ShowPow(time, letGo + FlightTime, goal);
            return isHit;
        }

        private void ShowFoe(int index, Vector2 place, bool isAsleep, float since)
        {
            Put(foes[index], isAsleep ? foe.asleepPicture : foe.pictures[0], place + (isAsleep ? Vector2.down * since * 26f : Vector2.zero), 1f);
        }

        private void ShowPow(float time, float at, Vector2 place)
        {
            float burst = (time - at) / 0.35f;
            bool isShown = burst > 0f && burst < 1f;
            pow.anchoredPosition = isShown ? place : Away;
            pow.localScale = Vector3.one * (0.7f + burst * 0.8f);
        }

        private void PlaceMagnet(Vector2 place, Sprite mood, float circleSize, bool isHolding)
        {
            magnet.sprite = mood;
            Put(magnet, place, 1f);
            circle.anchoredPosition = place;
            circle.sizeDelta = Vector2.one * circleSize;
            hand.anchoredPosition = place + new Vector2(30f, -86f) + (isHolding ? Vector2.zero : new Vector2(60f, -30f));
            hand.localScale = Vector3.one * (isHolding ? 0.92f : 1.1f);
        }

        private static void Put(Image image, Sprite sprite, Vector2 place, float size)
        {
            image.sprite = sprite;
            Put(image, place, size);
        }

        private static void Put(Image image, Vector2 place, float size)
        {
            image.rectTransform.anchoredPosition = place;
            image.rectTransform.localScale = Vector3.one * size;
        }

        private static void Hide(Image image)
        {
            image.rectTransform.anchoredPosition = Away;
        }

        private void Say(string text, Color color)
        {
            word.text = Words.Of(text);
            word.color = color;
        }

        private static float Ease(float time, float start, float end)
        {
            return Mathf.SmoothStep(0f, 1f, (time - start) / (end - start));
        }

        // A short bump that fades away.
        private static float Pop(float time, float at)
        {
            return time < at ? 0f : Mathf.Clamp01(1f - (time - at) / 0.3f);
        }

        private static float Arc(float time, float start, float end, float height)
        {
            float share = Mathf.Clamp01((time - start) / (end - start));
            return height * 4f * share * (1f - share);
        }
    }
}

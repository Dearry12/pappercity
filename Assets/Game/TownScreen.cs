using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The People town: six streets with two plots each, below a square for the things of the whole town. It scrolls up and down.
    // A tap on a house or its resident opens the card with the wish.
    public sealed class TownScreen : MonoBehaviour
    {
        private const float Width = 1080f;
        private const float SkyHeight = 520f;
        private const float SquareHeight = 380f;
        private const float RowHeight = 610f;
        private const float HouseLine = 440f;
        private const float RoadTop = 462f;
        private const float RoadHeight = 126f;
        private const float WalkLine = 566f;
        private const float BottomRoom = 330f;
        private const float LeftPlot = 292f;
        private const float PlotStep = 498f;
        private const float PersonHeight = 168f;
        private const float BarWidth = 560f;
        private const float EveningFrom = 18f;
        private const float MorningFrom = 6f;
        private const int Rows = 6;
        private const int LampFrom = 2;
        private const int SkyFrom = 3;
        private const int FountainFrom = 4;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Color Sky = new Color(0.56f, 0.84f, 0.91f);
        private static readonly Color Grass = new Color(0.663f, 0.875f, 0.627f);
        private static readonly Color Road = new Color(0.9f, 0.78f, 0.6f);
        private static readonly Color RoadLine = new Color(1f, 0.97f, 0.92f, 0.8f);
        private static readonly Color Evening = new Color(0.11f, 0.08f, 0.32f, 0.4f);
        private static readonly Color Glow = new Color(1f, 0.85f, 0.45f, 0.17f);
        private static readonly Color HeartColor = new Color(0.94f, 0.22f, 0.3f);

        private readonly List<TownWalker> walkers = new List<TownWalker>();
        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private Town town;
        private TownArt art;
        private RectTransform root;
        private RectTransform content;
        private RectTransform header;
        private DragScroll scroll;
        private Text gems;
        private Text scraps;
        private Transform plane;
        private Transform train;
        private Transform balloon;
        private float squareHeight;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign)
        {
            RectTransform group = PageKit.CreatePlain(ui, "Town", Grass);
            var screen = group.gameObject.AddComponent<TownScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.town = campaign.Town;
            screen.art = ui.Art.town;
            screen.root = group;
            screen.Build();
        }

        // How much of the page width the town needs. Wide screens show it a little smaller.
        private float Scale => root.rect.width > 0f ? root.rect.width / Width : 1f;
        private float StreetsTop => SkyHeight + squareHeight;
        private float FullHeight => StreetsTop + Rows * RowHeight + BottomRoom;

        private void Build()
        {
            scroll = root.gameObject.AddComponent<DragScroll>();
            BuildTown();

            header = ui.Group("Header");
            header.SetParent(root, false);
            PageKit.AddHoles(ui, header);
            PageKit.AddTitle(ui, header, ui.Art.washiOrange, "Town", 230f);
            gems = PageKit.AddCounter(ui, header, ui.Art.gem, 0, 404f, 210f);
            scraps = PageKit.AddCounter(ui, header, ui.Art.scrap, 0, 158f, 270f);
            AddCovers();
            Refresh();
        }

        // The counters and the bar with the Home button lie over the town.
        private void AddCovers()
        {
            scroll.AddCover((RectTransform)gems.transform.parent);
            scroll.AddCover((RectTransform)scraps.transform.parent);
            RectTransform home = ui.Picture(header, ui.Art.barFill, BottomCenter, new Vector2(0f, NavigationBar.HomeAbove * 0.5f), new Vector2(270f, NavigationBar.HomeAbove)).rectTransform;
            home.GetComponent<Image>().color = Color.clear;
            scroll.AddCover(home);
        }

        // Shows the numbers again, and the sheets that depend on them.
        private void Refresh()
        {
            gems.text = campaign.Wallet.Gems.ToString();
            scraps.text = campaign.Scraps.ToString();
            foreach (string old in new[] { "Stage", "Newcomers" })
            {
                Transform part = header.Find(old);
                if (part == null) continue;
                part.name = "Old";
                Destroy(part.gameObject);
            }
            AddStage();
            AddNewcomers();
        }

        private void AddStage()
        {
            int stage = town.Stage;
            RectTransform sheet = ui.Picture(header, ui.Art.paper, TopCenter, new Vector2(20f, -222f), new Vector2(1000f, 124f)).rectTransform;
            sheet.name = "Stage";
            scroll.AddCover(sheet);
            Text title = ui.Label(sheet, stage + ". " + TownText.StageName(stage), 42, Center, new Vector2(-300f, 2f), new Vector2(340f, 60f), PaperUi.Ink);
            title.alignment = TextAnchor.MiddleLeft;
            var place = new Vector2(190f, 0f);
            bool isLast = stage == Town.Stages;
            int from = Town.HeartsFor(stage);
            int next = isLast ? Residents.Count * Residents.Wishes : Town.HeartsFor(stage + 1);
            ui.Picture(sheet, ui.Art.barBack, Center, place, new Vector2(BarWidth, 52f)).preserveAspect = false;
            float share = Mathf.Clamp01((town.Hearts - from) / (float)(next - from));
            Image fill = ui.Picture(sheet, ui.Art.barFill, Center, place, new Vector2((BarWidth - 12f) * share, 38f));
            fill.preserveAspect = false;
            fill.color = HeartColor;
            fill.rectTransform.pivot = new Vector2(0f, 0.5f);
            fill.rectTransform.anchoredPosition = place + Vector2.left * (BarWidth * 0.5f - 6f);
            ui.Label(sheet, town.Hearts + " / " + next, 36, Center, place, new Vector2(BarWidth, 52f), PaperUi.Ink);
            ui.Picture(sheet, art.heart, Center, place + Vector2.left * (BarWidth * 0.5f - 6f), Vector2.one * 86f);
        }

        // Saved paper people on their way to a new resident. The button is red when someone waits at the gate.
        private void AddNewcomers()
        {
            if (town.NextChoices(null).Count == 0) return;
            int waiting = Mathf.Max(0, campaign.TotalPeople - town.PeopleUsed);
            bool isReady = town.CanWelcome(campaign.TotalPeople);
            PaperButton button = ui.Button(header, isReady ? ui.Art.yellow : ui.Art.paper, "", null, new Vector2(0f, 0f), new Vector2(232f, 96f), new Vector2(390f, 124f), OpenNewcomers);
            button.name = "Newcomers";
            var sheet = (RectTransform)button.transform;
            scroll.AddCover(sheet);
            ui.Picture(sheet, art.Of(town.NextChoices(campaign.PeopleFrom)[0]), Center, new Vector2(-136f, 4f), new Vector2(84f, 104f));
            string text = isReady ? "Someone new!" : "Saved " + Mathf.Min(waiting, Town.PeoplePerResident) + " / " + Town.PeoplePerResident;
            ui.Label(sheet, text, 38, Center, new Vector2(46f, 2f), new Vector2(270f, 60f), PaperUi.Ink);
        }

        // Builds the town again after every change. Everyone goes on from where they were.
        private void BuildTown()
        {
            var places = new List<float>();
            foreach (TownWalker walker in walkers) places.Add(walker.StreetX);
            walkers.Clear();
            float offset = scroll.Offset;
            if (content != null) Destroy(content.gameObject);

            squareHeight = HasSquare() ? SquareHeight : 0f;
            content = ui.Group("Streets");
            content.SetParent(root, false);
            content.SetAsFirstSibling();
            content.anchorMin = TopLeft;
            content.anchorMax = TopLeft;
            content.pivot = TopLeft;
            content.sizeDelta = new Vector2(Width, FullHeight);
            content.localScale = Vector3.one * Scale;
            root.Find(ui.Art.barFill.name).SetAsFirstSibling();

            AddLandscape();
            AddSquare();
            for (int row = 0; row < Rows; row++) AddRoad(row);
            for (int plot = 0; plot < Residents.Count; plot++) AddPlot(plot);
            for (int i = 0; i < town.Residents.Count; i++) AddWalker(i, i < places.Count ? places[i] : (float?)null);
            AddLights();
            scroll.Setup(content, root, FullHeight);
            scroll.JumpTo(offset);
        }

        private Image Block(Color color, float top, float height, float overlap = 0f)
        {
            Image block = ui.Picture(content, ui.Art.barFill, TopCenter, new Vector2(0f, -top - height * 0.5f), new Vector2(Width + overlap * 2f, height));
            block.preserveAspect = false;
            block.type = Image.Type.Simple;
            block.color = color;
            return block;
        }

        private RectTransform Put(Sprite picture, float x, float bottom, float size)
        {
            return TownPictures.Stand(ui, content, picture, TopLeft, new Vector2(x, -bottom), size);
        }

        private void AddLandscape()
        {
            Block(Sky, -1000f, SkyHeight + 1000f, 1600f);
            if (town.Stage >= SkyFrom)
            {
                Put(art.rainbow, 560f, SkyHeight - 30f, 0.5f);
                balloon = Put(art.balloon, 200f, SkyHeight - 40f, 0.55f);
            }
            if (town.Owns(TownGood.Kites)) Put(art.Of(TownGood.Kites), 880f, SkyHeight - 10f, 0.75f);
            Image hill = ui.Picture(content, art.hill, TopCenter, new Vector2(0f, -SkyHeight + 50f), new Vector2(1500f, 110f));
            hill.preserveAspect = false;
            if (town.Owns(TownGood.PaperPlane)) plane = Put(art.Of(TownGood.PaperPlane), 300f, SkyHeight - 120f, 0.8f);
        }

        private bool HasSquare()
        {
            return town.Stage >= FountainFrom || town.Owns(TownGood.IceCream) || town.Owns(TownGood.Clock) || town.Owns(TownGood.Statue);
        }

        // The things that belong to everyone stand on the square, in front of the first street.
        private void AddSquare()
        {
            float line = SkyHeight + squareHeight - 90f;
            if (town.Stage == Town.Stages) Put(art.stage, 740f, line - 40f, 0.95f);
            if (town.Owns(TownGood.Statue)) Put(art.Of(TownGood.Statue), 120f, line - 20f, 0.8f);
            if (town.Owns(TownGood.Clock)) Put(art.Of(TownGood.Clock), 990f, line - 10f, 0.8f);
            if (town.Owns(TownGood.IceCream)) Put(art.Of(TownGood.IceCream), 300f, line + 24f, 0.8f);
            if (town.Stage >= FountainFrom) Put(art.fountain, 500f, line + 50f, 0.85f);
        }

        private void AddRoad(int row)
        {
            float top = StreetsTop + row * RowHeight + RoadTop;
            Block(Road, top, RoadHeight, 1600f);
            for (int i = 0; i < 9; i++)
            {
                Image line = ui.Picture(content, ui.Art.barFill, TopLeft, new Vector2(60f + i * 120f, -top - RoadHeight * 0.5f), new Vector2(62f, 12f));
                line.preserveAspect = false;
                line.type = Image.Type.Simple;
                line.color = RoadLine;
            }
            if (row == 0 && town.Owns(TownGood.Train)) train = Put(art.Of(TownGood.Train), 500f, top + 62f, 0.75f);
        }

        // Where the house of a plot stands.
        private static Vector2 PlotAt(int plot, float streetsTop)
        {
            return new Vector2(LeftPlot + plot % 2 * PlotStep, -(streetsTop + plot / 2 * RowHeight + HouseLine));
        }

        private void AddPlot(int plot)
        {
            Vector2 spot = PlotAt(plot, StreetsTop);
            if (plot < town.Residents.Count)
            {
                Resident resident = town.Residents[plot];
                TownPictures.AddHouse(ui, content, resident, TopLeft, spot);
                if (plot == 1 && town.Owns(TownGood.Bunting)) Put(art.Of(TownGood.Bunting), Width * 0.5f, -spot.y - 340f, 1.32f);
                AddTouch(spot + Vector2.up * 180f, new Vector2(440f, 400f), () => OpenCard(plot));
                return;
            }

            bool isOpen = plot < town.Plots;
            RectTransform free = TownPictures.Stand(ui, content, art.plot, TopLeft, spot, TownPictures.HouseSize);
            if (!isOpen) ui.Picture(free, ui.Art.iconLock, Center, new Vector2(0f, 30f), Vector2.one * 80f).color = Color.white;
            string text = isOpen ? "Free plot" : TownText.StageName(Town.StageOfPlot(plot));
            ui.Label(free, text, 38, Center, new Vector2(0f, isOpen ? 0f : -54f), new Vector2(280f, 60f), PaperUi.Ink);
        }

        private void AddTouch(Vector2 place, Vector2 size, System.Action onClick)
        {
            ui.Button(content, ui.Art.barFill, "", null, TopLeft, place, size, onClick).GetComponent<Image>().color = Color.clear;
        }

        private void AddWalker(int index, float? oldPlace)
        {
            Resident resident = town.Residents[index];
            Vector2 house = PlotAt(index, StreetsTop);
            float middle = Width * 0.5f;
            float from = index % 2 == 0 ? 90f : middle - 130f;
            float to = index % 2 == 0 ? middle + 130f : Width - 90f;
            float line = StreetsTop + index / 2 * RowHeight + WalkLine + (index % 2 == 0 ? 0f : 22f);
            var start = new Vector2(oldPlace ?? house.x + Random.Range(-90f, 90f), -line);

            RectTransform place = ui.Group("Resident");
            place.SetParent(content, false);
            place.anchorMin = TopLeft;
            place.anchorMax = TopLeft;
            place.sizeDelta = Vector2.zero;
            place.pivot = BottomCenter;
            place.anchoredPosition = start;
            RectTransform person = TownPictures.AddPerson(ui, place, resident, Center, Vector2.zero, PersonHeight);
            if (resident.Wish.HasValue) AddWish(place, resident);
            ui.Button(place, ui.Art.barFill, "", null, Center, new Vector2(0f, PersonHeight * 0.5f), new Vector2(150f, PersonHeight), () => OpenCard(index)).GetComponent<Image>().color = Color.clear;

            var walker = place.gameObject.AddComponent<TownWalker>();
            walker.Setup(person, start, from, to, SeatOf(resident, house), town.Stage == Town.Stages);
            walkers.Add(walker);
        }

        private static Vector2? SeatOf(Resident resident, Vector2 house)
        {
            if (TownWalker.IsSeat(resident.Look(LookSpot.Left))) return house + new Vector2(-TownPictures.YardDistance, 22f);
            if (TownWalker.IsSeat(resident.Look(LookSpot.Right))) return house + new Vector2(TownPictures.YardDistance, 22f);
            return null;
        }

        // The bubble shows the wish. A green arrow means that the player can make it right now.
        private void AddWish(RectTransform place, Resident resident)
        {
            RectTransform bubble = ui.Picture(place, art.bubble, Center, new Vector2(74f, PersonHeight + 44f), new Vector2(134f, 112f)).rectTransform;
            ui.Picture(bubble, art.Of(resident.Wish.Value), Center, new Vector2(0f, 14f), new Vector2(92f, 70f));
            if (campaign.CanPay(town.WishPrice(resident))) ui.Picture(bubble, ui.Art.arrowUp, Center, new Vector2(58f, 44f), Vector2.one * 52f);
        }

        // Street lamps from the second stage on. In the evening of the phone's clock they light up.
        private void AddLights()
        {
            float hour = System.DateTime.Now.Hour;
            bool isEvening = hour >= EveningFrom || hour < MorningFrom;
            if (isEvening && town.Stage >= LampFrom) Block(Evening, -1000f, FullHeight + 2000f, 1600f);
            if (town.Stage < LampFrom) return;
            for (int row = 0; row < (town.Plots + 1) / 2; row++)
            {
                float line = StreetsTop + row * RowHeight + RoadTop + RoadHeight + 14f;
                Put(art.Of(TownGood.Lamp), Width * 0.5f, line, 0.72f);
                if (!isEvening) continue;
                for (int ring = 0; ring < 3; ring++)
                {
                    ui.Picture(content, ui.Art.dot, TopLeft, new Vector2(Width * 0.5f, -line + 138f), Vector2.one * (90f + ring * 66f)).color = Glow;
                }
            }
        }

        private void OpenCard(int index)
        {
            Resident resident = town.Residents[index];
            walkers[index].Jump(0.8f);
            sounds.Play(SoundId.Stick, 1.2f);
            ResidentCard.Open(ui, campaign, resident, () => Grant(index), () => HouseDialog.Open(ui, sounds, campaign, resident, Rebuild));
        }

        private void Rebuild()
        {
            BuildTown();
            Refresh();
        }

        private void Grant(int index)
        {
            int stage = town.Stage;
            if (!campaign.GrantWish(town.Residents[index], out TownGood? gift)) return;
            campaign.Missions.Count(MissionId.CraftThing);
            CampaignStore.Save(campaign);
            Celebrate(index);
            bool hasGrown = town.Stage > stage;
            if (gift.HasValue) TownDialogs.OpenGift(ui, town.Residents[index], gift.Value, () => ShowStage(hasGrown));
            else ShowStage(hasGrown);
        }

        private void ShowStage(bool hasGrown)
        {
            if (!hasGrown) return;
            sounds.Play(SoundId.Win);
            TownDialogs.OpenStage(ui, town, () => PaperRain.Burst(ui));
            GameSession.Book.RefreshMusic();
        }

        private void Celebrate(int index)
        {
            sounds.Play(SoundId.Star);
            Rebuild();
            PaperRain.Burst(ui);
            walkers[index].Jump(1.6f);
        }

        private void OpenNewcomers()
        {
            if (!town.CanWelcome(campaign.TotalPeople))
            {
                TownDialogs.OpenWait(ui, town.NextChoices(campaign.PeopleFrom)[0], campaign.TotalPeople - town.PeopleUsed);
                return;
            }
            sounds.Play(SoundId.PulseReady);
            TownDialogs.OpenNewcomers(ui, town.NextChoices(campaign.PeopleFrom), Welcome);
        }

        private void Welcome(ResidentId id)
        {
            if (!town.Welcome(id, campaign.TotalPeople)) return;
            CampaignStore.Save(campaign);
            int index = town.Residents.Count - 1;
            Celebrate(index);
            float line = StreetsTop + index / 2 * RowHeight;
            scroll.GlideTo(Mathf.Max(0f, (line - 260f) * Scale));
        }

        private void Update()
        {
            if (content.localScale.x != Scale) content.localScale = Vector3.one * Scale;
            if (plane != null) Fly(plane, 150f, SkyHeight - 190f, 34f);
            if (train != null) ((RectTransform)train).anchoredPosition = new Vector2(Mathf.Repeat(Time.time * 120f, Width + 600f) - 300f, ((RectTransform)train).anchoredPosition.y);
            if (balloon != null) ((RectTransform)balloon).anchoredPosition = new Vector2(200f + Mathf.Sin(Time.time * 0.4f) * 26f, -SkyHeight + 40f + Mathf.Sin(Time.time * 0.7f) * 14f);
        }

        private static void Fly(Transform thing, float speed, float height, float wave)
        {
            float x = Mathf.Repeat(Time.time * speed, Width + 500f) - 250f;
            ((RectTransform)thing).anchoredPosition = new Vector2(x, -height + Mathf.Sin(Time.time * 1.7f) * wave);
        }
    }
}

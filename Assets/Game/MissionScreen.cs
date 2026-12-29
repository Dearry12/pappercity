using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The clipboard with the three missions of today, the gift for all three, the stamp card, and the materials collected so far.
    public sealed class MissionScreen : MonoBehaviour
    {
        private const float DesignHeight = 1724f;
        private const float ExtraShare = 0.3f;
        private const float RowWidth = 1000f;
        private const float RowHeight = 226f;
        private const float RowGap = 14f;
        private const float FirstRow = -376f;
        private const float BarWidth = 440f;
        private const float StampSize = 118f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 TakeSize = new Vector2(212f, 116f);
        private static readonly Color BarColor = new Color(1f, 0.71f, 0.18f);
        private static readonly Color Quiet = new Color(0.36f, 0.27f, 0.2f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private WorldList worlds;
        private CraftList crafts;
        private DailyMissions missions;
        private RectTransform root;
        private RectTransform content;
        private Text gems;
        private Text scraps;
        private Text clock;

        public static void Create(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds, CraftList crafts)
        {
            RectTransform group = PageKit.Create(ui, "Missions", ui.Art.pageKraft);
            var screen = group.gameObject.AddComponent<MissionScreen>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.worlds = worlds;
            screen.crafts = crafts;
            screen.missions = campaign.Missions;
            screen.root = group;
            screen.Build();
        }

        private void Build()
        {
            GameArt art = ui.Art;
            PageKit.AddBack(ui, root);
            PageKit.AddTitle(ui, root, art.washiOrange, "Missions", 246f);
            gems = PageKit.AddCounter(ui, root, art.gem, 0, 388f, 184f);
            scraps = PageKit.AddCounter(ui, root, art.scrap, 0, 158f, 270f);
            Refresh();
        }

        // Builds the page again after every change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            gems.text = campaign.Wallet.Gems.ToString();
            scraps.text = campaign.Scraps.ToString();
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(root, false);
            content.pivot = TopCenter;

            clock = null;
            if (missions.HasLeftover) ui.Button(content, ui.Art.yellow, "Take your older gifts", ui.Art.gift, TopCenter, new Vector2(0f, -210f), new Vector2(720f, 106f), TakeLeftover);
            else clock = ui.Label(content, "", 42, TopCenter, new Vector2(0f, -212f), new Vector2(900f, 60f), Quiet);
            for (int i = 0; i < missions.Today.Count; i++) AddMission(i, FirstRow - i * (RowHeight + RowGap));
            AddBonus(FirstRow - 3f * (RowHeight + RowGap) + 18f);
            AddStampCard(FirstRow - 3f * (RowHeight + RowGap) - 196f);
            AddMaterials(FirstRow - 3f * (RowHeight + RowGap) - 424f);
            ShowClock();
        }

        private void AddMission(int index, float y)
        {
            GameArt art = ui.Art;
            Mission mission = missions.Today[index];
            Sprite paper = mission.IsDone && !mission.IsTaken ? art.green : art.paper;
            RectTransform row = ui.Picture(content, paper, TopCenter, new Vector2(0f, y), new Vector2(RowWidth, RowHeight)).rectTransform;
            ui.Picture(row, MissionText.Picture(mission.Id, art), Center, new Vector2(-404f, 4f), Vector2.one * 144f);
            Text title = ui.Label(row, MissionText.Title(mission.Id), 42, Center, new Vector2(-86f, 38f), new Vector2(450f, 110f), PaperUi.Ink);
            title.alignment = TextAnchor.MiddleLeft;
            title.lineSpacing = 0.88f;
            AddBar(row, new Vector2(-86f, -60f), mission);

            Prize prize = mission.Prize;
            bool isScraps = prize.Scraps > 0;
            ui.Picture(row, isScraps ? art.scrap : art.materials[(int)prize.Material], Center, new Vector2(212f, 28f), Vector2.one * 96f);
            ui.Label(row, "+" + (isScraps ? prize.Scraps : prize.MaterialCount), 46, Center, new Vector2(212f, -56f), new Vector2(140f, 60f), PaperUi.Ink);
            var place = new Vector2(378f, 0f);
            if (mission.IsTaken) ui.Picture(row, art.iconCheck, Center, place, Vector2.one * 110f);
            else if (mission.IsDone) ui.Button(row, art.yellow, "Take", null, Center, place, TakeSize, () => Take(index));
            else if (missions.CanSwap) ui.Button(row, art.roundPaper, "", art.iconSwap, Center, place, Vector2.one * 128f, () => Swap(index));
        }

        private void AddBar(RectTransform row, Vector2 place, Mission mission)
        {
            GameArt art = ui.Art;
            ui.Picture(row, art.barBack, Center, place, new Vector2(BarWidth, 48f)).preserveAspect = false;
            Image fill = ui.Picture(row, art.barFill, Center, place, new Vector2((BarWidth - 12f) * mission.Progress / mission.Goal, 36f));
            fill.preserveAspect = false;
            fill.color = BarColor;
            fill.rectTransform.pivot = new Vector2(0f, 0.5f);
            fill.rectTransform.anchoredPosition = place + Vector2.left * (BarWidth * 0.5f - 6f);
            ui.Label(row, mission.Progress + " / " + mission.Goal, 34, Center, place, new Vector2(BarWidth, 48f), PaperUi.Ink);
        }

        private void AddBonus(float y)
        {
            GameArt art = ui.Art;
            RectTransform row = ui.Picture(content, art.purple, TopCenter, new Vector2(0f, y), new Vector2(RowWidth, 184f)).rectTransform;
            ui.Picture(row, art.gift, Center, new Vector2(-404f, 4f), Vector2.one * 150f);
            Text title = ui.Label(row, "Finish all three\nfor gems and a stamp", 42, Center, new Vector2(-86f, 2f), new Vector2(450f, 130f), Color.white);
            title.alignment = TextAnchor.MiddleLeft;
            AddGems(row, DailyMissions.BonusGems, new Vector2(212f, 0f), Color.white);
            var place = new Vector2(378f, 0f);
            if (missions.IsBonusTaken) ui.Picture(row, art.iconCheck, Center, place, Vector2.one * 110f);
            else if (missions.IsBonusReady) ui.Button(row, art.yellow, "Take", null, Center, place, TakeSize, () => Take(missions.TakeBonus()));
            else ui.Label(row, missions.DoneCount + " / " + DailyMissions.PerDay, 54, Center, place, new Vector2(200f, 80f), Color.white);
        }

        private void AddStampCard(float y)
        {
            GameArt art = ui.Art;
            RectTransform row = ui.Picture(content, missions.IsCardFull ? art.yellow : art.paper, TopCenter, new Vector2(0f, y), new Vector2(RowWidth, 216f)).rectTransform;
            ui.Label(row, "Stamp card", 40, Center, new Vector2(-104f, 74f), new Vector2(700f, 56f), PaperUi.Ink);
            for (int i = 0; i < DailyMissions.StampsNeeded; i++)
            {
                ui.Picture(row, i < missions.Stamps ? art.stamp : art.stampEmpty, Center, new Vector2(-104f + (i - 2) * (StampSize + 10f), -22f), Vector2.one * StampSize);
            }
            if (missions.IsCardFull) ui.Button(row, art.green, "Take", null, Center, new Vector2(360f, -34f), new Vector2(212f, 100f), () => Take(missions.TakeStampGift()));
            AddGems(row, DailyMissions.StampGems, new Vector2(360f, missions.IsCardFull ? 60f : 0f), PaperUi.Ink);
        }

        private void AddGems(RectTransform row, int count, Vector2 place, Color color)
        {
            ui.Picture(row, ui.Art.gem, Center, place + Vector2.left * 40f, Vector2.one * 84f);
            ui.Label(row, "+" + count, 50, Center, place + Vector2.right * 38f, new Vector2(100f, 70f), color);
        }

        private void AddMaterials(float y)
        {
            RectTransform row = ui.Picture(content, ui.Art.paper, TopCenter, new Vector2(0f, y), new Vector2(RowWidth, 218f)).rectTransform;
            ui.Label(row, "Materials for the town. Use them at the Craft Table.", 34, Center, new Vector2(0f, 76f), new Vector2(940f, 50f), PaperUi.Ink);
            float step = (RowWidth - 40f) / Wallet.Materials;
            for (int i = 0; i < Wallet.Materials; i++)
            {
                var material = (CraftMaterial)i;
                float x = (i - (Wallet.Materials - 1) * 0.5f) * step;
                ui.Picture(row, ui.Art.materials[i], Center, new Vector2(x - 40f, 8f), Vector2.one * 84f);
                ui.Label(row, campaign.Wallet.Count(material).ToString(), 50, Center, new Vector2(x + 42f, 8f), new Vector2(92f, 70f), PaperUi.Ink);
                ui.Label(row, MissionText.Title(material), 32, Center, new Vector2(x, -64f), new Vector2(step - 10f, 50f), PaperUi.Ink);
            }
        }

        private void Take(int index)
        {
            Take(missions.Take(index));
        }

        private void Take(Prize prize)
        {
            campaign.Take(prize);
            Keep(SoundId.Star);
        }

        private void TakeLeftover()
        {
            campaign.TakeLeftover();
            Keep(SoundId.Star);
        }

        private void Swap(int index)
        {
            missions.Swap(index, MissionDay.NeedsOf(campaign, worlds, crafts));
            Keep(SoundId.Sticker);
        }

        private void Keep(SoundId sound)
        {
            sounds.Play(sound);
            CampaignStore.Save(campaign);
            Refresh();
        }

        // At midnight the new missions come, also while the page is open.
        private void ShowClock()
        {
            if (clock == null) return;
            TimeSpan left = MissionDay.Left;
            clock.text = Words.Of("New ones in " + left.Hours + " h " + left.Minutes.ToString("00") + " min" + (missions.CanSwap ? ".  One free swap a day" : ""));
        }

        // Everything shrinks a little on short screens, and moves down a little on tall ones.
        private void Update()
        {
            if (MissionDay.Start(campaign, worlds, crafts)) Refresh();
            ShowClock();
            float height = root.rect.height;
            content.localScale = Vector3.one * Mathf.Min(1f, height / DesignHeight);
            content.anchoredPosition = Vector2.down * (Mathf.Max(0f, height - DesignHeight) * ExtraShare);
        }
    }
}

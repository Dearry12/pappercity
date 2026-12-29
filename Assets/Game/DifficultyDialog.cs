using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The sheet for a level once its world is open for Hard: three difficulties, each with its own stars and prizes.
    public static class DifficultyDialog
    {
        private const float RowHeight = 288f;
        private const float RowGap = 16f;
        private const float FirstRow = -360f;
        private const float StarSize = 60f;
        private const float PrizeX = 218f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 RowSize = new Vector2(880f, RowHeight);
        private static readonly Color Closed = new Color(0.62f, 0.59f, 0.68f);

        public static void Open(PaperUi ui, Campaign campaign, WorldList worlds, int level, Action<Difficulty> onPick, Action onUpgrade)
        {
            GameArt art = ui.Art;
            LevelPlace place = worlds.Find(level);
            Dialog dialog = ui.OpenDialog(place.Name + "  " + place.Level.title, new Vector2(980f, 510f + DifficultyRules.Count * (RowHeight + RowGap)));
            RectTransform sheet = dialog.Sheet;
            for (int i = 0; i < DifficultyRules.Count; i++)
            {
                var difficulty = (Difficulty)i;
                var spot = new Vector2(0f, FirstRow - i * (RowHeight + RowGap));
                if (worlds.IsOpen(campaign, level, difficulty)) AddOpen(ui, dialog, campaign, place, level, difficulty, spot, onPick);
                else AddClosed(ui, sheet, difficulty, spot);
            }
            float bottom = FirstRow - DifficultyRules.Count * (RowHeight + RowGap) + 46f;
            ui.Button(sheet, art.blue, "Upgrade", art.iconCards, TopCenter, new Vector2(0f, bottom), new Vector2(560f, 140f), onUpgrade);
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-40f, -40f), Vector2.one * 130f, dialog.Close);
        }

        private static void AddOpen(PaperUi ui, Dialog dialog, Campaign campaign, LevelPlace place, int level, Difficulty difficulty, Vector2 spot, Action<Difficulty> onPick)
        {
            GameArt art = ui.Art;
            Sprite paper = difficulty == Difficulty.Normal ? art.green : difficulty == Difficulty.Hard ? art.yellow : art.red;
            Color ink = difficulty == Difficulty.VeryHard ? Color.white : PaperUi.Ink;
            var row = (RectTransform)ui.Button(dialog.Sheet, paper, "", null, TopCenter, spot, RowSize, () =>
            {
                dialog.Close();
                onPick(difficulty);
            }).transform;
            AddText(ui, row, DifficultyText.Title(difficulty), 60, 78f, ink);
            AddText(ui, row, DifficultyText.Description(difficulty), 36, 10f, ink).lineSpacing = 0.9f;
            // Yellow stars need a light strip on the yellow sheet.
            ui.Picture(row, art.paper, Center, new Vector2(-296f, -84f), new Vector2(252f, 84f));
            for (int i = 0; i < LevelStars.Max; i++)
            {
                ui.Picture(row, i < campaign.StarsAt(level, difficulty) ? art.star : art.starEmpty, Center, new Vector2(-366f + i * (StarSize + 8f), -84f), Vector2.one * StarSize);
            }

            // What a win brings now. The gems only come once.
            bool isFirstWin = !campaign.IsCleared(level, difficulty);
            Prize prize = Prize.ForLevel(difficulty, place.WorldIndex, 1, 2, place.IsBoss, isFirstWin);
            string scraps = difficulty == Difficulty.Hard ? "x1.5" : "x" + prize.Scraps / 2;
            AddPrize(ui, row, art.scrap, scraps, new Vector2(PrizeX, prize.Gems > 0 ? 82f : 42f), ink);
            AddPrize(ui, row, art.materials[(int)prize.Material], "+" + prize.MaterialCount, new Vector2(PrizeX, prize.Gems > 0 ? 0f : -42f), ink);
            if (prize.Gems > 0) AddPrize(ui, row, art.gem, "+" + prize.Gems, new Vector2(PrizeX, -82f), ink);
            ui.Picture(row, art.iconPlay, Center, new Vector2(376f, 0f), Vector2.one * 78f);
        }

        private static void AddClosed(PaperUi ui, RectTransform sheet, Difficulty difficulty, Vector2 spot)
        {
            Image row = ui.Picture(sheet, ui.Art.paper, TopCenter, spot, RowSize);
            row.color = Closed;
            AddText(ui, row.rectTransform, DifficultyText.Title(difficulty), 64, 42f, PaperUi.Ink);
            AddText(ui, row.rectTransform, "Win this level on Hard first", 36, -38f, PaperUi.Ink);
            ui.Picture(row.rectTransform, ui.Art.iconLock, Center, new Vector2(330f, 0f), Vector2.one * 120f);
        }

        private static Text AddText(PaperUi ui, RectTransform row, string text, int size, float y, Color color)
        {
            Text label = ui.Label(row, text, size, Center, new Vector2(-136f, y), new Vector2(520f, size * 2.2f), color);
            label.alignment = TextAnchor.MiddleLeft;
            return label;
        }

        private static void AddPrize(PaperUi ui, RectTransform row, Sprite icon, string text, Vector2 place, Color color)
        {
            ui.Picture(row, icon, Center, place + Vector2.left * 50f, Vector2.one * 70f);
            ui.Label(row, text, 44, Center, place + Vector2.right * 40f, new Vector2(130f, 60f), color);
        }
    }
}

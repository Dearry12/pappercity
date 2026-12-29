using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // The paper sheets of Endless Panic: pick a gift, pick a skill, pause, and the end of a run.
    public static class EndlessDialogs
    {
        private static readonly Gift[] Gifts = { Gift.Repair, Gift.FullPulse, Gift.GoldenTime };
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Purple = new Color(0.42f, 0.27f, 0.72f);

        public static Dialog OpenGift(PaperUi ui, EndlessRun run, Action<Gift> onPick)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("A gift for you!", new Vector2(960f, 1240f));
            RectTransform sheet = dialog.Sheet;
            ui.Picture(sheet, art.gift, TopCenter, new Vector2(0f, -320f), Vector2.one * 270f);
            AddLine(ui, sheet, EndlessText.Thousands(run.NextGiftAt) + " points! Pick one", 50, -500f, PaperUi.Ink);
            Sprite[] pictures = { art.giftRepair, art.stickers[(int)CardId.QuickPulse], art.giftGolden };
            for (int i = 0; i < Gifts.Length; i++)
            {
                Gift gift = Gifts[i];
                ChoiceButton.Add(ui, sheet, pictures[i], EndlessText.Title(gift), EndlessText.Description(gift), ChoiceY(-650f, i), () => onPick(gift));
            }
            return dialog;
        }

        public static void OpenSkills(PaperUi ui, EndlessRun run, IReadOnlyList<RunSkill> offer, Action<RunSkill> onPick)
        {
            GameArt art = ui.Art;
            RectTransform sheet = ui.OpenDialog("Wave " + run.Wave + " done!", new Vector2(960f, 670f + offer.Count * (ChoiceButton.Height + ChoiceButton.Gap))).Sheet;
            AddLine(ui, sheet, "City " + Mathf.CeilToInt(run.City.Integrity) + "%    Score " + EndlessText.Thousands(run.Score.Score), 48, -222f, PaperUi.Ink);
            AddLine(ui, sheet, "Pick a skill for this run", 48, -306f, Purple);
            for (int i = 0; i < offer.Count; i++)
            {
                RunSkill skill = offer[i];
                float y = ChoiceY(-440f, i);
                if (skill.IsPower) ChoiceButton.Add(ui, sheet, art.magnet.strain, "Magnet Power  " + (run.Power + 1) + " > " + (run.Power + 2), "All metal hits 1 harder", y, () => onPick(skill));
                else
                {
                    int level = run.Cards.Level(skill.Card);
                    ChoiceButton.Add(ui, sheet, art.stickers[(int)skill.Card], CardText.NextTitle(skill.Card, level), CardText.NextEffect(skill.Card, level), y, () => onPick(skill));
                }
            }

            // The player sees what comes next, and can choose for it.
            RectTransform next = ui.Picture(sheet, art.purple, new Vector2(0.5f, 0f), new Vector2(0f, 176f), new Vector2(840f, 190f)).rectTransform;
            ui.Label(next, "Next, wave " + (run.Wave + 1), 34, Center, new Vector2(0f, 32f), new Vector2(780f, 50f), Color.white);
            ui.Label(next, EndlessText.Title(run.Wave), 46, Center, new Vector2(0f, -20f), new Vector2(780f, 60f), Color.white);
        }

        public static Dialog OpenPause(PaperUi ui, SoundPlayer sounds, Action onResume, Action onEnd)
        {
            GameArt art = ui.Art;
            var size = new Vector2(600f, 150f);
            Dialog dialog = ui.OpenDialog("Paused", new Vector2(820f, 980f));
            ui.Button(dialog.Sheet, art.yellow, "Resume", art.iconPlay, Center, new Vector2(0f, 170f), size, onResume);
            ui.Button(dialog.Sheet, art.red, "End run", art.iconClose, Center, new Vector2(0f, -10f), size, () =>
            {
                dialog.Close();
                onEnd();
            });
            SettingsRow.Add(ui, dialog.Sheet, sounds, -260f);
            return dialog;
        }

        // prizes: things earned for good in this run. best: the record, with this run counted in.
        public static void OpenEnd(PaperUi ui, EndlessRun run, int scraps, IReadOnlyList<CraftItem> prizes, int best)
        {
            GameArt art = ui.Art;
            int score = run.Score.Score;
            bool isRecord = score > run.ScoreToBeat;
            float prizeHeight = prizes.Count > 0 ? 330f : 0f;
            RectTransform sheet = ui.OpenDialog(isRecord ? "New record!" : "What a run!", new Vector2(960f, 1410f + prizeHeight)).Sheet;
            ui.Picture(sheet, isRecord ? art.trophyChampion : art.resultLose, TopCenter, new Vector2(0f, -350f), new Vector2(420f, 310f));
            AddLine(ui, sheet, EndlessText.Thousands(score), 120, -590f, PaperUi.Ink);
            AddLine(ui, sheet, isRecord ? "Your best so far" : "Best " + EndlessText.Thousands(best), 44, -684f, Purple);
            AddFact(ui, sheet, "Waves", run.Wave.ToString(), -280f, -816f);
            AddFact(ui, sheet, "Best combo", run.Score.BestCombo.ToString(), 0f, -816f);
            AddFact(ui, sheet, "Scraps", "+" + scraps, 280f, -816f);

            for (int i = 0; i < prizes.Count; i++)
            {
                var place = new Vector2((i - (prizes.Count - 1) * 0.5f) * 220f, -1030f);
                ui.Picture(sheet, prizes[i].picture, TopCenter, place, new Vector2(180f, 180f));
                ui.Label(sheet, prizes[i].title, 34, TopCenter, place + Vector2.down * 116f, new Vector2(220f, 50f), PaperUi.Ink);
            }
            if (prizes.Count > 0) AddLine(ui, sheet, "New! It waits on the Craft Table.", 40, -1204f, Purple);

            var size = new Vector2(620f, 150f);
            ui.Button(sheet, art.yellow, "Play again", art.iconRestart, TopCenter, new Vector2(0f, -1020f - prizeHeight), size, GameSession.OpenEndless);
            ui.Button(sheet, art.green, "Home", art.iconHome, TopCenter, new Vector2(0f, -1190f - prizeHeight), size, GameSession.OpenMenu);
            if (OnlineScores.IsReady) ui.Button(sheet, art.roundYellow, "", art.iconScores, TopCenter, new Vector2(390f, -110f), Vector2.one * 150f, OnlineScores.Show);
        }

        private static float ChoiceY(float first, int index)
        {
            return first - index * (ChoiceButton.Height + ChoiceButton.Gap);
        }

        private static void AddFact(PaperUi ui, RectTransform sheet, string label, string value, float x, float y)
        {
            RectTransform box = ui.Picture(sheet, ui.Art.blue, TopCenter, new Vector2(x, y), new Vector2(270f, 196f)).rectTransform;
            ui.Label(box, value, 58, Center, new Vector2(0f, 24f), new Vector2(240f, 70f), Color.white);
            ui.Label(box, label, 34, Center, new Vector2(0f, -32f), new Vector2(240f, 50f), Color.white);
        }

        private static void AddLine(PaperUi ui, RectTransform sheet, string text, int size, float y, Color color)
        {
            ui.Label(sheet, text, size, TopCenter, new Vector2(0f, y), new Vector2(sheet.sizeDelta.x - 80f, size * 1.4f), color);
        }
    }
}

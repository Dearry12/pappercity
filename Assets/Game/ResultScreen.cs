using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The end of a round. Won: stars, paper scraps and one card. Lost: try again or go back to the map.
    public static class ResultScreen
    {
        private const float BossPrizeHeight = 70f;
        private const float PrizeStep = 224f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 LeftCenter = new Vector2(0f, 0.5f);

        // advice: what would help next time, or empty.
        public static void OpenLost(PaperUi ui, int score, bool hasCards, string advice)
        {
            GameArt art = ui.Art;
            RectTransform sheet = ui.OpenDialog("The city got cut", new Vector2(880f, hasCards ? 1350f : 1180f)).Sheet;
            ui.Picture(sheet, art.resultLose, TopCenter, new Vector2(0f, -370f), new Vector2(500f, 380f));
            AddLine(ui, sheet, "Score " + score, 72, -620f);
            AddLine(ui, sheet, advice.Length > 0 ? advice : "Next time they fall a little slower.", 42, -700f);
            var size = new Vector2(620f, 150f);
            ui.Button(sheet, art.yellow, "Try again", art.iconRestart, TopCenter, new Vector2(0f, -830f), size, GameSession.StartRound);
            ui.Button(sheet, art.green, "Map", art.iconMap, TopCenter, new Vector2(0f, -1000f), size, GameSession.OpenMap);
            if (hasCards) ui.Button(sheet, art.blue, "Upgrade", art.iconCards, TopCenter, new Vector2(0f, -1170f), size, GameSession.PrepareLevel);
        }

        // offer is empty when the level was won before or every card is full. Then there are buttons instead of cards.
        public static void OpenWon(PaperUi ui, SoundPlayer sounds, WonRound won, IReadOnlyList<CardId> offer, CardBook owned, Action<CardId> onPick, Action onNext)
        {
            GameArt art = ui.Art;
            float bottomPart = offer.Count > 0 ? 110f + offer.Count * (ChoiceButton.Height + ChoiceButton.Gap) : 380f;
            RectTransform sheet = ui.OpenDialog("City saved!", new Vector2(960f, 860f + bottomPart + (won.IsBossPrize ? BossPrizeHeight : 0f))).Sheet;
            StarRow.Create(ui, sheet, -320f, won.Stars.Count, sounds);
            AddGoal(ui, sheet, "Finish the level", true, -500f);
            AddGoal(ui, sheet, "Keep the city above 80%", won.Stars.IsCitySafe, -570f);
            AddGoal(ui, sheet, "Never get stunned", won.Stars.WasNeverStunned, -640f);

            AddPrizes(ui, sheet, won);

            if (won.IsBossPrize) AddLine(ui, sheet, "Boss prize: +1 magnet power and a card slot!", 42, -848f);
            float shift = won.IsBossPrize ? BossPrizeHeight : 0f;
            if (offer.Count == 0)
            {
                var size = new Vector2(620f, 150f);
                ui.Button(sheet, art.yellow, "Next", art.iconPlay, TopCenter, new Vector2(0f, -930f - shift), size, onNext);
                ui.Button(sheet, art.green, "Map", art.iconMap, TopCenter, new Vector2(0f, -1100f - shift), size, GameSession.OpenMap);
                return;
            }

            AddLine(ui, sheet, "Pick one card", 54, -862f - shift);
            for (int i = 0; i < offer.Count; i++) AddCard(ui, sheet, offer[i], owned, -995f - shift - i * (ChoiceButton.Height + ChoiceButton.Gap), onPick);
        }

        // One sheet for every kind of prize in this win, side by side.
        private static void AddPrizes(PaperUi ui, RectTransform sheet, WonRound won)
        {
            GameArt art = ui.Art;
            var prizes = new List<(Sprite Icon, int Count, Sprite Paper)>
            {
                (art.scrap, won.Prize.Scraps, art.green),
                (art.materials[(int)won.Prize.Material], won.Prize.MaterialCount, art.green),
                (art.gem, won.Prize.Gems, art.purple),
                (won.Person, won.People, art.yellow)
            };
            prizes.RemoveAll(prize => prize.Count == 0);
            for (int i = 0; i < prizes.Count; i++)
            {
                var place = new Vector2((i - (prizes.Count - 1) * 0.5f) * PrizeStep, -752f);
                RectTransform chip = ui.Picture(sheet, prizes[i].Paper, TopCenter, place, new Vector2(PrizeStep - 10f, 124f)).rectTransform;
                ui.Picture(chip, prizes[i].Icon, LeftCenter, new Vector2(68f, 2f), new Vector2(84f, 98f));
                ui.Label(chip, "+" + prizes[i].Count, 50, Center, new Vector2(42f, 2f), new Vector2(120f, 80f), prizes[i].Paper == art.purple ? Color.white : PaperUi.Ink);
            }
        }

        private static void AddGoal(PaperUi ui, RectTransform sheet, string text, bool isDone, float y)
        {
            ui.Picture(sheet, isDone ? ui.Art.iconCheck : ui.Art.starEmpty, TopCenter, new Vector2(-310f, y), Vector2.one * (isDone ? 62f : 48f));
            ui.Label(sheet, text, 46, TopCenter, new Vector2(30f, y), new Vector2(600f, 64f), PaperUi.Ink).alignment = TextAnchor.MiddleLeft;
        }

        private static void AddCard(PaperUi ui, RectTransform sheet, CardId card, CardBook owned, float y, Action<CardId> onPick)
        {
            int level = owned.Level(card);
            ChoiceButton.Add(ui, sheet, ui.Art.stickers[(int)card], CardText.NextTitle(card, level), CardText.NextEffect(card, level), y, () => onPick(card));
        }

        private static void AddLine(PaperUi ui, RectTransform sheet, string text, int size, float y)
        {
            ui.Label(sheet, text, size, TopCenter, new Vector2(0f, y), new Vector2(sheet.sizeDelta.x - 80f, size * 1.4f), PaperUi.Ink);
        }
    }
}

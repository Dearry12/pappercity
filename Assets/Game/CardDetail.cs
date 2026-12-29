using System;
using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Everything about one Magnet Card: what every level does, a button to upgrade it, and a button to use it.
    public static class CardDetail
    {
        private const float RowTop = -640f;
        private const float RowHeight = 116f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color NotYet = new Color(0.16f, 0.11f, 0.25f, 0.5f);

        // onUse is null when every slot is taken and the card is not in one of them.
        public static Dialog Open(PaperUi ui, Campaign campaign, CardId card, Action onUpgrade, Action onUse, Action onClose)
        {
            GameArt art = ui.Art;
            int level = campaign.Cards.Level(card);
            int limit = CardBook.LimitOf(card);
            float bottom = RowTop - limit * RowHeight;
            Dialog dialog = ui.OpenDialog(CardText.Title(card), new Vector2(900f, 420f - bottom));
            RectTransform sheet = dialog.Sheet;
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-60f, -60f), Vector2.one * 130f, onClose);
            ui.Picture(sheet, art.stickers[(int)card], TopCenter, new Vector2(0f, -320f), Vector2.one * 260f);
            ui.Label(sheet, CardText.Description(card), 46, TopCenter, new Vector2(0f, -500f), new Vector2(800f, 70f), PaperUi.Ink);

            for (int i = 1; i <= limit; i++) AddLevel(ui, sheet, card, i, level);
            AddUpgrade(ui, campaign, sheet, card, bottom - 60f, onUpgrade);

            bool isInUse = campaign.Cards.IsInUse(card);
            string label = isInUse ? "Take out" : onUse != null ? "Use this card" : "Every slot is taken";
            PaperButton use = ui.Button(sheet, isInUse ? art.paper : art.yellow, label, null, TopCenter, new Vector2(0f, bottom - 230f), new Vector2(620f, 140f), onUse ?? onClose);
            if (onUse == null) use.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.5f);
            return dialog;
        }

        // The level the player has is yellow, the ones after it are pale.
        private static void AddLevel(PaperUi ui, RectTransform sheet, CardId card, int level, int owned)
        {
            GameArt art = ui.Art;
            RectTransform row = ui.Picture(sheet, level == owned ? art.yellow : art.paper, TopCenter, new Vector2(0f, RowTop - (level - 1) * RowHeight), new Vector2(760f, 112f)).rectTransform;
            Color ink = level <= owned ? PaperUi.Ink : NotYet;
            ui.Label(row, "Level " + level, 44, Center, new Vector2(-230f, 2f), new Vector2(220f, 80f), ink);
            ui.Label(row, CardText.Effect(card, level), 40, Center, new Vector2(90f, 2f), new Vector2(430f, 80f), ink);
            if (level <= owned) ui.Picture(row, art.iconCheck, Center, new Vector2(330f, 0f), Vector2.one * 52f);
        }

        private static void AddUpgrade(PaperUi ui, Campaign campaign, RectTransform sheet, CardId card, float y, Action onUpgrade)
        {
            GameArt art = ui.Art;
            int cost = campaign.Cards.UpgradeCost(card);
            var place = new Vector2(0f, y);
            if (cost == 0)
            {
                ui.Label(sheet, "This card is at its highest level.", 42, TopCenter, place, new Vector2(800f, 70f), PaperUi.Ink);
                return;
            }
            if (campaign.Scraps < cost)
            {
                ui.Label(sheet, "Upgrade for " + cost + " scraps. You have " + campaign.Scraps + ".", 42, TopCenter, place, new Vector2(800f, 70f), PaperUi.Ink);
                return;
            }
            var button = (RectTransform)ui.Button(sheet, art.green, "", null, TopCenter, place, new Vector2(620f, 140f), onUpgrade).transform;
            ui.Label(button, "Upgrade  " + cost, 56, Center, new Vector2(-34f, 2f), new Vector2(480f, 90f), PaperUi.Ink);
            ui.Picture(button, art.scrap, Center, new Vector2(196f, 2f), Vector2.one * 84f);
        }
    }
}

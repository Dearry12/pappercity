using System;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The card of a resident: hearts, a line of speech, and the recipe for the wish.
    public static class ResidentCard
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Quiet = new Color(0.48f, 0.43f, 0.59f);

        public static void Open(PaperUi ui, Campaign campaign, Resident resident, Action onGrant, Action onDecorate)
        {
            GameArt art = ui.Art;
            bool hasWish = resident.Wish.HasValue;
            Dialog dialog = ui.OpenDialog("", new Vector2(980f, hasWish ? 1010f : 760f));
            RectTransform sheet = dialog.Sheet;
            TownPictures.AddPerson(ui, sheet, resident, TopCenter, new Vector2(-300f, -520f), 400f);
            ui.Label(sheet, TownText.Name(resident.Id), 84, TopCenter, new Vector2(130f, -120f), new Vector2(480f, 100f), PaperUi.Ink);
            ui.Label(sheet, TownText.Job(resident.Id), 42, TopCenter, new Vector2(130f, -190f), new Vector2(480f, 60f), Quiet);
            for (int i = 0; i < Residents.Wishes; i++)
            {
                ui.Picture(sheet, i < resident.Hearts ? art.town.heart : art.town.heartEmpty, TopCenter, new Vector2(130f + (i - 2) * 84f, -270f), Vector2.one * 80f);
            }
            ui.Label(sheet, "\"" + TownText.Speech(resident) + "\"", 48, TopCenter, new Vector2(130f, -420f), new Vector2(560f, 190f), PaperUi.Ink);

            var half = new Vector2(400f, 140f);
            if (hasWish)
            {
                Price price = campaign.Town.WishPrice(resident);
                RectTransform row = ui.Picture(sheet, art.yellow, TopCenter, new Vector2(0f, -660f), new Vector2(880f, 180f)).rectTransform;
                ui.Picture(row, art.town.Of(resident.Wish.Value), Center, new Vector2(-330f, 2f), new Vector2(160f, 140f));
                PriceTag.Add(ui, row, campaign, price, new Vector2(100f, 0f), 240f, true, 46);
                bool canPay = campaign.CanPay(price);
                PaperButton make = ui.Button(sheet, canPay ? art.green : art.paper, "", null, TopCenter, new Vector2(214f, -860f), half, () =>
                {
                    if (!canPay) return;
                    dialog.Close();
                    onGrant();
                });
                ui.Label((RectTransform)make.transform, canPay ? "Make and give" : "Not enough yet", 48, Center, new Vector2(0f, 2f), half, PaperUi.Ink);
            }
            ui.Button(sheet, art.blue, "Decorate", null, TopCenter, hasWish ? new Vector2(-214f, -860f) : new Vector2(0f, -626f), half, () =>
            {
                dialog.Close();
                onDecorate();
            });
            ui.Button(sheet, art.roundYellow, "", art.iconClose, Vector2.one, new Vector2(-40f, -40f), Vector2.one * 130f, dialog.Close);
        }
    }
}

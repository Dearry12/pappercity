using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The other sheets of the town: someone new, the gift at the fifth heart, and a new stage.
    public static class TownDialogs
    {
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Color Quiet = new Color(0.48f, 0.43f, 0.59f);

        public static void OpenNewcomers(PaperUi ui, IReadOnlyList<ResidentId> choices, Action<ResidentId> onPick)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("Someone new!", new Vector2(980f, 1010f));
            RectTransform sheet = dialog.Sheet;
            ui.Label(sheet, choices.Count > 1 ? "Who may move in? The other one comes again." : "Who may move in?", 42, TopCenter, new Vector2(0f, -220f), new Vector2(880f, 60f), Quiet);
            for (int i = 0; i < choices.Count; i++)
            {
                ResidentId id = choices[i];
                var spot = new Vector2((i - (choices.Count - 1) * 0.5f) * 440f, -600f);
                var card = (RectTransform)ui.Button(sheet, art.yellow, "", null, TopCenter, spot, new Vector2(410f, 640f), () =>
                {
                    dialog.Close();
                    onPick(id);
                }).transform;
                ui.Picture(card, art.town.Of(id), Center, new Vector2(0f, 74f), new Vector2(320f, 396f));
                ui.Label(card, TownText.Name(id), 64, Center, new Vector2(0f, -178f), new Vector2(380f, 80f), PaperUi.Ink);
                ui.Label(card, TownText.Job(id), 40, Center, new Vector2(0f, -242f), new Vector2(380f, 60f), PaperUi.Ink);
            }
            AddClose(ui, dialog);
        }

        // Tells what is still missing before someone new can come.
        public static void OpenWait(PaperUi ui, ResidentId next, int waiting)
        {
            Dialog dialog = ui.OpenDialog("Not yet", new Vector2(920f, 860f));
            int missing = Town.PeoplePerResident - waiting;
            string text = missing > 0
                ? "Save " + missing + " more paper " + (missing == 1 ? "person" : "people") + " in the levels. Then someone new wants to move in."
                : "Someone would like to move in, but every plot is taken. Fulfil wishes to open more plots.";
            ui.Picture(dialog.Sheet, ui.Art.town.Of(next), TopCenter, new Vector2(0f, -340f), new Vector2(250f, 310f));
            ui.Label(dialog.Sheet, text, 48, TopCenter, new Vector2(0f, -640f), new Vector2(780f, 240f), PaperUi.Ink);
            AddClose(ui, dialog);
        }

        public static void OpenGift(PaperUi ui, Resident resident, TownGood gift, Action onClose)
        {
            GameArt art = ui.Art;
            Dialog dialog = ui.OpenDialog("Best friends!", new Vector2(960f, 1240f));
            RectTransform sheet = dialog.Sheet;
            TownPictures.AddPerson(ui, sheet, resident, TopCenter, new Vector2(-210f, -580f), 360f);
            RectTransform box = ui.Picture(sheet, art.yellow, TopCenter, new Vector2(200f, -400f), new Vector2(380f, 330f)).rectTransform;
            ui.Picture(box, art.town.Of(gift), Center, new Vector2(0f, 30f), new Vector2(280f, 210f));
            ui.Label(box, TownText.Name(gift), 42, Center, new Vector2(0f, -118f), new Vector2(350f, 60f), PaperUi.Ink);
            ui.Label(sheet, "\"" + Words.Of(TownText.Story(resident.Id)) + "\"", 50, TopCenter, new Vector2(0f, -760f), new Vector2(820f, 240f), PaperUi.Ink);
            ui.Label(sheet, "This gift is yours. It fits every house.", 38, TopCenter, new Vector2(0f, -920f), new Vector2(820f, 60f), Quiet);
            ui.Button(sheet, art.green, "Thank you!", null, TopCenter, new Vector2(0f, -1070f), new Vector2(560f, 150f), () =>
            {
                dialog.Close();
                onClose();
            });
        }

        public static void OpenStage(PaperUi ui, Town town, Action onClose)
        {
            GameArt art = ui.Art;
            int stage = town.Stage;
            Dialog dialog = ui.OpenDialog("The town grows!", new Vector2(960f, 1010f));
            RectTransform sheet = dialog.Sheet;
            ui.Label(sheet, "Stage " + stage + ": " + TownText.StageName(stage), 58, TopCenter, new Vector2(0f, -230f), new Vector2(860f, 80f), Quiet);
            ui.Picture(sheet, art.town.tabTown, TopCenter, new Vector2(0f, -420f), Vector2.one * 270f);
            ui.Label(sheet, Town.PlotsAt(stage) - Town.PlotsAt(stage - 1) + " new plots are open", 50, TopCenter, new Vector2(0f, -610f), new Vector2(860f, 70f), PaperUi.Ink);
            ui.Label(sheet, TownText.News(stage), 44, TopCenter, new Vector2(0f, -688f), new Vector2(860f, 70f), PaperUi.Ink);
            ui.Button(sheet, art.green, "Hooray!", null, TopCenter, new Vector2(0f, -840f), new Vector2(520f, 150f), () =>
            {
                dialog.Close();
                onClose();
            });
        }

        private static void AddClose(PaperUi ui, Dialog dialog)
        {
            ui.Button(dialog.Sheet, ui.Art.roundYellow, "", ui.Art.iconClose, Vector2.one, new Vector2(-40f, -40f), Vector2.one * 130f, dialog.Close);
        }
    }
}

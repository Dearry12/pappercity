using System;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Dressing up a house and its resident, with a live preview. Everything here is already owned, so changing it is free.
    public sealed class HouseDialog : MonoBehaviour
    {
        private const float PreviewHeight = 520f;
        private const float GridTop = -1090f;
        private const float CellWidth = 218f;
        private const float CellHeight = 190f;
        private const int Columns = 4;
        private const int PerPage = 8;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        private static readonly Color Sky = new Color(0.56f, 0.84f, 0.91f);
        private static readonly Color Grass = new Color(0.663f, 0.875f, 0.627f);

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private Resident resident;
        private RectTransform sheet;
        private RectTransform content;
        private LookSpot spot;
        private int page;

        public static void Open(PaperUi ui, SoundPlayer sounds, Campaign campaign, Resident resident, Action onDone)
        {
            string name = TownText.Name(resident.Id);
            Dialog dialog = ui.OpenDialog(Words.Fill("{0}'s house", name), new Vector2(980f, 1720f));
            var screen = dialog.Sheet.gameObject.AddComponent<HouseDialog>();
            screen.ui = ui;
            screen.sounds = sounds;
            screen.campaign = campaign;
            screen.resident = resident;
            screen.sheet = dialog.Sheet;
            screen.Refresh();
            ui.Button(dialog.Sheet, ui.Art.green, "Done", null, TopCenter, new Vector2(0f, -1610f), new Vector2(460f, 136f), () =>
            {
                dialog.Close();
                onDone();
            });
        }

        // Builds everything again after a change. It holds few parts, so this stays simple and fast enough.
        private void Refresh()
        {
            if (content != null) Destroy(content.gameObject);
            content = ui.Group("Content");
            content.SetParent(sheet, false);
            AddPreview();
            for (LookSpot place = 0; (int)place < Resident.Spots; place++) AddTab(place);
            AddChoices();
        }

        private void AddPreview()
        {
            var size = new Vector2(880f, PreviewHeight);
            RectTransform view = ui.Picture(content, ui.Art.barFill, TopCenter, new Vector2(0f, -470f), size).rectTransform;
            Paint(view, Sky);
            Paint(ui.Picture(view, ui.Art.barFill, BottomCenter, new Vector2(0f, 90f), new Vector2(size.x, 180f)).rectTransform, Grass);
            TownPictures.AddHouse(ui, view, resident, BottomCenter, new Vector2(-150f, 74f));
            TownPictures.AddPerson(ui, view, resident, BottomCenter, new Vector2(290f, 40f), 290f);
        }

        private static void Paint(RectTransform block, Color color)
        {
            var image = block.GetComponent<UnityEngine.UI.Image>();
            image.preserveAspect = false;
            image.type = UnityEngine.UI.Image.Type.Simple;
            image.color = color;
        }

        // Four places at the house on the first row, and the rest on the second.
        private void AddTab(LookSpot place)
        {
            int index = (int)place;
            bool isFirstRow = index < 4;
            int inRow = isFirstRow ? 4 : Resident.Spots - 4;
            float x = ((isFirstRow ? index : index - 4) - (inRow - 1) * 0.5f) * 220f;
            ui.Button(content, place == spot ? ui.Art.yellow : ui.Art.paper, TownText.Title(place), null, TopCenter, new Vector2(x, isFirstRow ? -796f : -906f), new Vector2(212f, 100f), () =>
            {
                spot = place;
                page = 0;
                Refresh();
            });
        }

        private void AddChoices()
        {
            var choices = new List<TownGood?>();
            if (Resident.CanBeEmpty(spot)) choices.Add(null);
            foreach (TownGood good in campaign.Town.ChoicesFor(resident, spot)) choices.Add(good);
            int pages = (choices.Count + PerPage - 1) / PerPage;
            for (int i = page * PerPage; i < choices.Count && i < (page + 1) * PerPage; i++) AddChoice(choices[i], i - page * PerPage);
            if (pages > 1)
            {
                ui.Button(content, ui.Art.roundPaper, "", ui.Art.iconPlay, TopCenter, new Vector2(400f, -1500f), Vector2.one * 116f, () =>
                {
                    page = (page + 1) % pages;
                    Refresh();
                });
                ui.Label(content, page + 1 + " / " + pages, 40, TopCenter, new Vector2(270f, -1500f), new Vector2(160f, 60f), PaperUi.Ink);
            }
            else if (choices.Count <= Columns) ui.Label(content, "Make more at the Craft Table", 40, TopCenter, new Vector2(0f, GridTop - CellHeight), new Vector2(800f, 60f), PaperUi.Ink);
        }

        private void AddChoice(TownGood? good, int slot)
        {
            var place = new Vector2((slot % Columns - (Columns - 1) * 0.5f) * CellWidth, GridTop - slot / Columns * CellHeight);
            bool isOn = resident.Look(spot) == good;
            var cell = (RectTransform)ui.Button(content, isOn ? ui.Art.yellow : ui.Art.paper, "", null, TopCenter, place, new Vector2(CellWidth - 10f, CellHeight - 10f), () => Pick(good)).transform;
            if (!good.HasValue) ui.Label(cell, "None", 42, Center, Vector2.zero, new Vector2(180f, 60f), PaperUi.Ink);
            else GoodPicture.Add(ui, cell, good.Value, Vector2.zero, new Vector2(156f, 130f));
        }

        private void Pick(TownGood? good)
        {
            if (!campaign.Town.Dress(resident, spot, good)) return;
            sounds.Play(SoundId.Sticker);
            CampaignStore.Save(campaign);
            Refresh();
        }
    }
}

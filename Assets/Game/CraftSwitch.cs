using UnityEngine;

namespace PaperCityPanic.Game
{
    // The two halves of the Craft Table: things for the town, and things for the city in the box and the magnet.
    public static class CraftSwitch
    {
        private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        private static readonly Vector2 Size = new Vector2(496f, 104f);

        public static bool IsCity { get; private set; }

        public static void Add(PaperUi ui, RectTransform parent, bool isCity, float y)
        {
            AddHalf(ui, parent, "For the town", !isCity, new Vector2(-254f, y), false);
            AddHalf(ui, parent, "City and magnet", isCity, new Vector2(254f, y), true);
        }

        private static void AddHalf(PaperUi ui, RectTransform parent, string label, bool isOn, Vector2 place, bool leadsToCity)
        {
            ui.Button(parent, isOn ? ui.Art.blue : ui.Art.paper, label, null, TopCenter, place, Size, () =>
            {
                if (IsCity == leadsToCity || GameSession.Book == null) return;
                IsCity = leadsToCity;
                GameSession.Book.Reload();
            });
        }
    }
}

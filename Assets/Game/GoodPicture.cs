using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // A good on a card. Hats and clothes are drawn for a whole resident, so they are moved and enlarged to fill the card.
    public static class GoodPicture
    {
        private const float WornSize = 1.9f;
        private const float HatShift = -0.3f;
        private const float ClothesShift = 0.42f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        public static void Add(PaperUi ui, RectTransform card, TownGood good, Vector2 place, Vector2 size)
        {
            GoodKind kind = TownGoods.KindOf(good);
            bool isWorn = kind == GoodKind.Hat || kind == GoodKind.Clothes;
            float height = isWorn ? size.y * WornSize : size.y;
            float shift = kind == GoodKind.Hat ? HatShift : kind == GoodKind.Clothes ? ClothesShift : 0f;
            ui.Picture(card, ui.Art.town.Of(good), Center, place + Vector2.up * (shift * size.y), new Vector2(isWorn ? height : size.x, height));
        }
    }
}

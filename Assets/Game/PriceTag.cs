using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // A price as a row of pictures and numbers. A number turns red when the player does not have enough.
    public static class PriceTag
    {
        private const float IconSize = 62f;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color Missing = new Color(0.8f, 0.2f, 0.2f);

        // showsOwned: also tells how many the player has, for example 6/5. spot: the middle of the row.
        public static void Add(PaperUi ui, RectTransform parent, Campaign campaign, Price price, Vector2 spot, float step, bool showsOwned, int fontSize = 40)
        {
            GameArt art = ui.Art;
            var parts = new List<(Sprite Icon, int Need, int Have)>();
            if (price.Scraps > 0) parts.Add((art.scrap, price.Scraps, campaign.Scraps));
            if (price.MaterialCount > 0) parts.Add((art.materials[(int)price.Material], price.MaterialCount, campaign.Wallet.Count(price.Material)));
            if (price.Gems > 0) parts.Add((art.gem, price.Gems, campaign.Wallet.Gems));
            for (int i = 0; i < parts.Count; i++)
            {
                Vector2 place = spot + Vector2.right * ((i - (parts.Count - 1) * 0.5f) * step);
                float icon = IconSize * fontSize / 40f;
                ui.Picture(parent, parts[i].Icon, Center, place + Vector2.left * step * 0.28f, Vector2.one * icon);
                string text = showsOwned ? parts[i].Have + "/" + parts[i].Need : parts[i].Need.ToString();
                var size = new Vector2(step * 0.66f, fontSize * 1.5f);
                ui.Label(parent, text, fontSize, Center, place + Vector2.right * step * 0.18f, size, parts[i].Have >= parts[i].Need ? PaperUi.Ink : Missing);
            }
        }
    }
}

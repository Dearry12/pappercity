using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Puts houses and residents together from paper pieces.
    public static class TownPictures
    {
        public const float YardDistance = 188f;

        // Screen units for one pixel of a town picture. Yard things are a little smaller than the house.
        public const float HouseSize = 0.9f;
        public const float YardSize = 0.7f;

        private const float WallHeight = 234f;
        private const float RoofRise = 2f;
        private const float DoorRise = 6f;

        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        // spot: the middle of the house at its lower edge, measured from the anchor. Returns the house without its yard.
        public static RectTransform AddHouse(PaperUi ui, RectTransform parent, Resident resident, Vector2 anchor, Vector2 spot)
        {
            TownArt art = ui.Art.town;
            AddYard(ui, parent, resident.Look(LookSpot.Left), anchor, spot + Vector2.left * YardDistance);
            AddYard(ui, parent, resident.Look(LookSpot.Right), anchor, spot + Vector2.right * YardDistance);
            RectTransform walls = Stand(ui, parent, art.Of(resident.Look(LookSpot.Wall).Value), anchor, spot, HouseSize);
            Stand(ui, walls, art.Of(resident.Look(LookSpot.Door).Value), Bottom, new Vector2(0f, DoorRise), HouseSize);
            Stand(ui, walls, art.Of(resident.Look(LookSpot.Roof).Value), Bottom, new Vector2(0f, WallHeight - 30f + RoofRise), HouseSize);
            return walls;
        }

        // A picture that stands with its lower edge on a spot.
        public static RectTransform Stand(PaperUi ui, RectTransform parent, Sprite picture, Vector2 anchor, Vector2 spot, float size)
        {
            Vector2 full = picture.rect.size * size;
            RectTransform place = ui.Picture(parent, picture, anchor, spot, full).rectTransform;
            place.pivot = Bottom;
            place.anchoredPosition = spot;
            return place;
        }

        // The resident with hat and clothes on. All these pictures have the same size, so they simply lie on top of each other.
        public static RectTransform AddPerson(PaperUi ui, RectTransform parent, Resident resident, Vector2 anchor, Vector2 spot, float height)
        {
            TownArt art = ui.Art.town;
            TownGood? hat = resident.Look(LookSpot.Hat);
            TownGood? clothes = resident.Look(LookSpot.Clothes);
            Sprite body = hat.HasValue ? art.BareOf(resident.Id) : art.Of(resident.Id);
            var size = new Vector2(height * body.rect.width / body.rect.height, height);
            RectTransform person = ui.Picture(parent, body, anchor, spot, size).rectTransform;
            person.pivot = Bottom;
            person.anchoredPosition = spot;
            if (clothes.HasValue) ui.Picture(person, art.Of(clothes.Value), Center, Vector2.zero, size);
            if (hat.HasValue) ui.Picture(person, art.Of(hat.Value), Center, Vector2.zero, size);
            return person;
        }

        private static void AddYard(PaperUi ui, RectTransform parent, TownGood? good, Vector2 anchor, Vector2 spot)
        {
            if (good.HasValue) Stand(ui, parent, ui.Art.town.Of(good.Value), anchor, spot, YardSize);
        }
    }
}

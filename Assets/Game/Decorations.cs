using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The decorations in the city. They are only pictures: nothing bumps into them, and nothing can cut them.
    public sealed class Decorations : MonoBehaviour
    {
        private const float SwaySpeed = 1.3f;
        private const float SwayAngle = 5f;
        private const float FloatSpeed = 0.7f;
        private const float FloatHeight = 0.16f;
        private const float FloatWidth = 0.22f;
        private const float FlySpeed = 0.9f;
        private const float FlyWave = 0.25f;
        private const float FlyMargin = 2.5f;
        private const float BurstSpeed = 0.45f;
        private const float BurstGrow = 5f;
        private const float BurstTurn = 25f;

        private readonly List<Piece> pieces = new List<Piece>();
        private CraftList crafts;
        private Shapes shapes;

        public static Decorations Create(Transform parent, CraftList crafts, Shapes shapes)
        {
            var root = new GameObject("Decorations");
            root.transform.SetParent(parent, false);
            var decorations = root.AddComponent<Decorations>();
            decorations.crafts = crafts;
            decorations.shapes = shapes;
            decorations.Refresh();
            return decorations;
        }

        // Call this again after the player changes something.
        public void Refresh()
        {
            foreach (Piece piece in pieces) Destroy(piece.Picture.gameObject);
            pieces.Clear();
            foreach (CraftItem item in crafts.Of(CraftKind.Decoration))
            {
                if (crafts.IsInUse(item)) Place(item);
            }
        }

        private void Place(CraftItem item)
        {
            foreach (Vector2 place in item.places)
            {
                SpriteRenderer picture = shapes.Picture(transform, item.title, item.picture, place * PlayArea.Scale, item.sortingOrder);
                picture.transform.localScale = Vector3.one * PlayArea.Scale;
                picture.color = item.tint;
                pieces.Add(new Piece(picture.transform, place * PlayArea.Scale, item.motion));
            }
        }

        private void Update()
        {
            foreach (Piece piece in pieces) Move(piece);
        }

        private static void Move(Piece piece)
        {
            float phase = Time.time + piece.Home.x;
            switch (piece.Motion)
            {
                case DecorationMotion.Sway:
                    piece.Picture.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(phase * SwaySpeed) * SwayAngle);
                    break;
                case DecorationMotion.Float:
                    var offset = new Vector2(Mathf.Sin(phase * FloatSpeed * 0.6f) * FloatWidth, Mathf.Sin(phase * FloatSpeed) * FloatHeight);
                    piece.Picture.localPosition = piece.Home + offset;
                    break;
                case DecorationMotion.FlyAcross:
                    float width = PlayArea.HalfWidth * 2f + FlyMargin * 2f;
                    float x = Mathf.Repeat(piece.Home.x + Time.time * FlySpeed, width) - width * 0.5f;
                    piece.Picture.localPosition = new Vector2(x, piece.Home.y + Mathf.Sin(phase) * FlyWave);
                    break;
                case DecorationMotion.Burst:
                    // Opens fast, stays a moment, and folds away again.
                    float part = Mathf.Repeat(Time.time * BurstSpeed + piece.Home.x * 0.37f, 1f);
                    float size = Mathf.Clamp01(Mathf.Min(part * BurstGrow, (0.8f - part) * BurstGrow));
                    piece.Picture.localScale = Vector3.one * (PlayArea.Scale * Mathf.Sin(size * Mathf.PI * 0.5f));
                    piece.Picture.localRotation = Quaternion.Euler(0f, 0f, part * BurstTurn);
                    break;
            }
        }

        private readonly struct Piece
        {
            public readonly Transform Picture;
            public readonly Vector2 Home;
            public readonly DecorationMotion Motion;

            public Piece(Transform picture, Vector2 home, DecorationMotion motion)
            {
                Picture = picture;
                Home = home;
                Motion = motion;
            }
        }
    }
}

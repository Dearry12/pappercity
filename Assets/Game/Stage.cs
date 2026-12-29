using UnityEngine;

namespace PaperCityPanic.Game
{
    // The stage: the room, the box, the paper city, and the walls that keep everything in.
    public static class Stage
    {
        private const float WallThickness = 1f;
        private const float GrassHeight = 0.17f * PlayArea.Scale;

        // Which building stands where, from left to right. The third one is used twice, to fill the width.
        private static readonly int[] Street = { 0, 1, 2, 3, 4, 2, 5 };

        // The width and height of each building. Matches the size of its picture.
        private static readonly Vector2[] Buildings =
        {
            new Vector2(0.95f, 1.2f),
            new Vector2(1.05f, 2.2f),
            new Vector2(0.95f, 1.5f),
            new Vector2(1.05f, 2.5f),
            new Vector2(0.95f, 1.3f),
            new Vector2(1.05f, 1.9f)
        };

        public static void Build(Transform parent, WorldDefinition world, GameArt art, Shapes shapes)
        {
            Grow(shapes.Picture(parent, "Room", world.room, Vector2.zero, -30));
            Grow(shapes.Picture(parent, "Box inside", world.boxInside, Vector2.zero, -20));
            Grow(shapes.Picture(parent, "Box frame", world.boxFrame, Vector2.zero, 40));
            BuildWalls(parent);
            BuildCity(parent, world, art, shapes);
        }

        // The pictures of the box are drawn for the first, smaller box.
        private static void Grow(SpriteRenderer picture)
        {
            picture.transform.localScale = Vector3.one * PlayArea.Scale;
        }

        private static void BuildWalls(Transform parent)
        {
            float side = PlayArea.HalfWidth + WallThickness * 0.5f;
            float height = PlayArea.HalfHeight * 3f;
            CreateWall(parent, "Left wall", new Vector2(-side, 0f), new Vector2(WallThickness, height));
            CreateWall(parent, "Right wall", new Vector2(side, 0f), new Vector2(WallThickness, height));
            CreateWall(parent, "Ceiling", new Vector2(0f, PlayArea.HalfHeight + WallThickness), new Vector2(PlayArea.HalfWidth * 2f, WallThickness));
        }

        private static void CreateWall(Transform parent, string wallName, Vector2 position, Vector2 size)
        {
            var wall = new GameObject(wallName) { layer = GameLayers.Wall };
            wall.transform.SetParent(parent, false);
            wall.transform.position = position;
            wall.AddComponent<BoxCollider2D>().size = size;
        }

        private static void BuildCity(Transform parent, WorldDefinition world, GameArt art, Shapes shapes)
        {
            float groundHeight = PlayArea.GroundTop + PlayArea.HalfHeight;
            CityPart.CreateGround(parent, new Vector2(PlayArea.HalfWidth * 2f, groundHeight));
            float grassTop = PlayArea.GroundTop + GrassHeight;
            Grow(shapes.Picture(parent, "Ground picture", world.ground, new Vector2(0f, grassTop - world.ground.bounds.extents.y * PlayArea.Scale), 3));

            float total = 0f;
            foreach (int kind in Street) total += Buildings[kind].x;
            float gap = (PlayArea.HalfWidth * 2f - total) / (Street.Length + 1);
            float left = -PlayArea.HalfWidth + gap;
            foreach (int kind in Street)
            {
                Vector2 size = Buildings[kind];
                CityPart.CreateBuilding(parent, left + size.x * 0.5f, size, world.buildings[kind], world.roofs[kind], art.cutEdge, shapes);
                left += size.x + gap;
            }
        }
    }
}

using UnityEngine;

namespace PaperCityPanic.Game
{
    // Makes picture objects, and draws helper lines such as the reach circle in code.
    public sealed class Shapes
    {
        private const int TextureSize = 64;
        private const int ReachTextureSize = 512;
        private const int ReachDashes = 32;
        private const float ReachLineWidth = 6f;
        private const int AimTextureSize = 128;
        private const int AimDashes = 10;
        private const float AimLineWidth = 9f;

        private static readonly int MainTexture = Shader.PropertyToID("_MainTex");

        private readonly Material material;
        private readonly Sprite box;
        private readonly Sprite circle;
        private readonly Sprite reachRing;
        private readonly Sprite aimRing;

        public Shapes(Material material)
        {
            this.material = material;
            box = CreateSprite(false);
            circle = CreateSprite(true);
            reachRing = CreateDashedRing(ReachTextureSize, ReachDashes, ReachLineWidth);
            aimRing = CreateDashedRing(AimTextureSize, AimDashes, AimLineWidth);
        }

        // A shape made of triangles in plain colours.
        public void Mesh(Transform parent, string name, Mesh mesh, int order)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = part.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.sortingOrder = order;
            var white = new MaterialPropertyBlock();
            white.SetTexture(MainTexture, box.texture);
            renderer.SetPropertyBlock(white);
        }

        public SpriteRenderer Box(Transform parent, string name, Vector2 position, Vector2 size, Color color, int order)
        {
            return Create(parent, name, box, position, size, color, order);
        }

        public SpriteRenderer Circle(Transform parent, string name, Vector2 position, Vector2 size, Color color, int order)
        {
            return Create(parent, name, circle, position, size, color, order);
        }

        public SpriteRenderer ReachRing(Transform parent, string name, float diameter, Color color, int order)
        {
            return Create(parent, name, reachRing, Vector2.zero, Vector2.one * diameter, color, order);
        }

        public SpriteRenderer AimRing(Transform parent, string name, float diameter, Color color, int order)
        {
            return Create(parent, name, aimRing, Vector2.zero, Vector2.one * diameter, color, order);
        }

        // A picture from the assets, at its own size.
        public SpriteRenderer Picture(Transform parent, string name, Sprite sprite, Vector2 position, int order)
        {
            return Create(parent, name, sprite, position, Vector2.one, Color.white, order);
        }

        // A pale paper streak behind thrown metal. It only draws while `emitting` is on.
        public TrailRenderer Trail(Transform parent)
        {
            var part = new GameObject("Trail");
            part.transform.SetParent(parent, false);
            var trail = part.AddComponent<TrailRenderer>();
            trail.sharedMaterial = material;
            trail.time = 0.14f;
            trail.startWidth = 0.34f;
            trail.endWidth = 0f;
            trail.startColor = new Color(1f, 0.95f, 0.7f, 0.85f);
            trail.endColor = new Color(1f, 0.82f, 0.4f, 0f);
            trail.minVertexDistance = 0.05f;
            trail.sortingOrder = 9;
            trail.emitting = false;
            return trail;
        }

        private SpriteRenderer Create(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size, Color color, int order)
        {
            var part = new GameObject(name);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = new Vector3(size.x, size.y, 1f);

            var renderer = part.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            renderer.color = color;
            renderer.sortingOrder = order;
            return renderer;
        }

        // A dashed circle. The line width is in texture pixels.
        private static Sprite CreateDashedRing(int size, int dashes, float lineWidth)
        {
            var pixels = new Color[size * size];
            float center = (size - 1) * 0.5f;
            float outer = size * 0.5f - 1f;
            for (int i = 0; i < pixels.Length; i++)
            {
                var offset = new Vector2(i % size - center, i / size - center);
                float turn = Mathf.Atan2(offset.y, offset.x) / (Mathf.PI * 2f) + 0.5f;
                bool isDash = Mathf.Repeat(turn * dashes, 1f) < 0.6f;
                float edge = Mathf.Min(outer - offset.magnitude, offset.magnitude - (outer - lineWidth));
                pixels[i] = new Color(1f, 1f, 1f, isDash ? Mathf.Clamp01(edge + 0.5f) : 0f);
            }
            return ToSprite(pixels, size);
        }

        private static Sprite CreateSprite(bool isCircle)
        {
            var pixels = new Color[TextureSize * TextureSize];
            float center = (TextureSize - 1) * 0.5f;
            for (int i = 0; i < pixels.Length; i++)
            {
                float distance = Vector2.Distance(new Vector2(i % TextureSize, i / TextureSize), new Vector2(center, center));
                float alpha = isCircle ? Mathf.Clamp01(TextureSize * 0.5f - distance) : 1f;
                pixels[i] = new Color(1f, 1f, 1f, alpha);
            }
            return ToSprite(pixels, TextureSize);
        }

        private static Sprite ToSprite(Color[] pixels, int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), Vector2.one * 0.5f, size);
        }
    }
}

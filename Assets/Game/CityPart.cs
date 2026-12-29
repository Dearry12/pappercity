using System.Collections;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // One paper building, or the ground below it. A cut building gets shorter and loses its roof.
    public sealed class CityPart : MonoBehaviour
    {
        private const float KeptAfterCut = 0.65f;
        private const float MinHeight = 0.4f;
        private const float RoofSink = 0.12f;
        private const float RoofStand = 0.25f;
        private const float RoofFallTime = 0.7f;
        private const float RoofFallSpeed = 5f;
        private const float RoofSpin = 260f;
        private const float WobbleTime = 0.35f;
        private const float WobbleAngle = 5f;

        private BoxCollider2D box;
        private SpriteRenderer body;
        private SpriteRenderer roof;
        private SpriteRenderer edge;
        private Sprite full;
        private Vector2 size;
        private float height;

        public bool IsBuilding => body != null;
        public float HalfWidth => size.x * 0.5f;

        // Where someone can stand.
        public float Top => transform.position.y + height + (roof != null ? RoofStand : 0f);

        public static void CreateGround(Transform parent, Vector2 size)
        {
            CityPart part = Create(parent, "Ground", 0f, -PlayArea.HalfHeight, size);
            part.SetHeight(size.y);
        }

        public static void CreateBuilding(Transform parent, float x, Vector2 size, Sprite picture, Sprite roofPicture, Sprite cutEdge, Shapes shapes)
        {
            CityPart part = Create(parent, "Building", x, PlayArea.GroundTop, size);
            part.full = picture;
            part.body = shapes.Picture(part.transform, "Body", picture, Vector2.zero, 1);
            part.edge = shapes.Picture(part.transform, "Cut edge", cutEdge, Vector2.zero, 2);
            part.edge.enabled = false;
            part.roof = shapes.Picture(part.transform, "Roof", roofPicture, Vector2.zero, 2);
            part.SetHeight(size.y);
        }

        private static CityPart Create(Transform parent, string name, float x, float bottom, Vector2 size)
        {
            var root = new GameObject(name) { layer = GameLayers.City };
            root.transform.SetParent(parent, false);
            root.transform.position = new Vector2(x, bottom);
            var part = root.AddComponent<CityPart>();
            part.size = size;
            part.box = root.AddComponent<BoxCollider2D>();
            return part;
        }

        public void Cut()
        {
            if (body == null) return;
            SetHeight(Mathf.Max(MinHeight, height * KeptAfterCut));
            edge.enabled = true;
            if (roof != null) StartCoroutine(DropRoof(roof.transform));
            roof = null;
            StartCoroutine(Wobble());
        }

        // Only the picture stretches from the ground up, so nothing on the roofs gets pushed.
        public void Stretch(float amount)
        {
            if (body == null) return;
            body.transform.localScale = new Vector3(1f, amount, 1f);
            edge.transform.localPosition = new Vector2(0f, height * amount);
            if (roof != null) PlaceRoof(height * amount);
        }

        private void PlaceRoof(float top)
        {
            roof.transform.localPosition = new Vector2(0f, top + roof.sprite.bounds.extents.y - RoofSink);
        }

        // The base stays in place, only the top comes down.
        private void SetHeight(float newHeight)
        {
            height = newHeight;
            box.size = new Vector2(size.x, height);
            box.offset = new Vector2(0f, height * 0.5f);
            if (body == null) return;

            // Cuts the picture from the top, so the windows that are left do not get squashed.
            Rect area = full.rect;
            area.height = Mathf.Round(area.height * height / size.y);
            body.sprite = Sprite.Create(full.texture, area, new Vector2(0.5f, 0f), full.pixelsPerUnit);
            edge.transform.localPosition = new Vector2(0f, height);
            if (roof != null) PlaceRoof(height);
        }

        private static IEnumerator DropRoof(Transform fallingRoof)
        {
            for (float time = 0f; time < RoofFallTime; time += Time.deltaTime)
            {
                fallingRoof.position += Vector3.down * (RoofFallSpeed * time * Time.deltaTime);
                fallingRoof.Rotate(0f, 0f, RoofSpin * Time.deltaTime);
                fallingRoof.localScale = Vector3.one * (1f - time / RoofFallTime);
                yield return null;
            }
            Destroy(fallingRoof.gameObject);
        }

        private IEnumerator Wobble()
        {
            for (float time = 0f; time < WobbleTime; time += Time.deltaTime)
            {
                float left = 1f - time / WobbleTime;
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(time * 45f) * WobbleAngle * left);
                yield return null;
            }
            transform.rotation = Quaternion.identity;
        }
    }
}

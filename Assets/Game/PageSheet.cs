using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // One side of a turning page. The page is bound at its left edge and bends a little, because its free edge leads the way.
    // It is made of narrow strips, and every strip is drawn by the side that faces the player.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PageSheet : MaskableGraphic
    {
        private const int Strips = 28;
        private const float Bend = 0.45f;
        private const float EyeDistance = 4f;

        private readonly Vector3[] edges = new Vector3[Strips + 1];
        private Texture photo;
        private bool isBackSide;
        private float turned;

        public override Texture mainTexture => photo != null ? photo : s_WhiteTexture;

        public void Setup(bool backSide)
        {
            isBackSide = backSide;
            raycastTarget = false;
        }

        // photo: the picture on the page. turned: 0 lies flat, 1 is turned over completely.
        public void Show(Texture picture, float amount)
        {
            if (photo != picture)
            {
                photo = picture;
                SetMaterialDirty();
            }
            turned = amount;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect area = rectTransform.rect;
            float width = area.width;
            float x = 0f;
            float height = 0f;
            edges[0] = Project(area, 0f, 0f);
            for (int i = 0; i < Strips; i++)
            {
                float share = (i + 0.5f) / Strips;
                float angle = Mathf.PI * Mathf.Clamp01(turned * (1f + Bend) - Bend * (1f - share));
                x += Mathf.Cos(angle) * width / Strips;
                height += Mathf.Sin(angle) * width / Strips;
                edges[i + 1] = Project(area, x, height);
                bool showsBack = Mathf.Cos(angle) < 0f;
                if (showsBack == isBackSide) AddStrip(mesh, area, i, Mathf.Sin(angle));
            }
        }

        // The closer the paper comes to the player, the bigger it looks. z holds how much bigger.
        private static Vector3 Project(Rect area, float x, float height)
        {
            float distance = area.width * EyeDistance;
            float size = distance / (distance - height);
            return new Vector3((x - area.width * 0.5f) * size, area.height * 0.5f * size, size);
        }

        private void AddStrip(VertexHelper mesh, Rect area, int index, float steepness)
        {
            Vector3 left = edges[index];
            Vector3 right = edges[index + 1];
            Vector2 middle = area.center;
            float light = isBackSide ? 0.97f - 0.2f * steepness : 1f - 0.3f * steepness;
            Color32 shade = new Color(color.r * light, color.g * light, color.b * light, color.a);
            float from = (float)index / Strips;
            float to = (float)(index + 1) / Strips;
            int start = mesh.currentVertCount;
            mesh.AddVert(middle + new Vector2(left.x, -left.y), shade, new Vector2(from, 0f));
            mesh.AddVert(middle + new Vector2(left.x, left.y), shade, new Vector2(from, 1f));
            mesh.AddVert(middle + new Vector2(right.x, right.y), shade, new Vector2(to, 1f));
            mesh.AddVert(middle + new Vector2(right.x, -right.y), shade, new Vector2(to, 0f));
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}

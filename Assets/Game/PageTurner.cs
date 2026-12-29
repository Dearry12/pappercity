using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Turns the pages of the scrapbook. The turning page is a photo of the screen, so everything on it moves along:
    // buttons, text and the city behind them.
    public sealed class PageTurner : MonoBehaviour
    {
        private const int Order = 10;
        private const int DepthBits = 24;
        private const int OrderOverWorld = 1000;
        private const float Duration = 0.62f;
        private const float LongestFrame = 0.034f;
        private const float ShadeAlpha = 0.4f;
        private const float PlaneDistance = 5f;

        private static readonly Color BackOfPage = new Color(0.95f, 0.9f, 0.8f);

        private Canvas pages;
        private Camera view;
        private Canvas canvas;
        private RawImage cover;
        private Image shade;
        private PageSheet front;
        private PageSheet back;
        private PageBits bits;

        public static PageTurner Create(Canvas pages, Camera view, GameArt art)
        {
            var turner = new GameObject("Page turner").AddComponent<PageTurner>();
            turner.pages = pages;
            turner.view = view;
            turner.bits = PageBits.Create(art);
            turner.Build();
            return turner;
        }

        private void Build()
        {
            canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = Order;
            cover = Add<RawImage>("Cover");
            shade = Add<Image>("Shade");
            front = Add<PageSheet>("Front of the page");
            front.Setup(false);
            back = Add<PageSheet>("Back of the page");
            back.Setup(true);
            back.color = BackOfPage;
            canvas.enabled = false;
        }

        private T Add<T>(string partName) where T : Graphic
        {
            var place = new GameObject(partName, typeof(RectTransform)).GetComponent<RectTransform>();
            place.SetParent(transform, false);
            place.anchorMin = Vector2.zero;
            place.anchorMax = Vector2.one;
            place.sizeDelta = Vector2.zero;
            var part = place.gameObject.AddComponent<T>();
            part.raycastTarget = false;
            return part;
        }

        // Draws the world and the page on top of it into a picture. For that the canvas joins the camera for a moment, which
        // looks the same on the screen. Every step gets its own frame, because Unity mixes up pictures and text
        // when a canvas changes its mode and is drawn twice in one frame. Give the picture back with Release.
        public IEnumerator Photograph(Action<RenderTexture> onReady)
        {
            int order = pages.sortingOrder;
            pages.renderMode = RenderMode.ScreenSpaceCamera;
            pages.worldCamera = view;
            pages.planeDistance = PlaneDistance;
            pages.sortingOrder = OrderOverWorld;
            yield return null;
            yield return null;

            RenderTexture photo = RenderTexture.GetTemporary(Screen.width, Screen.height, DepthBits);
            view.targetTexture = photo;
            view.Render();
            view.targetTexture = null;
            yield return null;

            pages.worldCamera = null;
            pages.renderMode = RenderMode.ScreenSpaceOverlay;
            pages.sortingOrder = order;
            onReady(photo);
        }

        // Hides the pages behind a photo while they change.
        public void Cover(RenderTexture photo)
        {
            cover.texture = photo;
            cover.enabled = true;
            shade.color = Color.clear;
            front.enabled = false;
            back.enabled = false;
            canvas.enabled = true;
        }

        // Forward: the covered page is turned away. Back: `next`, a photo of the new page, is laid over the covered one.
        public IEnumerator Turn(RenderTexture covered, RenderTexture next, bool isForward)
        {
            cover.enabled = !isForward;
            front.enabled = true;
            back.enabled = true;
            RenderTexture photo = isForward ? covered : next;
            bits.Throw(isForward);
            for (float time = 0f; time < Duration; time += Mathf.Min(Time.unscaledDeltaTime, LongestFrame))
            {
                float eased = Mathf.SmoothStep(0f, 1f, Mathf.SmoothStep(0f, 1f, time / Duration));
                float turned = isForward ? eased : 1f - eased;
                front.Show(photo, turned);
                back.Show(null, turned);
                shade.color = new Color(0.11f, 0.08f, 0.25f, ShadeAlpha * (1f - turned));
                yield return null;
            }
            canvas.enabled = false;
        }

        public static void Release(RenderTexture photo)
        {
            if (photo != null) RenderTexture.ReleaseTemporary(photo);
        }
    }
}

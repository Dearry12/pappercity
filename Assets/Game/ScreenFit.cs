using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Fits the frame again every time the screen size changes.
    // Phones: the whole screen except the notch. Wide screens: as wide as the box, in the middle.
    public sealed class ScreenFit : MonoBehaviour
    {
        private const float WideAspect = 0.62f;
        private const float WideFrame = 980f;

        private CanvasScaler scaler;
        private RectTransform frame;
        private Vector2Int fittedSize;
        private Rect fittedSafeArea;

        public void Setup(CanvasScaler canvasScaler, RectTransform fittedFrame)
        {
            scaler = canvasScaler;
            frame = fittedFrame;
            Fit();
        }

        private void Update()
        {
            if (fittedSize.x != Screen.width || fittedSize.y != Screen.height || fittedSafeArea != Screen.safeArea) Fit();
        }

        private void Fit()
        {
            fittedSize = new Vector2Int(Screen.width, Screen.height);
            fittedSafeArea = Screen.safeArea;
            bool isWide = Screen.width > Screen.height * WideAspect;
            scaler.matchWidthOrHeight = isWide ? 1f : 0f;
            if (isWide)
            {
                frame.anchorMin = new Vector2(0.5f, 0f);
                frame.anchorMax = new Vector2(0.5f, 1f);
                frame.sizeDelta = new Vector2(WideFrame, 0f);
                return;
            }

            Rect safe = fittedSafeArea;
            frame.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            frame.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            frame.sizeDelta = Vector2.zero;
        }
    }
}

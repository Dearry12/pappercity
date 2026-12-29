using UnityEngine;

namespace PaperCityPanic.Game
{
    // Keeps the whole box in view on every screen size, and shakes the camera.
    public sealed class CameraRig : MonoBehaviour
    {
        private const float ShakeFade = 1.6f;
        private const float TiltSpeed = 9f;

        // At the Craft Table the camera steps back, and shows the city in the part above the panel.
        private const float TableZoom = 1.36f;
        private const float TableMargin = 0.35f * PlayArea.Scale;

        private Camera view;
        private Vector3 home;
        private float shake;
        private float hiddenPart;
        private float tilt;
        private float wantedTilt;

        public void Setup(Camera target)
        {
            view = target;
            home = target.transform.position;
        }

        public void Shake(float amount)
        {
            if (GameSettings.HasBigMoves) shake = Mathf.Max(shake, amount);
        }

        // Leans the whole box over. Zero puts it back.
        public void Tilt(float degrees)
        {
            wantedTilt = GameSettings.HasBigMoves ? degrees : 0f;
        }

        // part: how much of the screen the panel at the bottom covers.
        public void ShowAbovePanel(float part)
        {
            hiddenPart = part;
        }

        private void LateUpdate()
        {
            float size = Mathf.Max(PlayArea.HalfHeight, PlayArea.HalfWidth / view.aspect);
            Vector3 center = home;
            if (hiddenPart > 0f)
            {
                size *= TableZoom;
                center.y = -PlayArea.HalfHeight - TableMargin + size * (1f - hiddenPart * 2f);
            }
            view.orthographicSize = size;
            shake = Mathf.MoveTowards(shake, 0f, ShakeFade * Time.unscaledDeltaTime);
            tilt = Mathf.MoveTowards(tilt, wantedTilt, TiltSpeed * Time.deltaTime);
            view.transform.rotation = Quaternion.Euler(0f, 0f, tilt);
            view.transform.position = center + (Vector3)(Random.insideUnitCircle * shake);
        }
    }
}

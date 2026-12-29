using UnityEngine;

namespace PaperCityPanic.Game
{
    // A paper sheet that pops in with a small bounce. Keeps going while the game is paused.
    public sealed class PopIn : MonoBehaviour
    {
        private const float Duration = 0.28f;
        private const float Overshoot = 1.9f;

        private Transform target;
        private float age;

        public void Setup(Transform popTarget)
        {
            target = popTarget;
            Show(0f);
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            Show(Mathf.Clamp01(age / Duration));
            if (age >= Duration) enabled = false;
        }

        private void Show(float progress)
        {
            float back = progress - 1f;
            float eased = 1f + (Overshoot + 1f) * back * back * back + Overshoot * back * back;
            target.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, eased);
        }
    }
}

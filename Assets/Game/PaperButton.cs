using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PaperCityPanic.Game
{
    // A paper button. It shrinks while pressed, and works when the finger is lifted on top of it.
    public sealed class PaperButton : MonoBehaviour
    {
        private const float PressedScale = 0.92f;
        private const float NudgedScale = 0.84f;
        private const float ScaleSpeed = 20f;

        private RectTransform area;
        private PageGate gate;
        private DragScroll scroll;
        private Action clicked;
        private bool isPressed;

        public void Setup(Action onClick)
        {
            area = (RectTransform)transform;
            clicked = onClick;
            gate = GetComponentInParent<PageGate>();
            scroll = GetComponentInParent<DragScroll>();
        }

        public bool Contains(Vector2 screen)
        {
            if (gate != null && gate.IsClosed || scroll != null && scroll.Ignores(screen)) return false;
            return isActiveAndEnabled && RectTransformUtility.RectangleContainsScreenPoint(area, screen);
        }

        // A small jump, to draw the eye.
        public void Nudge()
        {
            transform.localScale = Vector3.one * NudgedScale;
        }

        private void OnDisable()
        {
            isPressed = false;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            float target = isPressed ? PressedScale : 1f;
            float scale = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-ScaleSpeed * Time.unscaledDeltaTime));
            transform.localScale = new Vector3(scale, scale, 1f);

            Pointer pointer = Pointer.current;
            if (pointer == null) return;
            bool isOver = Contains(pointer.position.ReadValue());
            if (pointer.press.wasPressedThisFrame) isPressed = isOver;
            if (!pointer.press.wasReleasedThisFrame || !isPressed) return;

            isPressed = false;
            if (isOver) clicked();
        }
    }
}

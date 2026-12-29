using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PaperCityPanic.Game
{
    // Lets a tall sheet follow the finger up and down, and glide on a little. Buttons on the sheet ignore a finger that was scrolling.
    public sealed class DragScroll : MonoBehaviour
    {
        private const float DragStart = 24f;
        private const float GlideFade = 5f;
        private const float ReturnSpeed = 12f;
        private const float MaxGlide = 6000f;

        private readonly List<RectTransform> covers = new List<RectTransform>();
        private RectTransform sheet;
        private RectTransform view;
        private PageGate gate;
        private float height;
        private float grabbedAt;
        private float offsetAtGrab;
        private float speed;
        private float target = -1f;
        private bool isHeld;

        // Something that lies on top of the sheet. Touches on it do not reach the sheet.
        public void AddCover(RectTransform cover)
        {
            covers.Add(cover);
        }

        // True when a button on the sheet should not react to a finger at this place.
        public bool Ignores(Vector2 screen)
        {
            if (IsDragging || !RectTransformUtility.RectangleContainsScreenPoint(view, screen)) return true;
            foreach (RectTransform cover in covers)
            {
                if (cover != null && cover.gameObject.activeInHierarchy && RectTransformUtility.RectangleContainsScreenPoint(cover, screen)) return true;
            }
            return false;
        }

        // How far the sheet has moved up.
        public float Offset { get; private set; }

        // True from the moment a touch turns into scrolling until the next touch.
        private bool IsDragging { get; set; }

        // sheet: hangs from the top edge of the view. height: how tall it is, before scaling.
        public void Setup(RectTransform scrolledSheet, RectTransform window, float sheetHeight)
        {
            sheet = scrolledSheet;
            view = window;
            height = sheetHeight;
            gate = GetComponentInParent<PageGate>();
        }

        private float Limit => Mathf.Max(0f, height * sheet.localScale.y - view.rect.height);

        public void GlideTo(float offset)
        {
            target = offset;
        }

        public void JumpTo(float offset)
        {
            Offset = Mathf.Clamp(offset, 0f, Limit);
            Place();
        }

        private void Update()
        {
            Pointer pointer = Pointer.current;
            if (pointer != null) Follow(pointer);
            if (!isHeld) Glide();
            Place();
        }

        private void Follow(Pointer pointer)
        {
            float position = pointer.position.ReadValue().y / view.lossyScale.y;
            if (pointer.press.wasPressedThisFrame && (gate == null || !gate.IsClosed))
            {
                isHeld = true;
                IsDragging = false;
                grabbedAt = position;
                offsetAtGrab = Offset;
                speed = 0f;
                target = -1f;
            }
            if (!isHeld) return;
            if (!pointer.press.isPressed)
            {
                isHeld = false;
                return;
            }
            float moved = position - grabbedAt;
            if (Mathf.Abs(moved) > DragStart) IsDragging = true;
            if (!IsDragging) return;
            float next = Mathf.Clamp(offsetAtGrab + moved, 0f, Limit);
            if (Time.unscaledDeltaTime > 0f) speed = Mathf.Clamp(Mathf.Lerp(speed, (next - Offset) / Time.unscaledDeltaTime, 0.4f), -MaxGlide, MaxGlide);
            Offset = next;
        }

        private void Glide()
        {
            if (target >= 0f)
            {
                Offset = Mathf.Lerp(Offset, Mathf.Min(target, Limit), 1f - Mathf.Exp(-ReturnSpeed * 0.5f * Time.unscaledDeltaTime));
                return;
            }
            speed *= Mathf.Exp(-GlideFade * Time.unscaledDeltaTime);
            Offset = Mathf.Clamp(Offset + speed * Time.unscaledDeltaTime, 0f, Limit);
        }

        private void Place()
        {
            if (sheet != null) sheet.anchoredPosition = new Vector2(sheet.anchoredPosition.x, Offset);
        }
    }
}

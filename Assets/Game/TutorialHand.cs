using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // A paper hand that shows the move on the real screen. It leaves as soon as the player holds the magnet,
    // and comes back when nothing happens for a while.
    public sealed class TutorialHand : MonoBehaviour
    {
        private const float IdleTime = 4f;
        private const float LoopTime = 2.6f;
        private const float MoveShare = 0.62f;
        private const float FadeShare = 0.12f;
        private const float UnderMagnet = 70f;
        private const float ShotDistance = 1.9f * PlayArea.Scale;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Color TouchColor = new Color(1f, 1f, 1f, 0.45f);

        private RoundController round;
        private Camera view;
        private RectTransform root;
        private RectTransform hand;
        private CanvasGroup group;
        private Image touch;
        private float idleTime;
        private float loop;

        public static TutorialHand Create(PaperUi ui, RoundController round, Camera view)
        {
            var root = (RectTransform)round.Hud.transform;
            RectTransform place = ui.Picture(root, ui.Art.dot, Center, Vector2.zero, Vector2.one * 130f).rectTransform;
            var helper = place.gameObject.AddComponent<TutorialHand>();
            helper.round = round;
            helper.view = view;
            helper.root = root;
            helper.touch = place.GetComponent<Image>();
            helper.group = place.gameObject.AddComponent<CanvasGroup>();
            helper.hand = AddHand(ui, place, 190f);
            helper.hand.anchoredPosition = Vector2.zero;
            helper.idleTime = IdleTime;
            helper.Hide();
            return helper;
        }

        // The finger tip is at the position of the picture.
        public static RectTransform AddHand(PaperUi ui, RectTransform parent, float width)
        {
            Sprite sprite = ui.Art.hand;
            RectTransform place = ui.Picture(parent, sprite, Center, Vector2.zero, new Vector2(width, width * sprite.rect.height / sprite.rect.width)).rectTransform;
            place.pivot = new Vector2(0.42f, 0.88f);
            place.localRotation = Quaternion.Euler(0f, 0f, 12f);
            return place;
        }

        public void Hide()
        {
            gameObject.SetActive(false);
            idleTime = IdleTime;
            loop = 0f;
        }

        // near: the hostile the shot should go to, or null.
        public void Show(TutorialHint hint, FallingItem near)
        {
            idleTime = round.MagnetReach > 0f ? 0f : idleTime + Time.deltaTime;
            bool isNeeded = idleTime >= IdleTime && round.MagnetReach <= 0f;
            if (gameObject.activeSelf != isNeeded) loop = 0f;
            gameObject.SetActive(isNeeded);
            if (!isNeeded) return;

            loop = Mathf.Repeat(loop + Time.deltaTime / LoopTime, 1f);
            Vector2 from = round.MagnetPosition;
            Vector2 at = Vector2.Lerp(from, Goal(hint, near, from), Mathf.SmoothStep(0f, 1f, loop / MoveShare));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, view.WorldToScreenPoint(at), null, out Vector2 place);
            ((RectTransform)transform).anchoredPosition = place + Vector2.down * UnderMagnet;

            bool isDown = loop < MoveShare + FadeShare;
            touch.color = isDown ? TouchColor : Color.clear;
            hand.localScale = Vector3.one * (isDown ? 0.92f : 1.08f);
            group.alpha = Mathf.Clamp01(Mathf.Min(loop, 1f - loop) / FadeShare);
        }

        // To the nearest metal without enough of it, and next to the hostile with it.
        private Vector2 Goal(TutorialHint hint, FallingItem near, Vector2 from)
        {
            bool needsMetal = hint == TutorialHint.HoldAndDrag || hint == TutorialHint.PickUpMore || hint == TutorialHint.Refill;
            if (needsMetal || near == null) return NearestMetal(from);
            Vector2 away = (from - near.Position).normalized;
            return near.Position + away * ShotDistance;
        }

        private Vector2 NearestMetal(Vector2 from)
        {
            var nearest = new Vector2(0f, PlayArea.RoofHeight);
            float best = float.MaxValue;
            foreach (FallingItem item in round.Items)
            {
                float distance = Vector2.Distance(item.Position, from);
                if (!item.CanBeGrabbed || distance >= best) continue;
                best = distance;
                nearest = item.Position;
            }
            return nearest;
        }
    }
}

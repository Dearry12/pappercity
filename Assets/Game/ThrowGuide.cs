using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PaperCityPanic.Game
{
    // Help right at the magnet, where the player looks: a big word and a lifting hand when it is time to let go,
    // a word every time the magnet runs empty, and a hand that shows the first move when nobody touches the screen.
    public sealed class ThrowGuide : MonoBehaviour
    {
        private const float WordAbove = 3.9f;
        private const float EmptyDelay = 0.8f;
        private const float EmptyTime = 1.4f;
        private const float HandSize = 210f;
        private const float HandLift = 110f;
        private const float HandRoom = 330f;
        private const float HandLoop = 0.9f;
        private const float WordBeat = 9f;
        private const float ScreenEdge = 250f;
        private const float WordTop = 330f;
        private const float DimSpeed = 1.5f;
        private const float DimMost = 0.34f;
        private const int DimOrder = 4;

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
        private static readonly Vector2 HandPlace = new Vector2(70f, -120f);
        private static readonly Color Go = new Color(0.45f, 1f, 0.65f);
        private static readonly Color Empty = new Color(1f, 0.56f, 0.6f);
        private static readonly Color Dark = new Color(0.09f, 0.05f, 0.16f);

        private RoundController round;
        private Camera view;
        private RectTransform root;
        private Text word;
        private RectTransform hand;
        private TutorialHand firstMove;
        private SpriteRenderer dim;
        private ReleaseCoach coach;
        private bool hasHeldMetal;
        private float emptyTime;

        // The word at the magnet comes first, so the banner stays away.
        public bool IsTalking => coach.IsShowing || IsEmptyTime;
        public bool IsReleaseTime => coach.IsShowing;
        public bool HasLearned => coach.HasLearned;
        public bool IsSlow => coach.IsSlow;

        private bool IsEmptyTime => hasHeldMetal && emptyTime >= EmptyDelay && emptyTime < EmptyDelay + EmptyTime;

        // Nobody has touched the screen for a while.
        public bool ShowsFirstMove => firstMove != null && firstMove.gameObject.activeSelf;

        public static ThrowGuide Create(PaperUi ui, RoundController round, Camera view, Shapes shapes, bool isNew, bool isLesson)
        {
            var guide = round.gameObject.AddComponent<ThrowGuide>();
            guide.round = round;
            guide.view = view;
            guide.coach = new ReleaseCoach(isNew);
            guide.root = (RectTransform)round.Hud.transform;
            guide.word = ui.Label(guide.root, "", 118, Center, Vector2.zero, new Vector2(760f, 160f), Go);
            guide.word.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -4f);
            var outline = guide.word.gameObject.AddComponent<Outline>();
            outline.effectColor = PaperUi.Ink;
            outline.effectDistance = Vector2.one * 6f;
            guide.hand = TutorialHand.AddHand(ui, guide.root, HandSize);
            if (!isLesson) guide.firstMove = TutorialHand.Create(ui, round, view);
            guide.dim = shapes.Box(round.transform, "Dim", Vector2.zero, new Vector2(PlayArea.HalfWidth, PlayArea.HalfHeight) * 2.4f, Color.clear, DimOrder);
            guide.word.gameObject.SetActive(false);
            guide.hand.gameObject.SetActive(false);
            return guide;
        }

        // Called by the magnet. hasShot: letting go now would hit something.
        public void Tick(bool isHolding, bool hasShot, int metal)
        {
            coach.Tick(Time.unscaledDeltaTime, isHolding, hasShot);
            hasHeldMetal |= metal > 0;
            float before = emptyTime;
            emptyTime = metal > 0 ? 0f : emptyTime + Time.deltaTime;
            if (hasHeldMetal && before < EmptyDelay && emptyTime >= EmptyDelay) round.Play(SoundId.Warning);
        }

        public void Thrown()
        {
            coach.Thrown();
        }

        private void Update()
        {
            bool isPlaying = round.IsPlaying && !round.IsPaused && !round.Super.IsActive;
            if (!isPlaying) emptyTime = 0f;
            bool isGo = isPlaying && coach.IsShowing;
            bool isEmpty = isPlaying && IsEmptyTime;
            ShowWord(isGo, isEmpty);
            ShowHand(isGo);
            if (firstMove != null)
            {
                if (isPlaying) firstMove.Show(TutorialHint.HoldAndDrag, null);
                else firstMove.Hide();
            }
            // The city steps back, so the glowing metal is easy to find.
            bool isDim = isPlaying && hasHeldMetal && emptyTime >= EmptyDelay;
            Color color = Dark;
            color.a = Mathf.MoveTowards(dim.color.a, isDim ? DimMost : 0f, DimSpeed * Time.unscaledDeltaTime);
            dim.color = color;
        }

        private void ShowWord(bool isGo, bool isEmpty)
        {
            word.gameObject.SetActive(isGo || isEmpty);
            if (!isGo && !isEmpty) return;
            word.text = Words.Of(isGo ? "LET GO!" : "EMPTY!");
            word.color = isGo ? Go : Empty;
            Vector2 place = PlaceOf(round.MagnetPosition + Vector2.up * WordAbove);
            Rect area = root.rect;
            place.x = Mathf.Clamp(place.x, area.xMin + ScreenEdge, area.xMax - ScreenEdge);
            place.y = Mathf.Min(place.y, area.yMax - WordTop);
            word.rectTransform.anchoredPosition = place;
            word.transform.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.unscaledTime * WordBeat));
        }

        // The finger goes up again and again.
        private void ShowHand(bool isGo)
        {
            hand.gameObject.SetActive(isGo);
            if (!isGo) return;
            float lift = Mathf.SmoothStep(0f, 1f, Mathf.Repeat(Time.unscaledTime / HandLoop, 1f) * 1.6f);
            Vector2 magnet = PlaceOf(round.MagnetPosition);
            // At the right edge the hand comes from the left.
            float side = magnet.x > root.rect.xMax - HandRoom ? -1f : 1f;
            Vector2 path = HandPlace + new Vector2(0.5f, 0.85f) * (HandLift * lift);
            hand.anchoredPosition = magnet + new Vector2(path.x * side, path.y);
            float size = 0.9f + 0.25f * lift;
            hand.localScale = new Vector3(size * side, size, 1f);
        }

        private Vector2 PlaceOf(Vector2 position)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(root, view.WorldToScreenPoint(position), null, out Vector2 place);
            return place;
        }
    }
}

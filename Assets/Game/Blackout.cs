using UnityEngine;

namespace PaperCityPanic.Game
{
    // The lights-out twist: a dark sheet with a hole that follows the magnet. Hostiles stay faintly visible,
    // and the paw stays bright, so nothing comes as a complete surprise.
    public sealed class Blackout : MonoBehaviour
    {
        private const int Order = 25;
        private const float Follow = 12f;
        private const float FadeSpeed = 1.2f;

        private RoundController round;
        private SpriteRenderer sheet;

        public static void Create(RoundController round, GameArt art, Shapes shapes)
        {
            SpriteRenderer sheet = shapes.Picture(round.transform, "Blackout", art.fxDark, Vector2.zero, Order);
            sheet.transform.localScale = Vector3.one * PlayArea.Scale;
            sheet.color = new Color(1f, 1f, 1f, 0f);
            var blackout = sheet.gameObject.AddComponent<Blackout>();
            blackout.round = round;
            blackout.sheet = sheet;
        }

        private void LateUpdate()
        {
            transform.position = Vector2.Lerp(transform.position, round.MagnetPosition, 1f - Mathf.Exp(-Follow * Time.deltaTime));
            Color color = sheet.color;
            color.a = Mathf.MoveTowards(color.a, round.IsOver || round.Super.IsActive ? 0f : 1f, FadeSpeed * Time.deltaTime);
            sheet.color = color;
        }
    }
}

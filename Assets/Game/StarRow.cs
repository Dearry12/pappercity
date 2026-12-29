using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Three stars that land one after another on the result sheet, each with a slightly higher note.
    public sealed class StarRow : MonoBehaviour
    {
        private const float FirstDelay = 0.35f;
        private const float Gap = 0.32f;
        private const float LandTime = 0.22f;
        private const float StartScale = 2.2f;
        private const float PitchStep = 0.12f;
        private const float Spacing = 230f;
        private const float SideSize = 190f;
        private const float MiddleSize = 230f;

        private readonly Transform[] stars = new Transform[LevelStars.Max];
        private SoundPlayer sounds;
        private int count;
        private int landed;
        private float age;

        public static void Create(PaperUi ui, RectTransform sheet, float y, int count, SoundPlayer sounds)
        {
            var row = sheet.gameObject.AddComponent<StarRow>();
            row.sounds = sounds;
            row.count = count;
            var top = new Vector2(0.5f, 1f);
            for (int i = 0; i < row.stars.Length; i++)
            {
                bool isMiddle = i == 1;
                var place = new Vector2((i - 1) * Spacing, y + (isMiddle ? 26f : 0f));
                Vector2 size = Vector2.one * (isMiddle ? MiddleSize : SideSize);
                ui.Picture(sheet, ui.Art.starEmpty, top, place, size);
                if (i >= count) continue;
                row.stars[i] = ui.Picture(sheet, ui.Art.star, top, place, size).transform;
                row.stars[i].localScale = Vector3.zero;
            }
        }

        private void Update()
        {
            age += Time.unscaledDeltaTime;
            for (int i = 0; i < count; i++)
            {
                float progress = (age - FirstDelay - i * Gap) / LandTime;
                if (progress <= 0f) continue;
                stars[i].localScale = Vector3.one * Mathf.Lerp(StartScale, 1f, progress);
                if (progress < 1f || i < landed) continue;
                landed = i + 1;
                sounds.Play(SoundId.Star, 1f + i * PitchStep);
            }
            if (landed >= count) enabled = false;
        }
    }
}

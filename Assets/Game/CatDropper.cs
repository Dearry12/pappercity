using System.Collections;
using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The cat on top of the box only drops sharp things. Its paw shows first as a warning, then the item falls.
    public sealed class CatDropper : MonoBehaviour
    {
        private const float PawHiddenOffset = 1.6f;
        private const float WallGap = 0.1f;

        private const float PawAboveDrop = 0.35f;

        private RoundController round;
        private LevelDefinition level;
        private GameTuning tuning;
        private GameArt art;
        private Shapes shapes;
        private readonly List<ItemDefinition> items = new List<ItemDefinition>();
        private DropPlanner planner;
        private readonly IdleWatch magnetWatch = new IdleWatch();
        private bool isBossDropped;

        public int PendingHostiles { get; private set; }

        public void Setup(LevelDefinition levelDefinition, RoundController owner, GameTuning gameTuning, GameArt gameArt, Shapes gameShapes)
        {
            level = levelDefinition;
            round = owner;
            tuning = gameTuning;
            art = gameArt;
            shapes = gameShapes;

            var entries = new List<DropEntry>();
            foreach (LevelDrop drop in level.drops)
            {
                if (!drop.item.IsHostile) continue;
                items.Add(drop.item);
                entries.Add(drop.ToEntry());
            }
            var pace = new DropPace(level.startInterval, level.endInterval, 0);
            planner = new DropPlanner(entries, pace, tuning.PickSeed());
        }

        public void Tick(float deltaTime, RoundState state)
        {
            if (state.IsCatTired) return;
            Vector2 magnet = round.MagnetPosition;
            magnetWatch.Tick(deltaTime, magnet.x / PlayArea.Scale, magnet.y / PlayArea.Scale);
            if (level.boss != null && !isBossDropped && state.Elapsed >= level.bossTime)
            {
                isBossDropped = true;
                StartCoroutine(WarnThenDrop(level.boss, 0f));
            }

            if (planner.TryPlan(deltaTime, state.Elapsed, state.Progress, state.IsPanic, 0, out Drop drop))
            {
                ItemDefinition item = items[drop.Entry];
                float place = magnetWatch.IsIdle ? IdleWatch.FarSide(magnet.x / PlayArea.Scale, Random.value < 0.5f ? -1f : 1f) : drop.Position;
                StartCoroutine(WarnThenDrop(item, place * DropRange(item)));
            }
        }

        // For a lesson: one item at a chosen place.
        public void DropAt(ItemDefinition item, float x)
        {
            StartCoroutine(WarnThenDrop(item, x));
        }

        // Wide items such as the ruler must not appear inside a wall.
        private static float DropRange(ItemDefinition item)
        {
            return Mathf.Min(PlayArea.DropHalfWidth, PlayArea.HalfWidth - (item.isTwin ? TwinLink.HalfGap : 0f) - item.size.x * 0.5f - FallRules.SideRoom(item.pattern, item.patternAmount) * PlayArea.Scale - WallGap);
        }

        private IEnumerator WarnThenDrop(ItemDefinition item, float x)
        {
            PendingHostiles++;
            round.Play(SoundId.Warning);
            var shown = new Vector2(x, PlayArea.DropHeight + PawAboveDrop);
            Vector2 hidden = shown + Vector2.up * PawHiddenOffset;
            Transform paw = shapes.Picture(transform, "Paw", art.paw, hidden, 30).transform;

            for (float time = 0f; time < tuning.warningTime; time += Time.deltaTime)
            {
                paw.position = Vector2.Lerp(hidden, shown, time / tuning.warningTime);
                yield return null;
            }

            Destroy(paw.gameObject);
            PendingHostiles--;
            var place = new Vector2(x, PlayArea.DropHeight);
            if (item.isTwin) round.SpawnTwins(item, place);
            else round.Spawn(item, place, Vector2.zero);
            if (item.splitInto != null) round.ShowDemo(DemoId.Box);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // Makes the Hard or Very Hard version of a level: the same items, but closer together, and changed by the challenge cards.
    public static class HardLevels
    {
        private const float FirstDrop = 2f;
        private const int ExtraFrom = 2;

        public static LevelDefinition Create(LevelPlace place, Difficulty difficulty, ChallengeSet challenge)
        {
            LevelDefinition level = UnityEngine.Object.Instantiate(place.Level);
            float interval = DifficultyRules.IntervalScale(difficulty) * challenge.IntervalScale;
            level.startInterval *= interval;
            level.endInterval *= interval;
            if (place.Index >= ExtraFrom) level.drops = level.drops.Concat(place.World.hardDrops).ToArray();
            if (challenge.HasOnlyToughOnes) level.drops = WithoutEasyOnes(level.drops, place.World);
            return level;
        }

        // Leaves out the easiest hostile. A level that has no other one borrows the next one of its world.
        private static LevelDrop[] WithoutEasyOnes(LevelDrop[] drops, WorldDefinition world)
        {
            var left = new List<LevelDrop>(drops);
            left.RemoveAt(left.FindIndex(drop => drop.item.IsHostile));
            int first = left.FindIndex(drop => drop.item.IsHostile);
            if (first < 0)
            {
                left.Add(new LevelDrop { item = EndlessLevels.HostilesOf(world)[1], chance = 1f });
                first = left.Count - 1;
            }
            LevelDrop earliest = left[first];
            earliest.unlockTime = Math.Min(earliest.unlockTime, FirstDrop);
            left[first] = earliest;
            return left.ToArray();
        }
    }
}

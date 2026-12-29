using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Turns a level number that counts through all worlds into a world and a place inside it.
    public sealed class WorldList
    {
        private readonly WorldDefinition[] worlds;

        public WorldList(WorldDefinition[] worlds)
        {
            this.worlds = worlds;
            foreach (WorldDefinition world in worlds)
            {
                LevelCount += world.levels.Length;
                if (world.levels.Length > 0) PlayableCount++;
            }
        }

        public int Count => worlds.Length;
        public int LevelCount { get; }

        // Worlds that already have levels.
        public int PlayableCount { get; }

        public WorldDefinition this[int index] => worlds[index];

        public int FirstLevelOf(int world)
        {
            int first = 0;
            for (int i = 0; i < world; i++) first += worlds[i].levels.Length;
            return first;
        }

        // The last level of every world is its boss. Each one beaten makes the magnet stronger and opens a card slot.
        public int BossesBeaten(Campaign campaign)
        {
            int count = 0;
            for (int i = 0; i < worlds.Length; i++)
            {
                if (worlds[i].levels.Length > 0 && campaign.IsCleared(LastLevelOf(i))) count++;
            }
            return count;
        }

        // What every piece of metal hits harder with: bosses beaten, and power bought with scraps.
        public int ExtraPower(Campaign campaign)
        {
            return BossesBeaten(campaign) + campaign.PowerBought;
        }

        // The boss of a world opens Hard for all of its levels, and a win on Hard opens Very Hard for that level.
        public bool IsOpen(Campaign campaign, int level, Difficulty difficulty)
        {
            switch (difficulty)
            {
                case Difficulty.Hard: return campaign.IsCleared(LastLevelOf(Find(level).WorldIndex));
                case Difficulty.VeryHard: return campaign.IsCleared(level, Difficulty.Hard);
                default: return campaign.IsOpen(level);
            }
        }

        // True as soon as one level can be played on Hard.
        public bool HasHard(Campaign campaign)
        {
            return BossesBeaten(campaign) > 0;
        }

        public int OpenWorlds(Campaign campaign)
        {
            int count = 0;
            for (int i = 0; i < worlds.Length; i++)
            {
                if (worlds[i].levels.Length > 0 && campaign.IsOpen(FirstLevelOf(i))) count++;
            }
            return count;
        }

        // True when paper people float down in a level the player can open.
        public bool HasPeople(Campaign campaign)
        {
            for (int level = 0; level < LevelCount && campaign.IsOpen(level); level++)
            {
                if (Find(level).Level.people > 0) return true;
            }
            return false;
        }

        // The materials and gems of every level won so far, for saves from before there were any.
        public List<Prize> PrizesSoFar(Campaign campaign)
        {
            var prizes = new List<Prize>();
            for (int level = 0; level < LevelCount; level++)
            {
                if (!campaign.IsCleared(level)) continue;
                LevelPlace place = Find(level);
                prizes.Add(Prize.ForLevel(Difficulty.Normal, place.WorldIndex, campaign.StarsAt(level), 0, place.IsBoss, true));
            }
            return prizes;
        }

        // The hostiles of every level won so far, for saves from before there was an album.
        public List<ToolId> ToolsSoFar(Campaign campaign)
        {
            var tools = new List<ToolId>();
            for (int level = 0; level < LevelCount; level++)
            {
                if (!campaign.IsCleared(level)) continue;
                LevelDefinition place = Find(level).Level;
                foreach (LevelDrop drop in place.drops)
                {
                    if (!drop.item.HasTrick) tools.Add(drop.item.tool);
                }
                if (place.boss != null) tools.Add(place.boss.tool);
            }
            return tools;
        }

        // Every hostile with a place in the album.
        public Dictionary<ToolId, ItemDefinition> Tools()
        {
            var tools = new Dictionary<ToolId, ItemDefinition>();
            foreach (WorldDefinition world in worlds)
            {
                foreach (LevelDefinition level in world.levels)
                {
                    foreach (LevelDrop drop in level.drops) tools[drop.item.tool] = drop.item;
                    if (level.boss != null) tools[level.boss.tool] = level.boss;
                }
            }
            return tools;
        }

        private int LastLevelOf(int world)
        {
            return FirstLevelOf(world) + worlds[world].levels.Length - 1;
        }

        // Past the last level, this stays on the last level.
        public LevelPlace Find(int level)
        {
            int left = Mathf.Clamp(level, 0, LevelCount - 1);
            int world = 0;
            while (left >= worlds[world].levels.Length)
            {
                left -= worlds[world].levels.Length;
                world++;
            }
            return new LevelPlace(worlds[world], world, left);
        }
    }

    public readonly struct LevelPlace
    {
        public readonly WorldDefinition World;
        public readonly int WorldIndex;
        public readonly int Index;

        public LevelPlace(WorldDefinition world, int worldIndex, int index)
        {
            World = world;
            WorldIndex = worldIndex;
            Index = index;
        }

        public LevelDefinition Level => World.levels[Index];
        public bool IsBoss => Index == World.levels.Length - 1;
        public string Name => (WorldIndex + 1) + "-" + (Index + 1);
    }
}

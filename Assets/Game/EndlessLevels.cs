using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Makes the level for one wave from the items of a world. The boss level of the world provides the metal and the boss.
    public static class EndlessLevels
    {
        private const float EasyChance = 3f;
        private const float OtherChance = 1.5f;

        // The first wave with paper people, and the first one with magic ammo.
        private const int PeopleFrom = 1;
        private const int MagicFrom = 2;

        public static LevelDefinition Create(WorldDefinition world, int wave)
        {
            LevelDefinition last = world.levels[world.levels.Length - 1];
            var level = ScriptableObject.CreateInstance<LevelDefinition>();
            level.name = "Wave " + (wave + 1);
            level.title = EndlessText.Title(wave);
            level.duration = EndlessRules.Duration(wave);
            level.startInterval = EndlessRules.StartInterval(wave);
            level.endInterval = level.startInterval * EndlessRules.EndIntervalShare;
            level.hasPanic = EndlessRules.HasPanic(wave);
            level.boss = EndlessRules.IsBoss(wave) ? last.boss : null;
            level.bossTime = EndlessRules.BossTime;
            level.hasSurprise = EndlessRules.HasSurprise(wave);
            level.people = wave >= PeopleFrom && !EndlessRules.IsBoss(wave) ? 1 : 0;
            level.magicCount = wave >= MagicFrom ? 1 : 0;
            level.magic = last.magic;
            level.gifts = EndlessRules.HasGift(wave) ? 1 : 0;

            var drops = new List<LevelDrop>();
            foreach (LevelDrop drop in last.drops)
            {
                if (!drop.item.IsHostile) drops.Add(drop);
            }
            List<ItemDefinition> hostiles = HostilesOf(world);
            int kinds = EndlessRules.KindsOf(wave, hostiles.Count);
            for (int i = EndlessRules.FirstKindOf(wave, kinds); i < kinds; i++)
            {
                drops.Add(new LevelDrop { item = hostiles[i], chance = i == 0 ? EasyChance : OtherChance });
            }
            level.drops = drops.ToArray();
            return level;
        }

        // The hostiles of a world, in the order in which its levels introduce them.
        public static List<ItemDefinition> HostilesOf(WorldDefinition world)
        {
            var found = new List<ItemDefinition>();
            foreach (LevelDefinition level in world.levels)
            {
                foreach (LevelDrop drop in level.drops)
                {
                    if (drop.item.IsHostile && !found.Contains(drop.item)) found.Add(drop.item);
                }
            }
            return found;
        }
    }
}

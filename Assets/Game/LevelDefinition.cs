using System;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    [Serializable]
    public struct LevelDrop
    {
        public ItemDefinition item;
        [Min(0f)] public float unlockTime;
        [Min(0f)] public float chance;

        public DropEntry ToEntry()
        {
            return new DropEntry(item.role, unlockTime, chance, item.isLight);
        }
    }

    // One level: how long it lasts, how dense it is, and which items fall.
    [CreateAssetMenu(menuName = "Paper City Panic/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        public string title;
        public float duration = 50f;
        public float startInterval = 1.5f;
        public float endInterval = 1.1f;
        public LevelDrop[] drops;

        [Header("Surprises")]
        public bool hasPanic;
        public ItemDefinition boss;
        public float bossTime;

        // Once in this level, the surprise of its world happens to the city.
        public bool hasSurprise;

        [Header("Visitors")]
        // How many paper people float down, and which magic ammo can appear.
        [Min(0)] public int people;
        [Min(0)] public int magicCount;
        // Mystery gifts that the player can hold in the circle to open.
        [Min(0)] public int gifts;
        public ItemDefinition[] magic = new ItemDefinition[0];
    }
}

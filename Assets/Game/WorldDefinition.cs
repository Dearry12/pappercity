using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // One world: a box with its own city, music and levels. The last level is the boss.
    // A world without levels shows up on the map as coming soon.
    [CreateAssetMenu(menuName = "Paper City Panic/World Definition")]
    public sealed class WorldDefinition : ScriptableObject
    {
        public string title;
        public Sprite mapPicture;
        public Sprite mapBox;
        public LevelDefinition[] levels;
        public AudioClip music;

        // The paper people who live here. They float down in turn.
        public Sprite[] people;

        // The items for the lessons before the first level. Only the first world needs it.
        public LevelDefinition tutorial;

        // What can happen to this city in the middle of a level, and the metal it brings, if any.
        [Header("Surprises")]
        public Surprise surprise;
        public ItemDefinition surpriseItem;

        // Comes down as well on Hard and Very Hard, from the third level on.
        public LevelDrop[] hardDrops = new LevelDrop[0];

        // The sleeping boss on the trophy shelf, and what it teaches. Leave empty until the world has a boss.
        [Header("Trophy")]
        public Sprite trophy;
        public string trophyTitle;
        public string trophyMessage;

        [Header("Box")]
        public Sprite room;
        public Sprite boxInside;
        public Sprite boxFrame;

        // Six buildings from left to right, and the roof of each.
        [Header("City")]
        public Sprite ground;
        public Sprite[] buildings;
        public Sprite[] roofs;
    }
}

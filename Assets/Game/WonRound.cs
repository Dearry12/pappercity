using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Everything the result screen shows after a win.
    public readonly struct WonRound
    {
        public readonly LevelStars Stars;
        public readonly Prize Prize;
        public readonly int People;
        public readonly Sprite Person;

        // True for the first win against a boss, which makes the magnet stronger.
        public readonly bool IsBossPrize;

        public WonRound(LevelStars stars, Prize prize, int people, Sprite person, bool isBossPrize)
        {
            Stars = stars;
            Prize = prize;
            People = people;
            Person = person;
            IsBossPrize = isBossPrize;
        }
    }
}

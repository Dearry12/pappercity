using System;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // One picture of the magnet for every mood.
    [Serializable]
    public struct MagnetLook
    {
        public Sprite normal;
        public Sprite pull;
        public Sprite empty;
        public Sprite hurt;
        public Sprite stunned;
        public Sprite happy;
        public Sprite shout;
        public Sprite scared;
        public Sprite blink;
        public Sprite strain;
    }
}

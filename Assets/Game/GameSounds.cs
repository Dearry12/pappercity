using System;
using UnityEngine;

namespace PaperCityPanic.Game
{
    public enum SoundId
    {
        Stick,
        Throw,
        Hit,
        BallHit,
        Sleep,
        Tear,
        Hurt,
        Stun,
        PulseReady,
        Pulse,
        Warning,
        Panic,
        Tap,
        Open,
        Sticker,
        Win,
        Lose,
        Star,
        Dive,
        Rip,
        Spark
    }

    [Serializable]
    public struct Sound
    {
        public SoundId id;

        // One clip is picked at random, never the same one twice in a row.
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volume;
        // The pitch varies a little, so frequent sounds do not get boring.
        [Range(0f, 0.3f)] public float pitchSpread;
    }

    [CreateAssetMenu(menuName = "Paper City Panic/Game Sounds")]
    public sealed class GameSounds : ScriptableObject
    {
        public Sound[] sounds;
        public AudioClip menuMusic;
        [Range(0f, 1f)] public float musicVolume = 0.5f;
        public float panicPitch = 1.15f;
    }
}

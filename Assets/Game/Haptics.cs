#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Short taps of the phone, felt together with the most important sounds. Only an iPhone can do this.
    public static class Haptics
    {
        private const int None = -1;
        private const int Light = 0;
        private const int Medium = 1;
        private const int Strong = 2;

        // Light taps right after each other would feel like one long buzz.
        private const float LightGap = 0.06f;

        private static float nextLightAt;

        // Unity can keep static values between plays.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            nextLightAt = 0f;
        }

        public static void PlayFor(SoundId sound)
        {
            int strength = StrengthOf(sound);
            if (strength == None || !GameSettings.IsVibrationOn) return;
            if (strength == Light)
            {
                if (Time.unscaledTime < nextLightAt) return;
                nextLightAt = Time.unscaledTime + LightGap;
            }
            Tap(strength);
        }

        private static int StrengthOf(SoundId sound)
        {
            switch (sound)
            {
                case SoundId.Stick: return Light;
                case SoundId.Tear:
                case SoundId.Warning:
                case SoundId.PulseReady: return Medium;
                case SoundId.BallHit:
                case SoundId.Hurt:
                case SoundId.Stun:
                case SoundId.Pulse: return Strong;
                default: return None;
            }
        }

#if UNITY_IOS && !UNITY_EDITOR
        private static void Tap(int strength)
        {
            PaperCityPanic_Tap(strength);
        }

        [DllImport("__Internal")]
        private static extern void PaperCityPanic_Tap(int strength);
#else
        private static void Tap(int strength)
        {
        }
#endif
    }
}

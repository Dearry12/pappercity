using UnityEngine;

namespace PaperCityPanic.Game
{
    // The player's choices, kept on the device.
    public static class GameSettings
    {
        private const string SoundKey = "sound";
        private const string MusicKey = "music";
        private const string BigMovesKey = "pageturn";
        private const string VibrationKey = "vibration";
        private const string LanguageKey = "language";

        public static bool IsSoundOn
        {
            get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
            set => Save(SoundKey, value);
        }

        public static bool IsMusicOn
        {
            get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
            set => Save(MusicKey, value);
        }

        public static bool IsVibrationOn
        {
            get => PlayerPrefs.GetInt(VibrationKey, 1) == 1;
            set => Save(VibrationKey, value);
        }

        // Turning pages, shaking, spinning rays. Off for players who do not like big moves on the screen.
        public static bool HasBigMoves
        {
            get => PlayerPrefs.GetInt(BigMovesKey, 1) == 1;
            set => Save(BigMovesKey, value);
        }

        // The first time, the game speaks the language of the phone when it can.
        public static Language Language
        {
            get
            {
                Language usual = Application.systemLanguage == SystemLanguage.Indonesian ? Language.Indonesian : Language.English;
                return (Language)PlayerPrefs.GetInt(LanguageKey, (int)usual);
            }
            set
            {
                PlayerPrefs.SetInt(LanguageKey, (int)value);
                PlayerPrefs.Save();
            }
        }

        private static void Save(string key, bool isOn)
        {
            PlayerPrefs.SetInt(key, isOn ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}

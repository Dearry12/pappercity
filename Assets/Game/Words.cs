using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The numbers are stored on the device. New languages go at the end.
    public enum Language { English, Indonesian }

    // The language of the game. Everything written on paper goes through here, so the rest of the code only knows English.
    // The translations are in Assets/Text, one line for each text.
    public static class Words
    {
        private static WordList list;

        public static bool IsTranslated => list != null;

        // English needs no list.
        public static void Setup(GameArt art)
        {
            list = GameSettings.Language == Language.Indonesian ? WordList.Parse(art.indonesian.text) : null;
        }

        public static string Of(string english)
        {
            return list != null ? list.Of(english) : english;
        }

        // For a sentence with a name in it: "{0}'s house". The parts are translated too.
        public static string Fill(string english, params string[] parts)
        {
            for (int i = 0; i < parts.Length; i++) parts[i] = Of(parts[i]);
            return string.Format(Of(english), parts);
        }

        // What a language calls itself.
        public static string NameOf(Language language)
        {
            return language == Language.Indonesian ? "Bahasa Indonesia" : "English";
        }
    }
}

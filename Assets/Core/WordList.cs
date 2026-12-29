using System;
using System.Collections.Generic;
using System.Text;

namespace PaperCityPanic.Core
{
    // Translates what the player reads. The game is written in English, and the list holds one line for every English text:
    //   Win # levels = Menangkan # level
    // # stands for any number, so one line is enough for every amount. #2 #1 in the translation changes their order.
    // A text that is put together from parts, such as a title above a name, is translated part by part.
    public sealed class WordList
    {
        private const char NumberMark = '#';
        private const string Equal = " = ";
        private const string Comment = "//";
        private const int CacheSize = 600;

        private static readonly string[] Seams = { "\n", ":  ", "  ", ": " };

        private readonly Dictionary<string, string> words = new Dictionary<string, string>();
        private readonly Dictionary<string, string> cache = new Dictionary<string, string>();
        private readonly HashSet<string> misses = new HashSet<string>();

        public int Count => words.Count;

        // Texts that were asked for and are not in the list. This helps to find what still needs a translation.
        public IEnumerable<string> Misses => misses;

        public static WordList Parse(string text)
        {
            var list = new WordList();
            foreach (string line in text.Split('\n'))
            {
                int middle = line.IndexOf(Equal, StringComparison.Ordinal);
                if (middle < 0 || line.StartsWith(Comment, StringComparison.Ordinal)) continue;
                string english = Unescape(line.Substring(0, middle).Trim());
                string translation = Unescape(line.Substring(middle + Equal.Length).Trim());
                list.words[english] = translation;
            }
            return list;
        }

        // A text without a translation comes back as it is, so nothing ever goes missing on the screen.
        public string Of(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            if (cache.TryGetValue(text, out string known)) return known;
            if (cache.Count >= CacheSize) cache.Clear();
            string translation = Translate(text);
            cache.Add(text, translation);
            return translation;
        }

        private string Translate(string text)
        {
            if (words.TryGetValue(text, out string whole)) return whole;
            var numbers = new List<string>();
            string marked = TakeNumbers(text, numbers);
            if (words.TryGetValue(marked, out string pattern)) return PutNumbers(pattern, numbers);
            foreach (string seam in Seams)
            {
                if (text.IndexOf(seam, StringComparison.Ordinal) < 0) continue;
                string[] parts = text.Split(new[] { seam }, StringSplitOptions.None);
                for (int i = 0; i < parts.Length; i++) parts[i] = parts[i].Length > 0 ? Translate(parts[i]) : "";
                return string.Join(seam, parts);
            }
            if (HasWord(text)) misses.Add(text);
            return HasLetter(text) ? text : PutNumbers(marked, numbers);
        }

        // Replaces every number by the mark. A number can hold a point or a comma, such as 36,569 or 0.8.
        private static string TakeNumbers(string text, List<string> numbers)
        {
            var pattern = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i]))
                {
                    pattern.Append(text[i]);
                    continue;
                }
                int start = i;
                while (i + 1 < text.Length && (char.IsDigit(text[i + 1]) || IsSeparator(text[i + 1]) && i + 2 < text.Length && char.IsDigit(text[i + 2]))) i++;
                numbers.Add(text.Substring(start, i - start + 1));
                pattern.Append(NumberMark);
            }
            return pattern.ToString();
        }

        private static string PutNumbers(string pattern, List<string> numbers)
        {
            var text = new StringBuilder();
            int next = 0;
            for (int i = 0; i < pattern.Length; i++)
            {
                if (pattern[i] != NumberMark)
                {
                    text.Append(pattern[i]);
                    continue;
                }
                int index = next;
                if (i + 1 < pattern.Length && char.IsDigit(pattern[i + 1])) index = pattern[++i] - '1';
                next++;
                if (index >= 0 && index < numbers.Count) text.Append(SwapSeparators(numbers[index]));
            }
            return text.ToString();
        }

        // Indonesian writes 36.569 and 0,8 where English writes 36,569 and 0.8.
        private static string SwapSeparators(string number)
        {
            var text = new StringBuilder(number.Length);
            foreach (char letter in number) text.Append(letter == ',' ? '.' : letter == '.' ? ',' : letter);
            return text.ToString();
        }

        private static bool IsSeparator(char letter)
        {
            return letter == '.' || letter == ',';
        }

        private static bool HasLetter(string text)
        {
            foreach (char letter in text)
            {
                if (char.IsLetter(letter)) return true;
            }
            return false;
        }

        private static bool HasWord(string text)
        {
            for (int i = 1; i < text.Length; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i - 1])) return true;
            }
            return false;
        }

        private static string Unescape(string text)
        {
            return text.Replace("\\n", "\n");
        }
    }
}

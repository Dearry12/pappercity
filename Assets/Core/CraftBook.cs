using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // What the player made at the Craft Table, and what is in use right now. Items are known by a short name.
    public sealed class CraftBook
    {
        private const char ItemSeparator = ',';
        private const char InUseMark = '*';

        private readonly List<string> owned = new List<string>();
        private readonly HashSet<string> inUse = new HashSet<string>();

        public bool Owns(string item)
        {
            return owned.Contains(item);
        }

        public bool IsInUse(string item)
        {
            return inUse.Contains(item);
        }

        // Returns false for a name that cannot be saved, or an item the player already has.
        public bool Add(string item)
        {
            if (!IsName(item) || Owns(item)) return false;
            owned.Add(item);
            return true;
        }

        public void SetInUse(string item, bool isUsed)
        {
            if (isUsed && Owns(item)) inUse.Add(item);
            else inUse.Remove(item);
        }

        public string ToText()
        {
            var parts = new List<string>();
            foreach (string item in owned) parts.Add(IsInUse(item) ? item + InUseMark : item);
            return string.Join(ItemSeparator.ToString(), parts);
        }

        // Names that cannot be read are skipped, so one bad entry does not cost the rest.
        public void Load(string text)
        {
            foreach (string part in (text ?? "").Split(ItemSeparator))
            {
                string item = part.TrimEnd(InUseMark);
                if (Add(item)) SetInUse(item, part.Length > item.Length);
            }
        }

        private static bool IsName(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (char letter in text)
            {
                if (!char.IsLetterOrDigit(letter)) return false;
            }
            return true;
        }
    }
}

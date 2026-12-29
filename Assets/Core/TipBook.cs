namespace PaperCityPanic.Core
{
    // Short tips for things that come up later. Each one is shown once, the first time it happens.
    public enum Tip { Stung, Empty, PulseReady, Boss, Panic, Swing, Super, People, Battery, Spring, Bell }

    public sealed class TipBook
    {
        // One bit for every tip, for the save.
        public int Seen { get; private set; }

        public void Load(int seen)
        {
            Seen = seen;
        }

        // Returns true only the first time.
        public bool TryShow(Tip tip)
        {
            int bit = 1 << (int)tip;
            if ((Seen & bit) != 0) return false;
            Seen |= bit;
            return true;
        }
    }
}

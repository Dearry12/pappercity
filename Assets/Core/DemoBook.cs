namespace PaperCityPanic.Core
{
    // Every new feature has a small demo with a moving picture. It opens the first time the feature shows up.
    // The numbers are bits in the save file, so new ones go at the end.
    public enum DemoId { Album, Fan, Steam, Buttons, Tilt, Box, Twins, Gift, Boss, WeakSpot, Claw, Shears, Sunflowers, PlantTag }

    public sealed class DemoBook
    {
        // One bit for every demo, for the save.
        public int Seen { get; private set; }

        public void Load(int seen)
        {
            Seen = seen;
        }

        public bool HasSeen(DemoId demo)
        {
            return (Seen & 1 << (int)demo) != 0;
        }

        // Returns true only the first time.
        public bool TryShow(DemoId demo)
        {
            if (HasSeen(demo)) return false;
            Seen |= 1 << (int)demo;
            return true;
        }
    }
}

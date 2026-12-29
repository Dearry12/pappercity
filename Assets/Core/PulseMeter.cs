using System;

namespace PaperCityPanic.Core
{
    // The Magnet Pulse skill. Fills by one for every hostile that falls asleep.
    public sealed class PulseMeter
    {
        private readonly int needed;
        private int charge;

        public PulseMeter(int needed, int charge = 0)
        {
            this.needed = Math.Max(1, needed);
            this.charge = Math.Min(this.needed, charge);
        }

        public int Charge => charge;
        public float Fill => (float)charge / needed;
        public bool IsReady => charge >= needed;

        public void Add()
        {
            charge = Math.Min(needed, charge + 1);
        }

        public void FillUp()
        {
            charge = needed;
        }

        public bool TryUse()
        {
            if (!IsReady) return false;
            charge = 0;
            return true;
        }
    }
}

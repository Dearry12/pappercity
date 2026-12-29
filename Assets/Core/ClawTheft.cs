namespace PaperCityPanic.Core
{
    // A garden claw steals one piece of metal, only once. The piece stops the next hit, and comes back when the claw sleeps.
    public sealed class ClawTheft
    {
        public bool HasStolen { get; private set; }

        // True while the stolen piece still stops a hit.
        public bool IsShielded { get; private set; }

        // Returns false when it has had its turn already.
        public bool TrySteal()
        {
            if (HasStolen) return false;
            HasStolen = true;
            IsShielded = true;
            return true;
        }

        // Returns true when this hit does nothing.
        public bool TryBlock()
        {
            bool isBlocked = IsShielded;
            IsShielded = false;
            return isBlocked;
        }
    }
}

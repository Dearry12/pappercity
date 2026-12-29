namespace PaperCityPanic.Core
{
    // Paper bands around a tough hostile show how much it can still take.
    public static class BandRules
    {
        // The hit points are shared by every band and the hostile itself, so a bare hostile is on its last share.
        public static int Left(int bands, int hitPoints, int fullHitPoints)
        {
            if (hitPoints <= 0) return 0;
            int shares = bands + 1;
            return (hitPoints * shares + fullHitPoints - 1) / fullHitPoints - 1;
        }
    }
}

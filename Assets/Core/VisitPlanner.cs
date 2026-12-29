using System;

namespace PaperCityPanic.Core
{
    // Spreads a few visits over a round, such as paper people and magic ammo. Every visit has its own part of the round
    // and comes at a random moment in it, so they never come all at once, too early or too late to be useful.
    public sealed class VisitPlanner
    {
        private const float From = 0.12f;
        private const float To = 0.8f;
        private const float Spread = 0.7f;

        private readonly float[] times;
        private int next;

        public VisitPlanner(float duration, int count, int seed)
        {
            var random = new Random(seed);
            times = new float[Math.Max(0, count)];
            for (int i = 0; i < times.Length; i++)
            {
                float place = (i + (float)random.NextDouble() * Spread) / times.Length;
                times[i] = duration * (From + (To - From) * place);
            }
        }

        public int Left => times.Length - next;

        // Returns true once for every visit whose time has come.
        public bool TryTake(float elapsed)
        {
            if (next >= times.Length || elapsed < times[next]) return false;
            next++;
            return true;
        }
    }
}

using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // One throw at one hostile. More than one piece of metal means they merge into a ball.
    public readonly struct Throw
    {
        public readonly int Target;
        public readonly int AmmoCount;
        public readonly bool IsEnough;

        // IsEnough: this hostile will fall asleep, not just get hurt.
        public Throw(int target, int ammoCount, bool isEnough)
        {
            Target = target;
            AmmoCount = ammoCount;
            IsEnough = isEnough;
        }

        public bool IsBall => AmmoCount > 1;
    }

    // Shares the metal between the targets, outermost first, with just enough for the hit points of each.
    public static class VolleyPlanner
    {
        // powers: the power of each piece in throwing order. hitPoints: what each hostile has left, most urgent first.
        // firstBonus: extra power for the first throw.
        public static List<Throw> Plan(IReadOnlyList<int> powers, IReadOnlyList<int> hitPoints, int firstBonus)
        {
            var throws = new List<Throw>();
            int used = 0;
            for (int target = 0; target < hitPoints.Count && used < powers.Count; target++)
            {
                int left = hitPoints[target] - (throws.Count == 0 ? firstBonus : 0);
                int first = used;
                do
                {
                    left -= powers[used];
                    used++;
                }
                while (left > 0 && used < powers.Count);
                throws.Add(new Throw(target, used - first, left <= 0));
            }
            return throws;
        }
    }
}

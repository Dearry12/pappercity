using System;

namespace PaperCityPanic.Core
{
    // A special rule for one wave, so Endless Panic does not get boring.
    // Swarm: many weak hostiles. HeavyMetal: only tough ones, but fewer. SlowGlue: everything falls slower and is tougher.
    // Blackout: only the area around the magnet is lit. FullPanic: light hostiles rain down the whole time.
    public enum Twist { None, Swarm, HeavyMetal, SlowGlue, Blackout, FullPanic }

    // The numbers behind Endless Panic. Waves count from 0.
    // Hostiles get tougher faster and faster, while the magnet grows by one skill per wave, so every run ends some day.
    public static class EndlessRules
    {
        public const int WavesPerWorld = 5;
        public const float BossTime = 2f;
        public const float EndIntervalShare = 0.85f;
        public const int GiftRepair = 25;
        public const float GoldenTime = 20f;

        // From this wave on, hostiles get tougher faster, because swing throws make a good player much stronger.
        private const int LateFrom = 14;

        private const float MaxFallScale = 1.35f;
        private const float MinInterval = 0.95f;
        private const float BossIntervalScale = 1.35f;
        private const int GentleWaves = 3;
        private const int BossRepair = 20;

        public static int WorldOf(int wave, int worldCount)
        {
            return wave / WavesPerWorld % worldCount;
        }

        public static bool IsBoss(int wave)
        {
            return wave % WavesPerWorld == WavesPerWorld - 1;
        }

        public static float Duration(int wave)
        {
            return IsBoss(wave) ? 32f : 24f;
        }

        public static float StartInterval(int wave)
        {
            float interval = Math.Max(MinInterval, 2.5f - 0.09f * wave);
            return (IsBoss(wave) ? interval * BossIntervalScale : interval) * IntervalScale(TwistOf(wave));
        }

        // How many kinds of hostiles of a world come down, from the easiest to the hardest.
        public static int KindsOf(int wave, int available)
        {
            int kinds = 1 + (IsBoss(wave) ? 2 : wave % WavesPerWorld + (wave >= WavesPerWorld ? 1 : 0));
            return Math.Min(available, kinds);
        }

        // The first kind that comes down. Heavy metal leaves the easiest one out.
        public static int FirstKindOf(int wave, int kinds)
        {
            return TwistOf(wave) == Twist.HeavyMetal && kinds > 1 ? 1 : 0;
        }

        // A short panic in the middle of some ordinary waves.
        public static bool HasPanic(int wave)
        {
            return wave == 3 || wave >= WavesPerWorld && wave % WavesPerWorld == 2;
        }

        // Every other ordinary wave has a surprise in the city, from the fourth one on. A wave with a panic has enough going on.
        public static bool HasSurprise(int wave)
        {
            return wave >= 3 && wave % 2 == 1 && !IsBoss(wave) && !HasPanic(wave) && TwistOf(wave) != Twist.FullPanic;
        }

        // The first wave of every new world brings a mystery gift.
        public static bool HasGift(int wave)
        {
            return wave >= WavesPerWorld && wave % WavesPerWorld == 0;
        }

        // Boss waves have no twist, and neither has the first world, where the player learns the mode.
        public static Twist TwistOf(int wave)
        {
            if (wave < WavesPerWorld) return Twist.None;
            int place = wave % WavesPerWorld;
            if (place != 1 && place != 3) return Twist.None;
            int turn = (wave / WavesPerWorld - 1) * 2 + (place == 3 ? 1 : 0);
            return (Twist)(1 + turn % 5);
        }

        // firstHitPoints: what the hostile takes in the first wave, with a magnet that has no upgrades.
        public static int HitPoints(float firstHitPoints, int wave)
        {
            int late = Math.Max(0, wave - LateFrom);
            float scale = 1f + 0.22f * wave + 0.034f * wave * wave + 0.08f * late * late;
            switch (TwistOf(wave))
            {
                case Twist.Swarm: scale *= 0.45f; break;
                case Twist.SlowGlue: scale *= 1.35f; break;
            }
            return Math.Max(1, (int)Math.Round(firstHitPoints * scale));
        }

        public static float FallScale(int wave)
        {
            float scale = Math.Min(MaxFallScale, 1f + 0.015f * wave);
            return TwistOf(wave) == Twist.SlowGlue ? scale * 0.65f : scale;
        }

        // The first waves cut less deep, so small children get some way too.
        public static float CityDamageScale(int wave)
        {
            return wave < GentleWaves ? 0.6f : 1f;
        }

        public static float RepairAfter(int wave)
        {
            return IsBoss(wave) ? BossRepair : 0f;
        }

        // The score for the next gift. The steps get longer, just like the waves get harder.
        public static int GiftScore(int giftsTaken)
        {
            return (int)Math.Round(1500 * Math.Pow(giftsTaken + 1, 1.6) / 100) * 100;
        }

        public static int Scraps(int wavesDone, int score)
        {
            return wavesDone * 6 + score / 500;
        }

        private static float IntervalScale(Twist twist)
        {
            switch (twist)
            {
                case Twist.Swarm: return 0.5f;
                case Twist.HeavyMetal: return 1.45f;
                case Twist.FullPanic: return 1.7f;
                default: return 1f;
            }
        }
    }
}

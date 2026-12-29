using System;

namespace PaperCityPanic.Core
{
    // Every boss has its own way to fight. Saved as a number in the item assets, so new ones go at the end.
    public enum BossKind { None, Scissors, Wheel, Cushion, Saw, Rake }

    // What a boss does right now. From Open on, its weak spot shows.
    public enum BossMove { Fall, Sway, Roll, Hop, Saw, Sweep, Shield, Aim, Dive, Climb, Rise, Open, Stuck, Dizzy, Bare }

    // A boss fight in three parts, one for every third of its hit points. Every part repeats its own few moves.
    // A boss never leaves the city: after a landing it jumps up again, with the hit points it had.
    public sealed class BossPlan
    {
        public const int Parts = 3;
        public const int WeakStrength = 2;

        private const float NextPartRise = 1.1f;
        private const float CityRise = 3.4f;
        private const float PushRise = 0.45f;

        private const float SwaySpeed = 1.4f;
        private const float SwayTurn = 1.6f;
        private const float ShieldSpeed = 0.8f;
        private const float RollSpeed = 1.8f;
        private const float HopSpeed = 2.3f;
        private const float HopHeight = 2.2f;
        private const float HopTurn = 5f;
        private const float SawSpeed = 2.8f;
        private const float SweepSpeed = 2f;
        private const float AimSpeed = 1.8f;
        private const float DiveSpeed = 3.2f;
        private const float ClimbSpeed = 1.95f;
        private const float RiseSpeed = 3.6f;

        // While it lines up, or shows its weak spot, it hardly comes down.
        private const float RestFall = 0.3f;

        private readonly struct Act
        {
            public readonly BossMove Move;
            public readonly float Time;

            public Act(BossMove move, float time)
            {
                Move = move;
                Time = time;
            }
        }

        // The moves of every part, for every kind from Scissors on.
        private static readonly Act[][][] Fights =
        {
            new[]
            {
                new[] { new Act(BossMove.Fall, 4f) },
                new[] { new Act(BossMove.Fall, 2.2f), new Act(BossMove.Open, 2f) },
                new[] { new Act(BossMove.Aim, 1.6f), new Act(BossMove.Dive, 0.55f), new Act(BossMove.Stuck, 2.6f), new Act(BossMove.Climb, 0.9f) }
            },
            new[]
            {
                new[] { new Act(BossMove.Roll, 4f) },
                new[] { new Act(BossMove.Hop, 4f) },
                new[] { new Act(BossMove.Roll, 2.4f), new Act(BossMove.Dizzy, 2.6f) }
            },
            new[]
            {
                new[] { new Act(BossMove.Sway, 4f) },
                new[] { new Act(BossMove.Shield, 3.4f), new Act(BossMove.Bare, 2.4f) },
                new[] { new Act(BossMove.Sway, 2f), new Act(BossMove.Bare, 3f) }
            },
            new[]
            {
                new[] { new Act(BossMove.Sway, 4f) },
                new[] { new Act(BossMove.Saw, 4f) },
                new[] { new Act(BossMove.Saw, 2.4f), new Act(BossMove.Stuck, 2.6f) }
            },
            new[]
            {
                new[] { new Act(BossMove.Sway, 4f) },
                new[] { new Act(BossMove.Sweep, 3.6f), new Act(BossMove.Sway, 1.6f) },
                new[] { new Act(BossMove.Sweep, 2.6f), new Act(BossMove.Dizzy, 2.8f) }
            }
        };

        private readonly Act[][] fight;
        private readonly int fullHitPoints;
        private int act;
        private float actTime;
        private float riseLeft;
        private float age;

        public BossPlan(BossKind kind, int fullHitPoints)
        {
            fight = Fights[(int)kind - 1];
            this.fullHitPoints = fullHitPoints;
        }

        // 0, 1 or 2.
        public int Part { get; private set; }
        public BossMove Move => riseLeft > 0f ? BossMove.Rise : fight[Part][act].Move;
        public bool IsWeak => Move >= BossMove.Open;
        public bool IsShielded => Move == BossMove.Shield;

        // Small hostiles only fall out of a boss before its last part.
        public bool DropsMinions => Part < Parts - 1 && !IsShielded && !IsWeak;

        // How hard metal of this power hits right now.
        public int Strength(int power)
        {
            if (IsWeak) return power * WeakStrength;
            return IsShielded ? Math.Max(1, power / 2) : power;
        }

        // The hit points after a hit. Even the hardest throw cannot jump over a whole part.
        public int HitPointsAfter(int hitPoints, int damage)
        {
            int left = hitPoints - damage;
            return Part == 0 ? Math.Max(left, fullHitPoints / Parts + 1) : left;
        }

        // Returns true when the next part begins. The boss gets thrown back up a little, so the player can pick up metal.
        public bool ShowHitPoints(int hitPoints)
        {
            int part = hitPoints * Parts > fullHitPoints * 2 ? 0 : hitPoints * Parts > fullHitPoints ? 1 : 2;
            if (part <= Part) return false;
            Part = part;
            Restart();
            riseLeft = NextPartRise;
            return true;
        }

        // Returns false while it is already on its way up.
        public bool TryLand()
        {
            if (riseLeft > 0f) return false;
            Restart();
            riseLeft = CityRise;
            return true;
        }

        // The Magnet Pulse.
        public void Push()
        {
            riseLeft = Math.Max(riseLeft, PushRise);
        }

        // Returns true at the moment a new move starts.
        public bool Tick(float deltaTime, bool isAtTop)
        {
            age += deltaTime;
            if (riseLeft > 0f)
            {
                riseLeft = isAtTop ? 0f : riseLeft - deltaTime;
                return riseLeft <= 0f;
            }
            actTime += deltaTime;
            if (actTime < fight[Part][act].Time) return false;
            actTime = 0f;
            act = (act + 1) % fight[Part].Length;
            return fight[Part].Length > 1;
        }

        // direction: where a rolling or sawing boss goes, or where the magnet is while it lines up.
        // down is negative on the way up.
        public void Velocity(float fallSpeed, float direction, out float sideways, out float down)
        {
            sideways = 0f;
            down = fallSpeed;
            switch (Move)
            {
                case BossMove.Sway:
                    sideways = SwaySpeed * (float)Math.Cos(age * SwayTurn);
                    break;
                case BossMove.Shield:
                    sideways = ShieldSpeed * (float)Math.Cos(age * SwayTurn);
                    break;
                case BossMove.Roll:
                    sideways = direction * RollSpeed;
                    break;
                case BossMove.Hop:
                    sideways = direction * HopSpeed;
                    down += HopHeight * (float)Math.Cos(age * HopTurn);
                    break;
                case BossMove.Saw:
                    sideways = direction * SawSpeed;
                    break;
                case BossMove.Sweep:
                    sideways = direction * SweepSpeed;
                    break;
                case BossMove.Aim:
                    sideways = direction * AimSpeed;
                    down *= RestFall;
                    break;
                case BossMove.Dive:
                    down = DiveSpeed;
                    break;
                case BossMove.Climb:
                    down = -ClimbSpeed;
                    break;
                case BossMove.Rise:
                    down = -RiseSpeed;
                    break;
                case BossMove.Open:
                case BossMove.Stuck:
                case BossMove.Dizzy:
                case BossMove.Bare:
                    down *= RestFall;
                    break;
            }
        }

        private void Restart()
        {
            act = 0;
            actTime = 0f;
        }
    }
}

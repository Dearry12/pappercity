using System;
using System.Collections.Generic;

namespace PaperCityPanic.Core
{
    // The swing throw. A long, fast move fills the meter, and letting go right after it makes all metal hit harder.
    // Only the way from start to end counts, so shaking on one spot fills nothing.
    public sealed class SwingMeter
    {
        public const int Strength = 2;
        public const float ReachScale = 1.25f;
        public const float ReadyFrom = 0.6f;

        private const float Window = 0.26f;
        private const float StartDistance = 1f;
        private const float FullDistance = 3.7f;
        private const float RiseSpeed = 22f;
        private const float FallSpeed = 7f;

        // Letting go a little late still counts.
        private const float Grace = 0.2f;

        private readonly Queue<Step> steps = new Queue<Step>();
        private readonly float scale;
        private float time;
        private float readyUntil = -1f;

        // scale: how much bigger the box is than the first one.
        public SwingMeter(float scale = 1f)
        {
            this.scale = scale;
        }

        // From 0 to 1. The swing is ready from ReadyFrom on.
        public float Charge { get; private set; }
        public bool IsReady => time < readyUntil;

        // canSwing: the magnet is held and carries metal.
        public void Tick(float deltaTime, float x, float y, bool canSwing)
        {
            time += deltaTime;
            if (!canSwing) steps.Clear();
            else steps.Enqueue(new Step(x, y, time));
            while (steps.Count > 0 && time - steps.Peek().Time > Window) steps.Dequeue();

            float wanted = canSwing ? Fill(steps.Peek().DistanceTo(x, y) / scale) : 0f;
            float speed = wanted > Charge ? RiseSpeed : FallSpeed;
            Charge += (wanted - Charge) * Math.Min(1f, deltaTime * speed);
            if (canSwing && Charge >= ReadyFrom) readyUntil = time + Grace;
        }

        // After a throw, the next one needs a new swing.
        public void Reset()
        {
            steps.Clear();
            Charge = 0f;
            readyUntil = -1f;
        }

        private static float Fill(float distance)
        {
            return Math.Max(0f, Math.Min(1f, (distance - StartDistance) / (FullDistance - StartDistance)));
        }

        private readonly struct Step
        {
            public readonly float Time;
            private readonly float x;
            private readonly float y;

            public Step(float x, float y, float time)
            {
                this.x = x;
                this.y = y;
                Time = time;
            }

            public float DistanceTo(float otherX, float otherY)
            {
                float across = otherX - x;
                float up = otherY - y;
                return (float)Math.Sqrt(across * across + up * up);
            }
        }
    }
}

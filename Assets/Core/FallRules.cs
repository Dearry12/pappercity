using System;

namespace PaperCityPanic.Core
{
    // How a hostile comes down. Saved as a number, so new patterns go at the end.
    public enum FallPattern { Straight, Sway, Step, Dive, Roll }

    // The speed of a falling hostile at a given age. `amount` means something different for each pattern.
    public static class FallRules
    {
        public const float DiveDelay = 1.5f;

        private const float SwaySpeed = 2.6f;
        private const float StepTime = 1.2f;
        private const float StepMoveTime = 0.5f;
        private const float StepMoveFall = 1.5f;
        private const float StepRestFall = 0.4f;
        private const float DiveWaitFall = 0.35f;
        private const float DiveTrackSpeed = 1.8f;

        // Straight: down only. Sway: `amount` is the side speed of the swing.
        // Step: walks sideways at `amount`, rests, then walks back. Dive: hangs while it lines up, then drops `amount` times faster.
        // Roll: moves sideways at `amount`.
        // The caller sets `direction`: a rolling hostile turns around at the walls, a diving one looks at the magnet.
        public static void Velocity(FallPattern pattern, float amount, float fallSpeed, float age, float direction, out float sideways, out float down)
        {
            sideways = 0f;
            down = fallSpeed;
            switch (pattern)
            {
                case FallPattern.Sway:
                    sideways = direction * amount * (float)Math.Cos(age * SwaySpeed);
                    break;
                case FallPattern.Step:
                    int step = (int)(age / StepTime);
                    bool isMoving = age - step * StepTime < StepMoveTime;
                    sideways = isMoving ? (step % 2 == 0 ? direction : -direction) * amount : 0f;
                    down = fallSpeed * (isMoving ? StepMoveFall : StepRestFall);
                    break;
                case FallPattern.Dive:
                    bool isWaiting = age < DiveDelay;
                    sideways = isWaiting ? direction * DiveTrackSpeed : 0f;
                    down = fallSpeed * (isWaiting ? DiveWaitFall : amount);
                    break;
                case FallPattern.Roll:
                    sideways = direction * amount;
                    break;
            }
        }

        // The room a hostile needs on each side of the place where it appears.
        public static float SideRoom(FallPattern pattern, float amount)
        {
            switch (pattern)
            {
                case FallPattern.Sway: return amount / SwaySpeed;
                case FallPattern.Step: return amount * StepMoveTime;
                default: return 0f;
            }
        }
    }
}

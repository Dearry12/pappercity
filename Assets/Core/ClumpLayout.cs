using System;

namespace PaperCityPanic.Core
{
    // Where each piece of metal sits on the magnet's two poles, left and right in turn. Higher numbers sit further out.
    // The poles point up. Distances are measured from the middle of the magnet.
    public static class ClumpLayout
    {
        private const float PoleX = 0.4f;
        private const float PoleY = 0.6f;

        // The distance from the pole, and the tilt in degrees. Positive leans outwards.
        private static readonly float[] Distances = { 0.26f, 0.32f, 0.36f, 0.58f, 0.62f, 0.66f };
        private static readonly float[] Tilts = { 8f, 58f, -38f, 32f, -12f, 72f };

        public static int Slots => Distances.Length * 2;

        public static void Slot(int index, out float x, out float y, out float angle)
        {
            int safeIndex = Math.Max(0, Math.Min(Slots - 1, index));
            float side = safeIndex % 2 == 0 ? -1f : 1f;
            int row = safeIndex / 2;
            double tilt = Tilts[row] * Math.PI / 180.0;
            x = side * (PoleX + Distances[row] * (float)Math.Sin(tilt));
            y = PoleY + Distances[row] * (float)Math.Cos(tilt);
            angle = -side * Tilts[row];
        }
    }
}

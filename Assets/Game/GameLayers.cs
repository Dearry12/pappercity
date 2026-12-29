using UnityEngine;

namespace PaperCityPanic.Game
{
    // Who may collide with whom. The numbers match Tags and Layers in Project Settings.
    public static class GameLayers
    {
        public const int City = 8;
        public const int Wall = 9;
        public const int LooseAmmo = 10;
        public const int FlyingAmmo = 11;
        public const int Hostile = 12;
        public const int Magnet = 13;
        public const int ReturningAmmo = 14;

        public static void Apply()
        {
            for (int a = City; a <= ReturningAmmo; a++)
            {
                for (int b = a; b <= ReturningAmmo; b++) Physics2D.IgnoreLayerCollision(a, b, true);
            }

            // ReturningAmmo collides with nothing on purpose, so it always reaches the magnet.
            Allow(LooseAmmo, City);
            Allow(LooseAmmo, Wall);
            Allow(LooseAmmo, LooseAmmo);
            Allow(FlyingAmmo, Wall);
            Allow(FlyingAmmo, Hostile);
            Allow(Hostile, City);
            Allow(Hostile, Wall);
            Allow(Hostile, Hostile);
            Allow(Hostile, Magnet);
        }

        private static void Allow(int a, int b)
        {
            Physics2D.IgnoreLayerCollision(a, b, false);
        }
    }
}

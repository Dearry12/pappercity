using System;

namespace PaperCityPanic.Core
{
    // Every world has its own material. The order matches the worlds, and the save file.
    public enum CraftMaterial { Cardboard, Foil, Buttons, Tape, Wood }

    // What a win or a finished mission brings.
    public readonly struct Prize
    {
        private const int NormalMaterials = 1;
        private const int HardMaterials = 3;
        private const int VeryHardMaterials = 4;
        private const int BossGems = 2;

        public readonly int Scraps;
        public readonly int Gems;
        public readonly CraftMaterial Material;
        public readonly int MaterialCount;

        public Prize(int scraps, int gems, CraftMaterial material = CraftMaterial.Cardboard, int materialCount = 0)
        {
            Scraps = scraps;
            Gems = gems;
            Material = material;
            MaterialCount = materialCount;
        }

        // scraps: what the level brings on Normal.
        public static Prize ForLevel(Difficulty difficulty, int world, int stars, int scraps, bool isBoss, bool isFirstWin)
        {
            CraftMaterial material = MaterialOf(world);
            switch (difficulty)
            {
                case Difficulty.Hard: return new Prize(scraps * 3 / 2, isFirstWin ? 1 : 0, material, HardMaterials);
                case Difficulty.VeryHard: return new Prize(scraps * 2, isFirstWin ? 2 : 0, material, VeryHardMaterials);
                default: return new Prize(scraps, isBoss && isFirstWin ? BossGems : 0, material, NormalMaterials + (stars == LevelStars.Max ? 1 : 0));
            }
        }

        public static CraftMaterial MaterialOf(int world)
        {
            return (CraftMaterial)Math.Max(0, Math.Min(world, Wallet.Materials - 1));
        }
    }
}

using UnityEngine;

namespace PaperCityPanic.Game
{
    // The numbers behind the feel of the game. Change them while playing; they stay, because this is an asset.
    [CreateAssetMenu(menuName = "Paper City Panic/Game Tuning")]
    public sealed class GameTuning : ScriptableObject
    {
        [Header("Round")]
        public float comboTime = 3f;
        public int seed;

        [Header("Cat and city")]
        public float warningTime = 0.8f;
        public float supplyInterval = 1.5f;
        public int startAmmo = 6;
        public int maxAmmo = 8;

        [Header("Magnet: movement")]
        public float followSpeed = 32.2f;
        public float slowPerWeight = 0.02f;
        public float fingerOffset = 1.5f;

        // The magnet's circle: metal inside is pulled in, hostiles inside can be shot.
        // It grows while held, and its limit shrinks when the magnet is stung.
        [Header("Magnet: reach and pull")]
        public float reach = 2.875f;
        public float chargeTime = 0.5f;
        [Range(0f, 1f)] public float tapShare = 0.3f;
        public float aimGrace = 0.25f;
        public float pullSpeed = 17.25f;
        public float pullAcceleration = 126.5f;
        public float returnSpeed = 16.1f;
        public float grabDistance = 0.75f;

        [Header("Magnet: power")]
        public float safeTime = 1.2f;
        public float recoverTime = 7f;
        public float stunTime = 3f;
        public int dropOnHit = 2;

        [Header("Metal clump")]
        public int capacity = 6;
        public float stickInterval = 0.12f;
        public float clumpRadius = 0.45f;
        public float touchDelay = 0.8f;

        [Header("Magnet: throwing")]
        public float shotSpeed = 27.6f;
        public float shotInterval = 0.05f;
        public float shotTime = 1.2f;
        public float bounceRange = 4f;
        public float knockback = 4f;

        // Super mode reaches this much further than the full circle.
        [Header("Super mode")]
        public float superReach = 1.25f;
        public float superSafeTime = 1f;
        public float superSlowTime = 0.75f;

        [Header("Metal ball")]
        public float splashRadius = 1.6f;
        public int splashDamage = 1;
        public float ballShake = 0.16f;

        [Header("Static Spark card")]
        public int sparkTargets = 2;
        public float sparkRange = 5.2f;

        [Header("Magic ammo")]
        public int batteryTargets = 4;
        public float batteryRange = 7f;
        public int batteryPower = 2;
        public float bellRange = 6f;
        public float bellTime = 4f;

        [Header("Paper people")]
        public int personScore = 50;
        public float personRepair = 3f;

        [Header("Bounced ammo")]
        public float scatterMin = 2.9f;
        public float scatterMax = 5.75f;

        [Header("Magnet pulse")]
        public int pulseCost = 12;
        public float pulseLift = 8f;
        public float pulseSlowTime = 2f;
        public float pulseCallTime = 1.5f;

        [Header("Effects")]
        public float ballHitStop = 0.06f;
        public float hurtHitStop = 0.08f;
        public float hitShake = 0.06f;
        public float pulseShake = 0.3f;
        public float swingShake = 0.2f;
        public float magnetShake = 0.2f;
        public float cityShake = 0.28f;
        public bool showFps = false;

        // Seed 0 means a new random round every time.
        public int PickSeed()
        {
            return seed != 0 ? seed : Random.Range(1, int.MaxValue);
        }
    }
}

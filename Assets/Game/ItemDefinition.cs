using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    public enum ItemShape { Box, Circle }

    // The data of one item. Every number can be changed in the Inspector without touching the code.
    [CreateAssetMenu(menuName = "Paper City Panic/Item Definition")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [Header("Role")]
        public ItemRole role;

        [Header("Shape")]
        public ItemShape shape;
        public Vector2 size = Vector2.one * 0.5f;

        // One picture is picked at random every time the item appears.
        public Sprite[] pictures;
        public Sprite asleepPicture;

        // Only for hostiles: the face right after a hit, and the colour of the scraps that fly off.
        public Sprite hurtPicture;
        public Color paperColor = Color.white;

        // Its own demo card, the first time it shows up.
        public bool hasDemo;
        public DemoId demo;

        [Header("Movement")]
        [Min(0.1f)] public float weight = 1f;
        [Min(0.1f)] public float fallSpeed = 2f;
        public float maxSpin = 60f;
        public FallPattern pattern;

        // Sway: side speed of the swing. Step and Roll: side speed. Dive: how many times faster it drops.
        [Min(0f)] public float patternAmount;

        [Header("Ammo")]
        [Min(0)] public int power = 1;

        // Only for ammo: a white edge around every picture, so metal is easy to find on the roofs.
        public Sprite[] rims = new Sprite[0];

        // Magic ammo works once, and then it is gone.
        public MagicKind magic;

        // Ordinary metal that also works only once.
        public bool isSingleUse;

        [Header("Hostile")]
        // Its place in the album.
        public ToolId tool;
        [Min(1)] public int hitPoints = 1;
        // Hit points in the first wave of Endless Panic, where the magnet starts without upgrades.
        [Min(0f)] public float endlessHitPoints = 1f;
        [Min(0f)] public float cityDamage = 10f;
        [Min(0)] public int score = 10;
        public bool isLever;
        public bool isCutter;
        public bool isLight;

        // The paper bands show how tough it is. A boss has none, and gets a hit point bar instead.
        public BandPlace[] bands;

        // Only for a boss: how it fights, and where its weak spot is.
        public BossKind boss;
        public Vector2 weakSpot;

        // Only for a boss: small hostiles it drops while it comes down.
        public ItemDefinition minion;
        [Min(0f)] public float minionInterval = 3f;

        // The box: opens when it is beaten, and these fall out. A ball or a swing throw puts all of them to sleep at once.
        [Header("Tricks")]
        public ItemDefinition splitInto;
        [Min(0)] public int splitCount;

        // The garden claw: steals one piece of metal from the magnet, and the piece stops one hit.
        public bool isThief;

        // The pruning shears: how they look while they are open. Metal hits twice as hard then, and only half as hard while they are closed.
        public Sprite openPicture;

        // Comes down as a pair with a ribbon. Both have to fall asleep within a few seconds.
        public bool isTwin;

        public bool IsHostile => role == ItemRole.Hostile;

        // Ammo that leaves by itself, on top of the usual supply.
        public bool IsExtra => magic != MagicKind.None || isSingleUse;

        // Came later than the levels it is in.
        public bool HasTrick => splitInto != null || isTwin;
    }
}

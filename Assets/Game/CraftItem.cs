using UnityEngine;

namespace PaperCityPanic.Game
{
    // Saved as numbers in the assets, so new values go at the end.
    public enum CraftKind { Decoration, Costume, Trophy }

    public enum DecorationMotion { Still, Sway, Float, FlyAcross, Burst }

    // Something on the Craft Table: a decoration for the city, a costume for the magnet, or a trophy for the shelf.
    // It only changes how the game looks. The file name is the name in the save file: letters and digits only.
    [CreateAssetMenu(menuName = "Paper City Panic/Craft Item")]
    public sealed class CraftItem : ScriptableObject
    {
        public string title;
        [Min(0)] public int price = 50;

        // Above 0: a prize for this score in Endless Panic. It cannot be bought.
        [Min(0)] public int endlessScore;
        public CraftKind kind;
        public Sprite picture;

        // Every place gets one copy of the picture. Orders above 4 stand in front of the city.
        [Header("Decoration")]
        public Vector2[] places;
        public int sortingOrder;
        public DecorationMotion motion;
        public Color tint = Color.white;

        [Header("Costume")]
        public MagnetLook look;
    }
}

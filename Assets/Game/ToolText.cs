using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // What the player reads about the tools in the album. Every tip says how to be careful with the real thing.
    public static class ToolText
    {
        public static string Name(ToolId tool)
        {
            switch (tool)
            {
                case ToolId.Ruler: return "Steel ruler";
                case ToolId.GiantScissors: return "Giant Scissors";
                case ToolId.PizzaCutter: return "Pizza Cutter";
                case ToolId.SafetyPin: return "Safety pin";
                case ToolId.SeamRipper: return "Seam ripper";
                case ToolId.PincushionKing: return "Pincushion King";
                case ToolId.BoxCutter: return "Box cutter";
                case ToolId.OldSaw: return "The Old Saw";
                case ToolId.PushpinBox: return "Box of pushpins";
                case ToolId.TwinScissors: return "Twin scissors";
                case ToolId.Rose: return "Thorny rose";
                case ToolId.Claw: return "Garden claw";
                case ToolId.Shears: return "Pruning shears";
                case ToolId.OldRake: return "The Old Rake";
                default: return tool.ToString();
            }
        }

        public static string Tip(ToolId tool)
        {
            switch (tool)
            {
                case ToolId.Pushpin: return "Stick it in cork, or put it back in its box. Never leave one on the floor.";
                case ToolId.Compass: return "Put cork or a cap on the point before it goes into your bag.";
                case ToolId.Scissors: return "Close them first, and hand them over with the handles in front.";
                case ToolId.Ruler: return "A steel edge is sharp too. Keep it flat in a drawer.";
                case ToolId.GiantScissors: return "Big scissors are for grown-ups. Hang them up high.";
                case ToolId.Toothpick: return "Do not run with one in your mouth. Throw it away after use.";
                case ToolId.Fork: return "It sleeps in the cutlery tray, with the points all the same way.";
                case ToolId.Grater: return "Stop before the last bit, so your fingers stay away from it.";
                case ToolId.PizzaCutter: return "Let the wheel sleep in a sleeve, never loose in a drawer.";
                case ToolId.Needle: return "Put it back in the cushion with a thread on it. Then it is easy to find.";
                case ToolId.SafetyPin: return "Always close it, even for a short break.";
                case ToolId.SeamRipper: return "Put the cap back on, and always cut away from yourself.";
                case ToolId.PincushionKing: return "Count your needles before and after sewing.";
                case ToolId.Nail: return "Keep nails in a jar with a lid, and pick up the ones that fall.";
                case ToolId.Screw: return "Sort screws in small boxes. Nobody should step on one.";
                case ToolId.BoxCutter: return "Slide the blade in after every cut. Ask a grown-up to use it.";
                case ToolId.OldSaw: return "Cover the teeth, and let a grown-up do the sawing.";
                case ToolId.PushpinBox: return "Close the lid until it clicks. One bump, and they are all over the floor.";
                case ToolId.Rose: return "Hold it between the thorns, or wear garden gloves.";
                case ToolId.Trowel: return "Rinse it, and stick it in a bucket of sand. The point rests there.";
                case ToolId.Claw: return "Lay it down with the teeth in the ground, never up.";
                case ToolId.Shears: return "Close the lock after every cut. Ask a grown-up to use them.";
                case ToolId.OldRake: return "Hang it up with the teeth to the wall. Never leave it in the grass.";
                case ToolId.TwinScissors: return "Count them after crafting, so both go back to bed.";
                default: return "";
            }
        }

        // Short names, so all five fit in one row.
        public static string PageName(int page)
        {
            switch (page)
            {
                case 0: return "Desk";
                case 1: return "Kitchen";
                case 2: return "Sewing";
                case 4: return "Garden";
                default: return "Workshop";
            }
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // A garden claw with its loot: the stolen piece of metal hangs between its teeth, with a ring around it while it still stops a hit.
    public sealed class ClawLoot : MonoBehaviour
    {
        private const float RingSize = 0.95f;
        private const float RingTurn = 120f;

        // How close the claw has to be to the metal on the magnet.
        public const float Reach = 0.85f;

        private static readonly Vector2 Teeth = new Vector2(0f, -0.42f);
        private static readonly Color RingColor = new Color(0.56f, 0.94f, 1f);

        private readonly ClawTheft theft = new ClawTheft();
        private FallingItem loot;
        private SpriteRenderer ring;

        public bool CanSteal => !theft.HasStolen;
        public bool IsShielded => theft.IsShielded;

        public static ClawLoot Create(FallingItem claw, Shapes shapes)
        {
            var place = claw.gameObject.AddComponent<ClawLoot>();
            place.ring = shapes.AimRing(claw.transform, "Shield ring", RingSize, RingColor, 14);
            place.ring.transform.localPosition = Teeth;
            place.ring.enabled = false;
            return place;
        }

        public void Take(FallingItem metal)
        {
            if (!theft.TrySteal()) return;
            loot = metal;
            loot.HangFrom(transform, Teeth);
            ring.enabled = true;
        }

        // Returns true when the metal stops this hit.
        public bool TryBlock()
        {
            if (!theft.TryBlock()) return false;
            ring.enabled = false;
            return true;
        }

        // The claw is asleep or gone. Its loot flies back to the magnet.
        public void GiveBack()
        {
            theft.TryBlock();
            ring.enabled = false;
            if (loot == null) return;
            loot.Drop(Vector2.up);
            loot.ComeBack();
            loot = null;
        }

        private void Update()
        {
            ring.transform.Rotate(0f, 0f, RingTurn * Time.deltaTime);
        }
    }
}

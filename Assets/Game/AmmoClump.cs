using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The metal that sits tight on the magnet's two poles. The outermost piece is thrown first.
    public sealed class AmmoClump
    {
        private const float DropSpeed = 1.5f;
        private const float CircleRadius = 2.05f;

        private static readonly Vector2 Center = new Vector2(0f, 0.85f);

        private readonly List<FallingItem> items = new List<FallingItem>();
        private readonly Transform magnet;
        private readonly GameTuning tuning;

        public AmmoClump(Transform magnet, GameTuning tuning)
        {
            this.magnet = magnet;
            this.tuning = tuning;
        }

        public int Count => items.Count;
        public float Weight { get; private set; }
        public Vector2 Point => (Vector2)magnet.position + Center;

        // Throwing order: outermost first.
        public void ReadPowers(List<int> powers)
        {
            powers.Clear();
            for (int i = items.Count - 1; i >= 0; i--) powers.Add(items[i].Power);
        }

        // In Super mode the metal circles around the magnet. turn: in degrees.
        public void Circle(float turn)
        {
            for (int i = 0; i < items.Count; i++)
            {
                float angle = turn + 360f * i / items.Count;
                items[i].MoveTo(Quaternion.Euler(0f, 0f, angle) * Vector2.right * CircleRadius, angle + 90f);
            }
        }

        // Back onto the poles.
        public void Settle()
        {
            for (int i = 0; i < items.Count; i++)
            {
                ClumpLayout.Slot(i, out float x, out float y, out float angle);
                items[i].MoveTo(new Vector2(x, y), angle);
            }
        }

        public bool IsNear(Vector2 position)
        {
            return Vector2.Distance(position, Point) <= tuning.grabDistance
                || Vector2.Distance(position, magnet.position) <= tuning.grabDistance;
        }

        public void Add(FallingItem item)
        {
            ClumpLayout.Slot(items.Count, out float x, out float y, out float angle);
            item.Stick(magnet, new Vector2(x, y), angle);
            items.Add(item);
            Weight += item.Definition.weight;
        }

        public FallingItem TakeOuter()
        {
            int last = items.Count - 1;
            FallingItem item = items[last];
            items.RemoveAt(last);
            Weight -= item.Definition.weight;
            return item;
        }

        public void Drop(int count)
        {
            for (int i = 0; i < count && items.Count > 0; i++) TakeOuter().Drop(Random.insideUnitCircle * DropSpeed);
        }

        // Scissors that touch the clump knock off a few pieces.
        public bool IsCutBy(IReadOnlyList<FallingItem> all)
        {
            if (items.Count == 0) return false;
            foreach (FallingItem item in all)
            {
                if (item.IsActiveHostile && item.Definition.isCutter && item.TryTouch(Point)) return true;
            }
            return false;
        }

        // A garden claw close to the metal pulls off the outermost piece. Returns false when nobody is near.
        public bool IsRobbed(IReadOnlyList<FallingItem> all)
        {
            if (items.Count == 0) return false;
            foreach (FallingItem item in all)
            {
                if (!item.CanSteal || item.DistanceFrom(Point) > ClawLoot.Reach) continue;
                item.Steal(TakeOuter());
                return true;
            }
            return false;
        }
    }
}

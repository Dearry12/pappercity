using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Two circles around the magnet. The outer one is the limit of its reach, and shrinks and changes colour with every sting:
    // blue is full, yellow has been stung, red is almost out. The inner one grows while the thumb is down,
    // and turns grey while the magnet is empty, and green when it is time to let go.
    public sealed class ReachRing : MonoBehaviour
    {
        private const float TurnSpeed = 25f;
        private const float ResizeSpeed = 6f;
        private const float LimitAlpha = 0.42f;
        private const float ChargeAlpha = 0.95f;
        private const int LowPower = 1;

        private static readonly Color FullColor = new Color(0.56f, 0.94f, 1f);
        private static readonly Color HurtColor = new Color(1f, 0.82f, 0.4f);
        private static readonly Color LowColor = new Color(1f, 0.56f, 0.61f);
        private static readonly Color GoColor = new Color(0.36f, 1f, 0.6f);
        private static readonly Color GoFill = new Color(0.36f, 1f, 0.6f, 0.22f);
        private static readonly Color EmptyColor = new Color(0.75f, 0.75f, 0.8f);

        private SpriteRenderer limit;
        private SpriteRenderer charge;
        private SpriteRenderer fill;
        private float limitSize;

        public static ReachRing Create(Transform magnet, float reach, Shapes shapes)
        {
            var root = new GameObject("Reach");
            root.transform.SetParent(magnet, false);
            var ring = root.AddComponent<ReachRing>();
            ring.limitSize = reach * 2f;
            ring.limit = shapes.ReachRing(root.transform, "Limit", ring.limitSize, FullColor, 5);
            ring.charge = shapes.ReachRing(root.transform, "Charge", ring.limitSize, FullColor, 6);
            ring.fill = shapes.Circle(root.transform, "Go", Vector2.zero, Vector2.one, GoFill, 5);
            ring.fill.enabled = false;
            return ring;
        }

        public void Show(MagnetPower power, float fullReach, float reach, bool isPulling, bool isEmpty, bool isGo)
        {
            Color color = power.Current == MagnetPower.Max ? FullColor : power.Current > LowPower ? HurtColor : LowColor;
            limitSize = Mathf.Lerp(limitSize, fullReach * 2f, 1f - Mathf.Exp(-ResizeSpeed * Time.deltaTime));
            Paint(limit, limitSize, color, LimitAlpha, !power.IsStunned);
            Paint(charge, reach * 2f, isGo ? GoColor : isEmpty ? EmptyColor : color, ChargeAlpha, isPulling);
            fill.enabled = isPulling && isGo;
            fill.transform.localScale = new Vector3(reach * 2f, reach * 2f, 1f);
            if (isPulling) charge.transform.Rotate(0f, 0f, -TurnSpeed * Time.deltaTime);
        }

        private static void Paint(SpriteRenderer line, float size, Color color, float alpha, bool isVisible)
        {
            line.enabled = isVisible;
            line.transform.localScale = new Vector3(size, size, 1f);
            line.color = new Color(color.r, color.g, color.b, alpha);
        }
    }
}

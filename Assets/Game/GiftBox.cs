using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The mystery gift on its parachute. It hangs around for a while, and opens after three seconds in the magnet's circle.
    // Nobody has to take it: it floats away again.
    public sealed class GiftBox : MonoBehaviour
    {
        private const int Order = 17;
        private const float FloatSpeed = 1.5f * PlayArea.Scale;
        private const float LeaveSpeed = 4.5f;
        private const float HangHeight = 0.6f;
        private const float StayTime = 15f;
        private const float SwaySpeed = 1.5f;
        private const float SwayWidth = 0.3f;
        private const float SwayAngle = 7f;
        private const float ShakeSpeed = 42f;
        private const float ShakeAngle = 7f;
        private const float ChuteAbove = 1.35f;
        private const float BoxSize = 0.42f;
        private const int Dots = 12;
        private const float DotRadius = 0.98f;
        private const float DotSize = 0.2f;

        private static readonly Color DotOff = new Color(1f, 0.97f, 0.92f, 0.45f);
        private static readonly Color DotOn = new Color(0.4f, 1f, 0.55f);

        private readonly SpriteRenderer[] dots = new SpriteRenderer[Dots];
        private readonly MysteryGift gift = new MysteryGift();
        private RoundController round;
        private Transform box;
        private float homeX;
        private float age;

        public static void Create(Vector2 position, RoundController round, GameArt art, Shapes shapes)
        {
            var giftBox = new GameObject("Mystery gift").AddComponent<GiftBox>();
            giftBox.transform.position = position;
            giftBox.round = round;
            giftBox.homeX = position.x;
            shapes.Picture(giftBox.transform, "Parachute", art.personChute, Vector2.up * ChuteAbove, Order - 1);
            giftBox.box = shapes.Picture(giftBox.transform, "Box", art.gift, Vector2.zero, Order).transform;
            giftBox.box.localScale = Vector3.one * BoxSize;
            for (int i = 0; i < Dots; i++)
            {
                Vector2 place = Quaternion.Euler(0f, 0f, -360f * i / Dots) * Vector2.up * DotRadius;
                giftBox.dots[i] = shapes.Circle(giftBox.transform, "Dot", place, Vector2.one * DotSize, DotOff, Order + 1);
            }
        }

        private void Update()
        {
            if (round.IsPaused) return;
            if (!round.IsPlaying)
            {
                Destroy(gameObject);
                return;
            }
            age += Time.deltaTime;
            Vector2 position = transform.position;
            bool isInCircle = round.MagnetReach > 0f && Vector2.Distance(position, round.MagnetPosition) <= round.MagnetReach;
            if (gift.Tick(Time.deltaTime, isInCircle))
            {
                round.GiftOpened(position);
                Destroy(gameObject);
                return;
            }
            ShowProgress(isInCircle);
            // It never leaves while someone is opening it.
            if (age > StayTime && !isInCircle) position.y += LeaveSpeed * Time.deltaTime;
            else position.y = Mathf.MoveTowards(position.y, HangHeight, FloatSpeed * Time.deltaTime);
            position.x = homeX + Mathf.Sin(age * SwaySpeed) * SwayWidth;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, Mathf.Cos(age * SwaySpeed) * SwayAngle));
            if (position.y > PlayArea.HalfHeight + 2f) Destroy(gameObject);
        }

        private void ShowProgress(bool isInCircle)
        {
            int lit = Mathf.FloorToInt(gift.Progress * Dots);
            for (int i = 0; i < Dots; i++)
            {
                dots[i].enabled = isInCircle || lit > 0;
                dots[i].color = i < lit ? DotOn : DotOff;
            }
            float shake = isInCircle ? Mathf.Sin(Time.time * ShakeSpeed) * ShakeAngle * (0.3f + gift.Progress) : 0f;
            box.localRotation = Quaternion.Euler(0f, 0f, shake);
        }
    }
}

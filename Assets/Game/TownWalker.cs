using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // One resident on the street: walks, stops, sits down in the own yard, jumps when something nice happens, and dances at the festival.
    public sealed class TownWalker : MonoBehaviour
    {
        private const float MinSpeed = 45f;
        private const float MaxSpeed = 80f;
        private const float StepSpeed = 9f;
        private const float StepHeight = 9f;
        private const float Lean = 5f;
        private const float JumpHeight = 46f;
        private const float DanceHeight = 26f;
        private const float RestChance = 0.4f;
        private const float RestTime = 7f;

        private RectTransform place;
        private RectTransform person;
        private Vector2 street;
        private Vector2? seat;
        private float from;
        private float to;
        private float speed;
        private float waitLeft;
        private float restLeft;
        private float jumpLeft;
        private float phase;
        private bool isDancing;

        // from, to: how far the street goes. restPlace: a bench, a hammock or a swing, or null.
        public void Setup(RectTransform body, Vector2 start, float streetFrom, float streetTo, Vector2? restPlace, bool dances)
        {
            place = (RectTransform)transform;
            person = body;
            street = start;
            from = streetFrom;
            to = streetTo;
            seat = restPlace;
            isDancing = dances;
            phase = Random.Range(0f, 6f);
            speed = Random.Range(MinSpeed, MaxSpeed) * (Random.value < 0.5f ? -1f : 1f);
            Move();
        }

        // The place on the street, to go on from there when the page is built again.
        public float StreetX => street.x;

        public void Jump(float seconds)
        {
            jumpLeft = seconds;
            waitLeft = Mathf.Max(waitLeft, seconds);
            restLeft = 0f;
        }

        // Yards that residents can rest in.
        public static bool IsSeat(TownGood? good)
        {
            return good == TownGood.Bench || good == TownGood.Hammock || good == TownGood.Swing;
        }

        private void Update()
        {
            Move();
        }

        private void Move()
        {
            float step = Time.deltaTime;
            phase += step * StepSpeed;
            jumpLeft -= step;
            if (restLeft > 0f)
            {
                restLeft -= step;
                place.anchoredPosition = Vector2.Lerp(place.anchoredPosition, seat.Value, 1f - Mathf.Exp(-6f * step));
                person.localRotation = Quaternion.Lerp(person.localRotation, Quaternion.identity, 0.2f);
                return;
            }

            bool isWalking = waitLeft <= 0f;
            if (isWalking) Walk(step);
            else waitLeft -= step;
            float hop = isWalking ? Mathf.Abs(Mathf.Sin(phase)) * StepHeight : 0f;
            if (isDancing) hop = Mathf.Abs(Mathf.Sin(phase * 0.75f)) * DanceHeight;
            if (jumpLeft > 0f) hop = Mathf.Abs(Mathf.Sin(jumpLeft * 12f)) * JumpHeight;
            place.anchoredPosition = Vector2.Lerp(place.anchoredPosition, street + Vector2.up * hop, step <= 0f ? 1f : 1f - Mathf.Exp(-18f * step));
            person.localRotation = Quaternion.Euler(0f, 0f, isWalking || isDancing ? Mathf.Sin(phase) * Lean : 0f);
            person.localScale = new Vector3(speed < 0f ? -1f : 1f, 1f, 1f);
        }

        private void Walk(float step)
        {
            street.x += speed * step;
            if (street.x < from || street.x > to)
            {
                street.x = Mathf.Clamp(street.x, from, to);
                speed = street.x <= from ? Mathf.Abs(speed) : -Mathf.Abs(speed);
            }
            if (Random.value > step * 0.2f) return;
            if (seat.HasValue && Random.value < RestChance) restLeft = RestTime * Random.Range(0.7f, 1.3f);
            else waitLeft = Random.Range(1.5f, 3.5f);
        }
    }
}

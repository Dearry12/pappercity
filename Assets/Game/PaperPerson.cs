using UnityEngine;

namespace PaperCityPanic.Game
{
    // One of the paper people. It floats down on a paper parachute with a paper clip on its head, so the magnet can catch it.
    // Close to the roofs it hops off by itself and is safe. Nobody ever gets hurt: a missed one lands softly too.
    public sealed class PaperPerson : MonoBehaviour
    {
        private enum State { Floating, Held, Hopping, Safe, Landed }

        private const int PersonOrder = 18;
        private const float FloatSpeed = 1.15f * PlayArea.Scale;
        private const float SwaySpeed = 1.3f;
        private const float SwayWidth = 0.35f;
        private const float SwayAngle = 9f;
        private const float PullSpeed = 11f;
        private const float CatchDistance = 0.45f;
        private const float HoldX = 0.98f;
        private const float HoldY = -0.3f;
        private const float WallRoom = 0.45f;
        private const float HoldFollow = 16f;
        private const float RecatchDelay = 0.8f;
        private const float FeetBelow = 0.6f;
        private const float ChuteAbove = 1.12f;
        private const float ClipAbove = 0.66f;
        private const float DropOffAbove = 0.9f;
        private const float HopTime = 0.45f;
        private const float HopHeight = 0.9f;
        private const float CheerTime = 1.3f;
        private const float CheerSpeed = 14f;
        private const float CheerHeight = 0.28f;
        private const float LeaveTime = 0.25f;

        private RoundController round;
        private Visitors visitors;
        private Transform chute;
        private Transform clip;
        private State state;
        private Vector2 from;
        private Vector2 roof;
        private float homeX;
        private float age;
        private float side;
        private float catchableAt;
        private int stingsBefore;

        public bool IsHeld => state == State.Held;
        public float Side => side;

        public static PaperPerson Create(Sprite picture, Vector2 position, Visitors visitors, RoundController round, GameArt art, Shapes shapes)
        {
            SpriteRenderer body = shapes.Picture(null, "Paper person", picture, position, PersonOrder);
            var person = body.gameObject.AddComponent<PaperPerson>();
            person.round = round;
            person.visitors = visitors;
            person.homeX = position.x;
            person.chute = shapes.Picture(body.transform, "Parachute", art.personChute, new Vector2(0f, ChuteAbove), PersonOrder - 1).transform;
            person.clip = shapes.Picture(body.transform, "Clip", art.personClip, new Vector2(0f, ClipAbove), PersonOrder + 1).transform;
            return person;
        }

        private void Update()
        {
            if (round.IsPaused) return;
            age += Time.deltaTime;
            switch (state)
            {
                case State.Floating: Float(); break;
                case State.Held: Hold(); break;
                case State.Hopping: Hop(); break;
                default: Cheer(); break;
            }
        }

        private void Float()
        {
            Vector2 position = transform.position;
            Vector2 grip = round.MagnetPosition + new Vector2(0f, HoldY);
            bool isPulled = round.MagnetReach > 0f && Time.time >= catchableAt && visitors.HasRoom && Vector2.Distance(position, round.MagnetPosition) <= round.MagnetReach;
            if (isPulled)
            {
                position = Vector2.MoveTowards(position, grip, PullSpeed * Time.deltaTime);
                homeX = position.x;
                if (Vector2.Distance(position, grip) < CatchDistance) Catch();
            }
            else
            {
                position.y -= FloatSpeed * Time.deltaTime;
                position.x = Mathf.Lerp(position.x, homeX + Mathf.Sin(age * SwaySpeed) * SwayWidth, Time.deltaTime * 4f);
                float ground = visitors.TopAt(position.x) + FeetBelow;
                if (position.y <= ground)
                {
                    roof = new Vector2(position.x, ground);
                    Settle(State.Landed);
                    return;
                }
            }
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, Mathf.Cos(age * SwaySpeed) * SwayAngle));
        }

        private void Catch()
        {
            side = visitors.FreeSide();
            state = State.Held;
            stingsBefore = round.StingCount;
            chute.gameObject.SetActive(false);
            round.PersonCaught(transform.position);
        }

        // The person hangs on beside the magnet, also while the player lets go to throw metal.
        private void Hold()
        {
            Vector2 magnet = round.MagnetPosition;
            float limit = PlayArea.HalfWidth - WallRoom;
            var place = new Vector2(Mathf.Clamp(magnet.x + side * HoldX, -limit, limit), magnet.y + HoldY);
            Vector2 position = Vector2.Lerp(transform.position, place, 1f - Mathf.Exp(-HoldFollow * Time.deltaTime));
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, -side * SwayAngle + Mathf.Sin(age * 6f) * SwayAngle * 0.5f));
            if (round.StingCount != stingsBefore) LetGo();
            else if (magnet.y < PlayArea.RoofHeight + DropOffAbove) HopOff();
        }

        // A sting shakes everyone off, but the parachute opens again.
        private void LetGo()
        {
            state = State.Floating;
            homeX = transform.position.x;
            catchableAt = Time.time + RecatchDelay;
            chute.gameObject.SetActive(true);
        }

        private void HopOff()
        {
            from = transform.position;
            Vector2 top = visitors.NearestRoof(from.x);
            roof = top + Vector2.up * FeetBelow;
            age = 0f;
            state = State.Hopping;
        }

        private void Hop()
        {
            float progress = Mathf.Clamp01(age / HopTime);
            Vector2 position = Vector2.Lerp(from, roof, progress) + Vector2.up * (HopHeight * 4f * progress * (1f - progress));
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, -side * 360f * progress));
            if (progress < 1f) return;
            Settle(State.Safe);
            round.PersonSaved(roof);
        }

        private void Settle(State end)
        {
            state = end;
            age = 0f;
            chute.gameObject.SetActive(false);
            clip.gameObject.SetActive(false);
            transform.rotation = Quaternion.identity;
        }

        // Jumps for joy, and then goes inside.
        private void Cheer()
        {
            float height = state == State.Safe ? CheerHeight : CheerHeight * 0.4f;
            transform.position = roof + Vector2.up * (Mathf.Abs(Mathf.Sin(age * CheerSpeed * 0.5f)) * height);
            float left = (CheerTime - age) / LeaveTime;
            transform.localScale = Vector3.one * Mathf.Clamp01(left);
            if (left <= 0f) visitors.Remove(this);
        }
    }
}

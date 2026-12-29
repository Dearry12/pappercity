using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Every short effect of a round, made of small paper pictures: impact stars, scraps, puffs, sleeping letters and confetti.
    // The pictures are used again and again, so a busy round does not create new objects all the time.
    public sealed class PaperEffects : MonoBehaviour
    {
        private const int StarOrder = 17;
        private const int BitOrder = 16;
        private const int ConfettiOrder = 45;
        private const float BitGravity = 9f;
        private const float ConfettiGravity = 2.2f;
        private const float ConfettiGap = 0.03f;
        private const float GlintLife = 0.13f;
        private const float StripGravity = 7f;

        private static readonly Color Cream = new Color(1f, 0.97f, 0.92f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.4f);
        private static readonly Color Red = new Color(0.94f, 0.22f, 0.3f);
        private static readonly Color Blue = new Color(0.56f, 0.94f, 1f);
        private static readonly Color Ink = new Color(0.16f, 0.11f, 0.25f, 0.9f);
        private static readonly Color Orange = new Color(1f, 0.48f, 0.24f);
        private static readonly Color Lilac = new Color(0.78f, 0.68f, 1f);
        private static readonly Color[] Party =
        {
            new Color(0.94f, 0.22f, 0.3f), new Color(1f, 0.82f, 0.4f), new Color(0.24f, 0.79f, 0.61f),
            new Color(0.23f, 0.63f, 1f), new Color(0.56f, 0.48f, 0.9f), new Color(1f, 0.56f, 0.67f)
        };

        private static readonly Color Streak = new Color(1f, 1f, 1f, 0.6f);
        private static readonly Color Cloud = new Color(1f, 1f, 1f, 0.4f);

        private readonly List<Bit> active = new List<Bit>();
        private readonly Stack<Bit> spare = new Stack<Bit>();
        private GameArt art;
        private Shapes shapes;
        private float confettiLeft;
        private float nextConfettiAt;

        public static PaperEffects Create(GameArt art, Shapes shapes)
        {
            var effects = new GameObject("Paper effects").AddComponent<PaperEffects>();
            effects.art = art;
            effects.shapes = shapes;
            return effects;
        }

        // Metal lands on a hostile.
        public void Hit(Vector2 at, Color paper)
        {
            Star(art.fxPow, at, 0.35f, 0.85f, 0.2f);
            Glint(at, 0.55f);
            Scatter(at, paper, 5, 4f);
        }

        public void BallHit(Vector2 at)
        {
            Layers(at, 1f);
            Glint(at, 1.3f);
            for (int i = 0; i < 6; i++) Puff(at, Direction(i / 6f) * 3.2f, Cream, 0.7f);
            for (int i = 0; i < 8; i++) Scatter(at, Party[i % Party.Length], 1, 7f);
            for (int i = 0; i < 4; i++) Strip(at, Party[i], new Vector2(Random.Range(-3.4f, 3.4f), Random.Range(3f, 5.5f)));
        }

        // Three letters float up from a sleeping hostile, with a few stars around them.
        public void Asleep(Vector2 at)
        {
            for (int i = 0; i < 5; i++) Puff(at, Direction(i / 5f + 0.1f) * 1.5f, Cream, 0.75f);
            for (int i = 0; i < 4; i++) Drift(at + new Vector2(Random.Range(-0.4f, 0.4f), 0.1f), Lilac, new Vector2(Random.Range(-1.4f, 1.4f), Random.Range(1.5f, 2.6f)));
            for (int i = 0; i < 3; i++)
            {
                Bit letter = Add(art.fxZ, at + new Vector2(0.25f + i * 0.22f, 0.3f + i * 0.3f), Color.white, StarOrder);
                letter.Velocity = new Vector2(0.35f, 0.9f);
                letter.Set(0.9f + i * 0.2f, 0.45f, 0.7f + i * 0.25f);
            }
            for (int i = 0; i < 5; i++)
            {
                Bit star = Add(art.fxStar, at, Gold, BitOrder);
                star.Velocity = Direction(i / 5f + 0.05f) * 3f;
                star.Spin = 200f;
                star.Drag = 3f;
                star.Set(0.55f, 0.65f, 0.1f);
            }
        }

        // A building gets cut.
        public void CityTorn(Vector2 at)
        {
            // First one bright line across the roof, then the paper comes up through it.
            Bit cut = Add(art.fxGlint, at, Color.white, StarOrder);
            cut.Picture.transform.rotation = Quaternion.Euler(0f, 0f, 90f + Random.Range(-14f, 14f));
            cut.Set(0.18f, 0.7f, 1.5f);
            Bit slash = Star(art.fxSting, at, 0.6f, 1.5f, 0.28f);
            slash.Wait(0.05f);
            for (int i = 0; i < 9; i++) Strip(at + Vector2.right * Random.Range(-0.6f, 0.6f), Party[i % Party.Length], new Vector2(Random.Range(-3f, 3f), Random.Range(3.5f, 7f)));
            for (int i = 0; i < 10; i++) Scatter(at, Party[i % Party.Length], 1, 6.5f);
            for (int i = 0; i < 5; i++) Puff(at + new Vector2(Random.Range(-0.6f, 0.6f), 0f), new Vector2(Random.Range(-1.6f, 1.6f), Random.Range(0.4f, 1.6f)), Cream, 0.9f);
        }

        public void Sting(Vector2 at)
        {
            Star(art.fxSting, at, 0.5f, 1.5f, 0.26f);
            Scatter(at, Red, 7, 5f);
        }

        public void Stick(Vector2 at)
        {
            for (int i = 0; i < 3; i++)
            {
                Bit star = Add(art.fxStar, at, Cream, 21);
                star.Velocity = Direction(i / 3f + Random.value * 0.3f) * 2f;
                star.Drag = 4f;
                star.Set(0.3f, 0.35f, 0.05f);
            }
        }

        public void Thrown(Vector2 at)
        {
            Puff(at, new Vector2(-1.2f, 0.4f), Cream, 0.45f);
            Puff(at, new Vector2(1.2f, 0.4f), Cream, 0.45f);
        }

        // A small scrap that is drawn to the magnet while it pulls.
        public void Pull(Transform magnet, Vector2 center, float reach)
        {
            Bit dot = Add(art.fxBits[Random.Range(0, art.fxBits.Length)], center + Direction(Random.value) * reach, Blue, 7);
            dot.Goal = magnet;
            dot.GoalOffset = center - (Vector2)magnet.position;
            dot.Spin = 360f;
            dot.Set(0.42f, 1.5f, 0.4f);
        }

        // Stars that keep circling above a stunned magnet.
        public void Dizzy(Vector2 at)
        {
            float turn = Time.time * 1.1f;
            for (int i = 0; i < 3; i++)
            {
                Vector2 side = Direction(turn + i / 3f);
                Bit star = Add(art.fxStar, at + new Vector2(side.x * 0.8f, side.y * 0.25f), Gold, side.y > 0f ? 19 : 22);
                star.Set(0.12f, 0.6f, 0.45f);
            }
        }

        // A swing throw lands: much bigger than a normal hit.
        public void SwingHit(Vector2 at)
        {
            Layers(at, 1.25f);
            Glint(at, 1.8f);
            for (int i = 0; i < 10; i++)
            {
                Bit star = Add(art.fxStar, at, Gold, BitOrder);
                star.Velocity = Direction(i / 10f) * 7f;
                star.Spin = 260f;
                star.Drag = 3f;
                star.Set(0.5f, 0.9f, 0.2f);
            }
        }

        // A pale copy of the magnet that stays behind for a moment.
        public void Ghost(Sprite picture, Vector2 at)
        {
            Add(picture, at, new Color(1f, 1f, 1f, 0.3f), 9).Set(0.22f, 1f, 0.95f);
        }

        // Magic ammo appears, or it is used up and gone.
        public void Sparkle(Vector2 at)
        {
            Puff(at, Vector2.zero, Cream, 1.3f);
            for (int i = 0; i < 8; i++)
            {
                Bit star = Add(art.fxStar, at, i % 2 == 0 ? Gold : Blue, StarOrder);
                star.Velocity = Direction(i / 8f) * 3.6f;
                star.Spin = 220f;
                star.Drag = 3f;
                star.Set(0.55f, 0.75f, 0.1f);
            }
        }

        // A paper person is safe on a roof.
        public void Saved(Vector2 at)
        {
            for (int i = 0; i < 14; i++) Scatter(at, Party[i % Party.Length], 1, 5.5f);
            Sparkle(at);
        }

        // One sleepy letter, for hostiles that heard the bell.
        public void Drowsy(Vector2 at)
        {
            Bit letter = Add(art.fxZ, at + new Vector2(0.3f, 0.35f), Color.white, StarOrder);
            letter.Velocity = new Vector2(0.3f, 0.7f);
            letter.Set(0.8f, 0.4f, 0.8f);
        }

        // The fan: a white streak from one wall to the other. side: 1 blows to the right.
        public void Wind(float side)
        {
            var at = new Vector2(-side * PlayArea.HalfWidth * Random.Range(0.2f, 1f), Random.Range(-0.45f, 0.8f) * PlayArea.HalfHeight);
            Bit streak = Add(art.fxArc, at, Streak, BitOrder - 1);
            streak.Velocity = new Vector2(side * Random.Range(7f, 11f), Random.Range(-0.4f, 0.4f));
            streak.Set(0.5f, Random.Range(0.5f, 0.9f), 1.1f);
        }

        // A warm cloud that rises from the roofs.
        // The rake drags dust over the roofs.
        public void Dust(Vector2 at, float side)
        {
            Puff(at, new Vector2(side * 3f, 0.5f), Cream, 0.6f);
            Drift(at, Lilac, new Vector2(side * 3.4f, Random.Range(0.3f, 1.2f)));
        }

        public void Steam(Vector2 at)
        {
            Bit cloud = Add(art.fxPuff, at, Cloud, BitOrder - 1);
            cloud.Velocity = new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(3f, 5f));
            cloud.Spin = Random.Range(-40f, 40f);
            cloud.Set(1.7f, 0.6f, 2.1f);
        }

        // Super mode: a hostile flies off in a burst of paper.
        public void Burst(Vector2 at, int count)
        {
            Star(art.fxPow, at, 0.5f, 1.4f, 0.26f);
            for (int i = 0; i < count; i++) Scatter(at, Party[i % Party.Length], 1, 8f);
        }

        public void PartyDot(Vector2 at)
        {
            Add(art.dot, at, Party[Random.Range(0, Party.Length)], 5).Set(0.5f, 1.1f, 0.3f);
        }

        public void Pulse(Vector2 at)
        {
            for (int i = 0; i < 26; i++)
            {
                Bit star = Add(i % 2 == 0 ? art.fxStar : art.fxBits[i % art.fxBits.Length], at, i % 2 == 0 ? Gold : Blue, BitOrder);
                star.Velocity = Direction(i / 26f) * Random.Range(7f, 11f);
                star.Spin = 300f;
                star.Drag = 1.6f;
                star.Set(0.8f, 0.9f, 0.2f);
            }
            Glint(at, 2f);
            // Pieces of the magnetic field fly out, one round after the other.
            for (int i = 0; i < 12; i++)
            {
                Vector2 way = Direction((i + i / 4 * 0.33f) / 4f);
                Bit arc = Add(art.fxArc, at + way * 0.8f, i / 4 == 1 ? Gold : Blue, BitOrder);
                arc.Picture.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg - 90f);
                arc.Velocity = way * 9f;
                arc.Drag = 1.2f;
                arc.Set(0.5f, 0.5f, 2.2f);
                arc.Wait(i / 4 * 0.09f);
            }
            for (int i = 0; i < 8; i++) Drift(at + Direction(i / 8f) * 2.4f, Party[i % Party.Length], Direction(i / 8f) * 4f + Vector2.up * 3f);
        }

        // It rains paper for a while after a win.
        public void Celebrate(float seconds)
        {
            confettiLeft = seconds;
        }

        // Four paper stars on top of each other: dark, orange, yellow and cream. The small ones are gone first.
        private void Layers(Vector2 at, float size)
        {
            Layer(at, Ink, size * 1.75f, 0.36f, 0f, -1);
            Layer(at, Orange, size * 1.5f, 0.34f, 0.015f, 0);
            Layer(at, Gold, size * 1.1f, 0.28f, 0.03f, 1);
            Layer(at, Cream, size * 0.62f, 0.2f, 0.03f, 2);
        }

        private void Layer(Vector2 at, Color color, float size, float life, float delay, int order)
        {
            Bit star = Add(art.fxBurst, at, color, StarOrder + order);
            star.Picture.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            star.IsPop = true;
            star.Set(life, size * 0.35f, size);
            star.Wait(delay);
        }

        // Light on metal, for the moment of contact.
        public void Glint(Vector2 at, float size)
        {
            Bit glint = Add(art.fxGlint, at, Color.white, StarOrder + 3);
            glint.Picture.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
            glint.Set(GlintLife, size, size * 0.4f);
        }

        // A torn strip that shoots up and then sails down like paper does.
        private void Strip(Vector2 at, Color color, Vector2 velocity)
        {
            Bit strip = Add(art.fxStrip, at, Color.Lerp(color, Color.white, Random.value * 0.3f), BitOrder);
            Sail(strip, velocity, Random.Range(0.9f, 1.4f), Random.Range(0.7f, 1.15f));
        }

        private void Drift(Vector2 at, Color color, Vector2 velocity)
        {
            Bit bit = Add(art.fxBits[Random.Range(0, art.fxBits.Length)], at, Color.Lerp(color, Color.white, Random.value * 0.3f), BitOrder);
            Sail(bit, velocity, Random.Range(0.8f, 1.3f), Random.Range(0.8f, 1.2f));
        }

        private static void Sail(Bit paper, Vector2 velocity, float life, float size)
        {
            paper.Velocity = velocity;
            paper.Spin = Random.Range(-160f, 160f);
            paper.Gravity = StripGravity;
            paper.Drag = 2.4f;
            paper.IsSailing = true;
            paper.Set(life, size, size);
        }

        private Bit Star(Sprite picture, Vector2 at, float from, float to, float life)
        {
            Bit star = Add(picture, at, Color.white, StarOrder);
            star.Picture.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
            star.Set(life, from, to);
            star.IsPop = true;
            return star;
        }

        private void Scatter(Vector2 at, Color color, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                Bit bit = Add(art.fxBits[Random.Range(0, art.fxBits.Length)], at, Color.Lerp(color, Color.white, Random.value * 0.25f), BitOrder);
                bit.Velocity = Direction(Random.value) * Random.Range(speed * 0.4f, speed) + Vector2.up * 1.5f;
                bit.Spin = Random.Range(-600f, 600f);
                bit.Gravity = BitGravity;
                float size = Random.Range(0.7f, 1.2f);
                bit.Set(Random.Range(0.45f, 0.8f), size, size * 0.5f);
            }
        }

        private void Puff(Vector2 at, Vector2 velocity, Color color, float size)
        {
            Bit puff = Add(art.fxPuff, at, color, BitOrder - 1);
            puff.Velocity = velocity;
            puff.Drag = 3f;
            puff.Set(0.45f, size * 0.4f, size);
        }

        private static Vector2 Direction(float turn)
        {
            float angle = turn * Mathf.PI * 2f;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }

        private Bit Add(Sprite sprite, Vector2 at, Color color, int order)
        {
            Bit bit = spare.Count > 0 ? spare.Pop() : new Bit(shapes.Picture(transform, "Bit", sprite, at, order));
            bit.Reset(sprite, at, color, order);
            active.Add(bit);
            return bit;
        }

        private void Update()
        {
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Bit bit = active[i];
                if (bit.Move(Time.deltaTime)) continue;
                bit.Picture.enabled = false;
                spare.Push(bit);
                active[i] = active[active.Count - 1];
                active.RemoveAt(active.Count - 1);
            }
            RainConfetti();
        }

        private void RainConfetti()
        {
            confettiLeft -= Time.deltaTime;
            if (confettiLeft <= 0f || Time.time < nextConfettiAt) return;
            nextConfettiAt = Time.time + ConfettiGap;
            var top = new Vector2(Random.Range(-PlayArea.HalfWidth, PlayArea.HalfWidth), PlayArea.HalfHeight + 0.5f);
            Bit bit = Add(art.fxBits[Random.Range(0, art.fxBits.Length)], top, Party[Random.Range(0, Party.Length)], ConfettiOrder);
            bit.Velocity = new Vector2(Random.Range(-1f, 1f), Random.Range(-4f, -1.5f));
            bit.Spin = Random.Range(-400f, 400f);
            bit.Gravity = ConfettiGravity;
            bit.Set(3f, 1.2f, 1.2f);
        }

        // One moving picture. It fades out in the last third of its life.
        private sealed class Bit
        {
            public readonly SpriteRenderer Picture;
            public Vector2 Velocity;
            public float Spin;
            public float Gravity;
            public float Drag;
            public Transform Goal;
            public Vector2 GoalOffset;
            // Grows fast and then shrinks away, instead of fading.
            public bool IsPop;
            // Turns over and swings from side to side on its way down.
            public bool IsSailing;

            private const float PopPeak = 0.45f;
            private const float FlipSpeed = 11f;
            private const float SwingSpeed = 6f;
            private const float SwingWidth = 1.3f;

            private Vector2 start;
            private Color color;
            private float life;
            private float age;
            private float fromSize;
            private float toSize;

            public Bit(SpriteRenderer picture)
            {
                Picture = picture;
            }

            public void Reset(Sprite sprite, Vector2 at, Color tint, int order)
            {
                Picture.sprite = sprite;
                Picture.enabled = true;
                Picture.sortingOrder = order;
                Picture.color = tint;
                Picture.transform.SetPositionAndRotation(at, Quaternion.identity);
                start = at;
                color = tint;
                age = 0f;
                Velocity = Vector2.zero;
                Spin = 0f;
                Gravity = 0f;
                Drag = 0f;
                Goal = null;
                IsPop = false;
                IsSailing = false;
            }

            public void Set(float seconds, float from, float to)
            {
                life = seconds;
                fromSize = from;
                toSize = to;
                Picture.transform.localScale = Vector3.one * from;
            }

            // Comes a little later than the rest of the effect. Call it after Set.
            public void Wait(float seconds)
            {
                age = -seconds;
                Picture.enabled = seconds <= 0f;
            }

            // Returns false when its time is over.
            public bool Move(float deltaTime)
            {
                age += deltaTime;
                if (age < 0f) return true;
                Picture.enabled = true;
                float progress = age / life;
                if (progress >= 1f) return false;

                Transform place = Picture.transform;
                Velocity += Vector2.down * (Gravity * deltaTime);
                Velocity *= Mathf.Exp(-Drag * deltaTime);
                if (Goal != null) place.position = Vector2.Lerp(start, (Vector2)Goal.position + GoalOffset, progress * progress);
                else place.position += (Vector3)(Velocity * deltaTime);
                place.Rotate(0f, 0f, Spin * deltaTime);
                if (IsPop)
                {
                    float grow = Mathf.Min(1f, progress / PopPeak);
                    float shrink = Mathf.Clamp01((1f - progress) / (1f - PopPeak));
                    place.localScale = Vector3.one * (Mathf.Lerp(fromSize, toSize, grow) * shrink);
                    return true;
                }
                float eased = 1f - (1f - progress) * (1f - progress);
                float size = Mathf.Lerp(fromSize, toSize, eased);
                place.localScale = Vector3.one * size;
                if (IsSailing)
                {
                    place.position += Vector3.right * (Mathf.Cos(age * SwingSpeed + Spin) * SwingWidth * deltaTime);
                    place.localScale = new Vector3(size * Mathf.Cos(age * FlipSpeed + Spin), size, 1f);
                }
                Picture.color = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01((1f - progress) * 3f));
                return true;
            }
        }
    }
}

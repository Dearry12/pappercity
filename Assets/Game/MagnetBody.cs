using UnityEngine;

namespace PaperCityPanic.Game
{
    // Pull: metal comes in. Strain: the poles are full. Shout: a throw. Happy: a hostile just fell asleep.
    // Scared: a sharp point is close. Empty: no metal left.
    public enum MagnetMood { Normal, Pull, Strain, Shout, Happy, Scared, Empty, Hurt, Stunned }

    // How the magnet looks: a face for every mood, blinking, breathing, a tilt while moving,
    // a squash when it throws or catches something, a hop when it is happy, and a shiver when it is scared or full.
    public sealed class MagnetBody : MonoBehaviour
    {
        private const float TiltPerSpeed = 0.9f;
        private const float MaxTilt = 14f;
        private const float Follow = 14f;
        private const float SafeBlinkSpeed = 18f;
        private const float EyesClosedTime = 0.13f;
        private const float MinEyesOpenTime = 1.6f;
        private const float MaxEyesOpenTime = 3.8f;
        private const float BreathSpeed = 3.2f;
        private const float BreathSize = 0.025f;
        private const float HopSpeed = 13f;
        private const float HopHeight = 0.2f;
        private const float ShiverSpeed = 55f;
        private const float JumpTime = 0.45f;
        private const float JumpSize = 0.5f;
        private const float ShiverSize = 0.035f;

        private MagnetLook look;
        private SpriteRenderer picture;
        private MagnetMood mood;
        private Vector3 lastPosition;
        private float tilt;
        private float kick;
        private float moodAge;
        private float nextBlinkAt;
        private float jumpAge = JumpTime;

        public Sprite Picture => picture.sprite;

        public static MagnetBody Create(Transform magnet, MagnetLook look, Shapes shapes)
        {
            SpriteRenderer picture = shapes.Picture(magnet, "Body", look.normal, Vector2.zero, 20);
            var body = picture.gameObject.AddComponent<MagnetBody>();
            body.look = look;
            body.picture = picture;
            body.lastPosition = magnet.position;
            return body;
        }

        public void Show(MagnetMood newMood, bool isBlinking)
        {
            if (newMood != mood) moodAge = 0f;
            mood = newMood;
            picture.sprite = SpriteOf(mood);
            bool isFaded = isBlinking && Mathf.Repeat(Time.time * SafeBlinkSpeed, 2f) < 1f;
            picture.color = isFaded ? new Color(1f, 1f, 1f, 0.35f) : Color.white;
        }

        // A positive amount squashes the magnet, a negative one stretches it.
        public void Kick(float amount)
        {
            kick = amount;
        }

        // The big jump at the start of Super mode. It runs in real time, because the game slows down then.
        public void Jump()
        {
            jumpAge = 0f;
        }

        private Sprite SpriteOf(MagnetMood shown)
        {
            switch (shown)
            {
                case MagnetMood.Pull: return look.pull;
                case MagnetMood.Strain: return look.strain;
                case MagnetMood.Shout: return look.shout;
                case MagnetMood.Happy: return look.happy;
                case MagnetMood.Scared: return look.scared;
                case MagnetMood.Empty: return look.empty;
                case MagnetMood.Hurt: return look.hurt;
                case MagnetMood.Stunned: return look.stunned;
                default: return AreEyesClosed() ? look.blink : look.normal;
            }
        }

        private bool AreEyesClosed()
        {
            if (Time.time > nextBlinkAt + EyesClosedTime) nextBlinkAt = Time.time + Random.Range(MinEyesOpenTime, MaxEyesOpenTime);
            return Time.time >= nextBlinkAt;
        }

        private void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            moodAge += Time.deltaTime;
            float speed = (transform.parent.position.x - lastPosition.x) / Time.deltaTime;
            lastPosition = transform.parent.position;
            float blend = 1f - Mathf.Exp(-Follow * Time.deltaTime);
            tilt = Mathf.Lerp(tilt, Mathf.Clamp(-speed * TiltPerSpeed, -MaxTilt, MaxTilt), blend);
            kick = Mathf.Lerp(kick, 0f, blend);

            float squash = kick + Mathf.Sin(Time.time * BreathSpeed) * BreathSize;
            float hop = mood == MagnetMood.Happy ? Mathf.Abs(Mathf.Sin(moodAge * HopSpeed)) * HopHeight : 0f;
            bool isShivering = mood == MagnetMood.Scared || mood == MagnetMood.Strain;
            float shiver = isShivering ? Mathf.Sin(Time.time * ShiverSpeed) * ShiverSize : 0f;
            transform.localPosition = new Vector3(shiver, hop, 0f);
            transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            jumpAge = Mathf.Min(JumpTime, jumpAge + Time.unscaledDeltaTime);
            float jump = 1f + JumpSize * Mathf.Sin(jumpAge / JumpTime * Mathf.PI);
            transform.localScale = new Vector3(1f + squash, 1f - squash, 1f) * jump;
        }
    }
}

using UnityEngine;

namespace PaperCityPanic.Game
{
    // A paper band that came off: it flutters away and fades.
    public sealed class TornBand : MonoBehaviour
    {
        private const float Duration = 0.7f;
        private const float Gravity = 9f;
        private const float MaxSideSpeed = 3f;
        private const float UpSpeed = 3.5f;
        private const float MaxSpin = 420f;

        private SpriteRenderer picture;
        private Vector2 velocity;
        private float spin;
        private float age;

        public static void Release(SpriteRenderer band)
        {
            band.transform.SetParent(null, true);
            var torn = band.gameObject.AddComponent<TornBand>();
            torn.picture = band;
            torn.velocity = new Vector2(Random.Range(-MaxSideSpeed, MaxSideSpeed), UpSpeed);
            torn.spin = Random.Range(-MaxSpin, MaxSpin);
        }

        private void Update()
        {
            age += Time.deltaTime;
            velocity.y -= Gravity * Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            transform.Rotate(0f, 0f, spin * Time.deltaTime);
            picture.color = new Color(1f, 1f, 1f, 1f - age / Duration);
            if (age >= Duration) Destroy(gameObject);
        }
    }
}

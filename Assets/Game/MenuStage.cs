using System.Collections.Generic;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The living picture behind the start menu: the magnet floats above the player's own city with metal circling around it,
    // while the hostiles of the current world peek in from the sides. Tapping the magnet makes it laugh.
    public sealed class MenuStage : MonoBehaviour
    {
        private const int MetalCount = 7;
        private const int PeekerCount = 4;
        private const float MagnetSize = 2.15f * PlayArea.Scale;
        private const float BobSpeed = 1.6f;
        private const float BobHeight = 0.2f * PlayArea.Scale;
        private const float SwayAngle = 5f;
        private const float RaySpeed = 7f;
        private const float RaySize = 1.35f * PlayArea.Scale;
        private const float RayAlpha = 0.2f;
        private const float OrbitSpeed = 0.55f;
        private const float OrbitWidth = 2.75f * PlayArea.Scale;
        private const float OrbitHeight = 0.6f * PlayArea.Scale;
        private const float OrbitRise = 0.95f * PlayArea.Scale;
        private const float MetalSize = 1.25f * PlayArea.Scale;
        private const float PeekSpeed = 0.75f;
        private const float PeekHidden = 7f * PlayArea.Scale;
        private const float PeekDepth = 2.9f * PlayArea.Scale;
        private const float LaughTime = 1.1f;

        private static readonly Vector2 Home = new Vector2(0f, -1f) * PlayArea.Scale;

        private readonly List<SpriteRenderer> metal = new List<SpriteRenderer>();
        private readonly List<Transform> peekers = new List<Transform>();
        private MagnetBody body;
        private PaperEffects effects;
        private Transform magnet;
        private Transform rays;
        private float laughUntil;

        public static MenuStage Create(WorldDefinition world, MagnetLook look, GameArt art, Shapes shapes)
        {
            var stage = new GameObject("Menu stage").AddComponent<MenuStage>();
            stage.Build(world, look, art, shapes);
            return stage;
        }

        private void Build(WorldDefinition world, MagnetLook look, GameArt art, Shapes shapes)
        {
            effects = PaperEffects.Create(art, shapes);
            effects.transform.SetParent(transform, false);
            SpriteRenderer glow = shapes.Picture(transform, "Rays", art.menuRays, Home, -15);
            glow.color = new Color(1f, 0.95f, 0.75f, RayAlpha);
            rays = glow.transform;
            rays.localScale = Vector3.one * RaySize;

            magnet = new GameObject("Magnet").transform;
            magnet.SetParent(transform, false);
            magnet.localScale = Vector3.one * MagnetSize;
            body = MagnetBody.Create(magnet, look, shapes);

            var ammo = new List<Sprite>();
            var hostiles = new List<Sprite>();
            foreach (LevelDefinition level in world.levels)
            {
                foreach (LevelDrop drop in level.drops)
                {
                    List<Sprite> list = drop.item.IsHostile ? hostiles : ammo;
                    foreach (Sprite picture in drop.item.pictures)
                    {
                        if (!list.Contains(picture)) list.Add(picture);
                    }
                }
            }
            for (int i = 0; i < MetalCount; i++)
            {
                SpriteRenderer piece = shapes.Picture(transform, "Metal", ammo[i % ammo.Count], Home, 21);
                piece.transform.localScale = Vector3.one * MetalSize;
                metal.Add(piece);
            }
            for (int i = 0; i < PeekerCount; i++)
            {
                Transform peeker = shapes.Picture(transform, "Peeker", hostiles[i % hostiles.Count], Vector2.zero, 42).transform;
                peeker.localScale = Vector3.one * PlayArea.Scale;
                peekers.Add(peeker);
            }
        }

        public void Laugh()
        {
            laughUntil = Time.time + LaughTime;
            body.Kick(0.3f);
            effects.Pulse(magnet.position);
        }

        private void Update()
        {
            rays.Rotate(0f, 0f, RaySpeed * Time.deltaTime);
            magnet.position = Home + Vector2.up * (Mathf.Sin(Time.time * BobSpeed) * BobHeight);
            magnet.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * BobSpeed * 0.5f) * SwayAngle);
            body.Show(Time.time < laughUntil ? MagnetMood.Happy : MagnetMood.Normal, false);
            MoveMetal();
            MovePeekers();
        }

        // The pieces circle on a flat ring: in front of the magnet on the way right, behind it on the way back.
        private void MoveMetal()
        {
            for (int i = 0; i < metal.Count; i++)
            {
                float turn = Time.time * OrbitSpeed + i * Mathf.PI * 2f / metal.Count;
                bool isInFront = Mathf.Sin(turn) < 0f;
                var place = new Vector2(Mathf.Cos(turn) * OrbitWidth, Mathf.Sin(turn) * OrbitHeight);
                metal[i].transform.position = (Vector2)magnet.position + Vector2.up * OrbitRise + place;
                metal[i].transform.rotation = Quaternion.Euler(0f, 0f, Time.time * 40f + i * 50f);
                metal[i].transform.localScale = Vector3.one * (MetalSize * (isInFront ? 1.1f : 0.8f));
                metal[i].sortingOrder = isInFront ? 23 : 18;
            }
        }

        // Every hostile sneaks up to the box from its side of the screen, waits, and pulls back again.
        private void MovePeekers()
        {
            for (int i = 0; i < peekers.Count; i++)
            {
                float side = i % 2 == 0 ? -1f : 1f;
                float wave = Mathf.Sin(Time.time * PeekSpeed + i * 1.9f);
                float shown = Mathf.Clamp01(wave * 1.6f + 0.45f);
                float x = side * (PeekHidden - PeekDepth * shown);
                peekers[i].position = new Vector2(x, (1.2f - i * 1.5f) * PlayArea.Scale);
                peekers[i].rotation = Quaternion.Euler(0f, 0f, side * (28f + 5f * Mathf.Sin(Time.time * 5f + i)));
            }
        }
    }
}

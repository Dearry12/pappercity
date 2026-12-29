using System;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Where one paper band sits on a hostile. The width is in world units.
    [Serializable]
    public struct BandPlace
    {
        public Vector2 position;
        public float width;
        public float angle;
    }

    // The paper bands wrapped around a tough hostile. They tear off one by one, the last in the list first.
    public sealed class PaperBands
    {
        private const int Order = 11;

        private readonly SpriteRenderer[] bands;
        private readonly int fullHitPoints;
        private int left;

        public PaperBands(Transform hostile, BandPlace[] places, Sprite[] pictures, int hitPoints, Shapes shapes)
        {
            fullHitPoints = hitPoints;
            left = places.Length;
            bands = new SpriteRenderer[left];
            for (int i = 0; i < left; i++)
            {
                Sprite picture = pictures[i % pictures.Length];
                bands[i] = shapes.Picture(hostile, "Band", picture, places[i].position, Order + i);
                bands[i].transform.localRotation = Quaternion.Euler(0f, 0f, places[i].angle);
                bands[i].transform.localScale = Vector3.one * (places[i].width / picture.bounds.size.x);
            }
        }

        // Returns true when at least one band came off.
        public bool Show(int hitPoints)
        {
            int wanted = BandRules.Left(bands.Length, hitPoints, fullHitPoints);
            if (wanted >= left) return false;
            while (left > wanted)
            {
                left--;
                TornBand.Release(bands[left]);
            }
            return true;
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Every picture of the People town, and its music. The lists follow the order of TownGood and ResidentId.
    [CreateAssetMenu(menuName = "Paper City Panic/Town Art")]
    public sealed class TownArt : ScriptableObject
    {
        public Sprite[] goods;
        public Sprite[] residents;

        // Residents who wear a hat for their job, without it, so another hat fits. Empty for everyone else.
        public Sprite[] bareResidents;

        [Header("Screens")]
        public Sprite tabTown;
        public Sprite tabShop;
        public Sprite heart;
        public Sprite heartEmpty;
        public Sprite plot;
        public Sprite bubble;

        [Header("Landscape")]
        public Sprite hill;
        public Sprite fountain;
        public Sprite stage;
        public Sprite balloon;
        public Sprite rainbow;

        [Header("Music")]
        public AudioClip music;
        public AudioClip song;

        public Sprite Of(TownGood good)
        {
            return goods[(int)good];
        }

        public Sprite Of(ResidentId id)
        {
            return residents[(int)id];
        }

        public Sprite BareOf(ResidentId id)
        {
            Sprite bare = bareResidents[(int)id];
            return bare != null ? bare : Of(id);
        }
    }
}

using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Keeps the progress on the device, so nothing is lost when the game closes.
    public static class CampaignStore
    {
        private const string OwnKey = "campaign";
        private const string GuestKey = "campaign_guest";

        // A new player tries the game on this phone, with a progress of their own. The real one stays as it is.
        // It lasts until the game closes.
        public static bool IsGuest { get; private set; }

        private static string Key => IsGuest ? GuestKey : OwnKey;

        // Unity can keep static values between plays.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            IsGuest = false;
        }

        public static void StartGuest()
        {
            IsGuest = true;
            Clear();
        }

        public static void EndGuest()
        {
            Clear();
            IsGuest = false;
        }

        public static Campaign Load()
        {
            return Campaign.FromText(PlayerPrefs.GetString(Key, ""));
        }

        public static void Save(Campaign campaign)
        {
            PlayerPrefs.SetString(Key, campaign.ToText());
            PlayerPrefs.Save();
        }

        public static void Clear()
        {
            PlayerPrefs.DeleteKey(Key);
        }
    }
}

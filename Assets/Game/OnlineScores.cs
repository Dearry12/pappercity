using PaperCityPanic.Core;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace PaperCityPanic.Game
{
    // The records of Endless Panic on Game Center. The game plays the same without it: nothing here waits for an answer.
    // It needs the two leaderboards below in App Store Connect, and a build with Paper City Panic > Online Scores switched on.
    public static class OnlineScores
    {
        private const string ScoreBoard = "com.derrymeiraldy.papercitypanic.score";
        private const string WaveBoard = "com.derrymeiraldy.papercitypanic.wave";

        private static bool hasAsked;

        // Unity can keep static values between plays.
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            hasAsked = false;
        }

        // Asks once. The first time ever, Game Center may show a page of its own, so this waits until the player opens Endless Panic.
        public static void SignIn()
        {
            if (hasAsked) return;
            hasAsked = true;
            PaperCityPanic_SignIn();
        }

        // False on every other device, without a connection, and when the player is not signed in.
        public static bool IsReady => PaperCityPanic_IsSignedIn();

        public static void Send(Campaign campaign)
        {
            if (!IsReady || CampaignStore.IsGuest || campaign.EndlessScore == 0) return;
            PaperCityPanic_SendScore(ScoreBoard, campaign.EndlessScore);
            PaperCityPanic_SendScore(WaveBoard, campaign.EndlessWaves);
        }

        public static void Show()
        {
            PaperCityPanic_ShowScores(ScoreBoard);
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void PaperCityPanic_SignIn();

        [DllImport("__Internal")]
        [return: MarshalAs(UnmanagedType.I1)]
        private static extern bool PaperCityPanic_IsSignedIn();

        [DllImport("__Internal")]
        private static extern void PaperCityPanic_SendScore(string board, int score);

        [DllImport("__Internal")]
        private static extern void PaperCityPanic_ShowScores(string board);
#else
        private static void PaperCityPanic_SignIn()
        {
        }

        private static bool PaperCityPanic_IsSignedIn()
        {
            return false;
        }

        private static void PaperCityPanic_SendScore(string board, int score)
        {
        }

        private static void PaperCityPanic_ShowScores(string board)
        {
        }
#endif
    }
}

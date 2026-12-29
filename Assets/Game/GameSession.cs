using PaperCityPanic.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PaperCityPanic.Game
{
    // Where the player is. Pages of the scrapbook change inside the scene. Everything else loads the scene again,
    // and then this remembers what the fresh scene should show.
    public static class GameSession
    {
        public static GameScreen Screen { get; private set; }

        // The scrapbook of this scene, or null during a round.
        public static Scrapbook Book { get; set; }

        // The page that Back leads to, or null.
        public static GameScreen? BackTarget => ScrapbookRules.BackFrom(Screen, isPreparing);

        // The challenge cards of the round on Hard or Very Hard. They stay for another try.
        public static ChallengeSet Challenge { get; private set; } = ChallengeSet.None;

        // The level and the difficulty the map should open right away, or null.
        private static (int Level, Difficulty Difficulty)? wish;

        // The cards were opened to get ready for a level.
        private static bool isPreparing;

        // The run of Endless Panic that is going on, or null.
        public static EndlessRun Run { get; private set; }

        // Unity can keep static values between plays, so every start goes back to the menu.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            Screen = GameScreen.Menu;
            Run = null;
            Book = null;
            isPreparing = false;
            Challenge = ChallengeSet.None;
            wish = null;
        }

        public static void OpenMenu()
        {
            Show(GameScreen.Menu);
        }

        public static void OpenMap()
        {
            Show(GameScreen.Map);
        }

        // Straight on to picking the challenge cards for this level.
        public static void OpenMapAt(int level, Difficulty difficulty)
        {
            wish = (level, difficulty);
            OpenMap();
        }

        public static bool TakeWish(out int level, out Difficulty difficulty)
        {
            level = wish?.Level ?? 0;
            difficulty = wish?.Difficulty ?? Difficulty.Normal;
            bool hasWish = wish.HasValue;
            wish = null;
            return hasWish;
        }

        public static void OpenMissions()
        {
            Show(GameScreen.Missions);
        }

        public static void OpenAlbum()
        {
            Show(GameScreen.Album);
        }

        public static void OpenTown()
        {
            Show(GameScreen.Town);
        }

        public static void OpenShop()
        {
            Show(GameScreen.Shop);
        }

        public static void OpenCraftTable()
        {
            Show(GameScreen.Craft);
        }

        public static void OpenCards()
        {
            if (Book != null && Screen == GameScreen.Cards) return;
            isPreparing = false;
            Show(GameScreen.Cards);
        }

        // The same page, with a button to start the level and a way back to the map.
        public static void PrepareLevel()
        {
            isPreparing = true;
            Show(GameScreen.Cards);
        }

        public static void GoBack()
        {
            if (BackTarget.HasValue) Show(BackTarget.Value);
        }

        // Loads everything again, for example after the progress is gone.
        public static void Restart()
        {
            Load(GameScreen.Menu);
        }

        // Hard or Very Hard, with the cards the player picked.
        public static void StartChallenge(ChallengeSet challenge)
        {
            Challenge = challenge;
            StartRound();
        }

        public static void StartRound()
        {
            Load(GameScreen.Round);
        }

        public static void OpenEndless()
        {
            Show(GameScreen.EndlessStart);
        }

        public static void StartEndless(EndlessRun run)
        {
            Run = run;
            Load(GameScreen.EndlessWave);
        }

        public static void ContinueEndless()
        {
            Load(GameScreen.EndlessWave);
        }

        public static void OpenTutorial()
        {
            Load(GameScreen.Tutorial);
        }

        // The first start of all goes straight to the tutorial, without showing the menu first.
        public static void StartWithTutorial()
        {
            Screen = GameScreen.Tutorial;
        }

        private static void Show(GameScreen page)
        {
            if (Book == null)
            {
                Load(page);
                return;
            }
            if (Book.IsTurning || page == Screen) return;
            GameScreen old = Screen;
            Screen = page;
            Book.TurnFrom(old);
        }

        private static void Load(GameScreen screen)
        {
            Screen = screen;
            Book = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}

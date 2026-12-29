namespace PaperCityPanic.Core
{
    public enum GameScreen { Menu, Map, Craft, Cards, Round, EndlessStart, EndlessWave, Tutorial, Missions, Town, Shop, Album }

    // The screens outside a round are pages of one scrapbook. This tells where each page lies,
    // which tab it belongs to, and where Back leads.
    public static class ScrapbookRules
    {
        public static bool IsPage(GameScreen screen)
        {
            return PlaceOf(screen) >= 0;
        }

        // A page further on is turned forward, an earlier one is turned back.
        public static bool IsForward(GameScreen from, GameScreen to)
        {
            return PlaceOf(to) > PlaceOf(from);
        }

        // The map, the missions, the album and the start of Endless Panic belong to Home.
        public static GameScreen TabOf(GameScreen page)
        {
            return page == GameScreen.Cards || page == GameScreen.Craft || page == GameScreen.Town || page == GameScreen.Shop ? page : GameScreen.Menu;
        }

        // isPreparing: the cards were opened to get ready for a level, and not with the tab.
        // Null when the page has no way back. The tabs are always in reach, so those pages need none.
        public static GameScreen? BackFrom(GameScreen page, bool isPreparing)
        {
            switch (page)
            {
                case GameScreen.Map:
                case GameScreen.Missions:
                case GameScreen.Album:
                case GameScreen.EndlessStart: return GameScreen.Menu;
                case GameScreen.Cards: return isPreparing ? GameScreen.Map : (GameScreen?)null;
                default: return null;
            }
        }

        private static int PlaceOf(GameScreen screen)
        {
            switch (screen)
            {
                case GameScreen.Cards: return 0;
                case GameScreen.Town: return 1;
                case GameScreen.Menu: return 2;
                case GameScreen.Missions: return 3;
                case GameScreen.Album: return 4;
                case GameScreen.Map: return 5;
                case GameScreen.EndlessStart: return 6;
                case GameScreen.Craft: return 7;
                case GameScreen.Shop: return 8;
                default: return -1;
            }
        }
    }
}

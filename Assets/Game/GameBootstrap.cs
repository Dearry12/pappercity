using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Where the game starts. Opens the scrapbook with the menus, or builds the stage for a round.
    public sealed class GameBootstrap : MonoBehaviour
    {
        private const int TargetFrameRate = 60;

        private static readonly Vector2 MagnetStart = new Vector2(0f, -1.5f) * PlayArea.Scale;

        [SerializeField] private Camera view;
        [SerializeField] private Material spriteMaterial;
        [SerializeField] private GameTuning tuning;
        [SerializeField] private GameArt art;
        [SerializeField] private GameSounds sounds;
        [SerializeField] private WorldDefinition[] worlds;
        [SerializeField] private CraftItem[] craftItems;

        private void Awake()
        {
            Application.targetFrameRate = TargetFrameRate;
            Time.timeScale = 1f;
            GameLayers.Apply();
            Words.Setup(art);

            Campaign campaign = CampaignStore.Load();
            var worldList = new WorldList(worlds);
            if (GameSession.Screen == GameScreen.Menu && campaign.NeedsTutorial) GameSession.StartWithTutorial();
            campaign.Cards.OpenSlots(CardBook.FirstSlots + worldList.BossesBeaten(campaign));
            if (campaign.MissesPrizes)
            {
                campaign.GiveMissedPrizes(worldList.PrizesSoFar(campaign));
                CampaignStore.Save(campaign);
            }
            if (campaign.MissesAlbum)
            {
                campaign.FindTools(worldList.ToolsSoFar(campaign));
                CampaignStore.Save(campaign);
            }
            var shapes = new Shapes(spriteMaterial);
            SoundPlayer player = SoundPlayer.Get(sounds);
            PaperUi ui = PaperUi.Create(art, player);
            var cameraRig = gameObject.AddComponent<CameraRig>();
            cameraRig.Setup(view);
            var crafts = new CraftList(craftItems, campaign, art.magnet);
            var demos = new DemoCards(ui, worldList);
            RoundMode mode = CreateMode(ui, player, campaign, worldList, crafts);
            player.PlayMusic(mode != null ? mode.World.music : sounds.menuMusic);
            if (mode == null)
            {
                GameSession.Book = Scrapbook.Create(gameObject, ui, player, campaign, worldList, crafts, demos, shapes, cameraRig, view, tuning.comboTime);
                return;
            }

            Stage.Build(transform, mode.World, art, shapes);
            Decorations.Create(transform, crafts, shapes);
            RoundController round = StartRound(mode, crafts.Magnet, shapes, player, ui, cameraRig, demos);
            if (GameSession.Screen == GameScreen.Tutorial) TutorialCoach.Create(ui, player, round, GetComponent<CatDropper>(), (TutorialMode)mode, campaign, view);
        }

        // Only the playing screens have a mode.
        private RoundMode CreateMode(PaperUi ui, SoundPlayer player, Campaign campaign, WorldList worldList, CraftList crafts)
        {
            switch (GameSession.Screen)
            {
                case GameScreen.Round: return new CampaignMode(ui, player, campaign, worldList, GameSession.Challenge, tuning.comboTime);
                case GameScreen.EndlessWave: return new EndlessMode(ui, player, campaign, worldList, crafts, GameSession.Run);
                case GameScreen.Tutorial: return new TutorialMode(ui, player, worlds[0], campaign, tuning.comboTime);
                default: return null;
            }
        }

        private RoundController StartRound(RoundMode mode, MagnetLook look, Shapes shapes, SoundPlayer player, PaperUi ui, CameraRig cameraRig, DemoCards demos)
        {
            var cat = gameObject.AddComponent<CatDropper>();
            var supply = gameObject.AddComponent<AmmoSupply>();
            var round = gameObject.AddComponent<RoundController>();
            cat.Setup(mode.Level, round, tuning, art, shapes);
            supply.Setup(mode.Level, round, tuning);
            round.Setup(mode, tuning, shapes, cat, supply, cameraRig, ui, player, demos);
            round.Guide = ThrowGuide.Create(ui, round, view, shapes, mode.IsBeginner, mode.IsLesson);
            Magnet.Create(MagnetStart, round, tuning, mode.Cards, look, shapes, view);
            return round;
        }

        // Right-click this component in the Inspector to start over from the first level.
        [ContextMenu("Clear progress")]
        private void ClearProgress()
        {
            CampaignStore.Clear();
        }
    }
}

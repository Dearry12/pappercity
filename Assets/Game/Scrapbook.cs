using System.Collections;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Everything outside a round is one scrapbook: Home, the map, Upgrade, Craft and the start of Endless Panic are its pages.
    // Only one page exists at a time. A new one is built while a photo of the old one covers the screen, so no scene has to load.
    public sealed class Scrapbook : MonoBehaviour
    {
        private const float NudgeGap = 0.03f;
        private const int MaxNudges = 16;
        private const int TownMusicFrom = 4;

        private PaperUi ui;
        private SoundPlayer sounds;
        private Campaign campaign;
        private WorldList worlds;
        private CraftList crafts;
        private DemoCards demos;
        private Shapes shapes;
        private CameraRig cameraRig;
        private float comboTime;
        private PageGate gate;
        private PageTurner turner;
        private NavigationBar bar;
        private Decorations decorations;
        private WorldDefinition shownWorld;
        private GameObject stage;
        private MenuStage menuStage;

        public static Scrapbook Create(GameObject host, PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds, CraftList crafts, DemoCards demos, Shapes shapes, CameraRig cameraRig, Camera view, float comboTime)
        {
            var book = host.AddComponent<Scrapbook>();
            book.ui = ui;
            book.sounds = sounds;
            book.campaign = campaign;
            book.worlds = worlds;
            book.crafts = crafts;
            book.demos = demos;
            book.shapes = shapes;
            book.cameraRig = cameraRig;
            book.comboTime = comboTime;
            book.gate = ui.Frame.gameObject.AddComponent<PageGate>();
            book.turner = PageTurner.Create(ui.Canvas, view, ui.Art);
            book.bar = NavigationBar.Create(ui, book.HasCardNews, () => crafts.HasNewOffer || TownNews.CanMake(campaign), () => campaign.Missions.HasGift || campaign.Album.HasGift, () => TownNews.HasWish(campaign), () => TownNews.HasNewOffers(campaign));
            book.BuildPage();
            return book;
        }

        public bool IsTurning => gate.IsTurning;

        // Shows GameSession.Screen as the next page.
        public void TurnFrom(GameScreen old)
        {
            StartCoroutine(Turn(ScrapbookRules.IsForward(old, GameSession.Screen)));
        }

        private IEnumerator Turn(bool isForward)
        {
            gate.IsTurning = true;
            ui.CloseDialogs();
            if (GameSettings.HasBigMoves)
            {
                RenderTexture old = null;
                yield return turner.Photograph(photo => old = photo);
                turner.Cover(old);
                bar.LieOnTop(true);
                BuildPage();
                // Two frames, so the new page and the camera have found their places.
                yield return null;
                yield return null;
                RenderTexture next = null;
                if (!isForward)
                {
                    bar.LieOnTop(false);
                    yield return turner.Photograph(photo => next = photo);
                    bar.LieOnTop(true);
                }
                sounds.Play(SoundId.Open);
                yield return turner.Turn(old, next, isForward);
                bar.LieOnTop(false);
                PageTurner.Release(old);
                PageTurner.Release(next);
            }
            else BuildPage();
            gate.IsTurning = false;
            yield return NudgeButtons();
        }

        private void BuildPage()
        {
            foreach (Transform part in ui.Frame)
            {
                if (part != bar.transform) Remove(part.gameObject);
            }
            if (menuStage != null) Remove(menuStage.gameObject);
            menuStage = null;
            cameraRig.ShowAbovePanel(0f);
            MissionDay.Start(campaign, worlds, crafts);
            ShowWorld(worlds.Find(campaign.Current).World);

            switch (GameSession.Screen)
            {
                case GameScreen.Map:
                    MapScreen.Create(ui, sounds, campaign, worlds);
                    break;
                case GameScreen.Missions:
                    MissionScreen.Create(ui, sounds, campaign, worlds, crafts);
                    break;
                case GameScreen.Album:
                    AlbumScreen.Create(ui, sounds, campaign, worlds);
                    ShowDemo(DemoId.Album);
                    break;
                case GameScreen.Town:
                    TownScreen.Create(ui, sounds, campaign);
                    break;
                case GameScreen.Shop:
                    ShopScreen.Create(ui, sounds, campaign);
                    break;
                case GameScreen.Craft when !CraftSwitch.IsCity:
                    TownCraftScreen.Create(ui, sounds, campaign);
                    break;
                case GameScreen.Craft:
                    CraftScreen.Create(ui, sounds, campaign, worlds, crafts, decorations, cameraRig, shapes);
                    break;
                case GameScreen.Cards:
                    CardScreen.Create(ui, sounds, campaign, worlds);
                    break;
                case GameScreen.EndlessStart:
                    EndlessScreen.Create(ui, sounds, campaign, crafts, comboTime);
                    break;
                default:
                    menuStage = MenuStage.Create(shownWorld, crafts.Magnet, ui.Art, shapes);
                    MenuScreen.Create(ui, sounds, menuStage, cameraRig, campaign, worlds, demos);
                    break;
            }
            bar.Show(GameSession.Screen, crafts.Magnet.happy);
            RefreshMusic();
        }

        // The first visit to a new page starts with its demo.
        private void ShowDemo(DemoId demo)
        {
            if (!campaign.Demos.TryShow(demo)) return;
            CampaignStore.Save(campaign);
            demos.Open(demo, true);
        }

        // Builds the same page again, for the two halves of the Craft Table.
        public void Reload()
        {
            if (!IsTurning) BuildPage();
        }

        // The town gets its own music with the fountain, and Lala's song when she gives it.
        public void RefreshMusic()
        {
            Town town = campaign.Town;
            bool hasSong = town.Owns(TownGood.Song);
            if (GameSession.Screen == GameScreen.Town && (hasSong || town.Stage >= TownMusicFrom)) sounds.PlayMusic(hasSong ? ui.Art.town.song : ui.Art.town.music);
            else sounds.PlayMenuMusic();
        }

        // The box and the city stay, unless the player has moved on to another world.
        private void ShowWorld(WorldDefinition world)
        {
            if (shownWorld == world) return;
            if (stage != null) Remove(stage);
            shownWorld = world;
            stage = new GameObject("World");
            Stage.Build(stage.transform, world, ui.Art, shapes);
            decorations = Decorations.Create(stage.transform, crafts, shapes);
        }

        // Unity removes an object at the end of the frame, so it is hidden right away.
        private static void Remove(GameObject part)
        {
            part.SetActive(false);
            Destroy(part);
        }

        // The buttons of a fresh page jump one after the other, as if they were just stuck on.
        private IEnumerator NudgeButtons()
        {
            PaperButton[] buttons = ui.Frame.GetComponentsInChildren<PaperButton>();
            for (int i = 0; i < buttons.Length && i < MaxNudges; i++)
            {
                if (gate.IsTurning) yield break;
                if (buttons[i] != null && !buttons[i].transform.IsChildOf(bar.transform)) buttons[i].Nudge();
                yield return new WaitForSecondsRealtime(NudgeGap);
            }
        }

        private bool HasCardNews()
        {
            return campaign.HasUpgrade(worlds.BossesBeaten(campaign));
        }
    }
}

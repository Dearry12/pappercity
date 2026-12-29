using System.Collections.Generic;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // Leads the player through the tutorial: opens the sheets, sets up every task, and shows the hints and the helping hand.
    public sealed class TutorialCoach : MonoBehaviour
    {
        private const float DropDelay = 0.7f;

        private static readonly Vector2 EasyPlace = new Vector2(1.6f, 2.4f) * PlayArea.Scale;
        private static readonly Vector2 ToughPlace = new Vector2(-1.5f, 2.4f) * PlayArea.Scale;
        private static readonly float[] PracticePlaces = { -1.6f * PlayArea.Scale, 1.7f * PlayArea.Scale, 0f };

        private PaperUi ui;
        private SoundPlayer sounds;
        private RoundController round;
        private CatDropper cat;
        private TutorialMode mode;
        private Campaign campaign;
        private Tutorial tutorial;
        private TutorialHand hand;
        private Dialog dialog;
        private GameObject pointer;
        private TutorialStep shownStep;
        private TutorialPhase shownPhase;
        private bool hasShown;
        private int stings;
        private int cuts;
        private int dropCount;
        private float dropWait;

        public static void Create(PaperUi ui, SoundPlayer sounds, RoundController round, CatDropper cat, TutorialMode mode, Campaign campaign, Camera view)
        {
            var coach = round.gameObject.AddComponent<TutorialCoach>();
            coach.ui = ui;
            coach.sounds = sounds;
            coach.round = round;
            coach.cat = cat;
            coach.mode = mode;
            coach.campaign = campaign;
            coach.tutorial = new Tutorial();
            coach.hand = TutorialHand.Create(ui, round, view);
            round.Hud.AddButton("Skip", mode.Skip);
            round.IsWaiting = true;
        }

        private void Update()
        {
            if (!round.IsPaused) PlayTask();
            if (hasShown && shownStep == tutorial.Step && shownPhase == tutorial.Phase) return;
            hasShown = true;
            shownStep = tutorial.Step;
            shownPhase = tutorial.Phase;
            ShowPhase();
        }

        private void PlayTask()
        {
            if (round.StingCount > stings) tutorial.MagnetWasStung();
            if (round.CutCount > cuts) tutorial.CityWasHit();
            stings = round.StingCount;
            cuts = round.CutCount;
            tutorial.Tick(Time.deltaTime, round.MetalHeld, round.AsleepCount);
            if (tutorial.Phase != TutorialPhase.Try) return;

            FallingItem near = NearestHostile();
            bool isInReach = near != null && round.MagnetReach > 0f && near.DistanceFrom(round.MagnetPosition) <= round.MagnetReach;
            TutorialHint hint = tutorial.Hint(round.MetalHeld, isInReach);
            round.Notice = TutorialText.Hint(hint, tutorial, round.MetalHeld);
            hand.Show(hint, near);
            KeepHostilesComing(near);
        }

        // Every task has a hostile to work on. In the practice, the next one falls when the last one is gone.
        private void KeepHostilesComing(FallingItem near)
        {
            if (tutorial.Step == TutorialStep.PickUp || near != null || cat.PendingHostiles > 0) return;
            dropWait -= Time.deltaTime;
            if (dropWait > 0f) return;
            dropWait = DropDelay;
            if (tutorial.Step == TutorialStep.Practice) cat.DropAt(mode.EasyHostile, PracticePlaces[dropCount++ % PracticePlaces.Length]);
            else if (tutorial.Step == TutorialStep.Shoot) round.Spawn(mode.EasyHostile, EasyPlace, Vector2.zero);
            else round.Spawn(mode.ToughHostile, ToughPlace, Vector2.zero);
        }

        private FallingItem NearestHostile()
        {
            FallingItem nearest = null;
            float best = float.MaxValue;
            foreach (FallingItem item in round.Items)
            {
                if (!item.IsActiveHostile) continue;
                float distance = item.DistanceFrom(round.MagnetPosition);
                if (distance >= best) continue;
                best = distance;
                nearest = item;
            }
            return nearest;
        }

        private void ShowPhase()
        {
            CloseSheets();
            hand.Hide();
            round.Notice = "";
            round.Hud.ShowBanner("");
            round.IsWaiting = tutorial.Phase == TutorialPhase.Explain;
            switch (tutorial.Phase)
            {
                case TutorialPhase.Explain:
                    Explain();
                    break;
                case TutorialPhase.Try:
                    mode.IsFalling = tutorial.Step == TutorialStep.Practice;
                    dropWait = 0f;
                    dropCount = 0;
                    break;
                case TutorialPhase.Praise:
                    sounds.Play(SoundId.Star);
                    round.Notice = TutorialText.Praise(tutorial.Step);
                    break;
            }
        }

        private void Explain()
        {
            switch (tutorial.Step)
            {
                case TutorialStep.Welcome:
                    dialog = TutorialSheets.OpenWelcome(ui, mode, tutorial.Confirm);
                    break;
                case TutorialStep.CatBar:
                    pointer = TutorialSheets.PointAt(ui, round.Hud.CatPlace, TutorialText.CatBar, "Next", tutorial.Confirm);
                    break;
                case TutorialStep.CityBar:
                    pointer = TutorialSheets.PointAt(ui, round.Hud.CityPlace, TutorialText.CityBar, "Got it!", tutorial.Confirm);
                    break;
                case TutorialStep.Ready:
                    int scraps = campaign.FinishTutorial();
                    CampaignStore.Save(campaign);
                    sounds.Play(SoundId.Win);
                    dialog = TutorialSheets.OpenReady(ui, scraps, StartPlaying);
                    break;
                default:
                    dialog = TutorialSheets.OpenLesson(ui, mode, tutorial.Step, tutorial.Confirm);
                    break;
            }
        }

        // A new player goes on to the first level. Someone who came from the help sheet goes back to the menu.
        private void StartPlaying()
        {
            if (campaign.Current == 0 && !campaign.IsCleared(0)) GameSession.StartRound();
            else GameSession.OpenMenu();
        }

        private void CloseSheets()
        {
            dialog.Close();
            dialog = default;
            if (pointer != null) Destroy(pointer);
            pointer = null;
        }
    }
}

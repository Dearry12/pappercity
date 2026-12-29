using System;
using PaperCityPanic.Core;
using UnityEngine;

namespace PaperCityPanic.Game
{
    // The round of the tutorial: no cards, nothing to lose, and hostiles that only move when the lesson wants it.
    public sealed class TutorialMode : RoundMode
    {
        private const float PracticeSpeed = 0.42f;

        private readonly PaperUi ui;
        private readonly SoundPlayer sounds;
        private readonly Campaign campaign;

        // In the tutorial level of the world, the first hostile is the easy one, and the second is the tough one.
        public TutorialMode(PaperUi ui, SoundPlayer sounds, WorldDefinition world, Campaign campaign, float comboTime)
        {
            this.ui = ui;
            this.sounds = sounds;
            this.campaign = campaign;
            World = world;
            Level = world.tutorial;
            Score = new ScoreKeeper(comboTime);
        }

        public override bool IsBeginner => true;
        public override WorldDefinition World { get; }
        public override LevelDefinition Level { get; }
        public override string Title => "";
        public override CardBook Cards { get; } = new CardBook();
        public override CityState City { get; } = new CityState();
        public override ScoreKeeper Score { get; }
        public override int ExtraPower => 0;
        public override float FallScale => IsFalling ? PracticeSpeed : 0f;
        public override float CityDamageScale => 0.5f;
        public override bool IsLesson => true;

        // In the first lessons, hostiles hang still in the air.
        public bool IsFalling { get; set; }

        public ItemDefinition EasyHostile => Hostile(0);
        public ItemDefinition ToughHostile => Hostile(1);
        public ItemDefinition Metal => Array.Find(Level.drops, drop => !drop.item.IsHostile).item;

        private ItemDefinition Hostile(int index)
        {
            return Array.FindAll(Level.drops, drop => drop.item.IsHostile)[index].item;
        }

        public void Skip()
        {
            campaign.SkipTutorial();
            CampaignStore.Save(campaign);
            GameSession.OpenMenu();
        }

        public override Dialog OpenPause(Action onResume)
        {
            var center = new Vector2(0.5f, 0.5f);
            var size = new Vector2(600f, 150f);
            Dialog dialog = ui.OpenDialog("Paused", new Vector2(820f, 980f));
            ui.Button(dialog.Sheet, ui.Art.yellow, "Resume", ui.Art.iconPlay, center, new Vector2(0f, 170f), size, onResume);
            ui.Button(dialog.Sheet, ui.Art.green, "Skip tutorial", null, center, new Vector2(0f, -10f), size, Skip);
            SettingsRow.Add(ui, dialog.Sheet, sounds, -260f);
            return dialog;
        }

        // The tutorial ends with its own sheet, so a round result never comes.
        public override void ShowWon(RoundReport report)
        {
        }

        public override void ShowLost(RoundReport report)
        {
        }
    }
}

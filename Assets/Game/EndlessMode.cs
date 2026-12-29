using System;
using System.Collections.Generic;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // One wave of Endless Panic. The run itself lives on in GameSession while the scene loads again for every wave.
    public sealed class EndlessMode : RoundMode
    {
        private readonly PaperUi ui;
        private readonly SoundPlayer sounds;
        private readonly Campaign campaign;
        private readonly CraftList crafts;
        private readonly EndlessRun run;
        private readonly int wave;
        private readonly int worldIndex;

        public EndlessMode(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds, CraftList crafts, EndlessRun run)
        {
            this.ui = ui;
            this.sounds = sounds;
            this.campaign = campaign;
            this.crafts = crafts;
            this.run = run;
            wave = run.Wave;
            worldIndex = EndlessRules.WorldOf(wave, worlds.PlayableCount);
            World = worlds[worldIndex];
            Level = EndlessLevels.Create(World, wave);
        }

        public override WorldDefinition World { get; }
        public override LevelDefinition Level { get; }
        public override string Title => "Wave " + (wave + 1) + "\n" + EndlessText.Title(wave);
        public override CardBook Cards => run.Cards;
        public override CityState City => run.City;
        public override ScoreKeeper Score => run.Score;
        public override int ExtraPower => run.Power;
        public override float FallScale => run.Cards.FallScale * EndlessRules.FallScale(wave);
        public override float CityDamageScale => EndlessRules.CityDamageScale(wave);
        public override int PulseCharge => run.PulseCharge;
        public override int SuperNeed => SuperMeter.EndlessNeed;
        public override int SuperCharge => run.SuperCharge;
        public override Twist Twist => EndlessRules.TwistOf(wave);
        public override EndlessRun Run => run;
        public override DailyMissions Missions => campaign.Missions;
        public override ToolAlbum Album => campaign.Album;
        public override DemoBook Demos => campaign.Demos;

        public override int HitPointsOf(ItemDefinition item)
        {
            return EndlessRules.HitPoints(item.endlessHitPoints, wave);
        }

        public override Dialog OpenPause(Action onResume)
        {
            return EndlessDialogs.OpenPause(ui, sounds, onResume, EndRun);
        }

        public override void AddScraps(int amount)
        {
            campaign.Take(new Prize(amount, 0));
        }

        public override void Keep()
        {
            CampaignStore.Save(campaign);
        }

        // The record is saved after every wave, so it is safe even when the player closes the game.
        public override void ShowWon(RoundReport report)
        {
            run.PulseCharge = report.PulseCharge;
            run.SuperCharge = report.SuperCharge;
            campaign.AddPeople(worldIndex, report.PeopleSaved);
            run.FinishWave();
            campaign.Missions.CountBest(MissionId.ReachWave, run.Wave + 1);
            campaign.RecordEndless(run.Score.Score, run.Wave);
            CampaignStore.Save(campaign);
            ShowNextChoice();
        }

        // First every gift that was earned, then one skill, then the next wave.
        private void ShowNextChoice()
        {
            if (run.HasGiftWaiting)
            {
                sounds.Play(SoundId.Star);
                Dialog dialog = default;
                dialog = EndlessDialogs.OpenGift(ui, run, gift =>
                {
                    dialog.Close();
                    TakeGift(gift);
                });
                return;
            }
            List<RunSkill> offer = run.OfferSkills(new Random());
            EndlessDialogs.OpenSkills(ui, run, offer, TakeSkill);
        }

        private void TakeGift(Gift gift)
        {
            sounds.Play(SoundId.PulseReady);
            run.Open(gift);
            if (gift == Gift.FullPulse) run.PulseCharge = int.MaxValue;
            ShowNextChoice();
        }

        private void TakeSkill(RunSkill skill)
        {
            sounds.Play(SoundId.Sticker);
            run.Take(skill);
            GameSession.ContinueEndless();
        }

        public override void ShowLost(RoundReport report)
        {
            campaign.AddPeople(worldIndex, report.PeopleSaved);
            EndRun();
        }

        private void EndRun()
        {
            int score = run.Score.Score;
            int scraps = EndlessRules.Scraps(run.Wave, score);
            campaign.AddScraps(scraps);
            campaign.RecordEndless(score, run.Wave);
            List<CraftItem> prizes = crafts.TakePrizes();
            CampaignStore.Save(campaign);
            OnlineScores.Send(campaign);
            if (score > run.ScoreToBeat) sounds.Play(SoundId.Win);
            EndlessDialogs.OpenEnd(ui, run, scraps, prizes, campaign.EndlessScore);
        }
    }
}

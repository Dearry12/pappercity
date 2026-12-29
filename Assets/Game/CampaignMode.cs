using System;
using System.Collections.Generic;
using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // A level on the map, played for stars and prizes. On Hard and Very Hard, the challenge cards change the rules.
    public sealed class CampaignMode : RoundMode
    {
        private const int CardChoices = 3;

        private readonly PaperUi ui;
        private readonly SoundPlayer sounds;
        private readonly Campaign campaign;
        private readonly WorldList worlds;
        private readonly LevelPlace place;
        private readonly Difficulty difficulty;
        private readonly float hitPointScale;

        public CampaignMode(PaperUi ui, SoundPlayer sounds, Campaign campaign, WorldList worlds, ChallengeSet picked, float comboTime)
        {
            this.ui = ui;
            this.sounds = sounds;
            this.campaign = campaign;
            this.worlds = worlds;
            place = worlds.Find(campaign.Current);
            difficulty = campaign.Difficulty;
            Challenge = difficulty == Difficulty.Normal ? ChallengeSet.None : picked;
            hitPointScale = DifficultyRules.HitPointScale(difficulty, place.WorldIndex) * Challenge.HitPointScale;
            Level = difficulty == Difficulty.Normal ? place.Level : HardLevels.Create(place, difficulty, Challenge);
            Cards = Challenge.HasOneCard ? campaign.Cards.OnlyFirst() : campaign.Cards;
            Score = new ScoreKeeper(comboTime);
        }

        public override WorldDefinition World => place.World;
        public override LevelDefinition Level { get; }
        public override string Title => place.Name + (difficulty == Difficulty.Normal ? "" : "  " + DifficultyText.Title(difficulty)) + "\n" + place.Level.title;
        public override CardBook Cards { get; }
        public override CityState City { get; } = new CityState();
        public override ScoreKeeper Score { get; }
        public override int ExtraPower => worlds.ExtraPower(campaign);
        public override float FallScale => campaign.HelpScale * Cards.FallScale * Challenge.FallScale;
        public override float CityDamageScale => Challenge.CityDamageScale;
        public override ChallengeSet Challenge { get; }
        public override TipBook Tips => campaign.Tips;
        public override DailyMissions Missions => campaign.Missions;
        private const int BeginnerLevels = 3;

        public override ToolAlbum Album => campaign.Album;
        public override bool IsBeginner => campaign.Unlocked < BeginnerLevels;
        public override DemoBook Demos => campaign.Demos;

        public override int HitPointsOf(ItemDefinition item)
        {
            return DifficultyRules.HitPoints(item.hitPoints, hitPointScale);
        }

        public override void AddScraps(int amount)
        {
            campaign.Take(new Prize(amount, 0));
        }

        public override void Keep()
        {
            CampaignStore.Save(campaign);
        }

        public override void Lose()
        {
            campaign.Lose();
            CampaignStore.Save(campaign);
        }

        public override Dialog OpenPause(Action onResume)
        {
            return PauseScreen.Open(ui, sounds, onResume);
        }

        public override void ShowLost(RoundReport report)
        {
            campaign.AddPeople(place.WorldIndex, report.PeopleSaved);
            CampaignStore.Save(campaign);
            ResultScreen.OpenLost(ui, Score.Score, campaign.Cards.Owned > 0, DifficultyText.PowerAdvice(difficulty, place.WorldIndex, ExtraPower + 1));
        }

        public override void ShowWon(RoundReport report)
        {
            bool isFirstWin = !campaign.IsCleared(campaign.Current, difficulty);
            // A new card only comes with the first win on Normal. Playing a level again is for stars and prizes.
            int choices = isFirstWin && difficulty == Difficulty.Normal ? CardChoices : 0;
            List<CardId> offer = campaign.Cards.Offer(choices, new Random());
            var stars = new LevelStars(City.Integrity, report.WasStunned);
            Prize prize = Prize.ForLevel(difficulty, place.WorldIndex, stars.Count, stars.Scraps(report.Asleep), place.IsBoss, isFirstWin);
            CountMissions(stars, report);
            campaign.Win(stars.Count, 0);
            campaign.Take(prize);
            campaign.AddPeople(place.WorldIndex, report.PeopleSaved);
            campaign.Cards.OpenSlots(CardBook.FirstSlots + worlds.BossesBeaten(campaign));
            if (offer.Count == 0) CampaignStore.Save(campaign);
            var won = new WonRound(stars, prize, report.PeopleSaved, World.people[0], choices > 0 && place.IsBoss);
            ResultScreen.OpenWon(ui, sounds, won, offer, campaign.Cards, PickCard, GoOn);
        }

        private void CountMissions(LevelStars stars, RoundReport report)
        {
            DailyMissions missions = campaign.Missions;
            missions.Count(MissionId.WinLevels);
            if (stars.Count == LevelStars.Max) missions.Count(MissionId.ThreeStars);
            if (difficulty != Difficulty.Normal) missions.Count(MissionId.WinHard);
            if (report.PulsesUsed == 0) missions.Count(MissionId.NoPulseWin);
            if (City.IsWhole) missions.Count(MissionId.WholeCity);
            if (Cards.InUse.Count <= 1) missions.Count(MissionId.OneCardWin);
        }

        private void PickCard(CardId card)
        {
            sounds.Play(SoundId.Sticker);
            campaign.Cards.Add(card);
            CampaignStore.Save(campaign);
            GoOn();
        }

        private void GoOn()
        {
            if (difficulty == Difficulty.Normal) GoToNextLevel();
            else GoToNextChallenge();
        }

        // On to the next level. After a boss, the map shows the new box first.
        // With more cards than slots, the player chooses before the level starts.
        private void GoToNextLevel()
        {
            int next = campaign.Current + 1;
            if (next < worlds.LevelCount) campaign.Select(next);
            CampaignStore.Save(campaign);
            if (place.IsBoss) GameSession.OpenMap();
            else if (campaign.Cards.HasSpare) GameSession.PrepareLevel();
            else GameSession.StartRound();
        }

        // The next level needs new challenge cards, and those are picked on the map.
        private void GoToNextChallenge()
        {
            int next = campaign.Current + 1;
            if (!place.IsBoss && worlds.IsOpen(campaign, next, difficulty)) GameSession.OpenMapAt(next, difficulty);
            else GameSession.OpenMap();
        }
    }
}

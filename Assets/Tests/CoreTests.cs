using System.Collections.Generic;
using NUnit.Framework;

namespace PaperCityPanic.Core.Tests
{
    public class CityStateTests
    {
        [Test]
        public void DamageNeverGoesBelowZero()
        {
            var city = new CityState();
            city.TakeDamage(70f);
            city.TakeDamage(70f);
            Assert.AreEqual(0f, city.Integrity);
            Assert.IsTrue(city.IsDestroyed);
        }
    }

    public class HitRulesTests
    {
        [Test]
        public void LeverTakesDoubleDamageNearEitherEnd()
        {
            Assert.AreEqual(1, HitRules.Damage(1, true, 0.1f));
            Assert.AreEqual(2, HitRules.Damage(1, true, 0.9f));
            Assert.AreEqual(2, HitRules.Damage(1, true, -0.9f));
        }

        [Test]
        public void OtherItemsIgnoreTheHitPosition()
        {
            Assert.AreEqual(3, HitRules.Damage(3, false, 0.9f));
        }
    }

    public class MagnetRulesTests
    {
        [Test]
        public void PullIsStrongestAtTheMagnetAndZeroOutside()
        {
            Assert.AreEqual(1f, MagnetRules.PullStrength(0f, 3f));
            Assert.Greater(MagnetRules.PullStrength(1f, 3f), MagnetRules.PullStrength(2f, 3f));
            Assert.AreEqual(0f, MagnetRules.PullStrength(3f, 3f));
        }

        [Test]
        public void AQuickTapReachesOnlyALittle()
        {
            Assert.AreEqual(0.4f, MagnetRules.ChargedReach(2f, 0.2f, 0f), 0.001f);
            Assert.AreEqual(2f, MagnetRules.ChargedReach(2f, 0.2f, 1.5f), 0.001f);
        }

        [Test]
        public void HeavierLoadIsSlower()
        {
            Assert.AreEqual(20f, MagnetRules.FollowSpeed(20f, 0f, 0.1f));
            Assert.AreEqual(10f, MagnetRules.FollowSpeed(20f, 10f, 0.1f), 0.001f);
        }
    }

    public class VolleyPlannerTests
    {
        [Test]
        public void ThinHostileGetsOneItem()
        {
            List<Throw> plan = VolleyPlanner.Plan(new[] { 1, 1, 1 }, new[] { 1 }, 0);
            Assert.AreEqual(1, plan.Count);
            Assert.AreEqual(1, plan[0].AmmoCount);
            Assert.IsFalse(plan[0].IsBall);
        }

        [Test]
        public void ThickHostileGetsABallOfJustEnough()
        {
            List<Throw> plan = VolleyPlanner.Plan(new[] { 1, 1, 1, 1, 1 }, new[] { 3 }, 0);
            Assert.AreEqual(3, plan[0].AmmoCount);
            Assert.IsTrue(plan[0].IsBall);
            Assert.IsTrue(plan[0].IsEnough);
        }

        [Test]
        public void ACoinReplacesAWholeBall()
        {
            Assert.AreEqual(1, VolleyPlanner.Plan(new[] { 3, 1, 1 }, new[] { 3 }, 0)[0].AmmoCount);
        }

        [Test]
        public void LeftoversGoToTheNextTarget()
        {
            List<Throw> plan = VolleyPlanner.Plan(new[] { 1, 1, 1 }, new[] { 1, 2 }, 0);
            Assert.AreEqual(2, plan.Count);
            Assert.AreEqual(1, plan[1].Target);
            Assert.AreEqual(2, plan[1].AmmoCount);
        }

        [Test]
        public void TooLittleOnlyWounds()
        {
            List<Throw> plan = VolleyPlanner.Plan(new[] { 1, 1 }, new[] { 9, 1 }, 0);
            Assert.AreEqual(1, plan.Count);
            Assert.AreEqual(2, plan[0].AmmoCount);
            Assert.IsFalse(plan[0].IsEnough);
        }

        [Test]
        public void FirstBonusSavesOneItem()
        {
            Assert.AreEqual(2, VolleyPlanner.Plan(new[] { 1, 1, 1 }, new[] { 3 }, 1)[0].AmmoCount);
        }

        [Test]
        public void NothingHappensWithoutTargetsOrAmmo()
        {
            Assert.IsEmpty(VolleyPlanner.Plan(new[] { 1 }, new int[0], 0));
            Assert.IsEmpty(VolleyPlanner.Plan(new int[0], new[] { 1 }, 0));
        }
    }

    public class ClumpLayoutTests
    {
        [Test]
        public void EveryItemHasItsOwnPlace()
        {
            for (int a = 0; a < ClumpLayout.Slots; a++)
            {
                for (int b = a + 1; b < ClumpLayout.Slots; b++)
                {
                    ClumpLayout.Slot(a, out float ax, out float ay, out _);
                    ClumpLayout.Slot(b, out float bx, out float by, out _);
                    double distance = System.Math.Sqrt((ax - bx) * (ax - bx) + (ay - by) * (ay - by));
                    Assert.Greater(distance, 0.15, "Slot " + a + " and " + b);
                }
            }
        }

        [Test]
        public void HoldsTheLargestCapacity()
        {
            var book = new CardBook();
            for (int i = 0; i < 9; i++) book.Add(CardId.ExtraClips);
            Assert.GreaterOrEqual(ClumpLayout.Slots, 6 + book.ExtraCapacity);
        }
    }

    public class MagnetPowerTests
    {
        [Test]
        public void OneTouchCostsOnlyOnePower()
        {
            var power = new MagnetPower(1f, 5f, 3f);
            Assert.IsTrue(power.TryHit());
            Assert.IsFalse(power.TryHit());
            Assert.AreEqual(MagnetPower.Max - 1, power.Current);
            Assert.Less(power.ReachScale, 1f);
        }

        [Test]
        public void RecoversWhenLeftAlone()
        {
            var power = new MagnetPower(1f, 5f, 3f);
            power.TryHit();
            power.Tick(5.1f);
            Assert.AreEqual(MagnetPower.Max, power.Current);
        }

        [Test]
        public void EmptyMeansAShortStunThenBackWithSomePower()
        {
            var power = new MagnetPower(1f, 5f, 3f);
            for (int i = 0; i < MagnetPower.Max; i++)
            {
                Assert.IsTrue(power.TryHit());
                if (!power.IsStunned) power.Tick(1.1f);
            }
            Assert.IsTrue(power.IsStunned);
            Assert.IsFalse(power.TryHit());
            power.Tick(3.1f);
            Assert.IsFalse(power.IsStunned);
            Assert.AreEqual(2, power.Current);
        }
    }

    public class TutorialTests
    {
        private static Tutorial At(TutorialStep step)
        {
            var tutorial = new Tutorial();
            int asleep = 0;
            while (tutorial.Step < step)
            {
                tutorial.Confirm();
                if (tutorial.Phase != TutorialPhase.Try) continue;
                asleep += Tutorial.PracticeHostiles;
                tutorial.Tick(0.1f, Tutorial.MetalNeeded, asleep);
                tutorial.Tick(5f, 0, asleep);
            }
            return tutorial;
        }

        [Test]
        public void NothingHappensUntilTheSheetIsConfirmed()
        {
            var tutorial = new Tutorial();
            tutorial.Tick(60f, 6, 9);
            Assert.AreEqual(TutorialStep.Welcome, tutorial.Step);
            tutorial.Confirm();
            Assert.AreEqual(TutorialStep.PickUp, tutorial.Step);
            Assert.AreEqual(TutorialPhase.Explain, tutorial.Phase);
        }

        [Test]
        public void PickUpNeedsThreePieces()
        {
            Tutorial tutorial = At(TutorialStep.PickUp);
            tutorial.Confirm();
            tutorial.Tick(1f, 2, 0);
            Assert.AreEqual(TutorialPhase.Try, tutorial.Phase);
            tutorial.Tick(1f, 3, 0);
            Assert.AreEqual(TutorialPhase.Praise, tutorial.Phase);
            tutorial.Tick(5f, 3, 0);
            Assert.AreEqual(TutorialStep.Shoot, tutorial.Step);
        }

        [Test]
        public void PracticeCountsOnlyItsOwnHostiles()
        {
            Tutorial tutorial = At(TutorialStep.Practice);
            int before = Tutorial.PracticeHostiles * 3;
            tutorial.Confirm();
            tutorial.Tick(0.1f, 1, before + 2);
            Assert.AreEqual(TutorialPhase.Try, tutorial.Phase);
            tutorial.Tick(0.1f, 1, before + 3);
            Assert.AreEqual(TutorialPhase.Praise, tutorial.Phase);
        }

        [Test]
        public void HintsLeadToTheShot()
        {
            Tutorial tutorial = At(TutorialStep.Tough);
            tutorial.Confirm();
            Assert.AreEqual(TutorialHint.PickUpMore, tutorial.Hint(2, true));
            Assert.AreEqual(TutorialHint.GetCloser, tutorial.Hint(3, false));
            Assert.AreEqual(TutorialHint.LetGo, tutorial.Hint(3, true));
            tutorial.MagnetWasStung();
            Assert.AreEqual(TutorialHint.KeepAway, tutorial.Hint(3, true));
        }

        [Test]
        public void EndsAtReady()
        {
            Tutorial tutorial = At(TutorialStep.Ready);
            tutorial.Confirm();
            Assert.IsTrue(tutorial.IsDone);
        }

        [Test]
        public void OnlyANewPlayerGetsItAndTheScrapsComeOnce()
        {
            var campaign = new Campaign();
            Assert.IsTrue(campaign.NeedsTutorial);
            campaign.SkipTutorial();
            campaign = Campaign.FromText(campaign.ToText());
            Assert.IsFalse(campaign.NeedsTutorial);
            Assert.AreEqual(30, campaign.FinishTutorial());
            campaign = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(0, campaign.FinishTutorial());
            Assert.AreEqual(30, campaign.Scraps);
            Assert.IsFalse(Campaign.FromText("v2|5,3,0,137|1|3,3,3,1,1||").NeedsTutorial);
        }

        [Test]
        public void EveryTipIsShownOnce()
        {
            var campaign = new Campaign();
            Assert.IsTrue(campaign.Tips.TryShow(Tip.Boss));
            campaign = Campaign.FromText(campaign.ToText());
            Assert.IsFalse(campaign.Tips.TryShow(Tip.Boss));
            Assert.IsTrue(campaign.Tips.TryShow(Tip.Stung));
        }
    }

    public class PulseMeterTests
    {
        [Test]
        public void WorksOnlyWhenFull()
        {
            var pulse = new PulseMeter(2);
            pulse.Add();
            Assert.IsFalse(pulse.TryUse());
            pulse.Add();
            Assert.IsTrue(pulse.TryUse());
            Assert.IsFalse(pulse.IsReady);
        }
    }

    public class CardBookTests
    {
        [Test]
        public void OfferHasNoTwinsAndNoFullCards()
        {
            var book = new CardBook();
            book.Add(CardId.Shield);
            for (int seed = 0; seed < 50; seed++)
            {
                List<CardId> offer = book.Offer(3, new System.Random(seed));
                Assert.AreEqual(3, offer.Count);
                Assert.That(offer, Is.Unique);
                Assert.IsFalse(offer.Contains(CardId.Shield));
            }
        }

        [Test]
        public void StackingStopsAtTheLimit()
        {
            var book = new CardBook();
            for (int i = 0; i < 9; i++) book.Add(CardId.ExtraClips);
            Assert.AreEqual(6, book.ExtraCapacity);
        }

        [Test]
        public void ACardWithoutASlotDoesNothing()
        {
            var book = new CardBook();
            book.Add(CardId.BigPull);
            book.Add(CardId.ExtraClips);
            book.Add(CardId.HeavyShot);
            book.Add(CardId.Ricochet);
            Assert.AreEqual(0, book.Bounces);
            Assert.IsTrue(book.HasSpare);
            Assert.IsFalse(book.SetInUse(CardId.Ricochet, true));

            book.SetInUse(CardId.BigPull, false);
            Assert.IsTrue(book.SetInUse(CardId.Ricochet, true));
            Assert.AreEqual(1, book.Bounces);
            Assert.AreEqual(1f, book.ReachScale);
        }

        [Test]
        public void ABossOpensOneMoreSlot()
        {
            var book = new CardBook();
            for (int i = 0; i < CardBook.FirstSlots + 1; i++) book.Add((CardId)i);
            book.OpenSlots(CardBook.FirstSlots + 1);
            Assert.IsTrue(book.SetInUse((CardId)CardBook.FirstSlots, true));
        }

        [Test]
        public void UnownedCardsCannotBeUsed()
        {
            Assert.IsFalse(new CardBook().SetInUse(CardId.Shield, true));
        }

        [Test]
        public void SparksComeFasterWithEveryLevel()
        {
            var book = new CardBook();
            Assert.AreEqual(0, book.HitsPerSpark);
            book.Add(CardId.StaticSpark);
            Assert.AreEqual(5, book.HitsPerSpark);
            book.Add(CardId.StaticSpark);
            Assert.AreEqual(4, book.HitsPerSpark);
        }
    }

    public class IdleWatchTests
    {
        [Test]
        public void SmallMovesDoNotCount()
        {
            var watch = new IdleWatch();
            for (int i = 0; i < 30; i++) watch.Tick(0.1f, i % 2 * 0.5f, 0f);
            Assert.IsTrue(watch.IsIdle);
            watch.Tick(0.1f, 2f, 0f);
            Assert.IsFalse(watch.IsIdle);
        }

        [TestCase(-2f, 1f)]
        [TestCase(2f, -1f)]
        [TestCase(0.1f, -1f)]
        public void TheCatAimsForTheFarSide(float x, float expected)
        {
            Assert.AreEqual(expected, IdleWatch.FarSide(x, -1f));
        }
    }

    public class BandRulesTests
    {
        [TestCase(3, 4, 3)]
        [TestCase(3, 3, 2)]
        [TestCase(3, 1, 0)]
        [TestCase(2, 9, 2)]
        [TestCase(2, 6, 1)]
        [TestCase(2, 0, 0)]
        public void OneBandForEveryShareOfHitPoints(int bands, int hitPoints, int expected)
        {
            Assert.AreEqual(expected, BandRules.Left(bands, hitPoints, bands == 3 ? 4 : 9));
        }
    }

    public class CampaignTests
    {
        [Test]
        public void SurvivesSavingAndLoading()
        {
            var campaign = new Campaign();
            campaign.Win(3, 20);
            campaign.Select(1);
            campaign.Win(2, 10);
            campaign.Select(2);
            campaign.Lose();
            campaign.Cards.Add(CardId.Ricochet);

            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(2, loaded.Unlocked);
            Assert.AreEqual(2, loaded.Current);
            Assert.AreEqual(1, loaded.Losses);
            Assert.AreEqual(30, loaded.Scraps);
            Assert.AreEqual(5, loaded.TotalStars);
            Assert.AreEqual(1, loaded.Cards.Bounces);
        }

        [Test]
        public void UpgradingCostsMoreEveryLevel()
        {
            var campaign = new Campaign();
            campaign.Win(1, 200);
            Assert.IsFalse(campaign.UpgradeCard(CardId.BigPull));
            campaign.Cards.Add(CardId.BigPull);
            Assert.IsTrue(campaign.UpgradeCard(CardId.BigPull));
            Assert.AreEqual(140, campaign.Scraps);
            Assert.IsTrue(campaign.UpgradeCard(CardId.BigPull));
            Assert.AreEqual(20, campaign.Scraps);
            Assert.AreEqual(3, campaign.Cards.Level(CardId.BigPull));
            Assert.IsFalse(campaign.UpgradeCard(CardId.BigPull));
        }

        [Test]
        public void MagnetPowerWaitsForTheNextBoss()
        {
            var campaign = new Campaign();
            campaign.Win(1, 500);
            Assert.IsTrue(campaign.UpgradePower(0));
            Assert.AreEqual(400, campaign.Scraps);
            Assert.IsFalse(campaign.UpgradePower(0));
            Assert.IsTrue(campaign.UpgradePower(1));
            Assert.AreEqual(240, campaign.Scraps);
            Assert.AreEqual(2, Campaign.FromText(campaign.ToText()).PowerBought);
        }

        [Test]
        public void CannotUpgradeWithoutEnoughScraps()
        {
            var campaign = new Campaign();
            campaign.Win(1, 59);
            campaign.Cards.Add(CardId.BigPull);
            Assert.IsFalse(campaign.UpgradeCard(CardId.BigPull));
            Assert.AreEqual(59, campaign.Scraps);
        }

        [Test]
        public void KeepsTheChosenCards()
        {
            var campaign = new Campaign();
            for (int i = 0; i < 5; i++) campaign.Cards.Add((CardId)i);
            campaign.Cards.SetInUse((CardId)0, false);
            campaign.Cards.SetInUse((CardId)4, true);

            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.IsFalse(loaded.Cards.IsInUse((CardId)0));
            Assert.IsTrue(loaded.Cards.IsInUse((CardId)4));
            Assert.AreEqual(1, loaded.Cards.Level((CardId)0));
        }

        // A save with stickers and no chosen cards fills the first slots by itself.
        [Test]
        public void StickersBecomeCardsInUse()
        {
            Campaign campaign = Campaign.FromText("v2|5,0,0,36|1,1,1,3,1,2,1,0|3,1,1,1,1");
            Assert.AreEqual(CardBook.FirstSlots, campaign.Cards.InUse.Count);
            Assert.AreEqual(3, campaign.Cards.Level(CardId.Ricochet));
        }

        [TestCase("")]
        [TestCase(null)]
        [TestCase("broken,badly")]
        [TestCase("v2|what|is|this")]
        public void BrokenSaveStartsOver(string text)
        {
            Campaign campaign = Campaign.FromText(text);
            Assert.AreEqual(0, campaign.Unlocked);
            Assert.AreEqual(0, campaign.TotalStars);
        }

        // A save from before the world map turns its stickers into cards and opens the second world.
        [Test]
        public void OldSaveKeepsItsProgress()
        {
            Campaign campaign = Campaign.FromText("8,2,0,1,1,3,1,1,1,0");
            Assert.AreEqual(5, campaign.Unlocked);
            Assert.AreEqual(5, campaign.Current);
            Assert.AreEqual(5, campaign.TotalStars);
            Assert.AreEqual(3, campaign.Cards.Level(CardId.Ricochet));
            Assert.AreEqual(0, campaign.Cards.Level(CardId.Shield));
        }

        [Test]
        public void ReplayingKeepsTheBestStarsAndOpensNothing()
        {
            var campaign = new Campaign();
            campaign.Win(3, 0);
            campaign.Select(0);
            campaign.Win(1, 0);
            Assert.AreEqual(3, campaign.StarsAt(0));
            Assert.AreEqual(1, campaign.Unlocked);
        }

        [Test]
        public void ClosedLevelsCannotBeSelected()
        {
            var campaign = new Campaign();
            campaign.Select(3);
            Assert.AreEqual(0, campaign.Current);
        }

        [Test]
        public void LosingSlowsHostilesAndWinningResetsIt()
        {
            var campaign = new Campaign();
            campaign.Lose();
            Assert.Less(campaign.FallScale, 1f);
            campaign.Win(1, 0);
            Assert.AreEqual(1f, campaign.FallScale);
        }
    }

    public class CraftBookTests
    {
        private static Campaign WithScraps(int scraps)
        {
            var campaign = new Campaign();
            campaign.Win(1, scraps);
            return campaign;
        }

        [Test]
        public void CraftingCostsScrapsOnce()
        {
            Campaign campaign = WithScraps(100);
            Assert.IsTrue(campaign.Craft("Kite", 70));
            Assert.IsFalse(campaign.Craft("Kite", 10));
            Assert.AreEqual(30, campaign.Scraps);
        }

        [Test]
        public void CannotCraftWithoutEnoughScraps()
        {
            Campaign campaign = WithScraps(20);
            Assert.IsFalse(campaign.Craft("Kite", 70));
            Assert.AreEqual(20, campaign.Scraps);
            Assert.IsFalse(campaign.Crafts.Owns("Kite"));
        }

        [Test]
        public void OnlyOwnedItemsCanBeUsed()
        {
            var crafts = new CraftBook();
            crafts.SetInUse("Kite", true);
            Assert.IsFalse(crafts.IsInUse("Kite"));
        }

        [Test]
        public void SurvivesSavingAndLoading()
        {
            Campaign campaign = WithScraps(200);
            campaign.Craft("Kite", 70);
            campaign.Craft("Flags", 30);
            campaign.Crafts.SetInUse("Flags", true);

            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(100, loaded.Scraps);
            Assert.IsTrue(loaded.Crafts.Owns("Kite"));
            Assert.IsFalse(loaded.Crafts.IsInUse("Kite"));
            Assert.IsTrue(loaded.Crafts.IsInUse("Flags"));
        }

        // Saves from before the Craft Table have no list of crafted things.
        [Test]
        public void SaveWithoutCraftsStillLoads()
        {
            Campaign campaign = Campaign.FromText("v2|5,5,0,40|0,0,0,0,0,0,0,0|1,1,1,1,1");
            Assert.AreEqual(5, campaign.Unlocked);
            Assert.AreEqual(40, campaign.Scraps);
            Assert.AreEqual("", campaign.Crafts.ToText());
        }

        [TestCase("Bad|Name")]
        [TestCase("Bad,Name")]
        [TestCase("")]
        public void NamesThatWouldBreakTheSaveAreRefused(string item)
        {
            Assert.IsFalse(new CraftBook().Add(item));
        }
    }

    public class EndlessRulesTests
    {
        [Test]
        public void EveryFifthWaveIsABossInTheNextWorld()
        {
            Assert.IsFalse(EndlessRules.IsBoss(3));
            Assert.IsTrue(EndlessRules.IsBoss(4));
            Assert.AreEqual(0, EndlessRules.WorldOf(4, 4));
            Assert.AreEqual(1, EndlessRules.WorldOf(5, 4));
            Assert.AreEqual(0, EndlessRules.WorldOf(20, 4));
        }

        [Test]
        public void HostilesOutgrowTheMagnet()
        {
            int early = EndlessRules.HitPoints(10f, 10) - EndlessRules.HitPoints(10f, 9);
            int late = EndlessRules.HitPoints(10f, 30) - EndlessRules.HitPoints(10f, 29);
            Assert.Greater(late, early);
            Assert.LessOrEqual(EndlessRules.FallScale(100), 1.35f);
        }

        [Test]
        public void BossesAndTheFirstWorldHaveNoTwist()
        {
            for (int wave = 0; wave < 40; wave++)
            {
                if (wave < EndlessRules.WavesPerWorld || EndlessRules.IsBoss(wave)) Assert.AreEqual(Twist.None, EndlessRules.TwistOf(wave));
            }
            Assert.AreEqual(Twist.Swarm, EndlessRules.TwistOf(6));
            Assert.AreEqual(Twist.HeavyMetal, EndlessRules.TwistOf(8));
        }

        [Test]
        public void GiftsGetFurtherApart()
        {
            Assert.AreEqual(1500, EndlessRules.GiftScore(0));
            for (int i = 1; i < 10; i++)
            {
                int step = EndlessRules.GiftScore(i) - EndlessRules.GiftScore(i - 1);
                Assert.Greater(EndlessRules.GiftScore(i + 1) - EndlessRules.GiftScore(i), step);
            }
        }
    }

    public class EndlessRunTests
    {
        [Test]
        public void StartsWithOneCardAndNoPower()
        {
            var run = new EndlessRun(CardId.Ricochet, 3f);
            Assert.AreEqual(0, run.Power);
            Assert.AreEqual(1, run.Cards.Bounces);
            Assert.AreEqual(1, run.Cards.Owned);
        }

        [Test]
        public void PowerIsAlwaysOffered()
        {
            var run = new EndlessRun(null, 3f);
            for (int seed = 0; seed < 20; seed++)
            {
                List<RunSkill> skills = run.OfferSkills(new System.Random(seed));
                Assert.AreEqual(3, skills.Count);
                Assert.IsTrue(skills[0].IsPower);
                run.Take(skills[1]);
            }
            Assert.AreEqual(0, run.Power);
        }

        [Test]
        public void AGiftRepairsTheCityAndSetsTheNextGoal()
        {
            var run = new EndlessRun(null, 3f);
            run.City.TakeDamage(60f);
            run.Score.HostileSlept(1600);
            Assert.IsTrue(run.HasGiftWaiting);
            run.Open(Gift.Repair);
            Assert.AreEqual(65f, run.City.Integrity);
            Assert.IsFalse(run.HasGiftWaiting);
        }

        [Test]
        public void GoldenTimeDoublesThePointsForAWhile()
        {
            var run = new EndlessRun(null, 3f);
            run.Open(Gift.GoldenTime);
            run.Score.HostileSlept(10);
            Assert.AreEqual(20, run.Score.Score);
            run.Score.Tick(EndlessRules.GoldenTime + 1f);
            run.Score.HostileSlept(10);
            Assert.AreEqual(30, run.Score.Score);
        }

        [Test]
        public void TheRecordSurvivesSaving()
        {
            var campaign = new Campaign();
            Assert.IsTrue(campaign.RecordEndless(5000, 7));
            Assert.IsFalse(campaign.RecordEndless(4000, 9));
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(5000, loaded.EndlessScore);
            Assert.AreEqual(9, loaded.EndlessWaves);
        }
    }

    public class LevelStarsTests
    {
        [TestCase(100f, false, 3)]
        [TestCase(80f, true, 2)]
        [TestCase(79f, false, 2)]
        [TestCase(10f, true, 1)]
        public void CountsEveryGoal(float integrity, bool wasStunned, int expected)
        {
            Assert.AreEqual(expected, new LevelStars(integrity, wasStunned).Count);
        }
    }

    public class FallRulesTests
    {
        private const float FallSpeed = 2f;

        [Test]
        public void DivesOnlyAfterHanging()
        {
            FallRules.Velocity(FallPattern.Dive, 2.5f, FallSpeed, 0f, 1f, out _, out float waiting);
            FallRules.Velocity(FallPattern.Dive, 2.5f, FallSpeed, FallRules.DiveDelay, 1f, out _, out float diving);
            Assert.Less(waiting, FallSpeed);
            Assert.AreEqual(FallSpeed * 2.5f, diving);
        }

        // Walking sideways must never carry a hostile further than the room it asked for.
        [TestCase(FallPattern.Step, 3f)]
        [TestCase(FallPattern.Sway, 1.6f)]
        public void StaysInsideItsRoom(FallPattern pattern, float amount)
        {
            const float tick = 0.01f;
            float place = 0f;
            for (float age = 0f; age < 12f; age += tick)
            {
                FallRules.Velocity(pattern, amount, FallSpeed, age, 1f, out float sideways, out _);
                place += sideways * tick;
                Assert.LessOrEqual(System.Math.Abs(place), FallRules.SideRoom(pattern, amount) + 0.1f);
            }
        }
    }

    public class ScoreKeeperTests
    {
        [Test]
        public void ComboMultipliesTheNextPoints()
        {
            var score = new ScoreKeeper(2f);
            score.HostileSlept(10);
            score.HostileSlept(10);
            Assert.AreEqual(30, score.Score);
        }

        [Test]
        public void ComboEndsWhenTimeRunsOut()
        {
            var score = new ScoreKeeper(2f);
            score.HostileSlept(10);
            score.Tick(1.9f);
            Assert.AreEqual(1, score.Combo);
            score.Tick(0.2f);
            Assert.AreEqual(0, score.Combo);
        }

        [Test]
        public void MultiplierHasALimit()
        {
            var score = new ScoreKeeper(2f);
            for (int i = 0; i < 15; i++) score.HostileSlept(1);
            Assert.AreEqual(ScoreKeeper.MaxMultiplier, score.Multiplier);
        }
    }

    public class RoundStateTests
    {
        [Test]
        public void WinNeedsATiredCatAndNoHostilesLeft()
        {
            var round = new RoundState(10f, false);
            round.Tick(11f, false, 1);
            Assert.AreEqual(RoundResult.Playing, round.Result);
            round.Tick(0.1f, false, 0);
            Assert.AreEqual(RoundResult.Won, round.Result);
        }

        [Test]
        public void LosingTheCityEndsTheRoundForGood()
        {
            var round = new RoundState(10f, false);
            round.Tick(11f, true, 0);
            round.Tick(1f, false, 0);
            Assert.AreEqual(RoundResult.Lost, round.Result);
        }

        [Test]
        public void PanicHappensOnceInTheMiddle()
        {
            var round = new RoundState(40f, true);
            round.Tick(21f, false, 1);
            Assert.IsFalse(round.IsPanic);
            round.Tick(2f, false, 1);
            Assert.IsTrue(round.IsPanic);
            round.Tick(7f, false, 1);
            Assert.IsFalse(round.IsPanic);
        }
    }

    public class DropPlannerTests
    {
        private static readonly DropPace Pace = new DropPace(1f, 0.5f, 8);

        private static readonly List<DropEntry> Entries = new List<DropEntry>
        {
            new DropEntry(ItemRole.Ammo, 0f, 1f, false),
            new DropEntry(ItemRole.Hostile, 5f, 1f, true)
        };

        [Test]
        public void SameSeedGivesTheSameRound()
        {
            var first = new DropPlanner(Entries, Pace, 7);
            var second = new DropPlanner(Entries, Pace, 7);
            for (int i = 0; i < 50; i++)
            {
                Assert.IsTrue(first.TryPlan(2f, 10f, 0.5f, false, 5, out Drop a));
                Assert.IsTrue(second.TryPlan(2f, 10f, 0.5f, false, 5, out Drop b));
                Assert.AreEqual(a.Entry, b.Entry);
                Assert.AreEqual(a.Position, b.Position);
            }
        }

        [Test]
        public void HostilesWaitForTheirUnlockTime()
        {
            AssertOnlyRole(ItemRole.Ammo, 4.9f, 5);
        }

        [Test]
        public void OnlyHostilesDropWhenTheScreenIsFullOfAmmo()
        {
            AssertOnlyRole(ItemRole.Hostile, 60f, 8);
        }

        [Test]
        public void HeavyHostilesWaitOutThePanic()
        {
            var heavy = new List<DropEntry> { Entries[0], new DropEntry(ItemRole.Hostile, 0f, 9f, false) };
            var planner = new DropPlanner(heavy, Pace, 11);
            for (int i = 0; i < 50; i++)
            {
                planner.TryPlan(2f, 10f, 0.5f, true, 5, out Drop drop);
                Assert.AreEqual(0, drop.Entry);
            }
        }

        [Test]
        public void DropsStayInsideTheBox()
        {
            var planner = new DropPlanner(Entries, Pace, 3);
            for (int i = 0; i < 500; i++)
            {
                planner.TryPlan(2f, 10f, 0.5f, false, 5, out Drop drop);
                Assert.That(drop.Position, Is.InRange(-1f, 1f));
            }
        }

        [Test]
        public void WaitsForTheInterval()
        {
            var planner = new DropPlanner(Entries, Pace, 3);
            Assert.IsTrue(planner.TryPlan(0.1f, 10f, 0f, false, 5, out _));
            Assert.IsFalse(planner.TryPlan(0.9f, 10f, 0f, false, 5, out _));
            Assert.IsTrue(planner.TryPlan(0.2f, 10f, 0f, false, 5, out _));
        }

        private static void AssertOnlyRole(ItemRole role, float elapsed, int ammoInPlay)
        {
            var planner = new DropPlanner(Entries, Pace, 11);
            for (int i = 0; i < 100; i++)
            {
                Assert.IsTrue(planner.TryPlan(2f, elapsed, 0.5f, false, ammoInPlay, out Drop drop));
                Assert.AreEqual(role, Entries[drop.Entry].Role);
            }
        }
    }

    public class ScrapbookRulesTests
    {
        [Test]
        public void OnlyScreensOutsideARoundArePages()
        {
            Assert.IsTrue(ScrapbookRules.IsPage(GameScreen.Menu));
            Assert.IsTrue(ScrapbookRules.IsPage(GameScreen.Cards));
            Assert.IsTrue(ScrapbookRules.IsPage(GameScreen.EndlessStart));
            Assert.IsTrue(ScrapbookRules.IsPage(GameScreen.Missions));
            Assert.IsFalse(ScrapbookRules.IsPage(GameScreen.Round));
            Assert.IsFalse(ScrapbookRules.IsPage(GameScreen.EndlessWave));
            Assert.IsFalse(ScrapbookRules.IsPage(GameScreen.Tutorial));
        }

        [Test]
        public void TabsOnTheRightTurnForwardAndTabsOnTheLeftTurnBack()
        {
            Assert.IsTrue(ScrapbookRules.IsForward(GameScreen.Menu, GameScreen.Craft));
            Assert.IsTrue(ScrapbookRules.IsForward(GameScreen.Cards, GameScreen.Menu));
            Assert.IsTrue(ScrapbookRules.IsForward(GameScreen.Menu, GameScreen.Map));
            Assert.IsFalse(ScrapbookRules.IsForward(GameScreen.Craft, GameScreen.Menu));
            Assert.IsFalse(ScrapbookRules.IsForward(GameScreen.Map, GameScreen.Cards));
        }

        [Test]
        public void TheMapAndEndlessPanicBelongToHome()
        {
            Assert.AreEqual(GameScreen.Menu, ScrapbookRules.TabOf(GameScreen.Map));
            Assert.AreEqual(GameScreen.Menu, ScrapbookRules.TabOf(GameScreen.EndlessStart));
            Assert.AreEqual(GameScreen.Cards, ScrapbookRules.TabOf(GameScreen.Cards));
            Assert.AreEqual(GameScreen.Craft, ScrapbookRules.TabOf(GameScreen.Craft));
        }

        [Test]
        public void BackFromTheCardsLeadsToTheMapOnlyWhenGettingReadyForALevel()
        {
            Assert.AreEqual(GameScreen.Map, ScrapbookRules.BackFrom(GameScreen.Cards, true));
            Assert.IsNull(ScrapbookRules.BackFrom(GameScreen.Cards, false));
        }

        [Test]
        public void BackFromTheOtherPagesNeverSkipsHome()
        {
            Assert.AreEqual(GameScreen.Menu, ScrapbookRules.BackFrom(GameScreen.Map, false));
            Assert.AreEqual(GameScreen.Menu, ScrapbookRules.BackFrom(GameScreen.Missions, false));
            Assert.AreEqual(GameScreen.Menu, ScrapbookRules.BackFrom(GameScreen.EndlessStart, true));
            Assert.IsNull(ScrapbookRules.BackFrom(GameScreen.Craft, false));
            Assert.IsNull(ScrapbookRules.BackFrom(GameScreen.Menu, false));
        }
    }

    public class SwingMeterTests
    {
        private const float Frame = 1f / 60f;

        [Test]
        public void ALongFastMoveMakesTheSwingReady()
        {
            Assert.IsTrue(Move(16f, 0.4f).IsReady);
        }

        [Test]
        public void ASlowMoveDoesNot()
        {
            Assert.IsFalse(Move(6f, 1f).IsReady);
        }

        [Test]
        public void ShakingOnOneSpotFillsNothing()
        {
            var meter = new SwingMeter();
            for (int i = 0; i < 120; i++) meter.Tick(Frame, i % 4 < 2 ? 0.4f : -0.4f, 0f, true);
            Assert.IsFalse(meter.IsReady);
            Assert.AreEqual(0f, meter.Charge, 0.01f);
        }

        [Test]
        public void NothingFillsWithoutMetal()
        {
            var meter = new SwingMeter();
            for (int i = 0; i < 30; i++) meter.Tick(Frame, i * 0.3f, 0f, false);
            Assert.IsFalse(meter.IsReady);
        }

        [Test]
        public void LettingGoALittleLateStillCountsButNotForLong()
        {
            SwingMeter meter = Move(16f, 0.4f);
            for (int i = 0; i < 6; i++) meter.Tick(Frame, 6.4f, 0f, false);
            Assert.IsTrue(meter.IsReady);
            for (int i = 0; i < 30; i++) meter.Tick(Frame, 6.4f, 0f, false);
            Assert.IsFalse(meter.IsReady);
        }

        [Test]
        public void AThrowEndsTheSwing()
        {
            SwingMeter meter = Move(16f, 0.4f);
            meter.Reset();
            Assert.IsFalse(meter.IsReady);
            Assert.AreEqual(0f, meter.Charge);
        }

        private static SwingMeter Move(float speed, float seconds)
        {
            var meter = new SwingMeter();
            for (float time = 0f; time < seconds; time += Frame) meter.Tick(Frame, speed * time, 0f, true);
            return meter;
        }
    }

    public class SuperMeterTests
    {
        [Test]
        public void AFullComboMakesItReady()
        {
            var meter = new SuperMeter(3);
            meter.Add();
            meter.Add();
            Assert.IsFalse(meter.IsReady);
            Assert.IsFalse(meter.TryStart());
            meter.Add();
            Assert.IsTrue(meter.IsReady);
        }

        [Test]
        public void ABrokenComboStartsOverUnlessItWasFull()
        {
            var meter = new SuperMeter(2);
            meter.Add();
            meter.Break();
            Assert.AreEqual(0, meter.Charge);
            meter.Add();
            meter.Add();
            meter.Break();
            Assert.IsTrue(meter.IsReady);
        }

        [Test]
        public void ItLastsSixSecondsAndTellsWhenItEnds()
        {
            var meter = new SuperMeter(1, 1);
            Assert.IsTrue(meter.TryStart());
            Assert.IsFalse(meter.Tick(5.9f));
            Assert.IsTrue(meter.IsActive);
            Assert.IsTrue(meter.Tick(0.2f));
            Assert.IsFalse(meter.IsActive);
            Assert.IsFalse(meter.Tick(0.2f));
        }

        [Test]
        public void HostilesDuringSuperDoNotFillTheNextOne()
        {
            var meter = new SuperMeter(1, 1);
            meter.TryStart();
            meter.Add();
            Assert.AreEqual(0, meter.Charge);
            Assert.IsFalse(meter.IsReady);
        }

        [Test]
        public void ABossLosesOnlyAQuarterInOneSuper()
        {
            int ticks = (int)(SuperMeter.Duration / SuperMeter.BossTick);
            Assert.AreEqual(6, SuperMeter.BossDamage(280));
            Assert.Less(ticks * SuperMeter.BossDamage(280), 280 * 0.3f);
            Assert.AreEqual(1, SuperMeter.BossDamage(1));
        }

        [Test]
        public void SuperGivesTheMagnetItsPowerBack()
        {
            var power = new MagnetPower(0f, 5f, 3f);
            for (int i = 0; i < MagnetPower.Max; i++) power.TryHit();
            Assert.IsTrue(power.IsStunned);
            power.Restore();
            Assert.IsFalse(power.IsStunned);
            Assert.AreEqual(MagnetPower.Max, power.Current);
            power.MakeSafe(1f);
            Assert.IsFalse(power.TryHit());
        }
    }

    public class VisitPlannerTests
    {
        [Test]
        public void EveryVisitComesOnceAndInTime()
        {
            for (int seed = 0; seed < 40; seed++)
            {
                var plan = new VisitPlanner(50f, 3, seed);
                int visits = 0;
                for (float time = 0f; time < 50f; time += 0.1f)
                {
                    if (!plan.TryTake(time)) continue;
                    visits++;
                    Assert.GreaterOrEqual(time, 50f * 0.12f);
                    Assert.LessOrEqual(time, 50f * 0.8f + 0.1f);
                }
                Assert.AreEqual(3, visits);
                Assert.AreEqual(0, plan.Left);
            }
        }

        [Test]
        public void WithoutVisitsNobodyComes()
        {
            Assert.IsFalse(new VisitPlanner(50f, 0, 1).TryTake(49f));
        }
    }

    public class PaperPeopleTests
    {
        [Test]
        public void SavedPeopleAreCountedForEveryWorldAndKept()
        {
            var campaign = new Campaign();
            campaign.AddPeople(2, 3);
            campaign.AddPeople(0, 1);
            campaign.AddPeople(2, 1);
            campaign.AddPeople(1, 0);
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(1, loaded.PeopleFrom(0));
            Assert.AreEqual(0, loaded.PeopleFrom(1));
            Assert.AreEqual(4, loaded.PeopleFrom(2));
            Assert.AreEqual(0, loaded.PeopleFrom(3));
            Assert.AreEqual(5, loaded.TotalPeople);
        }

        [Test]
        public void SavesFromBeforeThePaperPeopleStillWork()
        {
            Campaign campaign = Campaign.FromText("v2|7,7,0,156,0,36569,14,2,23|2,2,2,3,1,2,1,1,0,0,0,0|3,3,3,1,1,3,3|Fireworks,Origami*|0,3,1,4");
            Assert.AreEqual(0, campaign.TotalPeople);
            Assert.AreEqual(156, campaign.Scraps);
            Assert.AreEqual(17, campaign.TotalStars);
        }

        [Test]
        public void ABonusKeepsTheComboAliveButNotLonger()
        {
            var score = new ScoreKeeper(3f);
            score.HostileSlept(10);
            score.Tick(2.5f);
            score.AddBonus(50);
            score.Tick(2.5f);
            Assert.AreEqual(1, score.Combo);
            Assert.AreEqual(60, score.Score);
        }
    }

    public class DifficultyTests
    {
        private static Campaign WithWins(int count)
        {
            var campaign = new Campaign();
            for (int i = 0; i < count; i++)
            {
                campaign.Select(i);
                campaign.Win(2, 0);
            }
            return campaign;
        }

        [Test]
        public void EveryDifficultyHasItsOwnStars()
        {
            Campaign campaign = WithWins(5);
            campaign.Select(1, Difficulty.Hard);
            campaign.Win(3, 0);
            Assert.AreEqual(2, campaign.StarsAt(1));
            Assert.AreEqual(3, campaign.StarsAt(1, Difficulty.Hard));
            Assert.AreEqual(0, campaign.StarsAt(1, Difficulty.VeryHard));
            Assert.AreEqual(13, campaign.TotalStars);
            Assert.AreEqual(5, campaign.Unlocked);
        }

        [Test]
        public void AnotherDifficultyStartsWithoutLosses()
        {
            Campaign campaign = WithWins(5);
            campaign.Select(1);
            campaign.Lose();
            campaign.Select(1);
            Assert.AreEqual(1, campaign.Losses);
            campaign.Select(1, Difficulty.Hard);
            Assert.AreEqual(0, campaign.Losses);
        }

        [Test]
        public void TheSaveKeepsDifficultiesAndTheirStars()
        {
            Campaign campaign = WithWins(5);
            campaign.Select(2, Difficulty.Hard);
            campaign.Win(1, 0);
            campaign.Select(2, Difficulty.VeryHard);
            campaign.Win(3, 0);
            campaign.Lose();
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(Difficulty.VeryHard, loaded.Difficulty);
            Assert.AreEqual(1, loaded.Losses);
            Assert.AreEqual(1, loaded.StarsAt(2, Difficulty.Hard));
            Assert.AreEqual(3, loaded.StarsAt(2, Difficulty.VeryHard));
        }

        [Test]
        public void HarderMeansTougherAndFaster()
        {
            for (int world = 0; world < 4; world++)
            {
                Assert.Greater(DifficultyRules.HitPointScale(Difficulty.Hard, world), 1f);
                Assert.Greater(DifficultyRules.HitPointScale(Difficulty.VeryHard, world), DifficultyRules.HitPointScale(Difficulty.Hard, world));
            }
            Assert.Less(DifficultyRules.IntervalScale(Difficulty.VeryHard), DifficultyRules.IntervalScale(Difficulty.Hard));
            Assert.AreEqual(7, DifficultyRules.HitPoints(7, DifficultyRules.HitPointScale(Difficulty.Normal, 2)));
        }

        [TestCase(Difficulty.Normal, 0, 0)]
        [TestCase(Difficulty.Hard, 1, 3)]
        [TestCase(Difficulty.VeryHard, 2, 4)]
        public void HarderMeansMoreChallengeCards(Difficulty difficulty, int toPick, int offered)
        {
            Assert.AreEqual(toPick, DifficultyRules.CardsToPick(difficulty));
            Assert.AreEqual(offered, DifficultyRules.CardsOffered(difficulty));
        }
    }

    public class ChallengeSetTests
    {
        [Test]
        public void AnOfferHasNoTwinsAndOnlyOneCrowdCard()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                List<ChallengeCard> offer = ChallengeSet.Offer(4, seed);
                Assert.AreEqual(4, new HashSet<ChallengeCard>(offer).Count);
                int crowds = 0;
                foreach (ChallengeCard card in offer) crowds += card == ChallengeCard.Swarm || card == ChallengeCard.ToughOnes || card == ChallengeCard.FullPanic ? 1 : 0;
                Assert.LessOrEqual(crowds, 1);
            }
        }

        [Test]
        public void TheSameSeedShowsTheSameCards()
        {
            CollectionAssert.AreEqual(ChallengeSet.Offer(3, 42), ChallengeSet.Offer(3, 42));
        }

        [Test]
        public void WithoutCardsNothingChanges()
        {
            ChallengeSet none = ChallengeSet.None;
            Assert.AreEqual(1f, none.HitPointScale);
            Assert.AreEqual(1f, none.IntervalScale);
            Assert.AreEqual(1f, none.ReachScale);
            Assert.AreEqual(1f, none.FallScale);
            Assert.AreEqual(1f, none.CityDamageScale);
            Assert.AreEqual(8, none.Capacity(8));
            Assert.IsTrue(none.HasPulse);
        }

        [Test]
        public void TwoCardsWorkTogether()
        {
            var set = new ChallengeSet(new[] { ChallengeCard.LightHands, ChallengeCard.GlassCity });
            Assert.AreEqual(3, set.Capacity(8));
            Assert.AreEqual(2f, set.CityDamageScale);
            Assert.IsTrue(set.HasPulse);
        }

        [Test]
        public void OneCardKeepsTheFirstCardAndItsLevel()
        {
            var cards = new CardBook();
            cards.Add(CardId.HeavyShot);
            cards.Add(CardId.HeavyShot);
            cards.Add(CardId.BigPull);
            CardBook one = cards.OnlyFirst();
            Assert.AreEqual(2, one.FirstShotBonus);
            Assert.AreEqual(1f, one.ReachScale);
            Assert.AreEqual(2, cards.InUse.Count);
            Assert.AreEqual(0, new CardBook().OnlyFirst().InUse.Count);
        }
    }

    public class PrizeTests
    {
        [Test]
        public void HarderLevelsBringMore()
        {
            Prize normal = Prize.ForLevel(Difficulty.Normal, 1, 2, 40, false, true);
            Prize hard = Prize.ForLevel(Difficulty.Hard, 1, 1, 40, false, true);
            Prize veryHard = Prize.ForLevel(Difficulty.VeryHard, 1, 1, 40, false, true);
            Assert.AreEqual(CraftMaterial.Foil, normal.Material);
            CollectionAssert.AreEqual(new[] { 40, 1, 0 }, new[] { normal.Scraps, normal.MaterialCount, normal.Gems });
            CollectionAssert.AreEqual(new[] { 60, 3, 1 }, new[] { hard.Scraps, hard.MaterialCount, hard.Gems });
            CollectionAssert.AreEqual(new[] { 80, 4, 2 }, new[] { veryHard.Scraps, veryHard.MaterialCount, veryHard.Gems });
        }

        [Test]
        public void GemsOnlyComeWithTheFirstWin()
        {
            Assert.AreEqual(2, Prize.ForLevel(Difficulty.Normal, 0, 1, 40, true, true).Gems);
            foreach (Difficulty difficulty in new[] { Difficulty.Normal, Difficulty.Hard, Difficulty.VeryHard })
            {
                Assert.AreEqual(0, Prize.ForLevel(difficulty, 0, 3, 40, true, false).Gems);
            }
        }

        [Test]
        public void ThreeStarsBringOneMoreMaterial()
        {
            Assert.AreEqual(2, Prize.ForLevel(Difficulty.Normal, 0, 3, 40, false, false).MaterialCount);
        }

        [Test]
        public void TheSaveKeepsGemsAndMaterials()
        {
            var campaign = new Campaign();
            campaign.Take(new Prize(10, 3, CraftMaterial.Tape, 4));
            campaign.Take(new Prize(0, 0, CraftMaterial.Cardboard, 1));
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(10, loaded.Scraps);
            Assert.AreEqual(3, loaded.Wallet.Gems);
            Assert.AreEqual(4, loaded.Wallet.Count(CraftMaterial.Tape));
            Assert.AreEqual(1, loaded.Wallet.Count(CraftMaterial.Cardboard));
            Assert.IsFalse(loaded.MissesPrizes);
        }

        [Test]
        public void OldSavesGetTheirPrizesOnce()
        {
            Campaign campaign = Campaign.FromText("v2|7,7,0,156,0,36569,14,2,23|2,2|3,3,3,1,1,3,3|Fireworks|0,1|0,3,1,4");
            Assert.IsTrue(campaign.MissesPrizes);
            var prizes = new[] { new Prize(0, 2, CraftMaterial.Cardboard, 2) };
            campaign.GiveMissedPrizes(prizes);
            campaign.GiveMissedPrizes(prizes);
            Assert.AreEqual(2, campaign.Wallet.Gems);
            Assert.AreEqual(156, campaign.Scraps);
            Assert.AreEqual(4, campaign.PeopleFrom(3));
            Assert.IsFalse(Campaign.FromText(campaign.ToText()).MissesPrizes);
            Assert.IsFalse(new Campaign().MissesPrizes);
        }
    }

    public class DailyMissionsTests
    {
        private static readonly MissionNeeds Everything = new MissionNeeds { OpenWorlds = 4, CanCraft = true, HasPeople = true, HasCards = true, HasHard = true, HasEndless = true };
        private static readonly MissionNeeds Beginner = new MissionNeeds { OpenWorlds = 1 };

        private static DailyMissions On(int day)
        {
            var missions = new DailyMissions();
            missions.StartDay(day, Everything);
            return missions;
        }

        private static void FinishAll(DailyMissions missions)
        {
            foreach (Mission mission in missions.Today) missions.Count(mission.Id, mission.Goal);
        }

        [Test]
        public void EveryDayHasOneOfEachKindAndNothingImpossible()
        {
            for (int day = 0; day < 200; day++)
            {
                DailyMissions all = On(day);
                for (int part = 0; part < DailyMissions.PerDay; part++) Assert.AreEqual(part, (int)all.Today[part].Id / 5);

                var few = new DailyMissions();
                few.StartDay(day, Beginner);
                foreach (Mission mission in few.Today)
                {
                    CollectionAssert.DoesNotContain(new[] { MissionId.CraftThing, MissionId.SavePeople, MissionId.WinHard, MissionId.OneCardWin, MissionId.ReachWave }, mission.Id);
                    Assert.AreEqual(CraftMaterial.Cardboard, mission.Prize.Material);
                }
            }
        }

        [Test]
        public void TheSameDayKeepsItsMissionsAndTheNextOneBringsOthers()
        {
            DailyMissions missions = On(10);
            MissionId first = missions.Today[0].Id;
            Assert.IsFalse(missions.StartDay(10, Everything));
            Assert.AreEqual(first, missions.Today[0].Id);
            Assert.IsTrue(missions.StartDay(11, Everything));
            Assert.AreNotEqual(first, missions.Today[0].Id);
        }

        [Test]
        public void CountingStopsAtTheGoalAndReportsItOnce()
        {
            DailyMissions missions = On(3);
            Mission mission = missions.Today[0];
            if (mission.Goal > 1) Assert.IsFalse(missions.Count(mission.Id, mission.Goal - 1));
            Assert.IsTrue(missions.Count(mission.Id, 5));
            Assert.IsFalse(missions.Count(mission.Id, 5));
            Assert.AreEqual(mission.Goal, mission.Progress);
        }

        [Test]
        public void ABestResultIsNotAddedUp()
        {
            for (int day = 0; day < 100; day++)
            {
                DailyMissions missions = On(day);
                if (missions.Today[1].Id != MissionId.BigBall) continue;
                Assert.IsFalse(missions.CountBest(MissionId.BigBall, 2));
                Assert.IsFalse(missions.CountBest(MissionId.BigBall, 2));
                Assert.AreEqual(2, missions.Today[1].Progress);
                Assert.IsTrue(missions.CountBest(MissionId.BigBall, 4));
                return;
            }
            Assert.Fail("No day with this mission");
        }

        [Test]
        public void OneSwapADay()
        {
            DailyMissions missions = On(5);
            MissionId old = missions.Today[1].Id;
            Assert.IsTrue(missions.Swap(1, Everything));
            Assert.AreNotEqual(old, missions.Today[1].Id);
            Assert.AreEqual(1, (int)missions.Today[1].Id / 5);
            Assert.IsFalse(missions.Swap(0, Everything));
            missions.StartDay(6, Everything);
            Assert.IsTrue(missions.CanSwap);
        }

        [Test]
        public void AGiftIsTakenOnce()
        {
            DailyMissions missions = On(8);
            Assert.AreEqual(0, missions.Take(0).Scraps);
            FinishAll(missions);
            Assert.IsTrue(missions.HasGift);
            Assert.AreEqual(30, missions.Take(0).Scraps);
            Assert.AreEqual(0, missions.Take(0).Scraps);
            Assert.AreEqual(3, missions.Take(1).MaterialCount);
            Assert.AreEqual(3, missions.Take(2).MaterialCount);
            Assert.AreEqual(2, missions.TakeBonus().Gems);
            Assert.AreEqual(0, missions.TakeBonus().Gems);
            Assert.AreEqual(1, missions.Stamps);
            Assert.IsFalse(missions.HasGift);
        }

        [Test]
        public void GiftsNobodyTookWaitForThePlayer()
        {
            var campaign = new Campaign();
            campaign.Missions.StartDay(1, Everything);
            FinishAll(campaign.Missions);
            campaign.Missions.StartDay(2, Everything);
            Assert.IsTrue(campaign.Missions.HasLeftover);
            Campaign loaded = Campaign.FromText(campaign.ToText());
            loaded.TakeLeftover();
            Assert.AreEqual(30, loaded.Scraps);
            Assert.AreEqual(2, loaded.Wallet.Gems);
            Assert.AreEqual(1, loaded.Missions.Stamps);
            Assert.IsFalse(loaded.Missions.HasGift);
        }

        [Test]
        public void FiveStampsBringGemsAndAFullCardNeverLosesOne()
        {
            var missions = new DailyMissions();
            for (int day = 0; day < 5; day++)
            {
                missions.StartDay(day * 3, Everything);
                FinishAll(missions);
                missions.TakeBonus();
            }
            Assert.IsTrue(missions.IsCardFull);
            missions.StartDay(50, Everything);
            FinishAll(missions);
            missions.TakeBonus();
            Assert.AreEqual(1, missions.Stamps);
            Assert.AreEqual(5, missions.Leftover.Gems);
        }

        [Test]
        public void TheSaveKeepsTheDay()
        {
            var campaign = new Campaign();
            campaign.Missions.StartDay(77, Everything);
            campaign.Missions.Swap(2, Everything);
            campaign.Missions.Count(campaign.Missions.Today[0].Id);
            DailyMissions loaded = Campaign.FromText(campaign.ToText()).Missions;
            Assert.IsFalse(loaded.StartDay(77, Everything));
            Assert.IsFalse(loaded.CanSwap);
            for (int i = 0; i < DailyMissions.PerDay; i++)
            {
                Assert.AreEqual(campaign.Missions.Today[i].Id, loaded.Today[i].Id);
                Assert.AreEqual(campaign.Missions.Today[i].Progress, loaded.Today[i].Progress);
                Assert.AreEqual(campaign.Missions.Today[i].Prize.Material, loaded.Today[i].Prize.Material);
            }
        }
    }

    public class TownGoodsTests
    {
        [Test]
        public void TheListHasTheRightNumberOfEverything()
        {
            var tiers = new int[4];
            var kinds = new int[7];
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                tiers[(int)TownGoods.TierOf(good)]++;
                if (TownGoods.TierOf(good) != GoodTier.Gift) kinds[(int)TownGoods.KindOf(good)]++;
            }
            CollectionAssert.AreEqual(new[] { 37, 19, 13, 17 }, tiers);
            CollectionAssert.AreEqual(new[] { 8, 9, 6, 23, 10, 7, 6 }, kinds);
        }

        [Test]
        public void EveryThingToMakeHasARecipeAndGiftsHaveNone()
        {
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                bool isGift = TownGoods.TierOf(good) == GoodTier.Gift;
                Assert.AreEqual(isGift, TownGoods.RecipeOf(good).MaterialCount == 0, good.ToString());
                Assert.AreEqual(isGift, TownGoods.MakeableOf(TownGoods.KindOf(good)).Contains(good) == false, good.ToString());
            }
        }

        [Test]
        public void MakingSomethingTakesTheWholePriceOrNothing()
        {
            var campaign = new Campaign();
            Price price = TownGoods.RecipeOf(TownGood.Bench);
            campaign.AddScraps(price.Scraps);
            campaign.Wallet.Add(price.Material, price.MaterialCount - 1);
            Assert.IsFalse(campaign.Make(TownGood.Bench));
            Assert.AreEqual(price.Scraps, campaign.Scraps);
            campaign.Wallet.Add(price.Material, 1);
            Assert.IsTrue(campaign.Make(TownGood.Bench));
            Assert.AreEqual(0, campaign.Scraps);
            Assert.AreEqual(0, campaign.Wallet.Count(price.Material));
            Assert.IsFalse(campaign.Make(TownGood.Bench));
            Assert.IsFalse(campaign.Make(TownGood.Song));
        }
    }

    public class TownTests
    {
        private static void Finish(Town town, Resident resident)
        {
            while (resident.Wish.HasValue) town.Grant(resident);
        }

        [Test]
        public void TheTownStartsWithBellaAndFlora()
        {
            var town = new Town();
            Assert.AreEqual(2, town.Residents.Count);
            Assert.IsTrue(town.Lives(ResidentId.Bella));
            Assert.IsTrue(town.Lives(ResidentId.Flora));
            Assert.AreEqual(1, town.Stage);
            Assert.IsFalse(town.HasFreePlot);
        }

        [Test]
        public void EveryStageCanBeReachedWithThePeopleWhoLiveThere()
        {
            var town = new Town();
            int saved = 1000;
            while (town.Stage < Town.Stages)
            {
                int stage = town.Stage;
                foreach (Resident resident in town.Residents) Finish(town, resident);
                Assert.Greater(town.Stage, stage);
                while (town.CanWelcome(saved)) Assert.IsTrue(town.Welcome(town.NextChoices(null)[0], saved));
                if (town.HasFreePlot) break;
            }
            foreach (Resident resident in town.Residents) Finish(town, resident);
            Assert.AreEqual(Town.Stages, town.Stage);
            Assert.AreEqual(12, town.Plots);
            Assert.AreEqual(10, town.Residents.Count);
            Assert.IsTrue(town.WelcomeRare(ResidentId.Astro));
            Assert.IsTrue(town.WelcomeRare(ResidentId.Drago));
            Assert.IsFalse(town.HasFreePlot);
        }

        [Test]
        public void EightSavedPeopleBringSomeoneNew()
        {
            var town = new Town();
            foreach (Resident resident in town.Residents) Finish(town, resident);
            Assert.IsFalse(town.CanWelcome(7));
            Assert.IsTrue(town.CanWelcome(8));
            Assert.IsTrue(town.Welcome(ResidentId.Miko, 8));
            Assert.IsFalse(town.CanWelcome(15));
            Assert.IsFalse(town.Welcome(ResidentId.Miko, 16));
            Assert.IsFalse(town.Welcome(ResidentId.Astro, 16));
        }

        [Test]
        public void TheTwoWhoAskComeFromTheWorldsWithTheMostSavedPeople()
        {
            List<ResidentId> choices = new Town().NextChoices(world => world == 3 ? 5 : world == 2 ? 3 : 0);
            CollectionAssert.AreEqual(new[] { ResidentId.Bruno, ResidentId.Miko }, choices);
        }

        [Test]
        public void AWishIsPlacedGivesAHeartAndTheFifthOneAGift()
        {
            var town = new Town();
            Resident bella = town.Residents[0];
            Assert.IsNull(town.Grant(bella));
            Assert.AreEqual(1, bella.Hearts);
            Assert.AreEqual(TownGood.Oven, bella.Look(LookSpot.Left));
            Assert.IsTrue(town.Owns(TownGood.Oven));
            town.Grant(bella);
            Assert.AreEqual(TownGood.Bench, bella.Look(LookSpot.Right));
            town.Grant(bella);
            town.Grant(bella);
            Assert.AreEqual(TownGood.BakerySign, town.Grant(bella));
            Assert.IsTrue(town.Owns(TownGood.BakerySign));
            Assert.IsNull(bella.Wish);
            Assert.IsNull(town.Grant(bella));
        }

        [Test]
        public void OneMoreOfTheSameIsCheap()
        {
            var town = new Town();
            Resident bella = town.Residents[0];
            Assert.AreEqual(5, town.WishPrice(bella).MaterialCount);
            town.Add(TownGood.Oven);
            Assert.AreEqual(2, town.WishPrice(bella).MaterialCount);
            Assert.AreEqual(0, town.WishPrice(bella).Scraps);
        }

        [Test]
        public void OnlyOwnedLooksCanBeUsedAndTheHomeLookAlways()
        {
            var town = new Town();
            Resident bella = town.Residents[0];
            Assert.IsFalse(town.Dress(bella, LookSpot.Wall, TownGood.WallNight));
            Assert.IsFalse(town.Dress(bella, LookSpot.Wall, null));
            Assert.IsFalse(town.Dress(bella, LookSpot.Hat, TownGood.WallPink));
            town.Add(TownGood.WallNight);
            Assert.IsTrue(town.Dress(bella, LookSpot.Wall, TownGood.WallNight));
            Assert.IsTrue(town.Dress(bella, LookSpot.Wall, TownGood.WallPink));
            Assert.IsTrue(town.Dress(bella, LookSpot.Hat, null));
        }

        [Test]
        public void TheSaveKeepsTheTown()
        {
            var campaign = new Campaign();
            Town town = campaign.Town;
            foreach (Resident resident in town.Residents) Finish(town, resident);
            town.Welcome(ResidentId.Nana, 8);
            town.Add(TownGood.HatCrown);
            town.Dress(town.Residents[2], LookSpot.Hat, TownGood.HatCrown);
            campaign.Shop.StartDay(5, town);
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.AreEqual(town.Hearts, loaded.Town.Hearts);
            Assert.AreEqual(8, loaded.Town.PeopleUsed);
            Assert.AreEqual(ResidentId.Nana, loaded.Town.Residents[2].Id);
            CollectionAssert.AreEqual(town.ToNumbers(), loaded.Town.ToNumbers());
            CollectionAssert.AreEqual(town.OwnedNumbers(), loaded.Town.OwnedNumbers());
            CollectionAssert.AreEqual(campaign.Shop.Today, loaded.Shop.Today);
            Assert.AreEqual(5, loaded.Shop.Day);
        }

        [Test]
        public void SavesFromBeforeTheTownGetAFreshOne()
        {
            Campaign campaign = Campaign.FromText("v2|7,7,0,156,0,36569,14,2,23|2,2|3,3,3,1,1,3,3|Fireworks|0,1|0,3,1,4|0|2,8,2,0,0|||");
            Assert.AreEqual(2, campaign.Town.Residents.Count);
            Assert.AreEqual(-1, campaign.Shop.Day);
            Assert.AreEqual(8, campaign.Wallet.Count(CraftMaterial.Cardboard));
        }
    }

    public class DailyShopTests
    {
        [Test]
        public void EveryDayHasThreeOtherThingsAndAtMostOneRare()
        {
            var town = new Town();
            town.Add(TownGood.Bench);
            var shop = new DailyShop();
            for (int day = 0; day < 100; day++)
            {
                Assert.IsTrue(shop.StartDay(day, town));
                Assert.IsFalse(shop.StartDay(day, town));
                Assert.AreEqual(3, new HashSet<TownGood>(shop.Today).Count);
                int rare = 0;
                foreach (TownGood good in shop.Today)
                {
                    Assert.IsFalse(town.Owns(good));
                    Assert.AreNotEqual(GoodTier.Gift, TownGoods.TierOf(good));
                    rare += TownGoods.TierOf(good) == GoodTier.Rare ? 1 : 0;
                }
                Assert.LessOrEqual(rare, 1);
            }
        }

        [Test]
        public void OnlyTheOffersOfTheDayCanBeBought()
        {
            var campaign = new Campaign();
            campaign.AddScraps(1000);
            campaign.Wallet.AddGems(20);
            Assert.IsFalse(campaign.Buy(TownGood.Bench));
            campaign.Shop.StartDay(1, campaign.Town);
            TownGood offer = campaign.Shop.Today[0];
            Assert.IsTrue(campaign.Buy(offer));
            Assert.IsTrue(campaign.Town.Owns(offer));
            Assert.IsFalse(campaign.Buy(offer));
        }

        [Test]
        public void ThreePiecesOfOneMaterialBringOneOfAnother()
        {
            var wallet = new Wallet();
            wallet.Add(CraftMaterial.Foil, 4);
            Assert.IsFalse(wallet.Trade(CraftMaterial.Foil, CraftMaterial.Foil));
            Assert.IsTrue(wallet.Trade(CraftMaterial.Foil, CraftMaterial.Tape));
            Assert.IsFalse(wallet.Trade(CraftMaterial.Foil, CraftMaterial.Tape));
            Assert.AreEqual(1, wallet.Count(CraftMaterial.Foil));
            Assert.AreEqual(1, wallet.Count(CraftMaterial.Tape));
        }

        [Test]
        public void ARareResidentNeedsGemsAndAPlot()
        {
            var campaign = new Campaign();
            campaign.Wallet.AddGems(25);
            Assert.IsFalse(campaign.BuyRareResident(ResidentId.Astro));
            foreach (Resident resident in campaign.Town.Residents)
            {
                while (resident.Wish.HasValue) campaign.Town.Grant(resident);
            }
            Assert.IsFalse(campaign.BuyRareResident(ResidentId.Miko));
            Assert.IsTrue(campaign.BuyRareResident(ResidentId.Astro));
            Assert.IsFalse(campaign.BuyRareResident(ResidentId.Astro));
            Assert.AreEqual(15, campaign.Wallet.Gems);
        }
    }

    public class WordListTests
    {
        private static readonly WordList Words = WordList.Parse(
            "// Not a word = Bukan kata\nTown = Kampung\r\nWin # levels = Menangkan # level\nBest # = Terbaik #\n" +
            "# of # = Dari #2 ada #1\nHold\\nand drag = Tahan\\nlalu geser\nLevel # = Level #\nBig Magnet = Magnet Besar\nbroken line");

        [TestCase("Town", "Kampung")]
        [TestCase("Win 3 levels", "Menangkan 3 level")]
        [TestCase("Best 36,569", "Terbaik 36.569")]
        [TestCase("Best 0.8", "Terbaik 0,8")]
        [TestCase("2 of 5", "Dari 5 ada 2")]
        [TestCase("Hold\nand drag", "Tahan\nlalu geser")]
        [TestCase("Big Magnet  Level 4", "Magnet Besar  Level 4")]
        [TestCase("Big Magnet:  Level 4", "Magnet Besar:  Level 4")]
        [TestCase("Town\nBig Magnet", "Kampung\nMagnet Besar")]
        [TestCase("36,569", "36.569")]
        [TestCase("Something else", "Something else")]
        [TestCase("Not a word", "Not a word")]
        [TestCase("", "")]
        public void TranslatesText(string english, string expected)
        {
            Assert.AreEqual(expected, Words.Of(english));
        }

        [Test]
        public void RemembersWhatIsMissing()
        {
            WordList list = WordList.Parse("Town = Kampung");
            list.Of("Town");
            list.Of("12 / 20");
            list.Of("A new thing");
            CollectionAssert.AreEqual(new[] { "A new thing" }, list.Misses);
        }
    }

    public class ToolAlbumTests
    {
        [Test]
        public void EveryToolLiesOnOnePage()
        {
            var seen = new HashSet<ToolId>();
            for (int page = 0; page < ToolAlbum.PageCount; page++)
            {
                foreach (ToolId tool in ToolAlbum.PageOf(page)) Assert.IsTrue(seen.Add(tool));
            }
            Assert.AreEqual(ToolAlbum.ToolCount, seen.Count);
        }

        [Test]
        public void StarsComeWithSleep()
        {
            var album = new ToolAlbum();
            Assert.IsTrue(album.Add(ToolId.Fork));
            Assert.IsFalse(album.Add(ToolId.Fork));
            Assert.AreEqual(0, album.StarsOf(ToolId.Fork));
            for (int i = 0; i < 48; i++) album.Add(ToolId.Fork);
            Assert.AreEqual(2, album.StarsOf(ToolId.Fork));
            Assert.AreEqual(20, album.TakeStar(ToolId.Fork).Scraps);
            Prize second = album.TakeStar(ToolId.Fork);
            Assert.AreEqual(CraftMaterial.Foil, second.Material);
            Assert.AreEqual(5, second.MaterialCount);
            Assert.IsFalse(album.HasStarGift(ToolId.Fork));
            Assert.AreEqual(0, album.TakeStar(ToolId.Fork).Gems);
        }

        [Test]
        public void BossNeedsLessSleep()
        {
            var album = new ToolAlbum();
            album.Add(ToolId.OldSaw);
            Assert.AreEqual(1, album.StarsOf(ToolId.OldSaw));
        }

        [Test]
        public void NothingIsNoTool()
        {
            var album = new ToolAlbum();
            Assert.IsFalse(album.Add(ToolId.None));
            Assert.AreEqual(0, album.FoundCount);
        }

        [Test]
        public void FullPageBringsItsGiftOnce()
        {
            var campaign = new Campaign();
            Assert.IsFalse(campaign.TakePage(1));
            campaign.FindTools(ToolAlbum.PageOf(1));
            Assert.IsTrue(campaign.Album.HasGiftOn(1));
            Assert.IsTrue(campaign.TakePage(1));
            Assert.IsFalse(campaign.TakePage(1));
            Assert.AreEqual(ToolAlbum.PageGems, campaign.Wallet.Gems);
            Assert.IsTrue(campaign.Town.Owns(TownGood.CutleryTray));
        }

        [Test]
        public void SurvivesSavingAndLoading()
        {
            var campaign = new Campaign();
            for (int i = 0; i < 12; i++) campaign.Album.Add(ToolId.TwinScissors);
            campaign.Album.TakeStar(ToolId.TwinScissors);
            campaign.FindTools(ToolAlbum.PageOf(3));
            campaign.TakePage(3);
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.IsFalse(loaded.MissesAlbum);
            Assert.AreEqual(12, loaded.Album.Count(ToolId.TwinScissors));
            Assert.AreEqual(1, loaded.Album.StarsTaken(ToolId.TwinScissors));
            Assert.IsTrue(loaded.Album.IsPageTaken(3));
            Assert.IsTrue(loaded.Town.Owns(TownGood.ToolBox));
        }

        [Test]
        public void OldSaveMissesItsAlbum()
        {
            Assert.IsTrue(Campaign.FromText("v2|7,7,0,156|2,2|3,3,3").MissesAlbum);
            Assert.IsFalse(new Campaign().MissesAlbum);
        }
    }

    public class SurprisePlanTests
    {
        [Test]
        public void WarnsBeforeItRuns()
        {
            var plan = new SurprisePlan(Surprise.Fan, 60f, true, 5);
            var phases = new List<SurprisePhase>();
            var times = new List<float>();
            for (float time = 0f; time < 60f; time += 0.1f)
            {
                bool isPanic = time >= 33f && time < 40f;
                if (!plan.Tick(0.1f, time, isPanic)) continue;
                phases.Add(plan.Phase);
                times.Add(time);
            }
            CollectionAssert.AreEqual(new[] { SurprisePhase.Warning, SurprisePhase.Running, SurprisePhase.Over }, phases);
            Assert.AreEqual(SurprisePlan.WarningTime, times[1] - times[0], 0.15f);
            Assert.AreEqual(SurprisePlan.RunTime, times[2] - times[1], 0.15f);
        }

        [Test]
        public void NeverMeetsThePanic()
        {
            for (int seed = 0; seed < 200; seed++)
            {
                var plan = new SurprisePlan(Surprise.Tilt, 60f, true, seed);
                for (float time = 0f; time < 60f; time += 0.1f)
                {
                    bool isPanic = time >= 33f && time < 40f;
                    plan.Tick(0.1f, time, isPanic);
                    if (isPanic) Assert.AreNotEqual(SurprisePhase.Running, plan.Phase, "seed " + seed);
                }
                Assert.AreEqual(SurprisePhase.Over, plan.Phase);
            }
        }

        [Test]
        public void EmptyPlanDoesNothing()
        {
            var plan = new SurprisePlan(Surprise.None, 60f, false, 1);
            Assert.IsFalse(plan.Tick(1f, 30f, false));
            Assert.AreEqual(SurprisePhase.Over, plan.Phase);
        }

        [Test]
        public void BossWavesHaveNoSurprise()
        {
            for (int wave = 0; wave < 40; wave++)
            {
                if (EndlessRules.IsBoss(wave) || wave < 3) Assert.IsFalse(EndlessRules.HasSurprise(wave));
            }
            Assert.IsTrue(EndlessRules.HasSurprise(5));
        }
    }

    public class BossPlanTests
    {
        [TestCase(BossKind.Scissors)]
        [TestCase(BossKind.Wheel)]
        [TestCase(BossKind.Cushion)]
        [TestCase(BossKind.Saw)]
        [TestCase(BossKind.Rake)]
        public void LastPartShowsItsWeakSpotAgainAndAgain(BossKind kind)
        {
            var plan = new BossPlan(kind, 90);
            plan.ShowHitPoints(20);
            Assert.AreEqual(2, plan.Part);
            int weakTimes = 0;
            for (float time = 0f; time < 30f; time += 0.05f)
            {
                if (plan.Tick(0.05f, false) && plan.IsWeak) weakTimes++;
            }
            Assert.GreaterOrEqual(weakTimes, 3);
        }

        [Test]
        public void WeakSpotDoublesAndShieldHalves()
        {
            var plan = new BossPlan(BossKind.Cushion, 90);
            Assert.AreEqual(5, plan.Strength(5));
            plan.ShowHitPoints(50);
            while (!plan.IsShielded) plan.Tick(0.05f, false);
            Assert.AreEqual(2, plan.Strength(5));
            Assert.AreEqual(1, plan.Strength(1));
            while (!plan.IsWeak) plan.Tick(0.05f, false);
            Assert.AreEqual(10, plan.Strength(5));
        }

        [Test]
        public void NoThrowJumpsOverAPart()
        {
            var plan = new BossPlan(BossKind.Scissors, 28);
            int left = plan.HitPointsAfter(28, 500);
            Assert.IsTrue(plan.ShowHitPoints(left));
            Assert.AreEqual(1, plan.Part);
            Assert.LessOrEqual(plan.HitPointsAfter(left, 500), 0);
        }

        [Test]
        public void JumpsUpAfterALanding()
        {
            var plan = new BossPlan(BossKind.Saw, 90);
            Assert.IsTrue(plan.TryLand());
            Assert.IsFalse(plan.TryLand());
            plan.Velocity(0.4f, 1f, out _, out float down);
            Assert.Less(down, 0f);
            plan.Tick(0.1f, true);
            Assert.AreNotEqual(BossMove.Rise, plan.Move);
        }

        [Test]
        public void ComesDownSlowly()
        {
            var plan = new BossPlan(BossKind.Wheel, 90);
            float fallen = 0f;
            for (float time = 0f; time < 20f; time += 0.05f)
            {
                plan.Tick(0.05f, false);
                plan.Velocity(0.36f, 1f, out _, out float down);
                fallen += down * 0.05f;
            }
            Assert.AreEqual(7.2f, fallen, 0.5f);
        }
    }

    public class MysteryGiftTests
    {
        [Test]
        public void OpensAfterThreeSecondsInTheCircle()
        {
            var gift = new MysteryGift();
            for (int i = 0; i < 29; i++) Assert.IsFalse(gift.Tick(0.1f, true));
            Assert.IsFalse(gift.Tick(0.1f, false));
            Assert.Greater(gift.Progress, 0.9f);
            bool isOpen = false;
            for (int i = 0; i < 4; i++) isOpen |= gift.Tick(0.1f, true);
            Assert.IsTrue(isOpen);
            Assert.IsFalse(gift.Tick(0.1f, true));
        }

        [Test]
        public void OnlyHoldsWhatThePlayerCanUse()
        {
            for (int seed = 0; seed < 60; seed++)
            {
                Assert.AreEqual(Treat.Scraps, MysteryGift.Pick(100f, false, false, seed));
                Assert.AreNotEqual(Treat.Repair, MysteryGift.Pick(95f, true, true, seed));
            }
        }
    }

    public class DemoBookTests
    {
        [Test]
        public void EveryDemoOpensOnceAlsoAfterLoading()
        {
            var campaign = new Campaign();
            Assert.IsTrue(campaign.Demos.TryShow(DemoId.Gift));
            Campaign loaded = Campaign.FromText(campaign.ToText());
            Assert.IsFalse(loaded.Demos.TryShow(DemoId.Gift));
            Assert.IsTrue(loaded.Demos.TryShow(DemoId.Boss));
        }
    }

    public class ReleaseCoachTests
    {
        private static float TimeUntilShown(ReleaseCoach coach, float limit)
        {
            for (float time = 0f; time < limit; time += 0.05f)
            {
                coach.Tick(0.05f, true, true);
                if (coach.IsShowing) return time;
            }
            return limit;
        }

        [Test]
        public void TellsANewPlayerAtOnceAndWaitsForThem()
        {
            var coach = new ReleaseCoach(true);
            Assert.Less(TimeUntilShown(coach, 9f), 0.3f);
            Assert.IsTrue(coach.IsSlow);
            for (int i = 0; i < 100; i++) coach.Tick(0.05f, true, true);
            Assert.IsTrue(coach.IsShowing);
            Assert.IsFalse(coach.IsSlow);
        }

        [Test]
        public void StaysQuietAfterAFewGoodThrows()
        {
            var coach = new ReleaseCoach(true);
            for (int i = 0; i < ReleaseCoach.ThrowsToLearn; i++) coach.Thrown();
            Assert.IsTrue(coach.HasLearned);
            Assert.Greater(TimeUntilShown(coach, 9f), 3f);
            Assert.IsFalse(coach.IsSlow);
        }

        [Test]
        public void HelpsAnyoneWhoKeepsHolding()
        {
            var coach = new ReleaseCoach(false);
            Assert.Less(TimeUntilShown(coach, 9f), 2.5f);
            Assert.IsFalse(coach.IsSlow);
            coach.Tick(0.05f, true, false);
            Assert.IsFalse(coach.IsShowing);
        }
    }

    public class GardenTests
    {
        [Test]
        public void ShearsComeDownClosedAndOpenAgainAndAgain()
        {
            const float round = ShearsBeat.ClosedTime + ShearsBeat.OpenTime;
            Assert.IsFalse(ShearsBeat.IsOpen(0f));
            Assert.IsTrue(ShearsBeat.IsOpen(ShearsBeat.ClosedTime + 0.1f));
            Assert.IsFalse(ShearsBeat.IsOpen(round + 0.1f));
            Assert.IsTrue(ShearsBeat.IsOpen(round * 2f - 0.1f));
        }

        [TestCase(10, false, 5)]
        [TestCase(1, false, 1)]
        [TestCase(10, true, 20)]
        public void OpenShearsTakeDoubleAndClosedOnesHalf(int power, bool isOpen, int damage)
        {
            Assert.AreEqual(damage, ShearsBeat.Strength(power, isOpen));
        }

        [TestCase(30, 100, 30)]
        [TestCase(30, 50, 60)]
        [TestCase(31, 200, 16)]
        public void ThePowerNeededFollowsTheDamage(int hitPoints, int damageOfHundred, int power)
        {
            Assert.AreEqual(power, HitRules.PowerNeeded(hitPoints, damageOfHundred));
        }

        [Test]
        public void AClawStealsOnceAndItsLootStopsOneHit()
        {
            var theft = new ClawTheft();
            Assert.IsFalse(theft.TryBlock());
            Assert.IsTrue(theft.TrySteal());
            Assert.IsFalse(theft.TrySteal());
            Assert.IsTrue(theft.IsShielded);
            Assert.IsTrue(theft.TryBlock());
            Assert.IsFalse(theft.TryBlock());
            Assert.IsTrue(theft.HasStolen);
        }

        [Test]
        public void TheRakeSweepsInItsSecondPart()
        {
            var plan = new BossPlan(BossKind.Rake, 90);
            Assert.AreEqual(BossMove.Sway, plan.Move);
            plan.ShowHitPoints(50);
            while (plan.Move == BossMove.Rise) plan.Tick(0.05f, false);
            Assert.AreEqual(BossMove.Sweep, plan.Move);
            Assert.IsFalse(plan.IsWeak);
            plan.Velocity(1f, -1f, out float sideways, out float _);
            Assert.Less(sideways, 0f);
        }

        // Everything made before the garden keeps its recipe, or a resident could wish for something nobody can make yet.
        [Test]
        public void OnlyGardenThingsNeedWood()
        {
            for (TownGood good = 0; (int)good < TownGoods.Count; good++)
            {
                if (TownGoods.TierOf(good) == GoodTier.Gift) continue;
                bool isFromGarden = good >= TownGood.Wheelbarrow;
                Assert.AreEqual(isFromGarden, TownGoods.RecipeOf(good).Material == CraftMaterial.Wood, good.ToString());
            }
        }

        [Test]
        public void ASaveFromBeforeTheGardenKeepsEverything()
        {
            const string old = "v2|20,19,0,900,3,36569,14,2,8191|2,2,2,1,1,1,0,1,1,0,0,0|3,3,3,2,1,3,3,1,2,1,2,2,1,1,2,1,1,1,1,3|Flags|0,1,2,3|0,3,1,14|0|18,28,27,25,26|||"
                + "362,1,3,0,0,1,79,0,0,8,1,0,2,13,0,0,3,2,4,5,6,7|0,0,0,1,10,18,0,0,0,0,1,0,2,9,19,0,0,0,0||"
                + "|12,1,4,0,0,0,3,0,0,0,9,0,5,0,2,0,1,0,8,0,3,0,1,0,2,0,1,0,9,0,4,0,2,0,1,0,3,0|1,0,0,1|1023";
            Campaign campaign = Campaign.FromText(old);
            Assert.IsTrue(campaign.IsOpen(20));
            Assert.AreEqual(26, campaign.Wallet.Count(CraftMaterial.Tape));
            Assert.AreEqual(0, campaign.Wallet.Count(CraftMaterial.Wood));
            Assert.AreEqual(12, campaign.Album.Count(ToolId.Pushpin));
            Assert.AreEqual(0, campaign.Album.Count(ToolId.Rose));
            Assert.IsTrue(campaign.Album.IsPageTaken(3));
            Assert.IsFalse(campaign.Album.IsPageTaken(4));
            Assert.IsTrue(campaign.Demos.HasSeen(DemoId.WeakSpot));
            Assert.IsFalse(campaign.Demos.HasSeen(DemoId.Claw));
            campaign.Wallet.Add(CraftMaterial.Wood, 3);
            Assert.AreEqual(3, Campaign.FromText(campaign.ToText()).Wallet.Count(CraftMaterial.Wood));
        }
    }
}

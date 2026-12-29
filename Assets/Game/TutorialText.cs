using PaperCityPanic.Core;

namespace PaperCityPanic.Game
{
    // Every sentence of the tutorial. Short words, one thing at a time.
    public static class TutorialText
    {
        public const string CatBar = "This is the cat's energy.\nHold out until the cat is sleepy,\nand you win!";
        public const string CityBar = "This is your city.\nAt 0% you start the level again.";

        public static string Title(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.PickUp: return "Pick up metal";
                case TutorialStep.Shoot: return "Let go to shoot";
                case TutorialStep.Tough: return "Tough ones";
                default: return "Save the city!";
            }
        }

        public static string Lesson(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.PickUp: return "Hold and drag over the roofs.\nMetal sticks to you.";
                case TutorialStep.Shoot: return "Get close to the danger,\nthen lift your finger.";
                case TutorialStep.Tough: return "Paper bands mean tough.\nBring 3 pieces to throw a ball.";
                default: return "Sharp things cut the city.\nPut them to sleep before they land!";
            }
        }

        public static string Praise(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.PickUp: return "Great!\nYou picked up metal";
                case TutorialStep.Shoot: return "Nice shot!\nThe pushpin is asleep";
                case TutorialStep.Tough: return "What a ball!\nThe scissors are asleep";
                default: return "The city is safe!";
            }
        }

        public static string Hint(TutorialHint hint, Tutorial tutorial, int metalHeld)
        {
            string count = metalHeld + " / " + Tutorial.MetalNeeded;
            switch (hint)
            {
                case TutorialHint.HoldAndDrag: return "Hold and drag over the metal\n" + count;
                case TutorialHint.PickUpMore: return tutorial.Step == TutorialStep.Tough ? "Pick up 3 pieces\n" + count : "Pick up metal\nfrom the roofs";
                case TutorialHint.GetCloser: return tutorial.Step == TutorialStep.Tough ? "Keep holding, and drag\nclose to the scissors" : "Keep holding, and drag\nclose to the pushpin";
                case TutorialHint.LetGo: return "Now let go!";
                case TutorialHint.KeepAway: return "Ouch! Don't touch it.\nShoot from a distance";
                case TutorialHint.CityHit: return "Oh no, the city!\nTry the next one";
                case TutorialHint.Refill: return "No metal? Get it back\nfrom the roofs";
                default: return "Stop them before they land\n" + tutorial.Asleep + " / " + Tutorial.PracticeHostiles;
            }
        }
    }
}

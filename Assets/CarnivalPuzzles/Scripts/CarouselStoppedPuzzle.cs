using UnityEngine;

// Carnival puzzle 3 (easy): the carousel has stopped in the middle of a ride.
// Rohan's cricket ball rolled under the control box; when he reached in for it he grabbed the
// STOP lever to pull himself up. Three clues: his cricket ball under the lever, a small grassy
// handprint on the lever, and his grass-green right hand.
public class CarouselStoppedPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarouselStopped/";

    static readonly Color GrassStain = new Color(0.3f, 0.55f, 0.2f);

    public override string Title => "The Carousel Stopped!";

    public override string Story =>
        "The carousel stopped in the middle of a ride! Somebody pulled the STOP lever.\n\nWho did it? Find all 3 clues.";

    public override string Question => "Who stopped the carousel?";

    public override string Culprit => CarnivalPeople.Rohan;

    public override string SolvedText =>
        "Correct! Rohan's ball rolled under the control box. He grabbed the lever to pull himself up, and CLUNK! The " +
        "carousel stopped.";

    // A wrong answer explains why that person did not do it
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case CarnivalPeople.Singh: return "Not Mr. Singh! It's his ride. He'd never stop it with children on it.";
            case CarnivalPeople.Meera: return "Not Meera! She was riding a horse when it stopped.";
            case CarnivalPeople.Dad: return "Not Dad! He was waiting at the mirror maze.";
            default: return WrongText;
        }
    }

    // The player starts in the middle of the fair, looking towards the carousel
    public override Vector3 PlayerStart => AtTheCrossroads;
    public override float PlayerFacing => -35f;

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Rohan, OnCrossPathWest),
        new CastSpot(CarnivalPeople.Singh, AtCarousel),
        new CastSpot(CarnivalPeople.Meera, AtClownTent),
        new CastSpot(CarnivalPeople.Dad, AtMirrorMaze),
    };

    // Set up the carnival for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // The ride has stopped, and the lever is down
        CarnivalBuilder.Motion.carouselRunning = false;
        CarnivalBuilder.PullLeverDown();

        // What each person says (in CarnivalPuzzles/Resources/CarouselStopped)
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I was just throwing my ball up and catching it. Nowhere near that carousel. Honest!");
        Say(Person(scene, CarnivalPeople.Singh), "singh", "Oh no! My carousel has stopped! The horses are stuck in the middle of a gallop!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "I was riding a pink horse when it suddenly stopped. I nearly fell off!");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "I've been waiting for the mirror maze. With my coffee, of course.");

        // The 3 clues (the Hints panel lists them in this order)
        BuildBallClue();
        BuildHandprintClue();
        BuildGreenHandClue(scene);
    }

    // Clue 1: a red cricket ball lying right under the control box's lever
    static void BuildBallClue()
    {
        Vector3 spot = CarnivalBuilder.ControlBoxSpot + new Vector3(0.35f, 0f, 0.2f);
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cricket Ball", null, spot, new Vector3(0.3f, 0.25f, 0.3f), new Vector3(0f, 0.08f, 0f));
        PeopleBuilder.BuildCricketBall(clue, new Vector3(0f, 0.036f, 0f));

        ClueBuilder.AddClue(clue.gameObject,
            "A red cricket ball is under the carousel's lever. Who brought a cricket ball?",
            "Look at the ground by the carousel's control box.");
    }

    // Clue 2: a small, grassy green handprint on the lever (on the lever itself, so it is where the lever is)
    static void BuildHandprintClue()
    {
        Transform lever = CarnivalBuilder.CarouselLever;
        Transform clue = ClueBuilder.MakeClueArea("Clue - Grassy Handprint", lever, new Vector3(0.02f, 0.3f, 0f), new Vector3(0.2f, 0.3f, 0.2f), Vector3.zero);
        Vector3[] marks = { new Vector3(0.03f, 0.08f, 0.03f), new Vector3(0.035f, 0.06f, -0.02f), new Vector3(-0.01f, 0.1f, 0.035f), new Vector3(0.04f, 0.0f, 0f), new Vector3(0.025f, -0.06f, 0.01f) };
        foreach (Vector3 m in marks)
            Shapes.Part(PrimitiveType.Sphere, "Grass Smudge", m, new Vector3(0.042f, 0.05f, 0.042f), GrassStain, clue, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Grass Palm", new Vector3(0.03f, 0.03f, 0.01f), new Vector3(0.06f, 0.07f, 0.05f), GrassStain, clue, false, 0.1f);

        ClueBuilder.AddClue(clue.gameObject,
            "There's a small green handprint on the STOP lever. It's a child's hand, green from the grass.",
            "Has somebody touched the carousel's lever?");
    }

    // Clue 3: Rohan's right hand is green with grass
    static void BuildGreenHandClue(PuzzleScene scene)
    {
        Transform clue = MarksOnHand(scene, CarnivalPeople.Rohan, "Clue - Grassy Hand", GrassStain, 300);
        ClueBuilder.AddClue(clue.gameObject,
            "Rohan's hand is green with grass, just like the handprint on the lever!",
            "Whose hand is green?");
    }
}

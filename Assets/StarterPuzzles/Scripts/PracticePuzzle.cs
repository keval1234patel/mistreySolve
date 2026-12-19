using UnityEngine;

// The practice case: played once, the very first time the game is opened, before the mysteries screen
// (and again from "How to play" on that screen). It shows a new player how every case works, in the easiest
// way possible: read the question, talk to the family, find ONE clue, then give the answer.
// Dad left the last cookie on a plate, and now it's gone. Rohan took it: he is still holding it!
// It is not in any category's list, so it never counts for progress or stars (see GameManager.IsPractice).
public class PracticePuzzle : Puzzle
{
    // Where this puzzle's voice clips are, inside a Resources folder (StarterPuzzles/Resources/Practice)
    const string VoiceFolder = "Practice/";

    public override string Title => "Practice: The Last Cookie";

    public override string Story =>
        "This is a practice case, to show you how to play.\n\n"
        + "Dad left the last cookie on a plate. Now it's gone! Who took it?\n\n"
        + "1. Walk around and talk to everyone.\n"
        + "2. Find the clue.\n"
        + "3. Tap the question button and pick who did it.\n\n"
        + "Don't worry, the helper box will show you each step.";

    public override string Question => "Who took the last cookie?";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Easy;

    public override string Culprit => "Rohan";

    public override string SolvedText =>
        "Correct! Rohan took the cookie. He was still holding it, with crumbs on his fingers!\n\n"
        + "Every case works like this: talk to people, find the clues, then answer the question. "
        + "Now you're ready to be a real detective!";

    // Why the others didn't do it (so the player learns to look at the clue)
    public override string WrongTextFor(string suspectName)
    {
        switch (suspectName)
        {
            case "Meera":
                return "Not Meera! Her hands are empty. Look at your clue: who has the cookie?";
            case "Dad":
                return "Not Dad! He is only holding his coffee. Look at your clue: who has the cookie?";
            default:
                return WrongText;
        }
    }

    static readonly Color CookieColor = new Color(0.78f, 0.55f, 0.3f);    // golden-brown baked cookie
    static readonly Color ChocolateChip = new Color(0.22f, 0.11f, 0.05f); // dark chocolate chips

    public override void Build(PuzzleScene scene)
    {
        // The empty plate on the dining table, with a few crumbs (only a prop: the one clue is on Rohan)
        BuildEmptyPlate(new Vector3(0.25f, KitchenBuilder.TableHeight + 0.006f, -0.15f));
        KitchenBuilder.BuildFlowerVase();

        // What each person says, with their voice (StarterPuzzles/Resources/Practice)
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Cookie? What cookie? I've been playing cricket outside!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I was reading my book. I didn't eat anything!");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I was making coffee. The cookie was on the plate a minute ago!");

        // The one clue: the cookie in Rohan's hand
        BuildCookieInHandClue(scene.rohan.transform, scene.rohanRightPalm);
    }

    // A white plate with crumbs on it, where the cookie was
    static void BuildEmptyPlate(Vector3 position)
    {
        Transform plate = new GameObject("Empty Cookie Plate").transform;
        plate.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Plate", Vector3.zero, new Vector3(0.2f, 0.005f, 0.2f), Color.white, plate, false, 0.7f);
        Vector3[] crumbs = { new Vector3(0.03f, 0.008f, 0.02f), new Vector3(-0.04f, 0.008f, -0.01f), new Vector3(0.01f, 0.008f, -0.05f), new Vector3(-0.02f, 0.008f, 0.05f) };
        for (int i = 0; i < crumbs.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Cookie Crumb", crumbs[i], Vector3.one * 0.014f, CookieColor, new Vector3(0f, i * 40f, 0f), plate, false);
    }

    // Clue: a chocolate-chip cookie in the hand hanging by Rohan's side, with crumbs on his fingers
    static void BuildCookieInHandClue(Transform rohan, Vector3 rightPalm)
    {
        // A big clickable box round his hand and the cookie, poking out in front of his body
        Transform clue = ClueBuilder.MakeClueArea("Clue - Cookie in Hand", rohan, rightPalm,
            new Vector3(0.18f, 0.24f, 0.22f), new Vector3(0f, -0.04f, 0.05f));

        // The cookie stands up in his fingers, its face turned to the front so the player sees it clearly
        Transform cookie = new GameObject("Cookie in Hand").transform;
        cookie.SetParent(clue, false);
        cookie.localPosition = new Vector3(0f, -0.06f, 0.055f);
        GameObject body = Shapes.Part(PrimitiveType.Cylinder, "Cookie", Vector3.zero, new Vector3(0.13f, 0.008f, 0.13f), CookieColor, new Vector3(90f, 0f, 0f), cookie, false, 0.2f);
        Shapes.Glow(body, new Color(0.12f, 0.07f, 0.02f)); // a little warm glow so it shows against his clothes
        // Chocolate chips on the side facing the player
        Vector3[] chips = { new Vector3(-0.027f, 0.02f, 0.006f), new Vector3(0.02f, -0.027f, 0.006f), new Vector3(-0.032f, -0.032f, 0.006f), new Vector3(0.027f, 0.013f, 0.006f), new Vector3(0f, -0.006f, 0.006f) };
        foreach (Vector3 chip in chips)
            Shapes.Part(PrimitiveType.Sphere, "Chocolate Chip", chip, new Vector3(0.018f, 0.018f, 0.009f), ChocolateChip, cookie, false, 0.4f);

        // Crumbs on his fingers
        Vector3[] crumbs = { new Vector3(0.02f, 0.0f, 0.03f), new Vector3(-0.015f, -0.01f, 0.035f), new Vector3(0.005f, 0.015f, 0.03f) };
        for (int i = 0; i < crumbs.Length; i++)
            Shapes.Part(PrimitiveType.Cube, "Cookie Crumb", crumbs[i], Vector3.one * 0.012f, CookieColor, new Vector3(i * 30f, i * 45f, 0f), clue, false);

        ClueBuilder.AddClue(clue.gameObject,
            "Rohan is holding a chocolate-chip cookie, and there are crumbs on his fingers!",
            "Look at everyone's hands.");
    }
}

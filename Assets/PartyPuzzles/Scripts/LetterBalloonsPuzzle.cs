using System.Collections.Generic;
using UnityEngine;

// Party puzzle 4: "Happy Birthday, Meera!" - an easy task puzzle (not a mystery), a break among the easy mysteries.
// Mom bought five shiny letter balloons to spell MEERA on the living-room wall, but Rohan tried to carry all five at
// once and let go of them! They floated all over the house. The player hangs each letter on its numbered hook
// (1 to 5) so the name is spelled in order. A card under the hooks shows how it should look.
// The fun twist: there are two E's, and either E can go on hook 2 or hook 3 - both are right.
// Rohan let them go, so he is the "Culprit" only so that he blushes at the end.
public class LetterBalloonsPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "LetterBalloons/";

    // ---------- The letters and their hooks ----------
    const string Name = "MEERA";
    static readonly Color[] LetterColours =
    {
        new Color(0.95f, 0.25f, 0.45f), new Color(0.25f, 0.6f, 0.95f), new Color(0.3f, 0.8f, 0.45f), new Color(1f, 0.6f, 0.15f), new Color(0.65f, 0.35f, 0.9f),
    };
    const float LetterWidth = 0.3f, LetterHeight = 0.4f, Puffiness = 0.07f;   // how big and how puffy the foil letters are
    const float StringLength = 0.3f;                                          // the ribbon tail (hidden once it is hung up)

    // The hooks: high on the living-room back wall, above the TV (between the two windows)
    const float WallZ = PartyBuilder.BackZ - 0.1f;                  // the wall's inside face
    const float FirstHookX = -3.56f, HookGap = 0.48f;
    const float HookY = F + 2.65f;
    const float HookGap2 = 0.05f;                                   // the gap between the hook and the top of its letter
    static readonly Color HookGold = new Color(0.95f, 0.78f, 0.3f);

    // Where each balloon floated to (its middle) and the hint for it; the two E's are the same letter
    struct Floated
    {
        public int letter;          // position in MEERA (0 = M)
        public Vector3 spot;
        public string hint;
    }

    static readonly Floated[] Balloons =
    {
        new Floated { letter = 0, spot = new Vector3(-5.8f, F + 2.55f, 4.3f), hint = "The M floated up to the ceiling above the sofa." },
        new Floated { letter = 1, spot = new Vector3(-1.6f, F + 1.5f, 0.45f), hint = "An E is by the front window, next to the bunch of balloons." },
        new Floated { letter = 2, spot = new Vector3(-5.4f, F + 1.3f, -0.45f), hint = "An E floated out of the front door, onto the porch bench." },
        new Floated { letter = 3, spot = new Vector3(2.9f, F + 0.5f, 4.5f), hint = "The R is stuck under the end of the party table in the dining room." },
        new Floated { letter = 4, spot = new Vector3(4.6f, F + 2.1f, 8.25f), hint = "The A is floating next to the cake table." },
    };

    public override string Title => "Happy Birthday, Meera!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Letters hung up";

    public override string Story =>
        "Mom bought five shiny letter balloons to spell MEERA on the living-room wall. But Rohan tried to carry all five at once... " +
        "and let go! The letters floated all over the house.\n\n" +
        "Find all 5 letters and hang each one on its numbered hook, high on the wall above the TV, so the name is spelled in order. " +
        "The card under the hooks shows how it should look. Click a letter to pick it up, then click its hook.\n\n" +
        "Look closely: MEERA has two E's!";

    public override string Question => "Can you spell MEERA on the wall?";

    // Not a mystery: Rohan let go of the balloons, so he is the one who blushes when the name is up
    public override string Culprit => PartyPeople.Rohan;

    public override string SolvedText =>
        "Well done! M - E - E - R - A: the birthday girl's name shines on the wall! Meera is so happy she does a little dance, " +
        "and Rohan promises to carry balloons one at a time from now on.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mom, ByTheTv),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Meera, DiningByArch),
        new CastSpot(PartyPeople.Dadi, OnThePorch),
    };

    // Set up the party for this puzzle
    public override void Build(PuzzleScene scene)
    {
        // What each person says (in PartyPuzzles/Resources/LetterBalloons)
        Say(Person(scene, PartyPeople.Mom), "mom", "My letter balloons! They're supposed to spell MEERA on the wall, above the TV.");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I tried to carry all five at once... and WHOOSH, they floated away!");
        Say(Person(scene, PartyPeople.Meera), "meera", "M, E, E, R, A! That's me! Two E's, right next to each other!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "I saw a big shiny letter float out of the door, onto the porch!");

        PutBackTask task = new GameObject("Letter Balloons Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Which hook does it go on? Look at the card under the hooks!";

        // The five hooks (and the card that shows the name)
        PutBackOutline[] hooks = new PutBackOutline[Name.Length];
        for (int i = 0; i < Name.Length; i++) hooks[i] = BuildHook(task, i);
        BuildPlanCard();

        // The five balloons; each E fits on either E hook
        var letterOf = new Dictionary<PutBackItem, int>();
        foreach (Floated floated in Balloons)
        {
            PutBackItem balloon = AddBalloon(scene.game, task, floated);
            letterOf[balloon] = floated.letter;
            for (int i = 0; i < Name.Length; i++)
                if (Name[i] == Name[floated.letter]) hooks[i].accepts.Add(balloon);
        }

        // The tip for the wrong hook
        var hookOf = new Dictionary<PutBackOutline, int>();
        for (int i = 0; i < hooks.Length; i++) hookOf[hooks[i]] = i;
        task.wrongPlaceTip = (balloon, hook) =>
            "Hmm, hook " + (hookOf[hook] + 1) + " needs letter number " + (hookOf[hook] + 1) + " of MEERA: " + Name[hookOf[hook]] +
            ". That balloon is " + LetterWithArticle(Name[letterOf[balloon]]) + "!";
    }

    // "an M", "an E", "an R", "an A"
    static string LetterWithArticle(char letter) => "an " + letter;

    // Where hook number i is
    static Vector3 HookSpot(int i) => new Vector3(FirstHookX + i * HookGap, HookY, WallZ);

    // One gold hook on the wall with its number above it; the letter's string ties on here
    static PutBackOutline BuildHook(PutBackTask task, int i)
    {
        Vector3 hook = HookSpot(i);
        Shapes.Part(PrimitiveType.Sphere, "Gold Hook Paint", hook + new Vector3(0f, 0f, -0.02f), Vector3.one * 0.04f, HookGold, null, false, 0.9f);
        Transform tag = SchoolProps.OnSurface(null, "Hook Number " + (i + 1), hook + new Vector3(0f, 0.14f, -0.003f), Vector3.back);
        GameObject plate = Shapes.Part(PrimitiveType.Cylinder, "Hook Tag Paint", new Vector3(0f, 0f, 0.002f), new Vector3(0.12f, 0.002f, 0.12f), Color.white, new Vector3(90f, 0f, 0f), tag, false, 0.3f);
        SchoolProps.Write(tag, (i + 1).ToString(), Vector2.zero, 0.08f, new Color(0.3f, 0.2f, 0.5f));

        // Where the letter hangs: just below the hook, facing the room
        Transform hang = new GameObject("Hang Point").transform;
        hang.position = hook + new Vector3(0f, -HookGap2 - LetterHeight / 2f, -0.08f);

        PutBackOutline place = new GameObject("Place - hook " + (i + 1)).AddComponent<PutBackOutline>();
        place.transform.position = hook + new Vector3(0f, -0.2f, -0.12f);
        place.task = task;
        place.capacity = 1; // one letter per hook (the two E's both fit hooks 2 and 3)
        place.hangPoint = hang;
        place.placeName = "hook " + (i + 1);
        place.paint = new[] { plate.GetComponent<Renderer>() };
        place.holdingPrompt = "Hang {0} on hook " + (i + 1);
        place.emptyHandsPrompt = "Hook " + (i + 1);
        place.emptyHandsText = "This is hook " + (i + 1) + ". It needs letter number " + (i + 1) + " of MEERA - look at the card!";
        place.Setup(new Vector3(HookGap - 0.04f, 0.7f, 0.24f), Vector3.zero);
        return place;
    }

    // The card under the hooks (above the TV) showing how the name should look: numbers over letters
    static void BuildPlanCard()
    {
        Vector3 middle = new Vector3(FirstHookX + 2f * HookGap, F + 2.04f, WallZ);
        Transform card = SchoolProps.OnSurface(null, "Plan Card", middle, Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Plan Card Paper", new Vector3(0f, 0f, 0.003f), new Vector3(0.9f, 0.2f, 0.006f), new Color(1f, 0.97f, 0.88f), card, false, 0.2f);
        string numbers = "", letters = "";
        for (int i = 0; i < Name.Length; i++)
        {
            numbers += (i + 1) + (i < Name.Length - 1 ? "    " : "");
            letters += Name[i] + (i < Name.Length - 1 ? "    " : "");
        }
        SchoolProps.Write(card, numbers, new Vector2(0f, 0.045f), 0.05f, new Color(0.45f, 0.45f, 0.5f));
        SchoolProps.Write(card, letters, new Vector2(0f, -0.04f), 0.08f, new Color(0.85f, 0.2f, 0.45f));
    }

    // One shiny foil letter balloon (with its string), where it floated to
    static PutBackItem AddBalloon(GameManager game, PutBackTask task, Floated floated)
    {
        char letter = Name[floated.letter];
        GameObject holder = new GameObject("Letter Balloon " + letter);
        // Face the front door (where the player starts), so the letter can be read
        Vector3 away = floated.spot - PartyBuilder.InsideFrontDoor;
        away.y = 0f;
        holder.transform.SetPositionAndRotation(floated.spot, Quaternion.LookRotation(away.sqrMagnitude > 0.01f ? away : Vector3.forward));
        GameObject ribbon = BuildLetter(holder.transform, letter, LetterColours[floated.letter]);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = "the letter " + letter;
        item.task = task;
        item.landed = () => ribbon.SetActive(false); // on the wall it hangs from its hook: no ribbon tail
        item.Setup(new Vector3(LetterWidth + 0.12f, LetterHeight + 0.2f, 0.15f));
        item.step = new TaskStep("the letter " + letter + (letter == 'E' ? " (" + (floated.letter == 1 ? "first" : "second") + " E)" : ""), floated.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // A puffy foil letter made of rounded strokes, centred on the holder and readable from its front (-Z),
    // with a curly ribbon hanging from it. Returns the ribbon.
    static GameObject BuildLetter(Transform holder, char letter, Color colour)
    {
        Transform letterGroup = new GameObject("Letter").transform;
        letterGroup.SetParent(holder, false);
        float w = LetterWidth / 2f, h = LetterHeight / 2f;
        switch (letter)
        {
            case 'M':
                Stroke(letterGroup, new Vector2(-w, -h), new Vector2(-w, h), colour);
                Stroke(letterGroup, new Vector2(-w, h), new Vector2(0f, 0f), colour);
                Stroke(letterGroup, new Vector2(0f, 0f), new Vector2(w, h), colour);
                Stroke(letterGroup, new Vector2(w, h), new Vector2(w, -h), colour);
                break;
            case 'E':
                Stroke(letterGroup, new Vector2(-w, -h), new Vector2(-w, h), colour);
                Stroke(letterGroup, new Vector2(-w, h), new Vector2(w, h), colour);
                Stroke(letterGroup, new Vector2(-w, 0f), new Vector2(w * 0.6f, 0f), colour);
                Stroke(letterGroup, new Vector2(-w, -h), new Vector2(w, -h), colour);
                break;
            case 'R':
                Stroke(letterGroup, new Vector2(-w, -h), new Vector2(-w, h), colour);
                Stroke(letterGroup, new Vector2(-w, h), new Vector2(w * 0.5f, h), colour);
                Stroke(letterGroup, new Vector2(w * 0.5f, h), new Vector2(w, h * 0.5f), colour);
                Stroke(letterGroup, new Vector2(w, h * 0.5f), new Vector2(w * 0.5f, 0f), colour);
                Stroke(letterGroup, new Vector2(w * 0.5f, 0f), new Vector2(-w, 0f), colour);
                Stroke(letterGroup, new Vector2(-w * 0.1f, 0f), new Vector2(w, -h), colour);
                break;
            default: // 'A'
                Stroke(letterGroup, new Vector2(-w, -h), new Vector2(0f, h), colour);
                Stroke(letterGroup, new Vector2(0f, h), new Vector2(w, -h), colour);
                Stroke(letterGroup, new Vector2(-w * 0.5f, -h * 0.15f), new Vector2(w * 0.5f, -h * 0.15f), colour);
                break;
        }
        // The ribbon hanging down from the bottom of the letter
        return Shapes.Part(PrimitiveType.Cylinder, "Balloon String", new Vector3(0f, -h - StringLength / 2f, 0f), new Vector3(0.006f, StringLength / 2f, 0.006f), Color.white, holder, false, 0.3f);
    }

    // One puffy, shiny stroke of a letter, from a to b (in the letter's own flat space)
    static void Stroke(Transform letter, Vector2 a, Vector2 b, Color colour)
    {
        Vector2 along = b - a;
        float angle = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
        Vector2 middle = (a + b) / 2f;
        Shapes.Part(PrimitiveType.Capsule, "Balloon", new Vector3(middle.x, middle.y, 0f), new Vector3(Puffiness, along.magnitude / 2f + Puffiness / 2f, Puffiness * 0.7f),
            colour, new Vector3(0f, 0f, -angle), letter, false, 0.95f);
    }
}

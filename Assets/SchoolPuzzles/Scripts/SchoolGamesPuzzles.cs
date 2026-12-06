using UnityEngine;

// Five new kinds of game at school (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   SchoolHelperPuzzle      - Delivery Helper: bring Mrs. Sharma, Rohan, Meera and Aarav the things they ask for
//   SchoolHideSeekPuzzle    - Hide and Seek: help Mrs. Sharma find Rohan, Meera and Aarav at playtime
//   SchoolWhatChangedPuzzle - What Changed?: remember the playground, close your eyes, find the 4 changes
//   SchoolSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   SharmaPrizeBoxPuzzle    - Crack the Code: work out the 3 numbers of Mrs. Sharma's prize box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// School puzzle 5: "School Helper" - everyone has left something somewhere. Talk to them to hear what they need,
// find it, and bring it to them.
public class SchoolHelperPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolHelper/";
    const float F = SchoolBuilder.FloorY;

    public override string Title => "School Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "It's a busy morning at school, and everyone has left something somewhere - you're the helper!\n\n" +
        "Click on Mrs. Sharma, Rohan, Meera and Aarav to hear what each of them needs. Then find it, pick it up, and click " +
        "on the person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Mrs. Sharma has her chalk, Rohan has his football, Meera has her water bottle and Aarav " +
        "has his library book. Mrs. Sharma gives you a gold star!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(2.8f, F, 1.0f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-3.5f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(4.5f, 0f, -4.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC sharma = Person(scene, SchoolPeople.Sharma), rohan = Person(scene, SchoolPeople.Rohan);
        SuspectNPC meera = Person(scene, SchoolPeople.Meera), aarav = Person(scene, SchoolPeople.Aarav);
        Say(sharma, "sharma", "Could you bring me my box of chalk, please? I left it on the veranda bench.");
        Say(rohan, "rohan", "My football is stuck in the goal at the end of the pitch! Can you get it for me?");
        Say(meera, "meera", "I can't find my water bottle! I think I left it by the water cooler.");
        Say(aarav, "aarav", "I left my library book at the bottom of the slide. Could you bring it to me?");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toSharma = FindGames.DeliveryReceiver(task, sharma, RightPalm(scene, SchoolPeople.Sharma), "Mrs. Sharma");
        PutBackOutline toRohan = FindGames.DeliveryReceiver(task, rohan, RightPalm(scene, SchoolPeople.Rohan), "Rohan");
        PutBackOutline toMeera = FindGames.DeliveryReceiver(task, meera, RightPalm(scene, SchoolPeople.Meera), "Meera");
        PutBackOutline toAarav = FindGames.DeliveryReceiver(task, aarav, RightPalm(scene, SchoolPeople.Aarav), "Aarav");

        FindGames.AddDelivery(scene.game, task, BuildChalkBox(SchoolBuilder.VerandaBenchSeat + new Vector3(0.3f, 0.015f, -0.05f)), "the box of chalk", new Vector3(0.26f, 0.1f, 0.16f),
            toSharma, sharma, "My chalk! Now I can write on the blackboard. Thank you!", "Mrs. Sharma's box of chalk is on the bench on the veranda, in front of the science lab.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.Football(new Vector3(-1.35f, 0.11f, -7.0f), "Delivery - football"), "the football", new Vector3(0.26f, 0.26f, 0.26f),
            toRohan, rohan, "My football! Now we can play a match!", "Rohan's football is inside the football goal in the middle of the playground.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.WaterBottle(new Vector3(-11.7f, F, 1.9f), new Color(0.95f, 0.45f, 0.65f), "Delivery - water bottle"), "the water bottle", new Vector3(0.14f, 0.28f, 0.14f),
            toMeera, meera, "My water bottle! I was SO thirsty. Thank you!", "Meera's water bottle is on the veranda floor next to the water cooler, at the far end of the veranda.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.Book(new Vector3(8.7f, 0.005f, -3.85f), 25f, new Color(0.2f, 0.55f, 0.3f), "Delivery - library book"), "the library book", new Vector3(0.28f, 0.1f, 0.22f),
            toAarav, aarav, "My book! Now I can finish my story. You're the best!", "Aarav's library book is on the ground at the bottom of the slide.");
    }

    // A small white box of coloured chalk sticks
    static GameObject BuildChalkBox(Vector3 position)
    {
        GameObject box = new GameObject("Delivery - box of chalk");
        box.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 10f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Chalk Box Paper", new Vector3(0f, 0.025f, 0f), new Vector3(0.2f, 0.05f, 0.1f), Color.white, box.transform, false, 0.2f);
        Color[] chalk = { Color.white, new Color(1f, 0.9f, 0.3f), new Color(0.95f, 0.5f, 0.6f), new Color(0.5f, 0.75f, 1f) };
        for (int i = 0; i < chalk.Length; i++)
            Shapes.Part(PrimitiveType.Cylinder, "Chalk Stick", new Vector3(-0.06f + i * 0.04f, 0.055f, 0f), new Vector3(0.015f, 0.04f, 0.015f), chalk[i], new Vector3(90f, 0f, 0f), box.transform, false, 0.1f);
        return box;
    }
}

// ================= Hide and Seek =================

// School puzzle 7: "Hide and Seek" - it's playtime, and Mrs. Sharma can't find Rohan, Meera and Aarav. Something gives
// each of them away: Rohan is inside the football goal (but nets have holes!), Meera is behind a pillar that's thinner
// than she is, and the top of Aarav's head pokes up behind a bench. Their names are hidden until they are found.
public class SchoolHideSeekPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolHideSeek/";
    const float F = SchoolBuilder.FloorY;
    static readonly Vector3 RohanSpot = new Vector3(-1.25f, 0f, -7.25f);   // inside the football goal, behind the net
    static readonly Vector3 MeeraSpot = new Vector3(-6f, 0f, -0.2f);       // behind a veranda pillar, on the playground side
    static readonly Vector3 AaravSpot = new Vector3(1.5f, -0.3f, -12.5f);  // crouching behind the bench under the far tree

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "It's playtime, and Rohan, Meera and Aarav are playing hide and seek - but Mrs. Sharma can't find them anywhere!\n\n" +
        "Help her look. Look carefully for anything that gives them away: someone you can see through a net, a pillar that's " +
        "too thin, the top of a head! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was inside the football goal, Meera was behind a pillar, and Aarav was behind the bench under " +
        "the tree. Mrs. Sharma says you're the best seeker in the school!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(0.5f, F, 1.8f)),
        new CastSpot(SchoolPeople.Rohan, RohanSpot),
        new CastSpot(SchoolPeople.Meera, MeeraSpot),
        new CastSpot(SchoolPeople.Aarav, AaravSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "It's playtime, and Rohan, Meera and Aarav are hiding. Can you help me find them?");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Aww! I forgot that nets have holes in them!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "That pillar was thinner than I thought! You found me!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "You found me! I thought nobody would look behind the bench!");

        FindGames.Hide(scene.game, Person(scene, SchoolPeople.Rohan), RohanSpot, -90f,
            FindSpot.Create("Rohan in the goal", new Vector3(-1.4f, 0.8f, -7.25f), new Vector3(0.9f, 1.6f, 1.4f), "", "Found Rohan inside the football goal!",
                FindGames.Step(scene.game, "Rohan", "Look at the football goal in the middle of the playground. Nets have holes - can you see someone through it?")));

        FindGames.Hide(scene.game, Person(scene, SchoolPeople.Meera), MeeraSpot, 180f,
            FindSpot.Create("Meera behind the pillar", new Vector3(-6f, 0.9f, -0.15f), new Vector3(0.9f, 1.8f, 0.75f), "", "Found Meera behind a pillar!",
                FindGames.Step(scene.game, "Meera", "Look along the pillars at the front of the veranda. Is one pillar a bit too wide?")));

        FindGames.Hide(scene.game, Person(scene, SchoolPeople.Aarav), AaravSpot, 0f,
            FindSpot.Create("Aarav behind the bench", new Vector3(1.5f, 0.55f, -12.3f), new Vector3(1.8f, 1.1f, 0.9f), "", "Found Aarav behind the bench!",
                FindGames.Step(scene.game, "Aarav", "Look at the bench under the tree at the far end of the playground. Can you see the top of someone's head?")));
    }
}

// ================= What Changed? =================

// School puzzle 9: "What Changed?" - look round the playground for 30 seconds, then close your eyes: 4 things change -
// a colour (the slide), a time (the veranda clock), something gone (the school flag), something new (a football).
public class SchoolWhatChangedPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolWhatChanged/";
    const float F = SchoolBuilder.FloorY;
    const float LookSeconds = 30f;
    static readonly Vector3 SlideMiddle = new Vector3(8.5f, 0.8f, -5.4f);
    static readonly Vector3 FlagPole = new Vector3(2f, 0f, -2.2f);
    static readonly Vector3 BallSpot = new Vector3(6f, 0.11f, -1.5f);

    // Start on the playground, looking at the front of the school
    public override Vector3 PlayerStart => new Vector3(4f, 0f, -3.5f);
    public override float PlayerFacing => 0f;

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game at school! You have 30 seconds to look all round the playground and the veranda, and remember " +
        "everything you see.\n\nThen close your eyes... and 4 things will change! When you open them, find each thing that " +
        "changed and click it.\n\nLook at colours, times, and things that are new or gone. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The slide turned blue, the veranda clock jumped from 10:30 to 2:00, the school flag vanished from " +
        "its pole, and a football appeared on the playground. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(-1.0f, F, 1.6f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0.5f, 0f, -4.5f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(2.5f, 0f, -5.5f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(6.5f, 0f, -8f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "A good detective remembers everything. Let's see how good your memory is!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Don't forget to look up high too!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Look at everything really carefully before you close your eyes!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "I'm going to remember EVERYTHING. Well... most things.");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The red slide turns blue
        var slide = FindGameProps.Parts("Playground", new[] { "Slide", "Slide Side" }, SlideMiddle, 2.5f);
        game.AddChange(Spot(scene.game, "the slide", SlideMiddle + new Vector3(0f, 0.1f, 0f), new Vector3(0.9f, 1.9f, 3.0f),
            "Yes! The slide was RED - now it's BLUE!", "Look at the slide. Did something change colour?"),
            () => FindGameProps.Paint(slide, new Color(0.2f, 0.4f, 0.9f)));

        // 2. The veranda clock jumps from 10:30 to 2:00
        game.AddChange(Spot(scene.game, "the clock", SchoolBuilder.VerandaClockCentre, new Vector3(0.6f, 0.6f, 0.3f),
            "Yes! The clock said 10:30 - now it says 2:00!", "Look at the clock on the veranda wall. What time did it show before?"),
            () => { if (SchoolBuilder.VerandaClock != null) SchoolBuilder.VerandaClock.Set(2, 0); });

        // 3. The school flag vanishes from the top of the pole
        var flag = FindGameProps.Parts("Playground", new[] { "School Flag", "Flag Sun" }, FlagPole + new Vector3(0.48f, 5.75f, 0f), 1f);
        game.AddChange(Spot(scene.game, "the flag", FlagPole + new Vector3(0f, 0.8f, 0f), new Vector3(1.3f, 1.6f, 1.3f),
            "Yes! The blue school flag has VANISHED from the top of the pole!", "Look up at the flag pole. Is something missing from the top?"),
            () => { foreach (Renderer part in flag) part.gameObject.SetActive(false); });

        // 4. A football appears on the playground
        GameObject ball = FindGameProps.Football(BallSpot);
        ball.SetActive(false);
        game.AddChange(Spot(scene.game, "the football", BallSpot, new Vector3(0.5f, 0.5f, 0.5f),
            "Yes! That football wasn't there before - it's NEW!", "Look at the playground near the school. Is there something that wasn't there before?"),
            () => ball.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// School puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on the bench under the big tree,
// the water cooler dripping, an alarm clock ticking under the veranda bench, and a squeaky duck in a flower pot.
public class SchoolSoundsPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolSounds/";
    const float F = SchoolBuilder.FloorY;

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, drip, tick, squeak! Strange sounds keep coming from different places round the school.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mr. Kapoor's phone on the bench under the tree, the dripping water cooler, an alarm clock under " +
        "the veranda bench and Rohan's squeaky duck in a flower pot. You're a real sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Kapoor, new Vector3(3.5f, F, 1.5f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-3.5f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Priya, new Vector3(-5.5f, F, 1.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Kapoor), "kapoor", "Have you seen my phone? I can hear it ringing, but I can't find it!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Follow your ears! The sound gets louder when you get closer.");
        Say(Person(scene, SchoolPeople.Priya), "priya", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mr. Kapoor's phone, ringing on the bench under the big tree
        Vector3 phone = SchoolBuilder.PlaygroundBench + new Vector3(0f, 0.47f, 0.25f);
        FindGameProps.Phone(phone, 70f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Mr. Kapoor's phone, ringing on the bench under the tree!",
            "The ringing comes from the bench under the big tree, on the far side of the playground."), Load("ring"), "a phone ringing");

        // 2. The water cooler at the end of the veranda, dripping
        Vector3 tap = new Vector3(-11.88f, F + 0.97f, 2.52f);
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", tap + new Vector3(0f, -0.06f, 0f), new Vector3(0.015f, 0.025f, 0.015f), new Color(0.6f, 0.8f, 0.95f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping water cooler", new Vector3(-11.85f, F + 0.9f, 2.4f), new Vector3(0.4f, 0.6f, 0.7f), "Found it: the water cooler, going drip... drip... drip!",
            "The dripping comes from the water cooler, at the far end of the veranda."), Load("drip"), "something dripping");

        // 3. An alarm clock ticking under the veranda bench
        Vector3 clock = new Vector3(-0.8f, F, 2.45f);
        FindGameProps.AlarmClock(clock, 180f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, -0.05f), new Vector3(0.45f, 0.3f, 0.45f), "Found it: an alarm clock, hiding under the veranda bench!",
            "The ticking comes from the bench on the veranda, in front of the science lab - look low down, under it."), Load("tick"), "something ticking");

        // 4. Rohan's squeaky duck in the big flower pot outside Class 5B
        Vector3 duck = SchoolBuilder.ClassroomPotSpot + new Vector3(0.12f, 0.42f, -0.1f);
        FindGameProps.RubberDuck(duck, 180f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.1f, 0f), new Vector3(0.55f, 0.45f, 0.55f), "Found it: Rohan's squeaky toy duck, in the flower pot!",
            "The squeaking comes from the big flower pot outside Class 5B."), Load("squeak"), "something squeaking");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// School puzzle 13: "Mrs. Sharma's Prize Box" - the class prize box has a lock with 3 number wheels.
//   1. Read Mrs. Sharma's note (on the veranda bench, next to the box).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many football GOALS on the pitch (2), 2nd = how many STEPS on the slide's ladder (5),
//        3rd = how many doors on the veranda have a SIGN above them (4)
//   3. Turn the wheels to 2-5-4 and press OPEN (a wrong try costs a star).
public class SharmaPrizeBoxPuzzle : SchoolPuzzle
{
    protected override string VoiceFolder => "SchoolCode/";
    const float F = SchoolBuilder.FloorY;
    static readonly Color BoxRed = new Color(0.75f, 0.2f, 0.2f);
    static readonly int[] Code = { 2, 5, 4 };
    const string NoteText =
        "PRIZE BOX CODE\n1st: how many GOALS\non the football pitch?\n2nd: how many STEPS\non the slide's ladder?\n3rd: how many DOORS\nhave a sign above?";
    static readonly Vector3 BoxSpot = SchoolBuilder.VerandaBenchSeat + new Vector3(-0.35f, 0.015f, -0.05f);
    static readonly Vector3 NoteSpot = SchoolBuilder.VerandaBenchSeat + new Vector3(0.4f, 0.017f, -0.05f);

    public override string Title => "Mrs. Sharma's Prize Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Mrs. Sharma's prize box has a lock with 3 number wheels - and she's challenged Class 5B to open it!\n\n" +
        "First read her note, on the veranda bench next to the box. It tells you where each number is hiding round the " +
        "school. Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack the code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The prize box is open! The code was 2 - 5 - 4: two goals, five ladder steps and four door signs. " +
        "Inside are shiny gold medals for everyone in Class 5B!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SchoolPeople.Sharma, new Vector3(0.6f, F, 1.6f)),
        new CastSpot(SchoolPeople.Rohan, new Vector3(0f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Meera, new Vector3(-3.5f, 0f, -1.4f)),
        new CastSpot(SchoolPeople.Aarav, new Vector3(4.5f, 0f, -4.6f)),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SchoolPeople.Sharma), "sharma", "My prize box has a number lock. The clues are on my note, on the veranda bench!");
        Say(Person(scene, SchoolPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, SchoolPeople.Meera), "meera", "Count really carefully - every number is somewhere round the school!");
        Say(Person(scene, SchoolPeople.Aarav), "aarav", "Read the note first. It tells you where to look.");

        // The red prize box on the veranda bench (gold medals inside), its lock facing the playground
        CodeLock codeLock = FindGames.BuildCodeBox("Prize Box", BoxSpot, 0f, new Vector3(0.38f, 0.2f, 0.28f), BoxRed, Code, box =>
        {
            for (int i = 0; i < 4; i++)
                Shapes.Part(PrimitiveType.Cylinder, "Gold Medal", new Vector3(-0.12f + i * 0.08f, 0.17f, 0f), new Vector3(0.06f, 0.006f, 0.06f), new Color(1f, 0.82f, 0.25f), box, false, 0.9f);
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Mrs. Sharma's note", NoteSpot, 0f, NoteText,
            "Mrs. Sharma's note is on the veranda bench in front of the science lab, next to the red prize box.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the football goal", position = new Vector3(-1.4f, 0.8f, -7.25f), size = new Vector3(1.0f, 1.7f, 2.6f), prompt = "Count the goals",
                    foundText = "A football goal! How many goals are there on the WHOLE pitch? That's the 1st number of the code.",
                    stepName = "1st number: the goals", hint = "The 1st number: count the football goals on the pitch - look at BOTH ends!" },
                new CodeClue { name = "the slide", position = new Vector3(8.5f, 0.8f, -6.75f), size = new Vector3(0.8f, 1.8f, 0.8f), prompt = "Count the ladder steps",
                    foundText = "The slide's ladder! How many steps does it have? That's the 2nd number of the code.",
                    stepName = "2nd number: the slide", hint = "The 2nd number: count the steps on the ladder of the slide." },
                new CodeClue { name = "the door signs", position = new Vector3(SchoolBuilder.LabDoorX, F + 2.55f, SchoolBuilder.RoomFrontZ - 0.2f), size = new Vector3(1.4f, 0.5f, 0.4f), prompt = "Count the door signs",
                    foundText = "A door sign! How many doors along the veranda have a sign above them? That's the 3rd number of the code.",
                    stepName = "3rd number: the door signs", hint = "The 3rd number: walk along the veranda and count the doors with a sign above them." },
            });
    }
}

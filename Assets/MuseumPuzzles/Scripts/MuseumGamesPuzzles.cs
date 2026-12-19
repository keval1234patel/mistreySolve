using UnityEngine;

// Five kinds of game at the museum (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   MuseumHelperPuzzle       - Delivery Helper: bring Mr. Das, Dr. Iyer, Nina and Dadi what they lost
//   MuseumHideSeekPuzzle     - Hide and Seek: help Nina find Rohan, Meera and Dad
//   MuseumWhatChangedPuzzle  - What Changed?: remember the front of the museum, close your eyes, find the 4 changes
//   MuseumSoundsPuzzle       - Sound Detective: follow each sound to the thing making it
//   MuseumCodePuzzle         - Crack the Code: count the treasures to open Dr. Iyer's treasure box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Museum puzzle 5: "Museum Helper" - four people have lost something. Talk to them to hear what they need, find it,
// and bring it to them.
public class MuseumHelperPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumHelper/";

    public override string Title => "Museum Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "Four people at the museum have lost something!\n\nClick on Mr. Das, Dr. Iyer, Nina and Dadi to hear what " +
        "they need. Find it, pick it up, and click the person to give it to them.";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Everyone has their things back. Even Rexy looks happy!";

    public override CastSpot[] Cast => new[]
    {
        DasAtDesk,
        new CastSpot(MuseumPeople.Iyer, AtJewels),
        new CastSpot(MuseumPeople.Nina, AtDino),
        new CastSpot(MuseumPeople.Dadi, AtWestBench),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC das = Person(scene, MuseumPeople.Das), iyer = Person(scene, MuseumPeople.Iyer);
        SuspectNPC nina = Person(scene, MuseumPeople.Nina), dadi = Person(scene, MuseumPeople.Dadi);
        Say(das, "das", "I can't find my torch! I think I left it on the bench in the Egypt corner.");
        Say(iyer, "iyer", "I've lost my magnifying glass. I put it down on a table in the cafe.");
        Say(nina, "nina", "Where's my tour flag? I left it on the bench in the art gallery.");
        Say(dadi, "dadi", "Oh, my glasses! I took them off to look at the meteorite, the rock from space.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toDas = FindGames.DeliveryReceiver(task, das, RightPalm(scene, MuseumPeople.Das), "Mr. Das");
        PutBackOutline toIyer = FindGames.DeliveryReceiver(task, iyer, RightPalm(scene, MuseumPeople.Iyer), "Dr. Iyer");
        PutBackOutline toNina = FindGames.DeliveryReceiver(task, nina, RightPalm(scene, MuseumPeople.Nina), "Nina");
        PutBackOutline toDadi = FindGames.DeliveryReceiver(task, dadi, RightPalm(scene, MuseumPeople.Dadi), "Dadi");

        FindGames.AddDelivery(scene.game, task, BuildTorch(OnBench(MuseumBuilder.EgyptBench, new Vector3(0f, 0f, -0.35f))), "the torch", new Vector3(0.35f, 0.2f, 0.35f),
            toDas, das, "My torch! Now I can check all the dark corners. Thank you!", "Mr. Das's torch is on the bench in the Egypt corner.");
        FindGames.AddDelivery(scene.game, task, BuildMagnifier(MuseumBuilder.CafeTableA + new Vector3(0.1f, 0.005f, 0.05f)), "the magnifying glass", new Vector3(0.35f, 0.2f, 0.35f),
            toIyer, iyer, "My magnifying glass! Now I can look at the tiny gems. Thank you!", "Dr. Iyer's magnifying glass is on the north table in the cafe.");
        FindGames.AddDelivery(scene.game, task, BuildFlag(OnBench(MuseumBuilder.GalleryBench, new Vector3(0f, 0f, 0.3f))), "the tour flag", new Vector3(0.5f, 0.25f, 0.5f),
            toNina, nina, "My tour flag! Now my visitors can find me. Thank you!", "Nina's tour flag is on the bench in the art gallery.");
        FindGames.AddDelivery(scene.game, task, BuildGlasses(MuseumBuilder.MeteoriteTop + new Vector3(0.25f, 0.005f, -0.25f)), "the glasses", new Vector3(0.3f, 0.2f, 0.3f),
            toDadi, dadi, "My glasses! Now I can read all the signs. Thank you, beta!", "Dadi's glasses are on the meteorite's plinth.");
    }

    // Mr. Das's big black torch
    static GameObject BuildTorch(Vector3 position)
    {
        GameObject torch = new GameObject("Delivery - torch");
        torch.transform.position = position;
        MuseumProps.Torch(torch.transform, Vector3.zero, 20f);
        return torch;
    }

    // Dr. Iyer's magnifying glass
    static GameObject BuildMagnifier(Vector3 position)
    {
        GameObject glass = new GameObject("Delivery - magnifying glass");
        glass.transform.position = position;
        MuseumProps.MagnifyingGlass(glass.transform, Vector3.zero, 40f);
        return glass;
    }

    // Nina's yellow tour flag on a stick, lying down
    static GameObject BuildFlag(Vector3 position)
    {
        GameObject flag = new GameObject("Delivery - tour flag");
        flag.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, 0f));
        Shapes.Part(PrimitiveType.Cylinder, "Flag Stick", new Vector3(0f, 0.015f, 0f), new Vector3(0.02f, 0.25f, 0.02f), new Color(0.3f, 0.3f, 0.32f), new Vector3(90f, 0f, 0f), flag.transform, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Flag Cloth", new Vector3(0.11f, 0.012f, 0.16f), new Vector3(0.2f, 0.01f, 0.15f), MuseumPeople.BandYellow, flag.transform, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Flag Print", new Vector3(0.11f, 0.019f, 0.16f), new Vector3(0.07f, 0.003f, 0.07f), MuseumPeople.GuideTeal, flag.transform, false, 0.2f);
        return flag;
    }

    // Dadi's reading glasses
    static GameObject BuildGlasses(Vector3 position)
    {
        GameObject glasses = new GameObject("Delivery - glasses");
        glasses.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 160f, 0f));
        Color frame = new Color(0.55f, 0.25f, 0.4f);
        for (int side = -1; side <= 1; side += 2)
        {
            CarnivalProps.TossRing(glasses.transform, new Vector3(side * 0.045f, 0.01f, 0f), 0.035f, frame, Vector3.zero);
            GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Lens Glass", new Vector3(side * 0.045f, 0.01f, 0f), new Vector3(0.065f, 0.002f, 0.065f), new Color(0.8f, 0.92f, 1f), glasses.transform, false, 0.98f);
            Shapes.SeeThrough(lens, 0.4f);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.08f, 0.01f, 0.06f), new Vector3(0.008f, 0.008f, 0.12f), frame, glasses.transform, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.015f, 0f), new Vector3(0.025f, 0.008f, 0.008f), frame, glasses.transform, false, 0.6f);
        return glasses;
    }
}

// ================= Hide and Seek =================

// Museum puzzle 7: "Hide and Seek" - Nina is the seeker, but she can't find Rohan, Meera and Dad. Something gives each
// of them away: Rohan's head pokes up behind the cafe counter, Meera's feet show under the DINOSAUR FACTS poster, and
// Dad is standing on the swan's plinth in the gallery, pretending to be a statue (with his coffee mug!). Names are
// hidden until they are found.
public class MuseumHideSeekPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumHideSeek/";
    static readonly Vector3 RohanSpot = new Vector3(MuseumBuilder.CafeCounterTop.x - 0.75f, 0f, MuseumBuilder.CafeCounterTop.z + 0.4f);   // crouching behind the counter
    static readonly Vector3 MeeraSpot = MuseumBuilder.PosterSpot + new Vector3(0f, 0f, 0.35f);                                           // behind the poster
    static readonly Vector3 DadSpot = MuseumBuilder.SculptureTop;                                                                        // on the swan's plinth

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Nina can't find Rohan, Meera and Dad! Help her look.\n\nLook for things that give them away, like feet " +
        "sticking out. Click their hiding place when you spot them.";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the cafe counter, Meera was behind the poster, and Dad was a statue!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Nina, AtEastBench + new Vector3(-1.6f, 0f, -1.0f)),
        new CastSpot(MuseumPeople.Rohan, RohanSpot),
        new CastSpot(MuseumPeople.Meera, MeeraSpot),
        new CastSpot(MuseumPeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        MuseumBuilder.Sculpture.gameObject.SetActive(false); // the swan has been moved away: Dad stands in its place

        Say(Person(scene, MuseumPeople.Nina), "nina", "I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me look?");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "Aww, you found me! The cafe counter is a great hiding place.");
        Say(Person(scene, MuseumPeople.Meera), "meera", "Hee hee! Did my shoes give me away?");
        Say(Person(scene, MuseumPeople.Dad), "dad", "You found me! I was being a statue. I'm very good at standing still!");

        FindGames.Hide(scene.game, Person(scene, MuseumPeople.Rohan), RohanSpot, 90f,
            FindSpot.Create("Rohan behind the counter", new Vector3(MuseumBuilder.CafeCounterTop.x - 0.3f, 1.0f, RohanSpot.z), new Vector3(1.3f, 1.6f, 1.2f), "", "Found Rohan behind the cafe counter!",
                FindGames.Step(scene.game, "Rohan", "Look behind the cafe counter. Is someone's head poking up?")));

        FindGames.Hide(scene.game, Person(scene, MuseumPeople.Meera), MeeraSpot, 0f,
            FindSpot.Create("Meera behind the poster", MuseumBuilder.PosterSpot + new Vector3(0f, 0.9f, 0.15f), new Vector3(1.6f, 1.9f, 0.8f), "", "Found Meera behind the DINOSAUR FACTS poster!",
                FindGames.Step(scene.game, "Meera", "Look under the DINOSAUR FACTS poster. Can you see any feet?")));

        FindGames.Hide(scene.game, Person(scene, MuseumPeople.Dad), DadSpot, -90f,
            FindSpot.Create("Dad on the plinth", DadSpot + new Vector3(0f, 0.9f, 0f), new Vector3(0.9f, 1.9f, 0.9f), "", "Found Dad! He was standing very still on the plinth, pretending to be a statue!",
                FindGames.Step(scene.game, "Dad", "Look at the statue in the art gallery. Does it have a coffee mug?")));
    }
}

// ================= What Changed? =================

// Museum puzzle 9: "What Changed?" - look round the front of the museum for 30 seconds, then close your eyes: 4 things
// change - a colour (the flowers on the guard's desk), a time (the clock above it), something moved (the big toy
// dinosaur) and something new (a party hat on Rexy).
public class MuseumWhatChangedPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumWhatChanged/";
    const float LookSeconds = 30f;

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game! Look around the front of the museum for 30 seconds and remember what you see.\n\nThen 4 " +
        "things will change. Find each one and click it.\n\nPress Start when you're ready!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The flowers turned yellow, the clock jumped to 10:30, the toy dinosaur moved to the bench, " +
        "and Rexy got a party hat!";

    public override CastSpot[] Cast => new[]
    {
        NinaAtDesk,
        DasAtDesk,
        new CastSpot(MuseumPeople.Meera, AtWestBench + new Vector3(-1.2f, 0f, 0f)),
        new CastSpot(MuseumPeople.Dad, AtEastBench),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Nina), "nina", "A good detective notices everything. Let's see if you can!");
        Say(Person(scene, MuseumPeople.Das), "das", "Look at my desk, my clock and my flowers. Remember everything!");
        Say(Person(scene, MuseumPeople.Meera), "meera", "I'm going to remember EVERYTHING. Even Rexy's teeth!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "Look carefully before you close your eyes. Even the toy dinosaur!");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The red flowers on the guard's desk turn yellow
        Vector3 flowers = MuseumBuilder.GuardDeskTop + new Vector3(0.75f, 0.3f, -0.1f);
        game.AddChange(Spot(scene.game, "the flowers", flowers, new Vector3(0.6f, 0.7f, 0.6f),
            "Yes! The flowers on the guard's desk were RED - now they're YELLOW!", "Look at the flowers on the guard's desk. Did they change colour?"),
            () =>
            {
                foreach (Renderer flower in MuseumBuilder.DeskFlowers)
                    flower.material.color = new Color(1f, 0.85f, 0.15f);
            });

        // 2. The clock above the guard's desk jumps from 10:00 to 10:30
        game.AddChange(Spot(scene.game, "the clock", MuseumBuilder.GuardClockSpot + new Vector3(0f, 0f, 0.1f), new Vector3(0.8f, 0.8f, 0.4f),
            "Yes! The clock said 10:00 - now it says 10:30!", "Look at the clock above the guard's desk. What time did it show?"),
            () => MuseumBuilder.GuardClock.Set(10, 30));

        // 3. The big toy dinosaur moves from the information desk to the bench in front of Rexy
        Vector3 newSpot = OnBench(MuseumBuilder.WestBench, new Vector3(0.35f, 0f, 0f));
        game.AddChange(Spot(scene.game, "the toy dinosaur", newSpot + new Vector3(0f, 0.25f, 0f), new Vector3(0.9f, 0.7f, 0.8f),
            "Yes! The big toy dinosaur was on the information desk - now it's on the bench!", "The big green toy dinosaur was on the information desk. Is it still there?"),
            () =>
            {
                MuseumBuilder.BigToyDino.position = newSpot;
                MuseumBuilder.BigToyDino.rotation = Quaternion.Euler(0f, 180f, 0f);
            });

        // 4. Rexy gets a striped party hat
        Transform hat = new GameObject("Party Hat").transform;
        hat.position = MuseumBuilder.RexyHeadTop;
        Color[] stripes = { new Color(1f, 0.3f, 0.5f), new Color(1f, 0.85f, 0.2f), new Color(0.3f, 0.6f, 1f) };
        for (int i = 0; i < 6; i++)
        {
            float w = 0.36f * (1f - i / 6f);
            Shapes.Part(PrimitiveType.Cylinder, "Party Hat", new Vector3(0f, i * 0.07f + 0.035f, 0f), new Vector3(w, 0.035f, w), stripes[i % 3], hat, false, 0.4f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Hat Pompom", new Vector3(0f, 0.45f, 0f), Vector3.one * 0.1f, Color.white, hat, false, 0.2f);
        hat.gameObject.SetActive(false);
        game.AddChange(Spot(scene.game, "Rexy", MuseumBuilder.RexyHeadTop + new Vector3(0f, -0.1f, 0f), new Vector3(1.4f, 1.0f, 1.0f),
            "Yes! Rexy is wearing a party hat now!", "Look at Rexy's head. Is he wearing something new?"),
            () => hat.gameObject.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Museum puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on a bench in front of Rexy, an
// alarm clock ticking on the Egypt bench, a squeaky toy duck on the gallery bench, and the drinking fountain dripping.
public class MuseumSoundsPuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Strange sounds are coming from around the museum!\n\nThe sound gets louder as you get closer. The words at " +
        "the top help too: Cold, Warm, Hot! Click the thing making the sound.\n\nTurn your sound on!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found the phone, the alarm clock, the squeaky duck and the dripping water fountain.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Mom, AtInfoDesk),
        new CastSpot(MuseumPeople.Rohan, AtDinoTail),
        new CastSpot(MuseumPeople.Iyer, AtJewels),
        new CastSpot(MuseumPeople.Nina, AtSculpture),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "A museum should be quiet! Please find those noises for me.");
        Say(Person(scene, MuseumPeople.Nina), "nina", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on the bench on the right, in front of Rexy
        Vector3 phone = OnBench(MuseumBuilder.EastBench, new Vector3(0.4f, 0f, 0f));
        FindGameProps.Phone(phone, 20f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.5f, 0.35f, 0.5f), "Found it: Mom's phone, ringing on the bench in front of Rexy!",
            "The ringing comes from a bench in front of Rexy."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking on the Egypt bench
        Vector3 clock = OnBench(MuseumBuilder.EgyptBench, new Vector3(0f, 0f, 0.4f));
        FindGameProps.AlarmClock(clock, -90f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: an alarm clock, ticking on the bench in the Egypt corner!",
            "The ticking comes from the bench in the Egypt corner."), Load("tick"), "something ticking");

        // 3. A squeaky toy duck on the gallery bench
        Vector3 duck = OnBench(MuseumBuilder.GalleryBench, new Vector3(0f, 0f, -0.4f));
        FindGameProps.RubberDuck(duck, 90f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: a squeaky toy duck, on the bench in the art gallery!",
            "The squeaking comes from the bench in the art gallery."), Load("squeak"), "something squeaking");

        // 4. The drinking fountain by the doors, going drip... drip... drip
        Vector3 tap = MuseumBuilder.WaterTap;
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", tap + new Vector3(0f, -0.04f, 0.02f), new Vector3(0.015f, 0.022f, 0.015f), new Color(0.6f, 0.8f, 1f), null, false, 1f);
        Shapes.Part(PrimitiveType.Cylinder, "Water Puddle", new Vector3(tap.x, 0.005f, tap.z + 0.25f), new Vector3(0.3f, 0.002f, 0.24f), new Color(0.6f, 0.8f, 1f), null, false, 0.95f);
        hunt.AddSound(Sound(scene.game, "the dripping fountain", tap + new Vector3(0f, -0.1f, 0.1f), new Vector3(0.6f, 0.6f, 0.5f), "Found it: the drinking fountain by the doors, going drip... drip... drip!",
            "The dripping comes from the drinking fountain, near the guard's desk."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Museum puzzle 13: "Dr. Iyer's Treasure Box" - her treasure box has a lock with 3 number wheels.
//   1. Read her note (on the information desk, next to the box).
//   2. Count the treasures to find each number:
//        1st = how many PAINTINGS in the art gallery (4), 2nd = how many GLASS CASES in the jewel room (3),
//        3rd = how many SHIELDS on the wall above the knight (5)
//   3. Turn the wheels to 4-3-5 and press OPEN (a wrong try costs a star).
public class MuseumCodePuzzle : MuseumPuzzle
{
    protected override string VoiceFolder => "MuseumCode/";
    static readonly Color BoxPurple = new Color(0.45f, 0.22f, 0.55f);
    static readonly int[] Code = { 4, 3, 5 };
    const string NoteText =
        "TREASURE BOX CODE\n1st: how many\nPAINTINGS?\n2nd: how many\nGLASS CASES in\nthe jewel room?\n3rd: how many\nSHIELDS on\nthe wall?";
    static readonly Vector3 BoxSpot = MuseumBuilder.InfoDeskTop + new Vector3(0.25f, 0f, 0.05f);
    static readonly Vector3 NoteSpot = MuseumBuilder.InfoDeskTop + new Vector3(-0.3f, 0.002f, 0.05f);

    public override string Title => "Dr. Iyer's Treasure Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Dr. Iyer's treasure box has a lock with 3 number wheels. Can you open it?\n\nRead her note on the " +
        "information desk. It tells you what to count.\n\nSet the wheels, then press the red OPEN button. Each wrong " +
        "try loses a star!";
    public override string Question => "Can you crack Dr. Iyer's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! It's open! The code was 4 - 3 - 5: four paintings, three glass cases and five shields. Inside is a " +
        "JUNIOR CURATOR badge!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(MuseumPeople.Iyer, AtInfoDesk),
        new CastSpot(MuseumPeople.Rohan, AtWestBench),
        new CastSpot(MuseumPeople.Meera, AtEgypt),
        new CastSpot(MuseumPeople.Dad, AtDinoHead),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, MuseumPeople.Iyer), "iyer", "My treasure box has a number lock! The clues are on my note, on the information desk.");
        Say(Person(scene, MuseumPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, MuseumPeople.Meera), "meera", "Count really carefully. Every one counts!");
        Say(Person(scene, MuseumPeople.Dad), "dad", "Read Dr. Iyer's note first. It tells you what to count.");

        // The purple treasure box (a badge inside), its lock facing the hall (north)
        CodeLock codeLock = FindGames.BuildCodeBox("Treasure Box", BoxSpot, 180f, new Vector3(0.4f, 0.22f, 0.3f), BoxPurple, Code, box =>
        {
            Shapes.Part(PrimitiveType.Cube, "Cushion", new Vector3(0f, 0.12f, 0f), new Vector3(0.3f, 0.04f, 0.2f), MuseumBuilder.MuseumRed, box, false, 0.2f);
            GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Curator Badge", new Vector3(0f, 0.16f, 0f), new Vector3(0.08f, 0.005f, 0.08f), MuseumBuilder.Gold, box, false, 0.9f);
            Shapes.Glow(badge, new Color(0.3f, 0.24f, 0.05f));
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Dr. Iyer's note", NoteSpot, 180f, NoteText,
            "The note is on the information desk by the front doors, next to the purple box.",
            "Set the wheels to your 3 numbers, then press OPEN.",
            new[]
            {
                new CodeClue { name = "the paintings", position = new Vector3(11.9f, 2.0f, -5.0f), size = new Vector3(4.2f, 2.0f, 9.8f), prompt = "Count the paintings",
                    foundText = "The art gallery! How many paintings can you see? That's the 1st number.",
                    stepName = "1st number: the paintings", hint = "1st number: count the paintings in the art gallery (look at every wall!)." },
                new CodeClue { name = "the glass cases", position = new Vector3(10.6f, 1.3f, 6.9f), size = new Vector3(6.0f, 1.0f, 4.0f), prompt = "Count the glass cases",
                    foundText = "The jewel room! How many glass cases can you see? That's the 2nd number.",
                    stepName = "2nd number: the glass cases", hint = "2nd number: count the glass cases in the CROWNS AND JEWELS room." },
                new CodeClue { name = "the shields", position = new Vector3(MuseumBuilder.KnightSpot.x, 2.85f, MuseumBuilder.MaxZ - 0.3f), size = new Vector3(6.0f, 1.0f, 0.6f), prompt = "Count the shields",
                    foundText = "The shields above the knight! How many can you see? That's the 3rd number.",
                    stepName = "3rd number: the shields", hint = "3rd number: count the shields on the wall above the knight." },
            });
    }
}

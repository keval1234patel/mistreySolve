using UnityEngine;

// Five new kinds of game on the space station (all easy, all task puzzles - not mysteries), the same kinds as in the
// kitchen:
//   SpaceHelperPuzzle      - Delivery Helper: bring Commander Asha, Dr. Osei, Chef Marco and Dadi what they need
//   SpaceHideSeekPuzzle    - Hide and Seek: help Commander Asha find Rohan, Meera and Dad
//   SpaceWhatChangedPuzzle - What Changed?: remember the station, close your eyes, find the 4 changes
//   SpaceSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   MissionBoxPuzzle       - Crack the Code: work out the 3 numbers of Commander Asha's mission box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Space puzzle 5: "Space Helper" - everyone on the station needs something. Talk to them to hear what they need,
// find it, and bring it to them.
public class SpaceHelperPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceHelper/";

    public override string Title => "Space Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "Life on a space station is busy, and everyone has left something somewhere - you're the helper!\n\n" +
        "Click on Commander Asha, Dr. Osei, Chef Marco and Dadi to hear what each of them needs. Then find it, pick it up, and click " +
        "on the person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Commander Asha has her tablet, Dr. Osei has his goggles, Chef Marco has his recipe book and Dadi " +
        "has her knitting. Bolt the robot does a happy little spin for you!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Marco, AtGalley),
        new CastSpot(SpacePeople.Dadi, AtWindow),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC asha = Person(scene, SpacePeople.Asha), osei = Person(scene, SpacePeople.Osei);
        SuspectNPC marco = Person(scene, SpacePeople.Marco), dadi = Person(scene, SpacePeople.Dadi);
        Say(asha, "asha", "Could you bring me my mission tablet, please? I left it on the floor by the telescope.");
        Say(osei, "osei", "I need my safety goggles! I left them on a shelf in the space garden.");
        Say(marco, "marco", "My recipe book! I left it on the mission table. I can't cook lunch without it!");
        Say(dadi, "dadi", "Beta, could you fetch my knitting? I left it in sleeping pod number 3.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toAsha = FindGames.DeliveryReceiver(task, asha, RightPalm(scene, SpacePeople.Asha), "Commander Asha");
        PutBackOutline toOsei = FindGames.DeliveryReceiver(task, osei, RightPalm(scene, SpacePeople.Osei), "Dr. Osei");
        PutBackOutline toMarco = FindGames.DeliveryReceiver(task, marco, RightPalm(scene, SpacePeople.Marco), "Chef Marco");
        PutBackOutline toDadi = FindGames.DeliveryReceiver(task, dadi, RightPalm(scene, SpacePeople.Dadi), "Dadi");

        FindGames.AddDelivery(scene.game, task, BuildTablet(SpaceBuilder.TelescopeSpot + new Vector3(0.5f, 0.006f, -0.5f)), "the mission tablet", new Vector3(0.28f, 0.1f, 0.32f),
            toAsha, asha, "My mission tablet! Now I can plan today's space walk. Thank you!", "Commander Asha's tablet is on the floor next to the telescope, by the big window.");
        FindGames.AddDelivery(scene.game, task, BuildGoggles(new Vector3(-13.25f, 0.62f, -1.6f)), "the safety goggles", new Vector3(0.22f, 0.12f, 0.16f),
            toOsei, osei, "My goggles! Safety first in the science lab. Thank you!", "Dr. Osei's goggles are on the bottom shelf of the plant racks, in the space garden.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.Book(SpaceBuilder.MissionTableTop + new Vector3(0.5f, 0f, -0.45f), 30f, new Color(0.85f, 0.3f, 0.2f), "Delivery - recipe book"), "the recipe book", new Vector3(0.28f, 0.1f, 0.22f),
            toMarco, marco, "My recipe book! Now I can make my famous space curry. Grazie!", "Chef Marco's recipe book is on the round mission table.");
        FindGames.AddDelivery(scene.game, task, BuildKnitting(SpaceBuilder.PodMattress(2) + new Vector3(0.3f, 0f, 0.35f)), "the knitting", new Vector3(0.3f, 0.15f, 0.25f),
            toDadi, dadi, "My knitting! I'm making a scarf with stars on it. Thank you, beta!", "Dadi's knitting is in sleeping pod number 3.");
    }

    // Commander Asha's mission tablet, lying on the floor, its screen glowing
    static GameObject BuildTablet(Vector3 position)
    {
        GameObject tablet = new GameObject("Delivery - mission tablet");
        tablet.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 25f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Tablet", new Vector3(0f, 0.006f, 0f), new Vector3(0.2f, 0.012f, 0.26f), Color.black, tablet.transform, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Tablet Screen", new Vector3(0f, 0.013f, 0f), new Vector3(0.17f, 0.002f, 0.22f), SpaceProps.ScreenBlue, tablet.transform, false, 0.9f);
        Shapes.Glow(screen, SpaceProps.ScreenBlue * 0.5f);
        return tablet;
    }

    // Dr. Osei's clear safety goggles with an orange strap
    static GameObject BuildGoggles(Vector3 position)
    {
        GameObject goggles = new GameObject("Delivery - safety goggles");
        goggles.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 90f, 0f));
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Goggle Glass", new Vector3(side * 0.045f, 0.03f, 0f), new Vector3(0.07f, 0.02f, 0.07f), new Color(0.8f, 0.92f, 1f), new Vector3(90f, 0f, 0f), goggles.transform, false, 0.95f);
            Shapes.SeeThrough(lens, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cube, "Goggle Strap", new Vector3(0f, 0.03f, 0.04f), new Vector3(0.18f, 0.025f, 0.01f), SpacePeople.ScienceOrange, goggles.transform, false, 0.3f);
        return goggles;
    }

    // Dadi's knitting: a ball of pink wool, two needles and a little bit of scarf
    static GameObject BuildKnitting(Vector3 position)
    {
        GameObject knitting = new GameObject("Delivery - knitting");
        knitting.transform.position = position;
        Shapes.Part(PrimitiveType.Sphere, "Wool Ball", new Vector3(-0.06f, 0.05f, 0f), Vector3.one * 0.1f, new Color(0.95f, 0.5f, 0.7f), knitting.transform, false, 0.1f);
        Shapes.Part(PrimitiveType.Cube, "Scarf Wool", new Vector3(0.07f, 0.01f, 0f), new Vector3(0.14f, 0.02f, 0.1f), new Color(0.3f, 0.4f, 0.85f), knitting.transform, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Knitting Needle", new Vector3(0.07f, 0.03f, side * 0.02f), new Vector3(0.008f, 0.12f, 0.008f), new Color(0.78f, 0.8f, 0.83f), new Vector3(90f, side * 20f, 0f), knitting.transform, false, 0.9f);
        return knitting;
    }
}

// ================= Hide and Seek =================

// Space puzzle 7: "Hide and Seek" - Commander Asha is the seeker, but she can't find Rohan, Meera and Dad. Something
// gives each of them away: Rohan's cricket bat pokes up behind the commander's chair, Meera is "hiding" behind Bolt the
// robot (who is MUCH too small), and Dad's head pokes up among the tomato plants. Names are hidden until they are found.
public class SpaceHideSeekPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceHideSeek/";
    static readonly Vector3 RohanSpot = SpaceBuilder.CaptainChair + new Vector3(0f, -0.25f, 0.5f);          // crouching behind the commander's chair
    static readonly Vector3 MeeraSpot = new Vector3(SpaceBuilder.RobotHome.x, 0f, SpaceBuilder.RobotHome.z - 0.55f); // behind Bolt
    static readonly Vector3 DadSpot = SpaceBuilder.TomatoSpots[1] + new Vector3(-0.4f, -0.7f, 0f);         // crouching behind the tomatoes

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Commander Asha is the seeker - but she can't find Rohan, Meera and Dad anywhere on the station!\n\n" +
        "Help her look. Look carefully for anything that gives them away: a cricket bat poking up, someone too big for their " +
        "hiding place, a head among the plants! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the commander's chair, Meera was (nearly) behind Bolt, and Dad was among the tomato plants. " +
        "Commander Asha says you're the best seeker in the whole galaxy!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtMissionTable),
        new CastSpot(SpacePeople.Rohan, RohanSpot),
        new CastSpot(SpacePeople.Meera, MeeraSpot),
        new CastSpot(SpacePeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Asha), "asha", "I'm the seeker, but I can't find Rohan, Meera and Dad anywhere! Can you help me?");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Aww, you found me! My bat was sticking up over the chair, wasn't it?");
        Say(Person(scene, SpacePeople.Meera), "meera", "I thought Bolt would hide me! I suppose he's a bit small.");
        Say(Person(scene, SpacePeople.Dad), "dad", "Found me! I thought I'd blend in with the tomatoes. Big red face, you see!");

        FindGames.Hide(scene.game, Person(scene, SpacePeople.Rohan), RohanSpot, 180f,
            FindSpot.Create("Rohan behind the chair", SpaceBuilder.CaptainChair + new Vector3(0f, 0.7f, 0.3f), new Vector3(1.0f, 1.4f, 1.0f), "", "Found Rohan behind the commander's chair!",
                FindGames.Step(scene.game, "Rohan", "Look at the commander's chair by the control desk. Is that a cricket bat poking up behind it?")));

        FindGames.Hide(scene.game, Person(scene, SpacePeople.Meera), MeeraSpot, 0f,
            FindSpot.Create("Meera behind Bolt", new Vector3(SpaceBuilder.RobotHome.x, 0.65f, SpaceBuilder.RobotHome.z - 0.3f), new Vector3(0.9f, 1.3f, 1.2f), "", "Found Meera behind Bolt the robot!",
                FindGames.Step(scene.game, "Meera", "Look at Bolt the robot's charging dock. Is someone much bigger than Bolt standing behind him?")));

        FindGames.Hide(scene.game, Person(scene, SpacePeople.Dad), DadSpot, 90f,
            FindSpot.Create("Dad behind the tomatoes", SpaceBuilder.TomatoSpots[1] + new Vector3(-0.2f, 0.6f, 0f), new Vector3(0.9f, 1.2f, 1.2f), "", "Found Dad among the tomato plants!",
                FindGames.Step(scene.game, "Dad", "Look at the tomato plants in the space garden. Is one of those 'tomatoes' rather big - with a face?")));
    }
}

// ================= What Changed? =================

// Space puzzle 9: "What Changed?" - look round the station for 30 seconds, then close your eyes: 4 things change -
// a colour (the hologram), a time (the digital clock), something gone (the moon rock), something moved (Bolt).
public class SpaceWhatChangedPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 BoltNewSpot = new Vector3(-1.9f, 0.15f, 2.3f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game in space! You have 30 seconds to look all round the station and remember everything you see.\n\n" +
        "Then close your eyes... and 4 things will change! When you open them, find each thing that changed and click it.\n\n" +
        "Look at colours, times, and things that are gone or have moved. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The hologram Earth turned pink, the clock jumped from 10:00 to 10:30, the moon rock vanished from its " +
        "case, and Bolt floated over to the middle of the hall. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Osei, AtTelescope),
        new CastSpot(SpacePeople.Marco, AtGalley),
        new CastSpot(SpacePeople.Meera, AtPods),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Asha), "asha", "An astronaut notices everything. Let's see if you can too!");
        Say(Person(scene, SpacePeople.Osei), "osei", "Observe carefully, like a scientist! Every little detail matters.");
        Say(Person(scene, SpacePeople.Marco), "marco", "Look at everything before you close your eyes - even my kitchen!");
        Say(Person(scene, SpacePeople.Meera), "meera", "I'm going to remember EVERYTHING. Well... most things.");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The hologram Earth turns pink
        var hologram = FindGameProps.Parts("Mission Table", new[] { "Hologram Globe" }, SpaceBuilder.Hologram.position, 0.5f);
        game.AddChange(Spot(scene.game, "the hologram", SpaceBuilder.Hologram.position, new Vector3(0.9f, 0.9f, 0.9f),
            "Yes! The hologram Earth was BLUE - now it's PINK!", "Look at the spinning hologram above the mission table. Did it change colour?"),
            () =>
            {
                foreach (Renderer part in hologram)
                {
                    part.material.color = new Color(1f, 0.4f, 0.75f, part.material.color.a);
                    part.material.SetColor("_EmissionColor", new Color(0.6f, 0.15f, 0.4f));
                }
            });

        // 2. The digital clock jumps from 10:00 to 10:30
        game.AddChange(Spot(scene.game, "the clock", SpaceBuilder.ClockCentre, new Vector3(1.2f, 0.6f, 0.4f),
            "Yes! The clock said 10:00 - now it says 10:30!", "Look at the digital clock above the airlock. What time did it show before?"),
            () => SpaceBuilder.SetClock(10, 30));

        // 3. The moon rock vanishes from its case
        game.AddChange(Spot(scene.game, "the moon rock", SpaceBuilder.MoonRockCaseSpot + new Vector3(0f, 0.28f, 0f), new Vector3(0.5f, 0.5f, 0.5f),
            "Yes! The moon rock has VANISHED from its glass case!", "Look at the glass case in the science lab. Is something missing?"),
            () => SpaceBuilder.MoonRock.gameObject.SetActive(false));

        // 4. Bolt floats over to the middle of the hall
        game.AddChange(Spot(scene.game, "Bolt the robot", BoltNewSpot + new Vector3(0f, 0.35f, 0f), new Vector3(0.8f, 1.0f, 0.8f),
            "Yes! Bolt was on his charging dock - now he's floating in the middle of the hall!", "Bolt the robot usually rests on his charging dock. Is he still there?"),
            () => SpaceBuilder.Robot.position = BoltNewSpot);
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Space puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on the commander's chair, an alarm
// clock ticking in a sleeping pod, a squeaky duck in a tomato pot, and water dripping from the freezer.
public class SpaceSoundsPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, tick, squeak, drip! Strange sounds keep coming from all round the space station.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mom's phone on the commander's chair, an alarm clock in a sleeping pod, Rohan's squeaky duck in a " +
        "tomato pot, and the dripping freezer. You're a real space sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Mom, AtWindow),
        new CastSpot(SpacePeople.Rohan, AtMissionTable),
        new CastSpot(SpacePeople.Osei, AtLab),
        new CastSpot(SpacePeople.Marco, AtDiningTable),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, SpacePeople.Osei), "osei", "Sound gets louder as you get closer. That's science!");
        Say(Person(scene, SpacePeople.Marco), "marco", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on the commander's chair
        Vector3 phone = SpaceBuilder.CaptainChair + new Vector3(0f, 0.545f, 0.05f);
        FindGameProps.Phone(phone, 70f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Mom's phone, ringing on the commander's chair!",
            "The ringing comes from the control desk area - look on the commander's chair."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking in sleeping pod 3
        Vector3 clock = SpaceBuilder.PodMattress(2) + new Vector3(0.4f, 0f, 0.4f);
        FindGameProps.AlarmClock(clock, 0f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.3f, 0.45f), "Found it: an alarm clock, ticking in a sleeping pod!",
            "The ticking comes from the sleeping pods - look in pod number 3."), Load("tick"), "something ticking");

        // 3. Rohan's squeaky duck, hiding in a tomato pot
        Vector3 duck = SpaceBuilder.TomatoSpots[0] + new Vector3(0.05f, 0.2f, -0.06f);
        FindGameProps.RubberDuck(duck, 90f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.35f, 0.4f), "Found it: Rohan's squeaky toy duck, hiding in a tomato pot!",
            "The squeaking comes from the space garden - look in the tomato pots."), Load("squeak"), "something squeaking");

        // 4. Water dripping out of the bottom of the freezer, into a little puddle
        Vector3 drip = new Vector3(SpaceBuilder.FreezerSpot.x - 0.5f, 0f, SpaceBuilder.FreezerSpot.z + 0.2f);
        Shapes.Part(PrimitiveType.Cylinder, "Puddle", drip + new Vector3(-0.15f, 0.004f, 0f), new Vector3(0.35f, 0.002f, 0.28f), new Color(0.6f, 0.75f, 0.9f), null, false, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", drip + new Vector3(0f, 0.25f, 0f), new Vector3(0.02f, 0.03f, 0.02f), new Color(0.7f, 0.85f, 1f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping freezer", drip + new Vector3(-0.1f, 0.3f, 0f), new Vector3(0.5f, 0.6f, 0.6f), "Found it: the freezer, dripping drip... drip... drip! Somebody left its door a tiny bit open.",
            "The dripping comes from the tall freezer in the galley."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Space puzzle 13: "Commander Asha's Mission Box" - the commander's mission box has a lock with 3 number wheels.
//   1. Read her note (on the bench by the big window, next to the box).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many PLANETS on the stands (8), 2nd = how many SLEEPING PODS (3),
//        3rd = how many silver STRUTS divide the big window (5)
//   3. Turn the wheels to 8-3-5 and press OPEN (a wrong try costs a star).
public class MissionBoxPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "SpaceCode/";
    static readonly Color BoxSilver = new Color(0.65f, 0.68f, 0.75f);
    static readonly int[] Code = { 8, 3, 5 };
    const string NoteText =
        "MISSION BOX CODE\n1st: how many PLANETS\non the stands?\n2nd: how many\nSLEEPING PODS?\n3rd: how many silver\nSTRUTS in the window?";
    // The box and the note sit on the bench by the window (the player stands between the bench and the window)
    static readonly Vector3 BoxSpot = SpaceBuilder.ObservationBench + new Vector3(-0.3f, SpaceBuilder.BenchSeatY, 0f);
    static readonly Vector3 NoteSpot = SpaceBuilder.ObservationBench + new Vector3(0.45f, SpaceBuilder.BenchSeatY + 0.002f, 0f);

    public override string Title => "Commander Asha's Mission Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Commander Asha's silver mission box has a lock with 3 number wheels - and she's challenged you to open it!\n\n" +
        "First read her note, on the bench by the big window, next to the box. It tells you where each number is hiding on the " +
        "station. Find each clue and work out its number.\n\nThen click the wheels to set the code, and press the red OPEN button. " +
        "Careful - every wrong try loses a star, so don't guess!";
    public override string Question => "Can you crack the commander's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The mission box is open! The code was 8 - 3 - 5: eight planets, three sleeping pods and five window struts. Inside " +
        "are real mission patches for the whole family - you're official members of the Star Base Seven crew!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, AtMissionTable),
        new CastSpot(SpacePeople.Rohan, AtGalley),
        new CastSpot(SpacePeople.Meera, AtGreenhouse),
        new CastSpot(SpacePeople.Dad, AtRobotDock),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, SpacePeople.Asha), "asha", "My mission box has a number lock! The clues are on my note, on the bench by the big window.");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, SpacePeople.Meera), "meera", "Count really carefully - every number is somewhere on the station!");
        Say(Person(scene, SpacePeople.Dad), "dad", "Read the commander's note first. It tells you where to look.");

        // The silver mission box (mission patches inside), its lock facing the window
        CodeLock codeLock = FindGames.BuildCodeBox("Mission Box", BoxSpot, 180f, new Vector3(0.38f, 0.2f, 0.28f), BoxSilver, Code, box =>
        {
            Color[] patches = { new Color(0.85f, 0.2f, 0.2f), new Color(0.2f, 0.45f, 0.9f), new Color(0.95f, 0.75f, 0.2f) };
            for (int i = 0; i < patches.Length; i++)
                Shapes.Part(PrimitiveType.Cylinder, "Mission Patch", new Vector3(-0.1f + i * 0.1f, 0.165f, 0f), new Vector3(0.08f, 0.006f, 0.08f), patches[i], box, false, 0.5f);
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Commander Asha's note", NoteSpot, 180f, NoteText,
            "Commander Asha's note is on the bench in front of the big window, next to the silver mission box.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the planet stands", position = new Vector3(0f, 0.8f, 8.1f), size = new Vector3(13.2f, 0.8f, 0.7f), prompt = "Count the planets",
                    foundText = "The model planets! How many planets are on the stands? That's the 1st number of the code.",
                    stepName = "1st number: the planets", hint = "The 1st number: count the planets on the stands in front of the big window (not the Sun!)." },
                new CodeClue { name = "the sleeping pods", position = new Vector3(SpaceBuilder.PodX[1], 1.0f, -7.45f), size = new Vector3(7.6f, 1.4f, 0.3f), prompt = "Count the pods",
                    foundText = "The sleeping pods! How many are there? That's the 2nd number of the code.",
                    stepName = "2nd number: the pods", hint = "The 2nd number: count the sleeping pods in the south-east wall." },
                new CodeClue { name = "the window struts", position = new Vector3(0f, 2.1f, SpaceBuilder.MaxZ - 0.15f), size = new Vector3(16.4f, 2.8f, 0.25f), prompt = "Count the struts",
                    foundText = "The big window! How many tall silver struts divide it up, counting the ones at each end? That's the 3rd number of the code.",
                    stepName = "3rd number: the window", hint = "The 3rd number: count the tall silver struts in the big window - including the ones at the very ends." },
            });
    }
}

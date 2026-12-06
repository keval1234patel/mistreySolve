using UnityEngine;

// Five new kinds of game at the railway station (all easy, all task puzzles - not mysteries), the same kinds as in
// the kitchen:
//   StationHelperPuzzle      - Delivery Helper: bring Mr. Bose, Lata, Mom and Rohan the things they ask for
//   StationHideSeekPuzzle    - Hide and Seek: help Mr. Bose find Rohan, Meera and Dad
//   StationWhatChangedPuzzle - What Changed?: remember the station, close your eyes, find the 4 changes
//   StationSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   LostPropertyBoxPuzzle    - Crack the Code: work out the 3 numbers of Mr. Bose's lost property box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Railway puzzle 5: "Station Helper" - everyone at the station needs something. Talk to them to hear what they need,
// find it, and bring it to them.
public class StationHelperPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationHelper/";

    public override string Title => "Station Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "The station is so busy this morning that everyone has left something somewhere - and you're the helper!\n\n" +
        "Click on Mr. Bose, Lata, Mom and Rohan to hear what each of them needs. Then find it, pick it up, and click on the " +
        "person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Mr. Bose has his ticket punch, Lata has her tea leaves, Mom has her water bottle and Rohan has " +
        "his cricket ball. Mr. Bose blows his whistle for you - PHEEP!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Mom, UnderTheClock),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC bose = Person(scene, RailwayPeople.Bose), lata = Person(scene, RailwayPeople.Lata);
        SuspectNPC mom = Person(scene, RailwayPeople.Mom), rohan = Person(scene, RailwayPeople.Rohan);
        Say(bose, "bose", "Could you bring me my ticket punch, please? I left it on the shelf under the ticket window.");
        Say(lata, "lata", "I've run out of tea leaves! I left my tin of tea on a bench in the waiting room.");
        Say(mom, "mom", "I left my water bottle by the drinking-water tap. Could you fetch it for me?");
        Say(rohan, "rohan", "My cricket ball rolled away! I think it's next to the luggage trolley.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toBose = FindGames.DeliveryReceiver(task, bose, RightPalm(scene, RailwayPeople.Bose), "Mr. Bose");
        PutBackOutline toLata = FindGames.DeliveryReceiver(task, lata, RightPalm(scene, RailwayPeople.Lata), "Lata");
        PutBackOutline toMom = FindGames.DeliveryReceiver(task, mom, RightPalm(scene, RailwayPeople.Mom), "Mom");
        PutBackOutline toRohan = FindGames.DeliveryReceiver(task, rohan, RightPalm(scene, RailwayPeople.Rohan), "Rohan");

        FindGames.AddDelivery(scene.game, task, BuildTicketPunch(RailwayBuilder.TicketLedgeTop + new Vector3(0.35f, 0.01f, 0f)), "the ticket punch", new Vector3(0.2f, 0.1f, 0.14f),
            toBose, bose, "My ticket punch! Now I can check everyone's tickets. Thank you!", "Mr. Bose's ticket punch is on the little shelf under the ticket window.");
        FindGames.AddDelivery(scene.game, task, BuildTeaTin(RailwayBuilder.WaitingBenches[0] + new Vector3(0.3f, RailwayBuilder.BenchSeatY, 0.05f)), "the tin of tea", new Vector3(0.18f, 0.22f, 0.18f),
            toLata, lata, "My tea leaves! Now I can make more chai for everyone. Thank you!", "Lata's tin of tea is on a bench in the waiting room.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.WaterBottle(new Vector3(RailwayBuilder.WaterTap.x + 0.6f, 0f, -5.5f), new Color(0.1f, 0.55f, 0.55f), "Delivery - water bottle"), "the water bottle", new Vector3(0.14f, 0.28f, 0.14f),
            toMom, mom, "My water bottle! Just what I need for the journey. Thank you!", "Mom's water bottle is on the floor next to the drinking-water tap, at the east end.");
        GameObject ball = new GameObject("Delivery - cricket ball");
        ball.transform.position = RailwayBuilder.TrolleySpot + new Vector3(1.2f, 0.036f, -0.6f);
        PeopleBuilder.BuildCricketBall(ball.transform, Vector3.zero);
        FindGames.AddDelivery(scene.game, task, ball, "the cricket ball", new Vector3(0.18f, 0.18f, 0.18f),
            toRohan, rohan, "My ball! You're the best!", "Rohan's cricket ball is on the floor next to the luggage trolley, at the west end.");
    }

    // Mr. Bose's steel ticket punch (like a pair of pliers)
    static GameObject BuildTicketPunch(Vector3 position)
    {
        GameObject punch = new GameObject("Delivery - ticket punch");
        punch.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 30f, 0f));
        Color steel = new Color(0.78f, 0.8f, 0.83f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Punch Handle Steel", new Vector3(-0.03f, 0.01f, side * 0.02f), new Vector3(0.12f, 0.012f, 0.014f), steel, new Vector3(0f, side * 8f, 0f), punch.transform, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Punch Head Steel", new Vector3(0.05f, 0.015f, 0f), new Vector3(0.035f, 0.012f, 0.035f), steel, punch.transform, false, 0.9f);
        return punch;
    }

    // Lata's green tin of tea leaves
    static GameObject BuildTeaTin(Vector3 position)
    {
        GameObject tin = new GameObject("Delivery - tin of tea");
        tin.transform.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Tea Tin", new Vector3(0f, 0.08f, 0f), new Vector3(0.12f, 0.08f, 0.12f), new Color(0.15f, 0.5f, 0.3f), tin.transform, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Tea Tin Lid Brass", new Vector3(0f, 0.165f, 0f), new Vector3(0.125f, 0.01f, 0.125f), new Color(0.95f, 0.75f, 0.3f), tin.transform, false, 0.9f);
        Transform words = SchoolProps.OnSurface(tin.transform, "Tin Words", new Vector3(0f, 0.08f, 0.061f), Vector3.forward);
        SchoolProps.Write(words, "TEA", Vector2.zero, 0.035f, new Color(0.95f, 0.85f, 0.4f));
        return tin;
    }
}

// ================= Hide and Seek =================

// Railway puzzle 7: "Hide and Seek" - the train is late, so Mr. Bose is playing hide and seek - but he can't find
// Rohan, Meera and Dad. Something gives each of them away: Rohan's cricket bat pokes up behind the suitcases on the
// luggage trolley, the top of Meera's head peeks over Lata's chai counter, and Dad is much wider than the iron pillar
// he's hiding behind. Their names are hidden until they are found.
public class StationHideSeekPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationHideSeek/";
    static readonly Vector3 RohanSpot = RailwayBuilder.TrolleySpot + new Vector3(0.1f, -0.42f, -0.85f);   // crouching behind the trolley
    static readonly Vector3 MeeraSpot = new Vector3(7.3f, -0.3f, -5.45f);                               // crouching behind the chai counter
    static readonly Vector3 DadSpot = new Vector3(6f, 0f, 1.38f);                                       // behind an iron pillar

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "The train is running a little late, so Mr. Bose has started a game of hide and seek - but he can't find Rohan, Meera " +
        "and Dad anywhere!\n\nHelp him look. Look carefully for anything that gives them away: a cricket bat poking up, the top of " +
        "a head, someone far too wide for their hiding place! When you spot someone, click on their hiding place.\n\n" +
        "Ready or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the suitcases on the luggage trolley, Meera was behind Lata's chai counter, and Dad was " +
        "(nearly) behind an iron pillar. Mr. Bose says you're the best seeker on the railway!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtTimetable),
        new CastSpot(RailwayPeople.Rohan, RohanSpot),
        new CastSpot(RailwayPeople.Meera, MeeraSpot),
        new CastSpot(RailwayPeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Bose), "bose", "The train is late, so we're playing hide and seek! But I can't find Rohan, Meera and Dad. Can you help me?");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "Aww, you found me! My bat was sticking up over the suitcases, wasn't it?");
        Say(Person(scene, RailwayPeople.Meera), "meera", "Lata let me hide behind her counter! But you spotted the top of my head.");
        Say(Person(scene, RailwayPeople.Dad), "dad", "Found me! I suppose an iron pillar is a bit too thin to hide behind!");

        // Two big suitcases on the trolley, for Rohan to hide behind
        Transform trolley = RailwayBuilder.LuggageTrolley;
        RailwayProps.Suitcase(trolley, new Vector3(-0.35f, RailwayBuilder.TrolleyDeckY, 0f), 90f, new Color(0.45f, 0.3f, 0.18f), new Vector3(0.7f, 0.5f, 0.28f));
        RailwayProps.Suitcase(trolley, new Vector3(0.4f, RailwayBuilder.TrolleyDeckY, 0f), 90f, new Color(0.1f, 0.55f, 0.55f), new Vector3(0.6f, 0.42f, 0.26f));

        FindGames.Hide(scene.game, Person(scene, RailwayPeople.Rohan), RohanSpot, 0f,
            FindSpot.Create("Rohan behind the trolley", RailwayBuilder.TrolleySpot + new Vector3(0f, 0.6f, -0.5f), new Vector3(2.0f, 1.2f, 1.1f), "", "Found Rohan behind the luggage trolley!",
                FindGames.Step(scene.game, "Rohan", "Look at the luggage trolley at the west end. Is that a cricket bat poking up behind the suitcases?")));

        FindGames.Hide(scene.game, Person(scene, RailwayPeople.Meera), MeeraSpot, 0f,
            FindSpot.Create("Meera behind the counter", new Vector3(7.3f, 0.9f, -5.1f), new Vector3(1.2f, 1.0f, 1.1f), "", "Found Meera behind Lata's chai counter!",
                FindGames.Step(scene.game, "Meera", "Look at Lata's chai stall. Can you see the top of someone's head peeking over the counter?")));

        FindGames.Hide(scene.game, Person(scene, RailwayPeople.Dad), DadSpot, 180f,
            FindSpot.Create("Dad behind the pillar", DadSpot + new Vector3(0f, 0.95f, -0.2f), new Vector3(0.9f, 1.9f, 1.0f), "", "Found Dad behind the iron pillar!",
                FindGames.Step(scene.game, "Dad", "Look at the green iron pillars along the platform. Is someone much wider than one of them?")));
    }
}

// ================= What Changed? =================

// Railway puzzle 9: "What Changed?" - look round the station for 30 seconds, then close your eyes: 4 things change -
// a colour (the engine's lamp), a time (the station clock), something gone (Lata's samosas), something moved (the trolley).
public class StationWhatChangedPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 TrolleyNewSpot = new Vector3(-9.5f, 0f, -1.6f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game at the station! You have 30 seconds to look all round the platform and remember everything you see.\n\n" +
        "Then close your eyes... and 4 things will change! When you open them, find each thing that changed and click it.\n\n" +
        "Look at colours, times, and things that are gone or have moved. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The engine's lamp turned red, the station clock jumped from 10:00 to 10:45, Lata's samosas vanished, and " +
        "the luggage trolley rolled along the platform. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Lata, BehindChaiCounter),
        new CastSpot(RailwayPeople.Fernandes, AtEngineCab),
        new CastSpot(RailwayPeople.Meera, AtBookstall),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Bose), "bose", "A good station master notices everything. Let's see if you can too!");
        Say(Person(scene, RailwayPeople.Lata), "lata", "Look at everything really carefully before you close your eyes!");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "Don't forget to look at my engine, Little Star!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "I'm going to remember EVERYTHING. Well... most things.");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The engine's big lamp turns red
        Transform lamp = RailwayBuilder.EngineLamp;
        game.AddChange(Spot(scene.game, "the engine's lamp", lamp.position, new Vector3(0.6f, 0.6f, 0.6f),
            "Yes! The engine's big lamp was WHITE - now it's RED!", "Look at the front of the steam engine. Did something change colour?"),
            () =>
            {
                Material m = lamp.GetComponent<Renderer>().material;
                m.color = new Color(1f, 0.15f, 0.1f);
                m.SetColor("_EmissionColor", new Color(0.8f, 0.05f, 0.02f));
            });

        // 2. The station clock jumps from 10:00 to 10:45
        game.AddChange(Spot(scene.game, "the clock", RailwayBuilder.ClockCentre, new Vector3(1.0f, 1.0f, 0.4f),
            "Yes! The clock said 10:00 - now it says 10:45!", "Look at the big station clock. What time did it show before?"),
            () => RailwayBuilder.SetClockTime(10, 45));

        // 3. Lata's basket of samosas vanishes
        game.AddChange(Spot(scene.game, "the samosas", RailwayBuilder.ChaiCounterTop + new Vector3(0f, 0.12f, 0f), new Vector3(0.45f, 0.3f, 0.45f),
            "Yes! Lata's basket of samosas has VANISHED from her counter!", "Look at Lata's chai counter. Is something missing?"),
            () => RailwayBuilder.SamosaBasket.gameObject.SetActive(false));

        // 4. The luggage trolley rolls along the platform
        game.AddChange(Spot(scene.game, "the luggage trolley", TrolleyNewSpot + new Vector3(0f, 0.5f, 0f), new Vector3(2.0f, 1.0f, 1.1f),
            "Yes! The luggage trolley was at the far west end - now it's in the middle of the platform!", "The luggage trolley usually stands at the west end of the platform. Is it still there?"),
            () => RailwayBuilder.LuggageTrolley.position = TrolleyNewSpot);
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Railway puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing in the waiting room, an alarm clock
// ticking under a bench, a squeaky duck in a fire bucket, and the drinking-water tap dripping.
public class StationSoundsPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, tick, squeak, drip! Even with the steam engine puffing, strange sounds keep coming from all round the station.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mom's phone in the waiting room, an alarm clock under a bench, Rohan's squeaky duck in a fire bucket " +
        "and the dripping tap. You're a real sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Mom, AtTimetable),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
        new CastSpot(RailwayPeople.Bose, AtOfficeDoor),
        new CastSpot(RailwayPeople.Fernandes, AtEngineFront),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, RailwayPeople.Bose), "bose", "Follow your ears! The sound gets louder when you get closer.");
        Say(Person(scene, RailwayPeople.Fernandes), "fernandes", "If Little Star's puffing is too loud, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on a bench in the waiting room
        Vector3 phone = RailwayBuilder.WaitingBenches[2] + new Vector3(-0.3f, RailwayBuilder.BenchSeatY, 0.05f);
        FindGameProps.Phone(phone, 80f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Mom's phone, ringing on a bench in the waiting room!",
            "The ringing comes from the waiting room."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking under the bench at the east end
        Vector3 clock = RailwayBuilder.PlatformBenches[2] + new Vector3(0.2f, 0f, 0.05f);
        FindGameProps.AlarmClock(clock, 0f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.12f, 0f), new Vector3(0.45f, 0.3f, 0.45f), "Found it: an alarm clock, hiding under a bench!",
            "The ticking comes from the bench at the east end of the platform - look low down, under it."), Load("tick"), "something ticking");

        // 3. Rohan's squeaky duck, sitting in one of the fire buckets
        Vector3 duck = RailwayBuilder.FireBucketsSpot + new Vector3(-0.15f, 0.92f, 0.12f);
        FindGameProps.RubberDuck(duck, 0f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.3f, 0.4f), "Found it: Rohan's squeaky toy duck, sitting in a fire bucket!",
            "The squeaking comes from the red fire buckets, at the east end."), Load("squeak"), "something squeaking");

        // 4. The drinking-water tap, dripping into its basin
        Vector3 tap = RailwayBuilder.WaterTap;
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", tap + new Vector3(0f, -0.13f, 0.04f), new Vector3(0.015f, 0.025f, 0.015f), new Color(0.6f, 0.8f, 0.95f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping tap", tap + new Vector3(0f, -0.05f, 0.12f), new Vector3(0.5f, 0.45f, 0.4f), "Found it: the drinking-water tap, going drip... drip... drip!",
            "The dripping comes from the drinking-water tap, near the fire buckets."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Railway puzzle 13: "Mr. Bose's Lost Property Box" - the station's lost property box has a lock with 3 number wheels.
//   1. Read Mr. Bose's note (on the bench at the east end, next to the box).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many CARRIAGES the train has (2), 2nd = how many FIRE BUCKETS (4),
//        3rd = how many big RED wheels on the side of the engine (3)
//   3. Turn the wheels to 2-4-3 and press OPEN (a wrong try costs a star).
public class LostPropertyBoxPuzzle : RailwayPuzzle
{
    protected override string VoiceFolder => "StationCode/";
    static readonly Color BoxBlue = new Color(0.2f, 0.35f, 0.6f);
    static readonly int[] Code = { 2, 4, 3 };
    const string NoteText =
        "LOST PROPERTY CODE\n1st: how many CARRIAGES\ndoes the train have?\n2nd: how many FIRE\nBUCKETS are there?\n3rd: how many big RED\nwheels on the engine's side?";
    // The box and the note sit on the bench at the east end (the player stands north of it, so they face north)
    static readonly Vector3 BoxSpot = RailwayBuilder.PlatformBenches[2] + new Vector3(-0.3f, RailwayBuilder.BenchSeatY, 0f);
    static readonly Vector3 NoteSpot = RailwayBuilder.PlatformBenches[2] + new Vector3(0.45f, RailwayBuilder.BenchSeatY + 0.002f, 0f);

    public override string Title => "Mr. Bose's Lost Property Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Mr. Bose keeps the station's lost property in a box with a 3-number lock - and he's forgotten the code! Luckily, he wrote " +
        "himself some clues.\n\nFirst read his note, on the bench at the east end, next to the box. It tells you where each number " +
        "is hiding at the station. Find each clue and work out its number.\n\nThen click the wheels to set the code, and press the " +
        "red OPEN button. Careful - every wrong try loses a star, so don't guess!";
    public override string Question => "Can you crack Mr. Bose's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The box is open! The code was 2 - 4 - 3: two carriages, four fire buckets and three big red wheels. Inside is " +
        "all the lost property - including Dadi's reading glasses, which she lost here LAST year!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(RailwayPeople.Bose, new Vector3(13.4f, 0f, -2.2f)),
        new CastSpot(RailwayPeople.Dadi, AtWaterTap),
        new CastSpot(RailwayPeople.Rohan, AtCarriageDoor),
        new CastSpot(RailwayPeople.Meera, UnderTheClock),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, RailwayPeople.Bose), "bose", "I've forgotten the code for my lost property box! Luckily I wrote some clues on a note, on the bench.");
        Say(Person(scene, RailwayPeople.Dadi), "dadi", "I lost my reading glasses at this station last year. Perhaps they're in that box!");
        Say(Person(scene, RailwayPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, RailwayPeople.Meera), "meera", "Count really carefully - every number is somewhere at the station!");

        // The blue lost property box (lost things inside), its lock facing north, towards the platform
        CodeLock codeLock = FindGames.BuildCodeBox("Lost Property Box", BoxSpot, 180f, new Vector3(0.38f, 0.2f, 0.28f), BoxBlue, Code, box =>
        {
            Shapes.Part(PrimitiveType.Sphere, "Lost Teddy", new Vector3(-0.08f, 0.16f, 0f), new Vector3(0.1f, 0.12f, 0.08f), new Color(0.6f, 0.4f, 0.22f), box, false, 0.2f);
            for (int side = -1; side <= 1; side += 2)
                Shapes.Part(PrimitiveType.Cylinder, "Lost Glasses Rim", new Vector3(0.08f + side * 0.03f, 0.165f, 0f), new Vector3(0.045f, 0.004f, 0.045f), new Color(0.25f, 0.15f, 0.1f), box, false, 0.6f);
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Mr. Bose's note", NoteSpot, 180f, NoteText,
            "Mr. Bose's note is on the bench at the east end of the platform, next to the blue lost property box.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the carriages", position = new Vector3(-8f, 1.4f, 2.35f), size = new Vector3(16f, 2.0f, 0.3f), prompt = "Count the carriages",
                    foundText = "A carriage of the Sunnyvale Express! How many carriages does the train have? That's the 1st number of the code.",
                    stepName = "1st number: the carriages", hint = "The 1st number: walk along the train and count its maroon carriages (the tender behind the engine is not a carriage)." },
                new CodeClue { name = "the fire buckets", position = RailwayBuilder.FireBucketsSpot + new Vector3(0f, 0.9f, 0.12f), size = new Vector3(1.4f, 0.5f, 0.45f), prompt = "Count the fire buckets",
                    foundText = "The fire buckets! How many are there? That's the 2nd number of the code.",
                    stepName = "2nd number: the fire buckets", hint = "The 2nd number: count the red fire buckets on their stand, at the east end of the station." },
                new CodeClue { name = "the engine's wheels", position = new Vector3(8.7f, -0.1f, 3.05f), size = new Vector3(4.4f, 1.4f, 0.5f), prompt = "Count the big red wheels",
                    foundText = "Little Star's big red wheels! How many can you see on this side of the engine? That's the 3rd number of the code.",
                    stepName = "3rd number: the wheels", hint = "The 3rd number: look over the edge of the platform at the steam engine, and count its big RED wheels on this side." },
            });
    }
}

using UnityEngine;

// Five new kinds of game at the carnival (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   CarnivalHelperPuzzle      - Delivery Helper: bring Dadi, Mom, Meera and Rohan the things they lost
//   CarnivalHideSeekPuzzle    - Hide and Seek: help Bubbles the clown find Rohan, Meera and Dad
//   CarnivalWhatChangedPuzzle - What Changed?: remember the fair, close your eyes, find the 4 changes
//   CarnivalSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   SinghPrizeChestPuzzle     - Crack the Code: work out the 3 numbers of Mr. Singh's prize chest
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Carnival puzzle 5: "Carnival Helper" - everyone has lost something at the fair. Talk to them to hear what they need,
// find it, and bring it to them.
public class CarnivalHelperPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalHelper/";

    public override string Title => "Carnival Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "The fair is so exciting that everyone has lost something - and you're the helper!\n\n" +
        "Click on Dadi, Mom, Meera and Rohan to hear what each of them needs. Then find it, pick it up, and click on the " +
        "person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Dadi has her shawl, Mom has her purse, Meera has her teddy and Rohan has his cricket ball. " +
        "Mr. Singh gives you a free ride on the Ferris wheel!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Dadi, AtCarousel),
        new CastSpot(CarnivalPeople.Mom, AtRosasStall),
        new CastSpot(CarnivalPeople.Meera, AtStriker),
        new CastSpot(CarnivalPeople.Rohan, AtFerrisWheel),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC dadi = Person(scene, CarnivalPeople.Dadi), mom = Person(scene, CarnivalPeople.Mom);
        SuspectNPC meera = Person(scene, CarnivalPeople.Meera), rohan = Person(scene, CarnivalPeople.Rohan);
        Say(dadi, "dadi", "Beta, I'm feeling cold. I left my shawl on the bench near the carousel. Could you fetch it?");
        Say(mom, "mom", "I've lost my purse! Maybe someone took it to the Lost and Found counter.");
        Say(meera, "meera", "I won a teddy at the ring toss, but I forgot to take it! It's on their counter.");
        Say(rohan, "rohan", "My cricket ball rolled away! I think it's next to the bin near the Ferris wheel.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toDadi = FindGames.DeliveryReceiver(task, dadi, RightPalm(scene, CarnivalPeople.Dadi), "Dadi");
        PutBackOutline toMom = FindGames.DeliveryReceiver(task, mom, RightPalm(scene, CarnivalPeople.Mom), "Mom");
        PutBackOutline toMeera = FindGames.DeliveryReceiver(task, meera, RightPalm(scene, CarnivalPeople.Meera), "Meera");
        PutBackOutline toRohan = FindGames.DeliveryReceiver(task, rohan, RightPalm(scene, CarnivalPeople.Rohan), "Rohan");

        FindGames.AddDelivery(scene.game, task, BuildShawl(new Vector3(-2.8f, 0.47f, 4.6f)), "the shawl", new Vector3(0.36f, 0.1f, 0.3f),
            toDadi, dadi, "My warm shawl! Thank you, beta. You are so kind!", "Dadi's shawl is on the bench beside the walkway, near the carousel.");
        FindGames.AddDelivery(scene.game, task, BuildPurse(CarnivalBuilder.LostAndFound.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.LostAndFound, 0.5f))), "the purse", new Vector3(0.24f, 0.18f, 0.16f),
            toMom, mom, "My purse! The Lost and Found really works! Thank you!", "Mom's purse is on the counter of the Lost & Found stall, near the entrance.");
        FindGames.AddDelivery(scene.game, task, BuildTeddy(CarnivalBuilder.RingToss.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RingToss, 0.6f))), "the teddy", new Vector3(0.22f, 0.3f, 0.22f),
            toMeera, meera, "My teddy! I'm going to call him Mr. Fluffy. Thank you!", "Meera's teddy is on the counter of the ring toss stall.");
        GameObject ball = new GameObject("Delivery - cricket ball");
        ball.transform.position = new Vector3(-2.2f, 0.036f, 13.5f);
        PeopleBuilder.BuildCricketBall(ball.transform, Vector3.zero);
        FindGames.AddDelivery(scene.game, task, ball, "the cricket ball", new Vector3(0.18f, 0.18f, 0.18f),
            toRohan, rohan, "My ball! You're the best!", "Rohan's cricket ball is on the ground next to the litter bin, on the way to the Ferris wheel.");
    }

    // Dadi's folded shawl: a soft cream cloth with a red border
    static GameObject BuildShawl(Vector3 position)
    {
        GameObject shawl = new GameObject("Delivery - shawl");
        shawl.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 15f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Shawl Cloth", new Vector3(0f, 0.025f, 0f), new Vector3(0.3f, 0.05f, 0.24f), new Color(0.95f, 0.9f, 0.78f), shawl.transform, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Shawl Border", new Vector3(0f, 0.051f, 0.1f), new Vector3(0.3f, 0.003f, 0.03f), new Color(0.75f, 0.15f, 0.15f), shawl.transform, false, 0.05f);
        return shawl;
    }

    // Mom's little purse with a gold clasp
    static GameObject BuildPurse(Vector3 position)
    {
        GameObject purse = new GameObject("Delivery - purse");
        purse.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, -10f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Purse", new Vector3(0f, 0.06f, 0f), new Vector3(0.18f, 0.12f, 0.07f), new Color(0.15f, 0.55f, 0.55f), purse.transform, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Purse Clasp", new Vector3(0f, 0.125f, 0f), new Vector3(0.025f, 0.02f, 0.025f), new Color(1f, 0.82f, 0.25f), purse.transform, false, 0.9f);
        return purse;
    }

    // Meera's prize teddy: a small pink bear sitting on the counter
    static GameObject BuildTeddy(Vector3 position)
    {
        GameObject teddy = new GameObject("Delivery - teddy");
        teddy.transform.position = position;
        CarnivalProps.TeddyBear(teddy.transform, Vector3.zero, 1.0f, new Color(0.95f, 0.6f, 0.75f), 90f);
        return teddy;
    }
}

// ================= Hide and Seek =================

// Carnival puzzle 7: "Hide and Seek" - Bubbles the clown is the seeker, but he can't find Rohan, Meera and Dad.
// Something gives each of them away: the top of Rohan's head pokes over a litter bin, Meera's pink hair tie shows
// behind the balloon cart, and Dad is much wider than the lamp post he's hiding behind. Names are hidden until found.
public class CarnivalHideSeekPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalHideSeek/";
    static readonly Vector3 RohanSpot = new Vector3(3.15f, -0.42f, 0.5f);   // crouching behind the litter bin by the cross path
    static readonly Vector3 MeeraSpot = new Vector3(-4.1f, -0.3f, -1.6f);   // crouching behind the balloon cart
    static readonly Vector3 DadSpot = new Vector3(-2.95f, 0f, -8.5f);       // behind a lamp post by the walkway

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Bubbles the clown is the seeker - but he can't find Rohan, Meera and Dad anywhere!\n\n" +
        "Help him look. Look carefully for anything that gives them away: the top of a head, a pink hair tie, someone far " +
        "too wide for their hiding place! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind a litter bin, Meera was behind the balloon cart, and Dad was (nearly) behind a lamp " +
        "post. Bubbles gives you a balloon dog for being the best seeker at the fair!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Bubbles, AtTicketBooth),
        new CastSpot(CarnivalPeople.Rohan, RohanSpot),
        new CastSpot(CarnivalPeople.Meera, MeeraSpot),
        new CastSpot(CarnivalPeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Honk honk! I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me?");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Aww, you found me! That bin wasn't big enough to hide me!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "My pink hair tie gave me away, didn't it?");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "Found me! I suppose a lamp post is a bit too thin to hide behind!");

        FindGames.Hide(scene.game, Person(scene, CarnivalPeople.Rohan), RohanSpot, -120f,
            FindSpot.Create("Rohan behind the bin", new Vector3(2.9f, 0.6f, 0.35f), new Vector3(1.0f, 1.2f, 1.0f), "", "Found Rohan behind the litter bin!",
                FindGames.Step(scene.game, "Rohan", "Look at the litter bins along the walkway. Is the top of someone's head poking up behind one?")));

        FindGames.Hide(scene.game, Person(scene, CarnivalPeople.Meera), MeeraSpot, 90f,
            FindSpot.Create("Meera behind the cart", new Vector3(-3.8f, 0.7f, -1.6f), new Vector3(1.3f, 1.4f, 1.1f), "", "Found Meera behind the balloon cart!",
                FindGames.Step(scene.game, "Meera", "Look at Bubbles' balloon cart. Can you see a pink hair tie behind it?")));

        FindGames.Hide(scene.game, Person(scene, CarnivalPeople.Dad), DadSpot, 90f,
            FindSpot.Create("Dad behind the lamp post", DadSpot + new Vector3(0.1f, 0.95f, 0f), new Vector3(0.9f, 1.9f, 0.9f), "", "Found Dad behind the lamp post!",
                FindGames.Step(scene.game, "Dad", "Look at the lamp posts along the walkway. Is someone much wider than one of them?")));
    }
}

// ================= What Changed? =================

// Carnival puzzle 9: "What Changed?" - look round the fair for 30 seconds, then close your eyes: 4 things change -
// a colour (a litter bin), something gone (the giant teddy), something moved (the strongman puck), something new (a ball).
public class CarnivalWhatChangedPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 BinSpot = new Vector3(2.7f, 0f, 0.2f);
    static readonly Vector3 BallSpot = new Vector3(-0.9f, 0.15f, -6.5f);

    // Start inside the fair, looking up the walkway
    public override Vector3 PlayerStart => new Vector3(0f, 0f, -10.5f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game at the fair! You have 30 seconds to look all round the walkway and the stalls, and remember " +
        "everything you see.\n\nThen close your eyes... and 4 things will change! When you open them, find each thing that " +
        "changed and click it.\n\nLook at colours, at where things are, and at things that are new or gone. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! A litter bin turned orange, the giant teddy vanished, the strongman puck shot up to the top, " +
        "and a beach ball appeared on the walkway. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Singh, AtTicketBooth),
        new CastSpot(CarnivalPeople.Rosa, AtRosasStall),
        new CastSpot(CarnivalPeople.Rohan, AtRingToss),
        new CastSpot(CarnivalPeople.Meera, AtBalloonCart),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Singh), "singh", "I know every corner of my fair. Let's see if you can remember it too!");
        Say(Person(scene, CarnivalPeople.Rosa), "rosa", "Look at everything really carefully before you close your eyes, sweetie!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Don't forget to look up high too!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "I'm going to remember EVERYTHING. Well... most things.");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. A green litter bin turns orange
        var bin = FindGameProps.Parts("Walkway Lights", new[] { "Litter Bin", "Bin Lid" }, BinSpot + new Vector3(0f, 0.6f, 0f), 0.6f);
        game.AddChange(Spot(scene.game, "the litter bin", BinSpot + new Vector3(0f, 0.45f, 0f), new Vector3(0.6f, 0.9f, 0.6f),
            "Yes! That litter bin was GREEN - now it's ORANGE!", "Look at the litter bins by the walkway. Did one change colour?"),
            () => FindGameProps.Paint(bin, new Color(1f, 0.55f, 0.1f)));

        // 2. The giant teddy vanishes from the prize stand
        Transform teddy = CarnivalBuilder.GiantTeddy;
        Vector3 teddySpot = teddy != null ? teddy.position : new Vector3(5.3f, 1.67f, -2.1f);
        game.AddChange(Spot(scene.game, "the giant teddy", teddySpot + new Vector3(0f, 0.4f, 0f), new Vector3(1.0f, 1.0f, 1.0f),
            "Yes! The GIANT teddy has VANISHED from the prize stand!", "Look at the prize stand. Is the top prize still there?"),
            () => { if (teddy != null) teddy.gameObject.SetActive(false); });

        // 3. The strongman puck shoots up the tower, near the bell
        Transform puck = CarnivalBuilder.StrikerPuck;
        game.AddChange(Spot(scene.game, "the strongman tower", CarnivalBuilder.StrikerSpot + new Vector3(0f, 1.2f, 0f), new Vector3(1.1f, 2.4f, 1.1f),
            "Yes! The red puck was at the bottom - now it's right up near the bell!", "Look at the strongman tower with the bell. Has something moved up it?"),
            () => { if (puck != null) puck.localPosition = new Vector3(puck.localPosition.x, 4.9f, puck.localPosition.z); });

        // 4. A beach ball appears on the walkway
        GameObject ball = FindGameProps.BeachBall(BallSpot);
        ball.SetActive(false);
        game.AddChange(Spot(scene.game, "the ball", BallSpot, new Vector3(0.5f, 0.5f, 0.5f),
            "Yes! That ball wasn't there before - it's NEW!", "Look along the walkway. Is there something on the ground that wasn't there before?"),
            () => ball.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Carnival puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on a bench, an alarm clock
// ticking at the Lost & Found, Bubbles' squeaky duck on the stool by his tent, and a leaky bucket dripping by the goats.
public class CarnivalSoundsPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, tick, squeak, drip! Even with all the music, strange sounds keep coming from different places at the fair.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mom's phone on the bench, an alarm clock at the Lost & Found, Bubbles' squeaky duck and the " +
        "leaky bucket by the goats. You're a real sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Mom, AtTicketBooth),
        new CastSpot(CarnivalPeople.Bubbles, AtClownTent),
        new CastSpot(CarnivalPeople.Rohan, AtTheCrossroads),
        new CastSpot(CarnivalPeople.Meera, AtStriker),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, CarnivalPeople.Bubbles), "bubbles", "Honk honk! Even a clown can't hide a sound from a good detective!");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on the bench near the carousel
        Vector3 phone = new Vector3(-2.8f, 0.47f, 5.1f);
        FindGameProps.Phone(phone, 0f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Mom's phone, ringing on the bench!",
            "The ringing comes from the bench beside the walkway, near the carousel."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking on the Lost & Found counter
        Vector3 clock = CarnivalBuilder.LostAndFound.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.LostAndFound, 0.5f));
        FindGameProps.AlarmClock(clock, -90f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, 0f), new Vector3(0.4f, 0.35f, 0.4f), "Found it: a lost alarm clock, on the Lost & Found counter!",
            "The ticking comes from the Lost & Found stall, near the entrance."), Load("tick"), "something ticking");

        // 3. Bubbles' squeaky duck on the stool by his tent
        Vector3 duck = CarnivalBuilder.TentStool + new Vector3(0f, 0.58f, 0f);
        FindGameProps.RubberDuck(duck, 90f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Bubbles' squeaky toy duck, on the stool by his tent!",
            "The squeaking comes from the clown's big tent - look on the stool by the door."), Load("squeak"), "something squeaking");

        // 4. A leaky water bucket dripping by the petting zoo
        Vector3 bucket = new Vector3(6.6f, 0f, 13.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Water Bucket", bucket + new Vector3(0f, 0.15f, 0f), new Vector3(0.3f, 0.15f, 0.3f), new Color(0.6f, 0.62f, 0.65f), null, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Bucket Water", bucket + new Vector3(0f, 0.27f, 0f), new Vector3(0.27f, 0.005f, 0.27f), new Color(0.4f, 0.6f, 0.8f), null, false, 0.95f);
        Shapes.Part(PrimitiveType.Cylinder, "Puddle", bucket + new Vector3(0.25f, 0.005f, -0.1f), new Vector3(0.35f, 0.002f, 0.25f), new Color(0.35f, 0.4f, 0.48f), null, false, 0.95f);
        hunt.AddSound(Sound(scene.game, "the leaky bucket", bucket + new Vector3(0f, 0.2f, 0f), new Vector3(0.5f, 0.45f, 0.5f), "Found it: the goats' water bucket, leaking drip... drip... drip!",
            "The dripping comes from near the petting zoo - look on the ground outside its fence."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Carnival puzzle 13: "Mr. Singh's Prize Chest" - the fair's prize chest has a lock with 3 number wheels.
//   1. Read Mr. Singh's note (on the bench by the walkway, next to the chest).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many GOATS in the petting zoo (3), 2nd = how many RINGS on the ring toss counter (6),
//        3rd = how many HORSES on the carousel (8) - the carousel is stopped so they're easy to count
//   3. Turn the wheels to 3-6-8 and press OPEN (a wrong try costs a star).
public class SinghPrizeChestPuzzle : CarnivalPuzzle
{
    protected override string VoiceFolder => "CarnivalCode/";
    static readonly Color ChestRed = new Color(0.7f, 0.15f, 0.15f);
    static readonly int[] Code = { 3, 6, 8 };
    const string NoteText =
        "PRIZE CHEST CODE\n1st: how many GOATS\nin the petting zoo?\n2nd: how many RINGS\non the ring toss counter?\n3rd: how many HORSES\non the carousel?";
    // The chest and the note lie on the bench east of the walkway (it faces west, towards the walkway)
    static readonly Vector3 ChestSpot = new Vector3(2.8f, 0.47f, 5.15f);
    static readonly Vector3 NoteSpot = new Vector3(2.8f, 0.472f, 4.45f);

    public override string Title => "Mr. Singh's Prize Chest";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Mr. Singh's prize chest has a lock with 3 number wheels - and he's challenged you to open it!\n\n" +
        "First read his note, on the bench beside the walkway. It tells you where each number is hiding at the fair. " +
        "Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack Mr. Singh's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The chest is open! The code was 3 - 6 - 8: three goats, six rings and eight carousel horses. " +
        "Inside are golden tickets for free rides all night!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(CarnivalPeople.Singh, new Vector3(1.4f, 0f, 3.6f)),
        new CastSpot(CarnivalPeople.Rohan, AtStriker),
        new CastSpot(CarnivalPeople.Meera, AtBalloonCart),
        new CastSpot(CarnivalPeople.Dad, AtPrizeStand),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, CarnivalPeople.Singh), "singh", "My prize chest has a number lock! The clues are on my note, on the bench next to it.");
        Say(Person(scene, CarnivalPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, CarnivalPeople.Meera), "meera", "Count really carefully - every number is somewhere at the fair!");
        Say(Person(scene, CarnivalPeople.Dad), "dad", "Mr. Singh stopped the carousel, so you can count the horses.");

        // The carousel stands still for this puzzle, so its horses can be counted
        if (CarnivalBuilder.Motion != null) CarnivalBuilder.Motion.carouselRunning = false;

        // The red prize chest (golden tickets inside), its lock facing west towards the walkway
        CodeLock codeLock = FindGames.BuildCodeBox("Prize Chest", ChestSpot, 90f, new Vector3(0.38f, 0.2f, 0.28f), ChestRed, Code, chest =>
        {
            for (int i = 0; i < 4; i++)
                Shapes.Part(PrimitiveType.Cube, "Golden Ticket Paper", new Vector3(-0.1f + i * 0.065f, 0.17f, 0f), new Vector3(0.05f, 0.004f, 0.12f), new Color(1f, 0.82f, 0.25f), new Vector3(0f, i * 12f, 0f), chest, false, 0.8f);
        });

        Vector3 rings = CarnivalBuilder.RingToss.TransformPoint(CarnivalBuilder.CounterSpot(CarnivalBuilder.RingToss, -0.88f));
        FindGameProps.CodeHunt(scene.game, codeLock, "Mr. Singh's note", NoteSpot, 90f, NoteText,
            "Mr. Singh's note is on the bench beside the walkway, next to the red prize chest.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the petting zoo", position = CarnivalBuilder.PenCorner + new Vector3(2.5f, 0.6f, 2.1f), size = new Vector3(5f, 1.2f, 4.2f), prompt = "Count the goats",
                    foundText = "The petting zoo! How many goats are in it? That's the 1st number of the code.",
                    stepName = "1st number: the goats", hint = "The 1st number: count the goats in the petting zoo, near the Ferris wheel." },
                new CodeClue { name = "the ring toss rings", position = rings + new Vector3(0f, 0.08f, 0f), size = new Vector3(0.5f, 0.3f, 0.9f), prompt = "Count the rings",
                    foundText = "The ring toss rings! How many are on the counter? That's the 2nd number of the code.",
                    stepName = "2nd number: the rings", hint = "The 2nd number: count the rings on the counter of the ring toss stall." },
                new CodeClue { name = "the carousel", position = CarnivalBuilder.CarouselCentre + new Vector3(0f, 1.25f, 0f), size = new Vector3(7f, 2.5f, 7f), prompt = "Count the horses",
                    foundText = "The carousel! How many horses does it have? That's the 3rd number of the code.",
                    stepName = "3rd number: the horses", hint = "The 3rd number: count the horses on the carousel - walk all the way round it!" },
            });
    }
}

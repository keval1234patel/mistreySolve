using UnityEngine;

// Five new kinds of game at Meera's birthday party (all easy, all task puzzles - not mysteries), the same kinds as in the
// kitchen:
//   PartyHelperPuzzle      - Delivery Helper: bring Dadi, Mom, Meera and Rohan the things they ask for
//   PartyHideSeekPuzzle    - Hide and Seek: help Meera find Rohan, Aarav and Priya
//   PartyWhatChangedPuzzle - What Changed?: remember the party rooms, close your eyes, find the 4 changes
//   PartySoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   DadiSurpriseBoxPuzzle  - Crack the Code: work out the 3 numbers of Dadi's surprise box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Party puzzle 5: "Party Helper" - everyone has lost something at the party. Talk to them to hear what they need,
// find it, and bring it to them.
public class PartyHelperPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyHelper/";

    public override string Title => "Party Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "The party is so busy that everyone has lost something - and you're the helper!\n\n" +
        "Click on Dadi, Mom, Meera and Rohan to hear what each of them needs. Then find it, pick it up, and click on the " +
        "person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Dadi has her glasses, Mom has her camera, Meera has her birthday badge and Rohan has his " +
        "party blower. Now the party can really begin!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dadi, ByTheCake),
        new CastSpot(PartyPeople.Mom, ByTheTv),
        new CastSpot(PartyPeople.Meera, BySofa),
        new CastSpot(PartyPeople.Rohan, DiningByWindow),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC dadi = Person(scene, PartyPeople.Dadi), mom = Person(scene, PartyPeople.Mom);
        SuspectNPC meera = Person(scene, PartyPeople.Meera), rohan = Person(scene, PartyPeople.Rohan);
        Say(dadi, "dadi", "Beta, have you seen my glasses? I think I left them on the armchair.");
        Say(mom, "mom", "I need my camera for the party photos! I left it on the sofa.");
        Say(meera, "meera", "My birthday badge fell off! I think it rolled under the party table.");
        Say(rohan, "rohan", "Where's my party blower? I left it on the bench outside the front door.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toDadi = FindGames.DeliveryReceiver(task, dadi, RightPalm(scene, PartyPeople.Dadi), "Dadi");
        PutBackOutline toMom = FindGames.DeliveryReceiver(task, mom, RightPalm(scene, PartyPeople.Mom), "Mom");
        PutBackOutline toMeera = FindGames.DeliveryReceiver(task, meera, RightPalm(scene, PartyPeople.Meera), "Meera");
        PutBackOutline toRohan = FindGames.DeliveryReceiver(task, rohan, RightPalm(scene, PartyPeople.Rohan), "Rohan");

        FindGames.AddDelivery(scene.game, task, BuildGlasses(PartyBuilder.ArmchairSeat + new Vector3(0f, 0.03f, 0f)), "the glasses", new Vector3(0.2f, 0.08f, 0.12f),
            toDadi, dadi, "My glasses! Now I can see the birthday cake properly. Thank you, beta!", "Dadi's glasses are on the armchair, near the front door.");
        FindGames.AddDelivery(scene.game, task, BuildCamera(PartyBuilder.SofaSeat + new Vector3(0.05f, 0.05f, 0.45f)), "the camera", new Vector3(0.22f, 0.15f, 0.16f),
            toMom, mom, "My camera! Everyone say CHEESE! Thank you!", "Mom's camera is on the big sofa in the living room.");
        FindGames.AddDelivery(scene.game, task, BuildBadge(new Vector3(4.95f, F + 0.005f, 4.6f)), "the birthday badge", new Vector3(0.16f, 0.08f, 0.16f),
            toMeera, meera, "My badge! Now everyone knows it's MY birthday!", "Meera's birthday badge is on the floor under the party table - look from the end of the table.");
        FindGames.AddDelivery(scene.game, task, BuildPartyBlower(PartyBuilder.PorchBenchSeat + new Vector3(0.2f, 0.02f, 0f)), "the party blower", new Vector3(0.24f, 0.08f, 0.12f),
            toRohan, rohan, "My party blower! PARP-PARP! Thank you!", "Rohan's party blower is on the bench outside, by the front door.");
    }

    // Dadi's round glasses: two rims with lenses, a bridge and two arms, lying folded
    static GameObject BuildGlasses(Vector3 position)
    {
        GameObject glasses = new GameObject("Delivery - glasses");
        glasses.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 30f, 0f));
        Transform t = glasses.transform;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Glasses Rim", new Vector3(side * 0.035f, 0.004f, 0f), new Vector3(0.055f, 0.004f, 0.055f), new Color(0.25f, 0.15f, 0.1f), t, false, 0.6f);
            Shapes.Part(PrimitiveType.Cylinder, "Glasses Lens", new Vector3(side * 0.035f, 0.006f, 0f), new Vector3(0.045f, 0.003f, 0.045f), new Color(0.8f, 0.9f, 1f), t, false, 0.95f);
            Shapes.Part(PrimitiveType.Cube, "Glasses Arm", new Vector3(side * 0.025f, 0.004f, 0.045f), new Vector3(0.005f, 0.005f, 0.07f), new Color(0.25f, 0.15f, 0.1f), t, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Glasses Bridge", new Vector3(0f, 0.006f, 0f), new Vector3(0.02f, 0.005f, 0.006f), new Color(0.25f, 0.15f, 0.1f), t, false, 0.6f);
        return glasses;
    }

    // A small black camera with a big round lens
    static GameObject BuildCamera(Vector3 position)
    {
        GameObject camera = new GameObject("Delivery - camera");
        camera.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 90f, 0f));
        Transform t = camera.transform;
        Shapes.Part(PrimitiveType.Cube, "Camera Body", new Vector3(0f, 0.045f, 0f), new Vector3(0.14f, 0.09f, 0.06f), new Color(0.12f, 0.12f, 0.14f), t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Camera Lens", new Vector3(0f, 0.045f, 0.05f), new Vector3(0.06f, 0.025f, 0.06f), new Color(0.2f, 0.2f, 0.22f), new Vector3(90f, 0f, 0f), t, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Camera Glass", new Vector3(0f, 0.045f, 0.076f), new Vector3(0.045f, 0.002f, 0.045f), new Color(0.3f, 0.45f, 0.7f), new Vector3(90f, 0f, 0f), t, false, 0.95f);
        Shapes.Part(PrimitiveType.Cube, "Camera Button", new Vector3(0.045f, 0.095f, 0f), new Vector3(0.02f, 0.01f, 0.02f), new Color(0.85f, 0.2f, 0.2f), t, false, 0.5f);
        return camera;
    }

    // Meera's pink "birthday girl" badge, lying on the floor
    static GameObject BuildBadge(Vector3 position)
    {
        GameObject badge = new GameObject("Delivery - birthday badge");
        badge.transform.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Badge Rim", new Vector3(0f, 0.003f, 0f), new Vector3(0.1f, 0.003f, 0.1f), new Color(1f, 0.82f, 0.25f), badge.transform, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Badge Middle", new Vector3(0f, 0.006f, 0f), new Vector3(0.085f, 0.003f, 0.085f), new Color(0.95f, 0.4f, 0.65f), badge.transform, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Badge Star", new Vector3(0f, 0.008f, 0f), new Vector3(0.035f, 0.003f, 0.035f), Color.white, badge.transform, false, 0.5f);
        return badge;
    }

    // A party blower: a short mouthpiece and a rolled-up curl of striped paper
    static GameObject BuildPartyBlower(Vector3 position)
    {
        GameObject blower = new GameObject("Delivery - party blower");
        blower.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 20f, 0f));
        Transform t = blower.transform;
        Shapes.Part(PrimitiveType.Cylinder, "Blower Mouthpiece", new Vector3(-0.07f, 0.012f, 0f), new Vector3(0.022f, 0.04f, 0.022f), Color.white, new Vector3(0f, 0f, 90f), t, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Blower Curl Paper", new Vector3(0.03f, 0.03f, 0f), new Vector3(0.07f, 0.02f, 0.07f), new Color(0.2f, 0.6f, 0.95f), new Vector3(90f, 0f, 0f), t, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Blower Curl Stripe", new Vector3(0.03f, 0.03f, 0f), new Vector3(0.05f, 0.021f, 0.05f), new Color(1f, 0.85f, 0.2f), new Vector3(90f, 0f, 0f), t, false, 0.4f);
        return blower;
    }
}

// ================= Hide and Seek =================

// Party puzzle 7: "Hide and Seek" - Meera's favourite party game! She can't find Rohan, Aarav and Priya. Something gives
// each of them away: Rohan is under the party table (you can see him from the end), Aarav's hair pokes up behind the
// sofa, and Priya is "hiding" behind a bunch of balloons. Their names are hidden until they are found.
public class PartyHideSeekPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyHideSeek/";
    static readonly Vector3 RohanSpot = new Vector3(4.0f, F - 0.6f, 4.5f);    // kneeling under the party table
    static readonly Vector3 AaravSpot = new Vector3(-6.78f, F - 0.45f, 4.7f); // crouching behind the sofa
    static readonly Vector3 PriyaSpot = new Vector3(6.4f, F, 0.7f);          // behind the balloons in the dining-room corner

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Hide and seek is Meera's favourite party game - but she can't find Rohan, Aarav and Priya anywhere!\n\n" +
        "Help her look. Look carefully for anything that gives them away: someone under something, hair poking up, legs " +
        "where there shouldn't be legs! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was under the party table, Aarav was behind the sofa, and Priya was behind the balloons. " +
        "Meera says you're the best seeker at the party!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Meera, new Vector3(-3.3f, F, 1.8f)),
        new CastSpot(PartyPeople.Rohan, RohanSpot),
        new CastSpot(PartyPeople.Aarav, AaravSpot),
        new CastSpot(PartyPeople.Priya, PriyaSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Meera), "meera", "Hide and seek is my favourite party game! But I can't find Rohan, Aarav and Priya. Can you help me?");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "You found me! It's cosy under the party table!");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "Oh no, my hair was sticking up, wasn't it? You found me!");
        Say(Person(scene, PartyPeople.Priya), "priya", "I thought the balloons would hide me. I forgot about my legs!");

        FindGames.Hide(scene.game, Person(scene, PartyPeople.Rohan), RohanSpot, 90f,
            FindSpot.Create("Rohan under the table", new Vector3(4.0f, F + 0.36f, 4.5f), new Vector3(2.3f, 0.7f, 1.15f), "", "Found Rohan under the party table!",
                FindGames.Step(scene.game, "Rohan", "Look at the party table in the dining room. Is someone underneath? Look from the end of the table!")));

        FindGames.Hide(scene.game, Person(scene, PartyPeople.Aarav), AaravSpot, 90f,
            FindSpot.Create("Aarav behind the sofa", new Vector3(-6.6f, F + 0.6f, 4.7f), new Vector3(0.8f, 1.2f, 1.0f), "", "Found Aarav behind the sofa!",
                FindGames.Step(scene.game, "Aarav", "Look at the big sofa in the living room. Is someone's hair poking up behind it?")));

        FindGames.Hide(scene.game, Person(scene, PartyPeople.Priya), PriyaSpot, -45f,
            FindSpot.Create("Priya behind the balloons", PriyaSpot + new Vector3(0f, 0.9f, 0f), new Vector3(0.9f, 1.8f, 0.9f), "", "Found Priya behind the balloons!",
                FindGames.Step(scene.game, "Priya", "Look at the balloons in the corners of the dining room. Can you see legs under one bunch?")));
    }
}

// ================= What Changed? =================

// Party puzzle 9: "What Changed?" - look round the party for 30 seconds, then close your eyes: 4 things change -
// a colour (the rug), something gone (the party hats), something moved (the window balloons), something new (a present).
public class PartyWhatChangedPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 RugMiddle = new Vector3(-4.2f, F + 0.01f, 4.4f);
    static readonly Vector3 BalloonsNewSpot = new Vector3(-0.3f, F, 7.4f);
    static readonly Vector3 PresentSpot = PartyBuilder.CoffeeTableTop + new Vector3(0f, 0f, 0f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game at the party! You have 30 seconds to look all round the living room and the dining room, and " +
        "remember everything you see.\n\nThen close your eyes... and 4 things will change! When you open them, find each thing " +
        "that changed and click it.\n\nLook at colours, at where things are, and at things that are new or gone. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The rug turned green, the party hats vanished, the balloons by the window floated over to the TV, " +
        "and a new present appeared on the coffee table. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mom, DiningByArch),
        new CastSpot(PartyPeople.Dadi, ByTheCake),
        new CastSpot(PartyPeople.Rohan, BehindTheChairs),
        new CastSpot(PartyPeople.Aarav, DiningByWindow),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Mom), "mom", "I decorated these rooms myself. Let's see if you can remember them!");
        Say(Person(scene, PartyPeople.Dadi), "dadi", "Look slowly at everything, beta. A good memory is like a good recipe!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I'm going to remember EVERYTHING. Well... most things.");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "Don't forget to look in the dining room too!");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The red rug turns green
        var rug = FindGameProps.Parts("Living Room", new[] { "Rug" }, RugMiddle, 0.5f);
        game.AddChange(Spot(scene.game, "the rug", RugMiddle, new Vector3(3.6f, 0.06f, 3.4f),
            "Yes! The big rug was RED - now it's GREEN!", "Look down at the floor of the living room. Did something change colour?"),
            () => FindGameProps.Paint(rug, new Color(0.2f, 0.6f, 0.3f)));

        // 2. The pile of party hats vanishes from the little table by the door
        game.AddChange(Spot(scene.game, "the party hats", PartyBuilder.HatTableTop + new Vector3(0f, 0.12f, 0f), new Vector3(0.9f, 0.3f, 0.6f),
            "Yes! The pile of party hats has VANISHED from the little table!", "Look at the little table by the front door. Is something missing?"),
            () => { if (PartyBuilder.HatPile != null) PartyBuilder.HatPile.gameObject.SetActive(false); });

        // 3. The balloons by the window float over to the TV
        game.AddChange(Spot(scene.game, "the balloons", BalloonsNewSpot + new Vector3(0f, 1.1f, 0f), new Vector3(0.9f, 2.2f, 0.9f),
            "Yes! Those balloons were by the window - now they're next to the TV!", "Look at the balloons by the front window. Are they still there?"),
            () => { if (PartyBuilder.WindowBalloons != null) PartyBuilder.WindowBalloons.position = BalloonsNewSpot; });

        // 4. A new present appears on the coffee table
        Transform present = new GameObject("New Present").transform;
        PartyProps.Present(present, PresentSpot, new Vector3(0.2f, 0.16f, 0.2f), new Color(0.3f, 0.75f, 0.95f), new Color(1f, 0.85f, 0.2f), 20f);
        present.gameObject.SetActive(false);
        game.AddChange(Spot(scene.game, "the present", PresentSpot + new Vector3(0f, 0.1f, 0f), new Vector3(0.35f, 0.3f, 0.35f),
            "Yes! That present wasn't there before - it's NEW!", "Look at the coffee table in front of the sofa. Is there something that wasn't there before?"),
            () => present.gameObject.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Party puzzle 11: "Sound Detective" - four sounds, one at a time: Mom's phone ringing on the armchair, an alarm clock
// ticking under the coffee table, Mr. Mystico's squeaky duck on his magic table, and melting ice cream dripping
// out of the freezer.
public class PartySoundsPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartySounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, tick, squeak, drip! Strange sounds keep coming from different places at the party.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mom's phone on the armchair, an alarm clock under the coffee table, Mr. Mystico's squeaky duck " +
        "and the ice cream dripping out of the freezer. You're a real sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Mom, DiningByWindow),
        new CastSpot(PartyPeople.Mystico, ByTheMagicCorner),
        new CastSpot(PartyPeople.Rohan, ByTheTv),
        new CastSpot(PartyPeople.Meera, ByThePresents),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, PartyPeople.Mystico), "mystico", "Listen closely, young detective. Even a magician cannot hide a sound!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, PartyPeople.Meera), "meera", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on the armchair
        Vector3 phone = PartyBuilder.ArmchairSeat + new Vector3(0f, 0.03f, 0f);
        FindGameProps.Phone(phone, 40f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.5f, 0.35f, 0.5f), "Found it: Mom's phone, ringing on the armchair!",
            "The ringing comes from the armchair in the living room, near the front door."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking under the coffee table
        Vector3 clock = new Vector3(PartyBuilder.CoffeeTableTop.x, F + 0.014f, PartyBuilder.CoffeeTableTop.z);
        FindGameProps.AlarmClock(clock, 90f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.12f, 0f), new Vector3(0.4f, 0.3f, 0.5f), "Found it: an alarm clock, hiding under the coffee table!",
            "The ticking comes from the coffee table in front of the sofa - look low down, under it."), Load("tick"), "something ticking");

        // 3. Mr. Mystico's squeaky toy duck on his magic table
        Vector3 duck = PartyBuilder.MagicTableTop + new Vector3(0.15f, 0f, -0.2f);
        FindGameProps.RubberDuck(duck, 160f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.3f, 0.4f), "Found it: Mr. Mystico's squeaky toy duck, on his magic table!",
            "The squeaking comes from the magician's corner - look on his round table."), Load("squeak"), "something squeaking");

        // 4. Melting ice cream dripping out of the freezer, making a little puddle
        Vector3 drip = new Vector3(PartyBuilder.FreezerSpot.x - 0.45f, F, PartyBuilder.FreezerSpot.z);
        Shapes.Part(PrimitiveType.Cylinder, "Ice Cream Puddle", drip + new Vector3(0f, 0.004f, 0f), new Vector3(0.22f, 0.002f, 0.16f), new Color(0.98f, 0.8f, 0.85f), null, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Ice Cream Drip", drip + new Vector3(0.12f, 0.2f, 0f), new Vector3(0.02f, 0.03f, 0.02f), new Color(0.98f, 0.8f, 0.85f), null, false, 0.9f);
        hunt.AddSound(Sound(scene.game, "the dripping freezer", drip + new Vector3(0.05f, 0.35f, 0f), new Vector3(0.5f, 0.8f, 0.8f), "Found it: ice cream melting and dripping out of the freezer!",
            "The dripping comes from the tall white freezer in the dining room."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Party puzzle 13: "Dadi's Surprise Box" - Dadi locked a birthday surprise for Meera in a box with 3 number wheels.
//   1. Read Dadi's note (on the little gift table in the living room, next to the box).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many CANDLES on the birthday cake (5), 2nd = how many MUSICAL CHAIRS (6),
//        3rd = how many family PHOTOS above the sofa (3)
//   3. Turn the wheels to 5-6-3 and press OPEN (a wrong try costs a star).
public class DadiSurpriseBoxPuzzle : PartyPuzzle
{
    protected override string VoiceFolder => "PartyCode/";
    static readonly Color BoxPink = new Color(0.9f, 0.4f, 0.65f);
    static readonly Color TableWood = new Color(0.55f, 0.38f, 0.22f);
    static readonly int[] Code = { 5, 6, 3 };
    const string NoteText =
        "DADI'S SECRET CODE\n1st: how many CANDLES\non the birthday cake?\n2nd: how many CHAIRS\nfor musical chairs?\n3rd: how many PHOTOS\nabove the sofa?";
    static readonly Vector3 GiftTableTop = new Vector3(-0.4f, F + 0.72f, 2.6f);

    public override string Title => "Dadi's Surprise Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Dadi has locked a birthday surprise for Meera in a box with 3 number wheels - and she's challenged you to open it!\n\n" +
        "First read her note, on the little gift table in the living room. It tells you where each number is hiding at the " +
        "party. Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack Dadi's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The box is open! The code was 5 - 6 - 3: five candles, six musical chairs and three family photos. " +
        "Inside is Dadi's surprise: a sparkly golden bracelet for Meera!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(PartyPeople.Dadi, new Vector3(0.2f, F, 1.5f)),
        new CastSpot(PartyPeople.Meera, BySofa),
        new CastSpot(PartyPeople.Rohan, DiningByWindow),
        new CastSpot(PartyPeople.Aarav, BehindTheChairs),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, PartyPeople.Dadi), "dadi", "I locked a surprise for Meera in my box, beta. My note with the clues is on the little gift table!");
        Say(Person(scene, PartyPeople.Meera), "meera", "A surprise for me? Please open it quickly!");
        Say(Person(scene, PartyPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, PartyPeople.Aarav), "aarav", "Count really carefully - every number is somewhere at the party!");

        // The little gift table in the living room, with the pink box and Dadi's note on it
        Transform table = new GameObject("Gift Table").transform;
        Shapes.Part(PrimitiveType.Cube, "Gift Table Top", GiftTableTop + new Vector3(0f, -0.02f, 0f), new Vector3(1.0f, 0.04f, 0.5f), TableWood, table, true, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Table Leg", new Vector3(GiftTableTop.x + side * 0.45f, F + 0.35f, GiftTableTop.z), new Vector3(0.04f, 0.7f, 0.4f), TableWood * 0.85f, table, false);

        CodeLock codeLock = FindGames.BuildCodeBox("Surprise Box", GiftTableTop + new Vector3(-0.22f, 0f, 0f), 0f, new Vector3(0.38f, 0.2f, 0.28f), BoxPink, Code, box =>
        {
            for (int i = 0; i < 10; i++) // a bracelet of gold beads in a ring
            {
                Vector3 bead = Quaternion.Euler(0f, i * 36f, 0f) * new Vector3(0f, 0f, 0.06f) + new Vector3(0f, 0.17f, 0f);
                Shapes.Part(PrimitiveType.Sphere, "Bracelet Bead", bead, Vector3.one * 0.025f, new Color(1f, 0.82f, 0.25f), box, false, 0.95f);
            }
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Dadi's note", GiftTableTop + new Vector3(0.3f, 0.002f, 0f), 0f, NoteText,
            "Dadi's note is on the little gift table in the living room, next to the pink box.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the birthday cake", position = PartyBuilder.CakeTableTop + new Vector3(0f, 0.15f, 0f), size = new Vector3(0.6f, 0.4f, 0.6f), prompt = "Count the candles",
                    foundText = "The birthday cake! How many candles are on it? That's the 1st number of the code.",
                    stepName = "1st number: the candles", hint = "The 1st number: count the candles on the birthday cake, on the cake table in the dining room." },
                new CodeClue { name = "the musical chairs", position = PartyBuilder.MusicalChairsCentre + new Vector3(0f, 0.45f, 0f), size = new Vector3(2.6f, 0.9f, 1.5f), prompt = "Count the chairs",
                    foundText = "The musical chairs! How many chairs are there? That's the 2nd number of the code.",
                    stepName = "2nd number: the musical chairs", hint = "The 2nd number: count the coloured chairs for musical chairs, in the middle of the living room." },
                new CodeClue { name = "the family photos", position = new Vector3(PartyBuilder.MinX + 0.2f, F + 1.8f, 4.3f), size = new Vector3(0.3f, 0.7f, 2.4f), prompt = "Count the photos",
                    foundText = "The family photos! How many are there above the sofa? That's the 3rd number of the code.",
                    stepName = "3rd number: the photos", hint = "The 3rd number: count the family photos on the wall above the big sofa." },
            });
    }
}

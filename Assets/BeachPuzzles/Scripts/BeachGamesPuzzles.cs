using UnityEngine;

// Five new kinds of game on the beach (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   BeachHelperPuzzle      - Delivery Helper: bring Dadi, Dad, Meera and Rohan the things they left around the beach
//   BeachHideSeekPuzzle    - Hide and Seek: help Mom find Rohan, Meera and Dad
//   BeachWhatChangedPuzzle - What Changed?: remember the beach, close your eyes, find the 4 changes
//   BeachSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   PintoTreasureChestPuzzle - Crack the Code: work out the 3 numbers of Captain Pinto's treasure chest
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Beach puzzle 5: "Beach Helper" - everyone has left something somewhere on the beach. Talk to them to hear what they
// need, find it, and bring it to them.
public class BeachHelperPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachHelper/";

    public override string Title => "Beach Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "It's a lovely day at the beach, and everyone has left something somewhere - you're the helper!\n\n" +
        "Click on Dadi, Dad, Meera and Rohan to hear what each of them needs. Then find it, pick it up, and click on the " +
        "person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Dadi has her book, Dad has his sunglasses, Meera has her spade and Rohan has his football. " +
        "Uncle Joe gives you a free ice cream!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Dadi, OnPromenade),
        new CastSpot(BeachPeople.Dad, AtPicnic),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Rohan, AtCricketPitch),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC dadi = Person(scene, BeachPeople.Dadi), dad = Person(scene, BeachPeople.Dad);
        SuspectNPC meera = Person(scene, BeachPeople.Meera), rohan = Person(scene, BeachPeople.Rohan);
        Say(dadi, "dadi", "Beta, could you fetch my story book? I left it on a bench on the promenade.");
        Say(dad, "dad", "It's so bright! I left my sunglasses on the orange towel, under the other umbrella.");
        Say(meera, "meera", "I need my spade for my sandcastle! I left it by the rock pools.");
        Say(rohan, "rohan", "I kicked my football too hard! It rolled all the way to Captain Pinto's boat.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toDadi = FindGames.DeliveryReceiver(task, dadi, RightPalm(scene, BeachPeople.Dadi), "Dadi");
        PutBackOutline toDad = FindGames.DeliveryReceiver(task, dad, RightPalm(scene, BeachPeople.Dad), "Dad");
        PutBackOutline toMeera = FindGames.DeliveryReceiver(task, meera, RightPalm(scene, BeachPeople.Meera), "Meera");
        PutBackOutline toRohan = FindGames.DeliveryReceiver(task, rohan, RightPalm(scene, BeachPeople.Rohan), "Rohan");

        FindGames.AddDelivery(scene.game, task, FindGameProps.Book(new Vector3(-3.8f, 0.47f, -9.6f), 80f, new Color(0.75f, 0.2f, 0.3f), "Delivery - story book"), "the story book", new Vector3(0.28f, 0.1f, 0.22f),
            toDadi, dadi, "My book! Now I can read in the sunshine. Thank you, beta!", "Dadi's story book is on one of the benches along the promenade.");
        FindGames.AddDelivery(scene.game, task, BuildSunglasses(new Vector3(9.05f, 0.03f, -0.2f)), "the sunglasses", new Vector3(0.2f, 0.08f, 0.12f),
            toDad, dad, "Ahh, much better! Thank you, helper!", "Dad's sunglasses are on the orange-and-yellow towel under the umbrella near the pier.");
        GameObject spade = new GameObject("Delivery - spade");
        spade.transform.position = new Vector3(-13.4f, 0.02f, 5.9f);
        BeachProps.Spade(spade.transform, Vector3.zero, 30f, new Color(0.95f, 0.4f, 0.65f), "", false);
        FindGames.AddDelivery(scene.game, task, spade, "the spade", new Vector3(0.5f, 0.12f, 0.5f),
            toMeera, meera, "My spade! Now I can finish my sandcastle. Thank you!", "Meera's spade is on the sand next to the rock pools, at the far west end of the beach.");
        FindGames.AddDelivery(scene.game, task, FindGameProps.Football(new Vector3(14.2f, 0.11f, 7.6f), "Delivery - football"), "the football", new Vector3(0.26f, 0.26f, 0.26f),
            toRohan, rohan, "My football! You're the best!", "Rohan's football is next to Captain Pinto's rowing boat, at the east end of the beach.");
    }

    // Dad's dark sunglasses, lying folded
    static GameObject BuildSunglasses(Vector3 position)
    {
        GameObject glasses = new GameObject("Delivery - sunglasses");
        glasses.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, -20f, 0f));
        Transform t = glasses.transform;
        Color frame = new Color(0.1f, 0.1f, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cylinder, "Sunglasses Lens", new Vector3(side * 0.035f, 0.005f, 0f), new Vector3(0.055f, 0.004f, 0.05f), new Color(0.15f, 0.15f, 0.2f), t, false, 0.95f);
            Shapes.Part(PrimitiveType.Cube, "Sunglasses Arm", new Vector3(side * 0.03f, 0.004f, 0.045f), new Vector3(0.005f, 0.005f, 0.07f), frame, t, false, 0.6f);
        }
        Shapes.Part(PrimitiveType.Cube, "Sunglasses Bridge", new Vector3(0f, 0.006f, 0f), new Vector3(0.02f, 0.005f, 0.006f), frame, t, false, 0.6f);
        return glasses;
    }
}

// ================= Hide and Seek =================

// Beach puzzle 7: "Hide and Seek" - Mom is the seeker, but she can't find Rohan, Meera and Dad. Something gives each of
// them away: Rohan's head and bat poke up behind Meera's sandcastle, Meera's feet show under the tide board, and Dad is
// much wider than the palm tree he's hiding behind. Their names are hidden until they are found.
public class BeachHideSeekPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachHideSeek/";
    static readonly Vector3 RohanSpot = BeachBuilder.CastleSpot + new Vector3(0f, -0.45f, 0.95f);  // crouching behind the sandcastle
    static readonly Vector3 MeeraSpot = BeachBuilder.TideBoardFoot + new Vector3(0f, 0f, 0.3f);    // behind the tide board
    static readonly Vector3 DadSpot = new Vector3(1.6f, 0f, -4.3f);                                // behind a palm tree

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Mom is the seeker - but she can't find Rohan, Meera and Dad anywhere on the beach!\n\n" +
        "Help her look. Look carefully for anything that gives them away: a cricket bat poking up, feet that show, someone " +
        "far too wide for their hiding place! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the sandcastle, Meera was behind the tide board, and Dad was (nearly) behind a palm " +
        "tree. Mom says you're the best seeker on the beach!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Mom, new Vector3(-1.5f, 0f, -6.4f)),
        new CastSpot(BeachPeople.Rohan, RohanSpot),
        new CastSpot(BeachPeople.Meera, MeeraSpot),
        new CastSpot(BeachPeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Mom), "mom", "I'm the seeker, but I can't find Rohan, Meera and Dad anywhere! Can you help me?");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "Aww, you found me! My bat was sticking up, wasn't it?");
        Say(Person(scene, BeachPeople.Meera), "meera", "Hee hee! My feet gave me away, didn't they?");
        Say(Person(scene, BeachPeople.Dad), "dad", "Found me! I suppose a palm tree is a bit too thin to hide behind!");

        FindGames.Hide(scene.game, Person(scene, BeachPeople.Rohan), RohanSpot, 180f,
            FindSpot.Create("Rohan behind the sandcastle", BeachBuilder.CastleSpot + new Vector3(0f, 0.6f, 0.5f), new Vector3(1.4f, 1.2f, 1.6f), "", "Found Rohan behind the sandcastle!",
                FindGames.Step(scene.game, "Rohan", "Look at the sandcastle contest. Is that a cricket bat poking up behind Meera's big castle?")));

        FindGames.Hide(scene.game, Person(scene, BeachPeople.Meera), MeeraSpot, 180f,
            FindSpot.Create("Meera behind the tide board", BeachBuilder.TideBoardFoot + new Vector3(0f, 0.95f, 0.15f), new Vector3(1.2f, 1.9f, 0.7f), "", "Found Meera behind the tide board!",
                FindGames.Step(scene.game, "Meera", "Look at the blue tide board near the lifeguard tower. Can you see feet underneath it?")));

        FindGames.Hide(scene.game, Person(scene, BeachPeople.Dad), DadSpot, 180f,
            FindSpot.Create("Dad behind the palm tree", DadSpot + new Vector3(0f, 0.95f, -0.15f), new Vector3(0.9f, 1.9f, 1.0f), "", "Found Dad behind the palm tree!",
                FindGames.Step(scene.game, "Dad", "Look at the palm trees by the promenade. Is someone much wider than one of the trunks?")));
    }
}

// ================= What Changed? =================

// Beach puzzle 9: "What Changed?" - look round the beach for 30 seconds, then close your eyes: 4 things change -
// a colour (the picnic umbrella), something gone (the golden spade trophy), something moved (the cool box),
// something new (a beach ball).
public class BeachWhatChangedPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 CoolBoxNewSpot = new Vector3(-0.6f, 0f, 2.4f);
    static readonly Vector3 BallSpot = new Vector3(1.6f, 0.15f, -1.6f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game on the beach! You have 30 seconds to look all round the beach and remember everything you see.\n\n" +
        "Then close your eyes... and 4 things will change! When you open them, find each thing that changed and click it.\n\n" +
        "Look at colours, at where things are, and at things that are new or gone. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The picnic umbrella turned green, the golden spade trophy vanished, the cool box moved, and a " +
        "beach ball appeared on the sand. You spotted them all!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
        new CastSpot(BeachPeople.Rohan, AtJudgesTable),
        new CastSpot(BeachPeople.Meera, AtWaterEdge),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Kiran), "kiran", "A lifeguard has to notice everything. Let's see if you can too!");
        Say(Person(scene, BeachPeople.Joe), "joe", "Look at everything really carefully before you close your eyes!");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I'm going to remember EVERYTHING. Well... most things.");
        Say(Person(scene, BeachPeople.Meera), "meera", "Don't forget to look at the picnic too!");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The red stripes of the picnic umbrella turn green
        var cloth = FindGameProps.Parts("Family Picnic", new[] { "Umbrella Cloth", "Umbrella Top" }, BeachBuilder.PicnicSpot + new Vector3(0f, 2.2f, 0f), 1.5f);
        game.AddChange(Spot(scene.game, "the umbrella", BeachBuilder.PicnicSpot + new Vector3(0f, 1.2f, 0f), new Vector3(2.4f, 2.4f, 2.4f),
            "Yes! The picnic umbrella was RED and white - now it's GREEN and white!", "Look at the family's picnic umbrella. Did something change colour?"),
            () =>
            {
                foreach (Renderer part in cloth)
                    if (part.material.color.r > 0.8f && part.material.color.g < 0.5f) part.material.color = new Color(0.25f, 0.7f, 0.3f);
            });

        // 2. The golden spade trophy vanishes from the judges' table
        game.AddChange(Spot(scene.game, "the trophy", BeachBuilder.JudgesTableTop + new Vector3(0f, 0.25f, 0f), new Vector3(0.6f, 0.5f, 0.5f),
            "Yes! The golden spade trophy has VANISHED from the judges' table!", "Look at the judges' table by the sandcastles. Is the trophy still there?"),
            () => { if (BeachBuilder.Trophy != null) BeachBuilder.Trophy.gameObject.SetActive(false); });

        // 3. The cool box moves from the picnic to the middle of the beach
        game.AddChange(Spot(scene.game, "the cool box", CoolBoxNewSpot + new Vector3(0f, 0.25f, 0f), new Vector3(0.8f, 0.6f, 0.7f),
            "Yes! The cool box was at the picnic - now it's in the middle of the beach!", "The blue cool box belongs at the family's picnic. Is it still there?"),
            () => { if (BeachBuilder.CoolBox != null) BeachBuilder.CoolBox.position = CoolBoxNewSpot; });

        // 4. A beach ball appears on the sand near the promenade
        GameObject ball = FindGameProps.BeachBall(BallSpot);
        ball.SetActive(false);
        game.AddChange(Spot(scene.game, "the beach ball", BallSpot, new Vector3(0.5f, 0.5f, 0.5f),
            "Yes! That beach ball wasn't there before - it's NEW!", "Look at the sand near the promenade. Is there something that wasn't there before?"),
            () => ball.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Beach puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on a promenade bench, an alarm clock
// ticking on a picnic towel, a squeaky duck in a rock pool, and the ice-cream van's tap dripping.
public class BeachSoundsPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, tick, squeak, drip! Even with the waves splashing, strange sounds keep coming from different places on the beach.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Mom's phone on the bench, an alarm clock on the picnic towel, Rohan's squeaky duck in a rock " +
        "pool and the dripping tap of the ice-cream van. You're a real sound detective!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Mom, AtPicnic),
        new CastSpot(BeachPeople.Joe, AtIceCreamVan),
        new CastSpot(BeachPeople.Rohan, InTheMiddleOfTheBeach),
        new CastSpot(BeachPeople.Pinto, AtTheBoat),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, BeachPeople.Joe), "joe", "Listen carefully! The sound gets louder when you get closer.");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Arr! If the waves are too loud, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on a bench on the promenade
        Vector3 phone = new Vector3(-12.2f, 0.47f, -9.6f);
        FindGameProps.Phone(phone, 80f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Mom's phone, ringing on the bench!",
            "The ringing comes from a bench on the promenade, towards the beach huts."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking on the picnic towel
        Vector3 clock = BeachBuilder.PicnicSpot + new Vector3(-0.7f, 0.02f, -0.8f);
        FindGameProps.AlarmClock(clock, 180f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, 0f), new Vector3(0.4f, 0.3f, 0.4f), "Found it: an alarm clock, on the picnic towel!",
            "The ticking comes from the family's picnic, under the red umbrella."), Load("tick"), "something ticking");

        // 3. Rohan's squeaky duck, floating in a rock pool
        Vector3 duck = new Vector3(-14.5f, 0.015f, 6.35f);   // in the rock pool nearest the beach
        FindGameProps.RubberDuck(duck, 150f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Rohan's squeaky toy duck, swimming in a rock pool!",
            "The squeaking comes from the rock pools, at the far west end of the beach."), Load("squeak"), "something squeaking");

        // 4. The ice-cream van's tap, dripping below the serving hatch
        Vector3 tap = BeachBuilder.VanHatch + new Vector3(0.4f, -0.2f, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", tap + new Vector3(0f, -0.08f, 0f), new Vector3(0.015f, 0.025f, 0.015f), new Color(0.6f, 0.8f, 0.95f), null, false, 1f);
        Shapes.Part(PrimitiveType.Cylinder, "Puddle", new Vector3(tap.x, 0.01f, tap.z + 0.1f), new Vector3(0.3f, 0.002f, 0.22f), new Color(0.55f, 0.5f, 0.42f), null, false, 0.9f);
        hunt.AddSound(Sound(scene.game, "the dripping tap", tap + new Vector3(0f, -0.1f, 0.1f), new Vector3(0.5f, 0.5f, 0.4f), "Found it: the ice-cream van's tap, going drip... drip... drip!",
            "The dripping comes from Uncle Joe's ice-cream van, just below its serving hatch."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Beach puzzle 13: "Captain Pinto's Treasure Chest" - the old fisherman's treasure chest has a lock with 3 number wheels.
//   1. Read Captain Pinto's note (on the judges' table, next to the chest).
//   2. Find the 3 clues and work out each number yourself:
//        1st = how many BEACH HUTS (5), 2nd = how many SANDCASTLES in the contest (3),
//        3rd = how many LEGS the lifeguard tower stands on (4)
//   3. Turn the wheels to 5-3-4 and press OPEN (a wrong try costs a star).
public class PintoTreasureChestPuzzle : BeachPuzzle
{
    protected override string VoiceFolder => "BeachCode/";
    static readonly Color ChestWood = new Color(0.5f, 0.32f, 0.18f);
    static readonly int[] Code = { 5, 3, 4 };
    const string NoteText =
        "CAPTAIN'S SECRET CODE\n1st: how many\nBEACH HUTS?\n2nd: how many\nSANDCASTLES?\n3rd: how many LEGS does\nthe lifeguard tower have?";
    static readonly Vector3 ChestSpot = BeachBuilder.JudgesTableTop + new Vector3(0.48f, 0f, 0f);
    static readonly Vector3 NoteSpot = BeachBuilder.JudgesTableTop + new Vector3(-0.5f, 0.002f, 0f);

    public override string Title => "Captain Pinto's Treasure Chest";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Captain Pinto's old treasure chest has a lock with 3 number wheels - and he's challenged you to open it!\n\n" +
        "First read his note, on the judges' table by the sandcastles. It tells you where each number is hiding on the beach. " +
        "Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack the Captain's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The chest is open! The code was 5 - 3 - 4: five beach huts, three sandcastles and four tower legs. " +
        "Inside is Captain Pinto's treasure: shiny chocolate gold coins for everyone!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(BeachPeople.Pinto, AtJudgesTable),
        new CastSpot(BeachPeople.Rohan, AtPicnic),
        new CastSpot(BeachPeople.Meera, AtSandcastles),
        new CastSpot(BeachPeople.Kiran, AtLifeguardTower),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, BeachPeople.Pinto), "pinto", "Arr! My treasure chest has a number lock. The clues are on my note, on the judges' table!");
        Say(Person(scene, BeachPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, BeachPeople.Meera), "meera", "Count really carefully - every number is somewhere on the beach!");
        Say(Person(scene, BeachPeople.Kiran), "kiran", "Read the Captain's note first. It tells you where to look.");

        // The wooden treasure chest (chocolate coins inside), its lock facing the beach
        CodeLock codeLock = FindGames.BuildCodeBox("Treasure Chest", ChestSpot, 0f, new Vector3(0.38f, 0.2f, 0.28f), ChestWood, Code, chest =>
        {
            for (int i = 0; i < 6; i++)
                Shapes.Part(PrimitiveType.Cylinder, "Gold Coin", new Vector3(-0.12f + (i % 3) * 0.12f, 0.17f + (i / 3) * 0.01f, (i / 3) * 0.06f - 0.03f), new Vector3(0.06f, 0.006f, 0.06f), new Color(1f, 0.82f, 0.25f), chest, false, 0.95f);
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Captain Pinto's note", NoteSpot, 0f, NoteText,
            "Captain Pinto's note is on the judges' table by the sandcastles, next to his treasure chest.",
            "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.",
            new[]
            {
                new CodeClue { name = "the beach huts", position = BeachBuilder.HutFront(5) + new Vector3(0f, 1.1f, -0.3f), size = new Vector3(2f, 2.2f, 0.6f), prompt = "Count the huts",
                    foundText = "A beach hut! How many beach huts are there in the row? That's the 1st number of the code.",
                    stepName = "1st number: the beach huts", hint = "The 1st number: count ALL the colourful beach huts in the row, at the west end of the beach." },
                new CodeClue { name = "the sandcastles", position = new Vector3(-4.8f, 0.4f, 5.0f), size = new Vector3(5f, 0.8f, 4.6f), prompt = "Count the sandcastles",
                    foundText = "The sandcastle contest! How many sandcastles are there? That's the 2nd number of the code.",
                    stepName = "2nd number: the sandcastles", hint = "The 2nd number: count the sandcastles inside the rope of the sandcastle contest." },
                new CodeClue { name = "the lifeguard tower", position = BeachBuilder.TowerSpot + new Vector3(0f, 1.05f, 0f), size = new Vector3(1.9f, 2.2f, 1.9f), prompt = "Count the tower's legs",
                    foundText = "The lifeguard tower! How many legs does it stand on? That's the 3rd number of the code.",
                    stepName = "3rd number: the tower", hint = "The 3rd number: count the legs of the lifeguard tower." },
            });
    }
}

using UnityEngine;

// Five kinds of game at the zoo (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   ZooHelperPuzzle      - Delivery Helper: bring Keeper Tara, Mr. Gupta, Leo and Mom what they lost
//   ZooHideSeekPuzzle    - Hide and Seek: help Leo find Rohan, Meera and Dad
//   ZooWhatChangedPuzzle - What Changed?: remember the zoo entrance, close your eyes, find the 4 changes
//   ZooSoundsPuzzle      - Sound Detective: follow each sound to the thing making it
//   FoodBoxPuzzle        - Crack the Code: count the animals to open Keeper Tara's food box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Zoo puzzle 5: "Zoo Helper" - four people have lost something. Talk to them to hear what they need, find it,
// and bring it to them.
public class ZooHelperPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooHelper/";

    public override string Title => "Zoo Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "Four people at the zoo have lost something!\n\nClick on Keeper Tara, Mr. Gupta, Leo and Mom to hear what " +
        "they need. Find it, pick it up, and click the person to give it to them.";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Everyone has their things back. Even the parrots are saying THANK YOU!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, AtKeeperHut),
        GuptaInShop,
        new CastSpot(ZooPeople.Leo, AtElephants),
        new CastSpot(ZooPeople.Mom, AtPenguins),
    };

    public override void Build(PuzzleScene scene)
    {
        SuspectNPC tara = Person(scene, ZooPeople.Tara), gupta = Person(scene, ZooPeople.Gupta);
        SuspectNPC leo = Person(scene, ZooPeople.Leo), mom = Person(scene, ZooPeople.Mom);
        Say(tara, "tara", "Oh no, I can't find my keys! I think I left them on the picnic table, near the snack kiosk.");
        Say(gupta, "gupta", "Could you bring me my box of postcards, please? I left it by the lion statue.");
        Say(leo, "leo", "Have you seen my megaphone? I left it on the bench by the duck pond.");
        Say(mom, "mom", "My camera! I put it down by the parrots. I want to take photos of the penguins!");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline toTara = FindGames.DeliveryReceiver(task, tara, RightPalm(scene, ZooPeople.Tara), "Keeper Tara");
        PutBackOutline toGupta = FindGames.DeliveryReceiver(task, gupta, RightPalm(scene, ZooPeople.Gupta), "Mr. Gupta");
        PutBackOutline toLeo = FindGames.DeliveryReceiver(task, leo, RightPalm(scene, ZooPeople.Leo), "Leo");
        PutBackOutline toMom = FindGames.DeliveryReceiver(task, mom, RightPalm(scene, ZooPeople.Mom), "Mom");

        FindGames.AddDelivery(scene.game, task, BuildKeys(ZooBuilder.PicnicTableTop + new Vector3(0.5f, 0.005f, 0.15f)), "the keys", new Vector3(0.35f, 0.12f, 0.35f),
            toTara, tara, "My keys! Now I can open the animal houses. Thank you!", "Keeper Tara's keys are on the picnic table, near the snack kiosk.");
        FindGames.AddDelivery(scene.game, task, BuildPostcards(new Vector3(-2.3f, 0f, -7.7f)), "the box of postcards", new Vector3(0.35f, 0.2f, 0.3f),
            toGupta, gupta, "My postcards! Animal pictures for everyone. Thank you, my friend!", "The postcards are on the ground next to the lion statue.");
        FindGames.AddDelivery(scene.game, task, BuildMegaphone(ZooBuilder.DuckBench + new Vector3(0.45f, ZooBuilder.BenchSeatY, 0f)), "the megaphone", new Vector3(0.4f, 0.25f, 0.3f),
            toLeo, leo, "My megaphone! Now everyone can hear my tour. Thank you!", "Leo's megaphone is on the bench by the duck pond.");
        FindGames.AddDelivery(scene.game, task, BuildCamera(new Vector3(-11.9f, 0f, 4.2f)), "the camera", new Vector3(0.3f, 0.2f, 0.3f),
            toMom, mom, "My camera! Smile, penguins! Thank you, sweetheart!", "Mom's camera is on the grass by the parrot perch.");
    }

    // Keeper Tara's bunch of keys on a big green key ring
    static GameObject BuildKeys(Vector3 position)
    {
        GameObject keys = new GameObject("Delivery - keys");
        keys.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 30f, 0f));
        CarnivalProps.TossRing(keys.transform, new Vector3(0f, 0.01f, 0f), 0.07f, ZooBuilder.ZooGreen, Vector3.zero);
        for (int i = 0; i < 3; i++)
        {
            Quaternion turn = Quaternion.Euler(0f, i * 40f - 40f, 0f);
            Shapes.Part(PrimitiveType.Cube, "Key", turn * new Vector3(0f, 0.008f, 0.14f), new Vector3(0.028f, 0.008f, 0.1f), new Color(0.85f, 0.75f, 0.35f), turn.eulerAngles, keys.transform, false, 0.9f);
            Shapes.Part(PrimitiveType.Cylinder, "Key Top", turn * new Vector3(0f, 0.008f, 0.085f), new Vector3(0.05f, 0.005f, 0.05f), new Color(0.85f, 0.75f, 0.35f), keys.transform, false, 0.9f);
        }
        return keys;
    }

    // Mr. Gupta's box of animal postcards
    static GameObject BuildPostcards(Vector3 position)
    {
        GameObject box = new GameObject("Delivery - postcards");
        box.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 10f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Postcard Box", new Vector3(0f, 0.06f, 0f), new Vector3(0.28f, 0.12f, 0.2f), ZooBuilder.SunYellow, box.transform, false, 0.3f);
        Color[] cards = { new Color(0.4f, 0.7f, 0.95f), new Color(0.95f, 0.6f, 0.3f), new Color(0.5f, 0.85f, 0.45f) };
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Postcard", new Vector3(-0.08f + i * 0.08f, 0.14f, 0f), new Vector3(0.07f, 0.1f, 0.004f), cards[i], new Vector3(-10f, 0f, 0f), box.transform, false, 0.2f);
        return box;
    }

    // Leo's orange megaphone, lying on its side
    static GameObject BuildMegaphone(Vector3 position)
    {
        GameObject megaphone = new GameObject("Delivery - megaphone");
        megaphone.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 70f, 0f));
        for (int i = 0; i < 4; i++) // a cone made of rings getting bigger
            Shapes.Part(PrimitiveType.Cylinder, "Megaphone", new Vector3(0f, 0.1f, -0.1f + i * 0.07f), new Vector3(0.07f + i * 0.045f, 0.035f, 0.07f + i * 0.045f), i == 3 ? Color.white : ZooPeople.CapOrange, new Vector3(90f, 0f, 0f), megaphone.transform, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Megaphone Handle", new Vector3(0f, 0.04f, -0.06f), new Vector3(0.03f, 0.08f, 0.04f), Color.black, megaphone.transform, false, 0.5f);
        return megaphone;
    }

    // Mom's camera with a strap
    static GameObject BuildCamera(Vector3 position)
    {
        GameObject camera = new GameObject("Delivery - camera");
        camera.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, -20f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Camera Body", new Vector3(0f, 0.05f, 0f), new Vector3(0.16f, 0.1f, 0.07f), new Color(0.15f, 0.15f, 0.17f), camera.transform, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Camera Lens", new Vector3(0f, 0.05f, 0.05f), new Vector3(0.07f, 0.03f, 0.07f), new Color(0.3f, 0.3f, 0.33f), new Vector3(90f, 0f, 0f), camera.transform, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Camera Button", new Vector3(0.05f, 0.105f, 0f), new Vector3(0.025f, 0.01f, 0.025f), new Color(0.85f, 0.2f, 0.2f), camera.transform, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Camera Strap", new Vector3(0f, 0.005f, -0.1f), new Vector3(0.2f, 0.008f, 0.03f), new Color(0.8f, 0.3f, 0.5f), camera.transform, false, 0.2f);
        return camera;
    }
}

// ================= Hide and Seek =================

// Zoo puzzle 7: "Hide and Seek" - Leo is the seeker, but he can't find Rohan, Meera and Dad. Something gives each
// of them away: Rohan's head pokes up behind Roary the lion statue, Meera's face is in the tiger photo board's face
// hole, and Dad's feet show under the zoo map board. Names are hidden until they are found.
public class ZooHideSeekPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooHideSeek/";
    static readonly Vector3 RohanSpot = ZooBuilder.StatueTop + new Vector3(-0.85f, -0.85f, 0f);       // crouching behind the statue
    static readonly Vector3 MeeraSpot = ZooBuilder.PhotoBoardSpot + new Vector3(0.32f, 0f, 0f);        // behind the tiger board
    static readonly Vector3 DadSpot = ZooBuilder.MapBoardSpot + new Vector3(0.4f, 0f, 0f);             // behind the zoo map

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Leo can't find Rohan, Meera and Dad! Help him look.\n\nLook for things that give them away, like feet " +
        "sticking out. Click their hiding place when you spot them.";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the lion statue, Meera was the tiger, and Dad was behind the zoo map!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Leo, InTheMiddle),
        new CastSpot(ZooPeople.Rohan, RohanSpot),
        new CastSpot(ZooPeople.Meera, MeeraSpot),
        new CastSpot(ZooPeople.Dad, DadSpot),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Leo), "leo", "I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me look?");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "Aww, you found me! The lion statue is great for hiding. Roar!");
        Say(Person(scene, ZooPeople.Meera), "meera", "Hee hee! I'm a tiger! Did my face give me away?");
        Say(Person(scene, ZooPeople.Dad), "dad", "Found me! I suppose my feet were sticking out under the map.");

        FindGames.Hide(scene.game, Person(scene, ZooPeople.Rohan), RohanSpot, 90f,
            FindSpot.Create("Rohan behind the statue", ZooBuilder.StatueTop + new Vector3(-0.3f, 0.1f, 0f), new Vector3(1.8f, 1.8f, 1.8f), "", "Found Rohan behind Roary the lion statue!",
                FindGames.Step(scene.game, "Rohan", "Look behind the lion statue. Is someone's head poking up?")));

        FindGames.Hide(scene.game, Person(scene, ZooPeople.Meera), MeeraSpot, -90f,
            FindSpot.Create("Meera in the photo board", ZooBuilder.PhotoBoardSpot + new Vector3(0.1f, 1.2f, 0f), new Vector3(0.7f, 2.0f, 2.1f), "", "Found Meera! She's the tiger in the photo board!",
                FindGames.Step(scene.game, "Meera", "Look at the tiger photo board. Does the tiger have a real face?")));

        FindGames.Hide(scene.game, Person(scene, ZooPeople.Dad), DadSpot, -90f,
            FindSpot.Create("Dad behind the map", ZooBuilder.MapBoardSpot + new Vector3(0.15f, 1.0f, 0f), new Vector3(0.9f, 2.0f, 2.0f), "", "Found Dad behind the zoo map!",
                FindGames.Step(scene.game, "Dad", "Look under the zoo map board. Can you see any feet?")));
    }
}

// ================= What Changed? =================

// Zoo puzzle 9: "What Changed?" - look round the zoo entrance for 30 seconds, then close your eyes: 4 things change -
// a colour (the kiosk balloon), a time (the gift shop clock), something moved (the big toy giraffe) and something
// new (a crown on Roary the lion statue).
public class ZooWhatChangedPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 GiraffeNewSpot = new Vector3(3.0f, 0f, -8.7f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game! Look around the zoo entrance for 30 seconds and remember what you see.\n\nThen 4 things will " +
        "change. Find each one and click it.\n\nPress Start when you're ready!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The balloon turned blue, the clock jumped to 10:30, the big giraffe moved, and Roary the " +
        "lion got a crown!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Leo, AtGate),
        GuptaInShop,
        new CastSpot(ZooPeople.Meera, AtMapBoard),
        new CastSpot(ZooPeople.Dad, AtStatue),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Leo), "leo", "A good zoo guide notices everything. Let's see if you can too!");
        Say(Person(scene, ZooPeople.Gupta), "gupta", "Look at my shop, my clock and my big giraffe. Remember everything!");
        Say(Person(scene, ZooPeople.Meera), "meera", "I'm going to remember EVERYTHING. Well... most things.");
        Say(Person(scene, ZooPeople.Dad), "dad", "Look carefully before you close your eyes. Even the balloons!");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The red balloon on the snack kiosk turns blue
        Transform balloon = ZooBuilder.KioskBalloon;
        game.AddChange(Spot(scene.game, "the balloon", balloon.position, new Vector3(0.8f, 1.2f, 0.8f),
            "Yes! The balloon on the snack kiosk was RED - now it's BLUE!", "Look at the balloon on the snack kiosk. Did it change colour?"),
            () =>
            {
                foreach (Renderer part in balloon.GetComponentsInChildren<Renderer>())
                    if (!part.name.Contains("String")) part.material.color = new Color(0.2f, 0.45f, 0.95f);
            });

        // 2. The gift shop clock jumps from 10:00 to 10:30
        Vector3 clock = new Vector3(-4.5f, 2.15f, -9.65f);
        game.AddChange(Spot(scene.game, "the clock", clock, new Vector3(0.6f, 0.6f, 0.6f),
            "Yes! The clock said 10:00 - now it says 10:30!", "Look at the clock on the gift shop. What time did it show?"),
            () => ZooBuilder.ShopClock.Set(10, 30));

        // 3. The big toy giraffe moves from the gift shop to the other side of the path
        game.AddChange(Spot(scene.game, "the big giraffe", GiraffeNewSpot + new Vector3(0f, 0.7f, 0f), new Vector3(1.0f, 1.4f, 1.0f),
            "Yes! The big toy giraffe was by the gift shop - now it's next to the zoo map!", "The big toy giraffe stood by the gift shop. Is it still there?"),
            () =>
            {
                ZooBuilder.BigToyGiraffe.position = GiraffeNewSpot;
                ZooBuilder.BigToyGiraffe.rotation = Quaternion.Euler(0f, -90f, 0f);
            });

        // 4. Roary the lion statue gets a gold crown
        Transform crown = new GameObject("Statue Crown").transform;
        crown.position = ZooBuilder.StatueHead + new Vector3(-0.05f, 0.2f, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Crown Band", Vector3.zero, new Vector3(0.3f, 0.05f, 0.3f), new Color(1f, 0.8f, 0.2f), crown, false, 0.8f);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            Shapes.Part(PrimitiveType.Cube, "Crown Point", new Vector3(Mathf.Cos(a) * 0.14f, 0.09f, Mathf.Sin(a) * 0.14f), new Vector3(0.06f, 0.08f, 0.01f), new Color(1f, 0.8f, 0.2f), new Vector3(0f, -a * Mathf.Rad2Deg + 90f, 45f), crown, false, 0.8f);
        }
        crown.gameObject.SetActive(false);
        game.AddChange(Spot(scene.game, "the lion statue", ZooBuilder.StatueTop + new Vector3(0.2f, 0.5f, 0f), new Vector3(1.2f, 1.0f, 1.6f),
            "Yes! Roary the lion statue is wearing a gold crown now!", "Look at Roary the lion statue. Is he wearing something new?"),
            () => crown.gameObject.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }
}

// ================= Sound Detective =================

// Zoo puzzle 11: "Sound Detective" - four sounds, one at a time: a phone ringing on the fountain bench, an alarm clock
// ticking on the keeper's feeding table, a squeaky toy duck by the duck pond, and the juice tap dripping at the
// snack kiosk.
public class ZooSoundsPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooSounds/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Strange sounds are coming from around the zoo!\n\nThe sound gets louder as you get closer. The words at the " +
        "top help too: Cold, Warm, Hot! Click the thing making the sound.\n\nTurn your sound on!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found the phone, the alarm clock, the squeaky duck and the dripping juice tap.";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Mom, AtGiftShop),
        new CastSpot(ZooPeople.Rohan, AtMonkeys),
        new CastSpot(ZooPeople.Tara, AtPenguins),
        new CastSpot(ZooPeople.Leo, AtGiraffes),
    };

    public override void Build(PuzzleScene scene)
    {
        Say(Person(scene, ZooPeople.Mom), "mom", "Have you seen my phone? I can hear it ringing somewhere!");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "Do you hear that? Something keeps making noises!");
        Say(Person(scene, ZooPeople.Tara), "tara", "Animals have super ears. Use yours too! Sounds get louder when you get closer.");
        Say(Person(scene, ZooPeople.Leo), "leo", "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Mom's phone, ringing on the bench by the fountain
        Vector3 phone = ZooBuilder.FountainBench + new Vector3(0f, ZooBuilder.BenchSeatY, 0.3f);
        FindGameProps.Phone(phone, 20f);
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.5f, 0.35f, 0.5f), "Found it: Mom's phone, ringing on the bench by the fountain!",
            "The ringing comes from the bench by the fountain."), Load("ring"), "a phone ringing");

        // 2. An alarm clock ticking on the keeper's feeding table
        Vector3 clock = ZooBuilder.KeeperTableTop + new Vector3(0.4f, 0f, 0f);
        FindGameProps.AlarmClock(clock, 180f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: an alarm clock, ticking on the keeper's feeding table!",
            "The ticking comes from the feeding table by the keeper's hut."), Load("tick"), "something ticking");

        // 3. A squeaky toy duck on the grass by the duck pond (it wants to join the real ducks!)
        Vector3 duck = new Vector3(10.3f, 0f, 2.95f);
        FindGameProps.RubberDuck(duck, 180f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.08f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: a squeaky toy duck, by the duck pond. It wants to swim with the real ducks!",
            "The squeaking comes from the grass by the duck pond."), Load("squeak"), "something squeaking");

        // 4. The juice tap at the snack kiosk, dripping into a little puddle on the counter
        Vector3 tap = ZooBuilder.KioskCounterTop + new Vector3(-0.15f, 0f, 1.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Juice Puddle", tap + new Vector3(0f, 0.004f, 0f), new Vector3(0.16f, 0.002f, 0.14f), new Color(1f, 0.65f, 0.2f), null, false, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Juice Drip", tap + new Vector3(0f, 0.05f, 0f), new Vector3(0.015f, 0.022f, 0.015f), new Color(1f, 0.65f, 0.2f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping tap", tap + new Vector3(0f, 0.15f, 0f), new Vector3(0.45f, 0.45f, 0.5f), "Found it: the juice tap at the snack kiosk, going drip... drip... drip!",
            "The dripping comes from the snack kiosk counter."), Load("drip"), "something dripping");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }
}

// ================= Crack the Code =================

// Zoo puzzle 13: "Keeper Tara's Food Box" - the keeper's food box has a lock with 3 number wheels.
//   1. Read her note (on the feeding table, next to the box).
//   2. Count the animals to find each number:
//        1st = how many PENGUINS (4), 2nd = how many MONKEYS on Monkey Island (3), 3rd = how many GIRAFFES (2)
//   3. Turn the wheels to 4-3-2 and press OPEN (a wrong try costs a star).
public class FoodBoxPuzzle : ZooPuzzle
{
    protected override string VoiceFolder => "ZooCode/";
    static readonly Color BoxGreen = new Color(0.3f, 0.6f, 0.35f);
    static readonly int[] Code = { 4, 3, 2 };
    const string NoteText =
        "FOOD BOX CODE\n1st: how many\nPENGUINS?\n2nd: how many\nMONKEYS?\n3rd: how many\nGIRAFFES?";
    static readonly Vector3 BoxSpot = ZooBuilder.KeeperTableTop + new Vector3(0.3f, 0f, 0.05f);
    static readonly Vector3 NoteSpot = ZooBuilder.KeeperTableTop + new Vector3(-0.2f, 0.002f, -0.05f);

    public override string Title => "Keeper Tara's Food Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Keeper Tara's food box has a lock with 3 number wheels. Can you open it?\n\nRead her note on the feeding " +
        "table, by her hut. It tells you which animals to count.\n\nSet the wheels, then press the red OPEN button. " +
        "Each wrong try loses a star!";
    public override string Question => "Can you crack the keeper's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! It's open! The code was 4 - 3 - 2: four penguins, three monkeys and two giraffes. Inside are animal " +
        "treats and a JUNIOR KEEPER badge!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(ZooPeople.Tara, new Vector3(-4.6f, 0f, 3.4f)),
        new CastSpot(ZooPeople.Rohan, new Vector3(5.9f, 0f, -1.8f)),   // outside the counting areas, so they can be talked to
        new CastSpot(ZooPeople.Meera, new Vector3(-5.9f, 0f, -1.8f)),
        new CastSpot(ZooPeople.Dad, new Vector3(-1.0f, 0f, 10.4f)),
    };

    public override void Build(PuzzleScene scene)
    {
        ZooBuilder.CarrotCrate.SetActive(false); // room on the table for the box and the note
        Say(Person(scene, ZooPeople.Tara), "tara", "My food box has a number lock! The clues are on my note, on the feeding table.");
        Say(Person(scene, ZooPeople.Rohan), "rohan", "I tried 1-2-3... it's still locked!");
        Say(Person(scene, ZooPeople.Meera), "meera", "Count really carefully. Every animal counts!");
        Say(Person(scene, ZooPeople.Dad), "dad", "Read Keeper Tara's note first. It tells you where to look.");

        // The green food box (animal treats and a badge inside), its lock facing the path
        CodeLock codeLock = FindGames.BuildCodeBox("Food Box", BoxSpot, 0f, new Vector3(0.4f, 0.22f, 0.3f), BoxGreen, Code, box =>
        {
            for (int i = 0; i < 3; i++)
                Shapes.Part(PrimitiveType.Sphere, "Animal Treat", new Vector3(-0.1f + i * 0.08f, 0.17f, 0.03f), new Vector3(0.06f, 0.04f, 0.06f), new Color(0.8f, 0.55f, 0.3f), box, false, 0.2f);
            GameObject badge = Shapes.Part(PrimitiveType.Cylinder, "Keeper Badge", new Vector3(0.11f, 0.18f, -0.04f), new Vector3(0.07f, 0.005f, 0.07f), ZooBuilder.SunYellow, box, false, 0.9f);
            Shapes.Glow(badge, new Color(0.3f, 0.24f, 0.05f));
        });

        FindGameProps.CodeHunt(scene.game, codeLock, "Keeper Tara's note", NoteSpot, 0f, NoteText,
            "The note is on the feeding table by the keeper's hut, next to the green box.",
            "Set the wheels to your 3 numbers, then press OPEN.",
            new[]
            {
                new CodeClue { name = "the penguins", position = ZooBuilder.PenguinCentre + new Vector3(0f, 0.7f, 0f), size = new Vector3(7.8f, 1.8f, 7.8f), prompt = "Count the penguins",
                    foundText = "The penguin pool! How many penguins can you see? That's the 1st number.",
                    stepName = "1st number: the penguins", hint = "1st number: count the penguins in the penguin pool." },
                new CodeClue { name = "the monkeys", position = ZooBuilder.MonkeyCentre + new Vector3(0f, 1.2f, 0f), size = new Vector3(7.9f, 2.6f, 7.9f), prompt = "Count the monkeys",
                    foundText = "Monkey Island! How many monkeys can you see? That's the 2nd number.",
                    stepName = "2nd number: the monkeys", hint = "2nd number: count the monkeys on Monkey Island (look up at the platform too!)." },
                new CodeClue { name = "the giraffes", position = new Vector3(0.5f, 1.5f, ZooBuilder.NorthFenceZ + 0.3f), size = new Vector3(9.4f, 3.0f, 1.4f), prompt = "Count the giraffes",
                    foundText = "The giraffe yard! How many giraffes can you see? That's the 3rd number.",
                    stepName = "3rd number: the giraffes", hint = "3rd number: count the real giraffes in the giraffe yard." },
            });
    }
}

using UnityEngine;

// Five new kinds of game in the garden (all easy, all task puzzles - not mysteries), the same kinds as in the kitchen:
//   GardenHelperPuzzle     - Delivery Helper: bring Raju, Dad, Meera and Rohan the things they ask for
//   GardenHideSeekPuzzle   - Hide and Seek: help Raju find Rohan, Meera and Dad
//   GardenWhatChangedPuzzle - What Changed?: remember the garden, close your eyes, find the 4 changes
//   GardenSoundsPuzzle     - Sound Detective: follow each sound to the thing making it
//   RajusSeedBoxPuzzle     - Crack the Code: work out the 3 numbers of Raju's seed box
// The shared building blocks are in Common/Scripts/Gameplay/FindGames.cs.
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Delivery Helper =================

// Garden puzzle 5: "Garden Helper" - everyone has lost something in the garden. Talk to them to hear what they need,
// find it, and bring it to them.
public class GardenHelperPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "GardenHelper/";
    static readonly Color CanGreen = new Color(0.2f, 0.6f, 0.3f);
    static readonly Color Straw = new Color(0.92f, 0.8f, 0.5f);
    static readonly Color RopePink = new Color(0.95f, 0.45f, 0.65f);

    public override string Title => "Garden Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "Everyone in the garden has lost something - and you're the helper!\n\n" +
        "Click on Raju, Dad, Meera and Rohan to hear what each of them needs. Then find it, pick it up, and click on the " +
        "person to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Raju has his watering can, Dad has his sun hat, Meera has her skipping rope and Rohan " +
        "has his football. Everyone is smiling - thanks to you!";

    public override void Build(PuzzleScene scene)
    {
        Say(scene.raju, "raju", "Could you bring me my watering can, please? I left it next to the bird bath.");
        Say(scene.dad, "dad", "It's so sunny! Could you find my sun hat? I think I left it on the swing.");
        Say(scene.meera, "meera", "Have you seen my skipping rope? I left it on the bench by the pond.");
        Say(scene.rohan, "rohan", "My football rolled away! I think it's under the patio table.");

        PutBackTask task = FindGames.NewDeliveryTask(scene.game);
        PutBackOutline raju = FindGames.DeliveryReceiver(task, scene.raju, scene.rajuRightPalm, "Raju");
        PutBackOutline dad = FindGames.DeliveryReceiver(task, scene.dad, scene.dadMug, "Dad");
        PutBackOutline meera = FindGames.DeliveryReceiver(task, scene.meera, scene.meeraRightPalm, "Meera");
        PutBackOutline rohan = FindGames.DeliveryReceiver(task, scene.rohan, scene.rohanRightPalm, "Rohan");

        FindGames.AddDelivery(scene.game, task, BuildWateringCan(new Vector3(2.2f, 0.12f, 4.05f)), "the watering can", new Vector3(0.45f, 0.35f, 0.3f),
            raju, scene.raju, "My watering can! Now the flowers can have a drink. Thank you!", "Raju's watering can is on the grass next to the bird bath.");
        FindGames.AddDelivery(scene.game, task, BuildSunHat(GardenBuilder.SwingCentre + new Vector3(0f, 0.47f, 0f)), "the sun hat", new Vector3(0.4f, 0.15f, 0.4f),
            dad, scene.dad, "Ahh, much better! Thank you, helper!", "Dad's sun hat is on the seat of the swing.");
        FindGames.AddDelivery(scene.game, task, BuildSkippingRope(new Vector3(GardenBuilder.BenchSeat.x, 0.475f, GardenBuilder.BenchSeat.z)), "the skipping rope", new Vector3(0.65f, 0.1f, 0.3f),
            meera, scene.meera, "Yay, my skipping rope! Now I can skip a hundred times!", "Meera's skipping rope is on the bench beside the pond.");
        FindGames.AddDelivery(scene.game, task, BuildFootball(new Vector3(2.6f, 0.11f, -4.7f)), "the football", new Vector3(0.26f, 0.26f, 0.26f),
            rohan, scene.rohan, "My football! You're the best!", "Rohan's football is on the patio, under the round table.");
    }

    // A green watering can with a long spout and a handle on top
    static GameObject BuildWateringCan(Vector3 position)
    {
        GameObject can = new GameObject("Delivery - watering can");
        can.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, -30f, 0f));
        Transform t = can.transform;
        Shapes.Part(PrimitiveType.Cylinder, "Watering Can", Vector3.zero, new Vector3(0.2f, 0.12f, 0.2f), CanGreen, t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Watering Can Spout", new Vector3(0.17f, 0.05f, 0f), new Vector3(0.03f, 0.12f, 0.03f), CanGreen, new Vector3(0f, 0f, -55f), t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Watering Can Rose", new Vector3(0.27f, 0.12f, 0f), new Vector3(0.06f, 0.015f, 0.06f), CanGreen * 0.8f, new Vector3(0f, 0f, -55f), t, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Watering Can Handle", new Vector3(-0.02f, 0.16f, 0f), new Vector3(0.16f, 0.025f, 0.03f), CanGreen * 0.8f, t, false, 0.6f);
        return can;
    }

    // A straw sun hat with a wide brim and a red band
    static GameObject BuildSunHat(Vector3 position)
    {
        GameObject hat = new GameObject("Delivery - sun hat");
        hat.transform.position = position;
        Transform t = hat.transform;
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", new Vector3(0f, 0.006f, 0f), new Vector3(0.36f, 0.006f, 0.36f), Straw, t, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Top", new Vector3(0f, 0.05f, 0f), new Vector3(0.19f, 0.045f, 0.19f), Straw, t, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.025f, 0f), new Vector3(0.195f, 0.015f, 0.195f), new Color(0.8f, 0.15f, 0.15f), t, false, 0.3f);
        return hat;
    }

    // A pink skipping rope: two wooden handles and the rope lying in a loop between them (along the bench)
    static GameObject BuildSkippingRope(Vector3 position)
    {
        GameObject rope = new GameObject("Delivery - skipping rope");
        rope.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 90f, 0f)); // lying along the bench
        Transform t = rope.transform;
        const int Pieces = 8;
        Vector3 previous = new Vector3(-0.24f, 0f, 0f);
        for (int i = 1; i <= Pieces; i++)
        {
            float angle = Mathf.PI * i / Pieces;
            Vector3 next = new Vector3(-0.24f * Mathf.Cos(angle), 0f, -0.1f * Mathf.Sin(angle));
            Tube(t, previous, next, 0.008f, RopePink);
            previous = next;
        }
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Rope Handle", new Vector3(side * 0.3f, 0f, 0f), new Vector3(0.025f, 0.055f, 0.025f), new Color(0.75f, 0.55f, 0.3f), new Vector3(0f, 0f, 90f), t, false, 0.3f);
        return rope;
    }

    // A white football with black patches
    static GameObject BuildFootball(Vector3 position)
    {
        GameObject ball = new GameObject("Delivery - football");
        ball.transform.position = position;
        Transform t = ball.transform;
        Shapes.Part(PrimitiveType.Sphere, "Football", Vector3.zero, Vector3.one * 0.22f, Color.white, t, false, 0.4f);
        Vector3[] patches = { Vector3.up, Vector3.forward, Vector3.back, Vector3.left, Vector3.right, new Vector3(0.6f, -0.6f, 0.5f) };
        foreach (Vector3 dir in patches)
            Shapes.Part(PrimitiveType.Sphere, "Football Patch", dir.normalized * 0.095f, Vector3.one * 0.06f, new Color(0.1f, 0.1f, 0.1f), t, false, 0.4f);
        return ball;
    }
}

// ================= Hide and Seek =================

// Garden puzzle 7: "Hide and Seek" - Raju counted to 20 but can't find anyone, so you help him. Something gives each
// hider away: Rohan's head and bat poke up behind the compost bin, Meera's hair bow shows above a bush, and Dad is
// much wider than the tree trunk he's hiding behind! Their names are hidden until they are found.
public class GardenHideSeekPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "GardenHideSeek/";

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Raju counted to 20 - but he can't find anyone! Rohan, Meera and Dad are hiding somewhere in the garden.\n\n" +
        "Help Raju find them. Look carefully for anything that gives them away: something poking up, a hair bow, " +
        "a tummy that's too big to hide! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was behind the compost bin, Meera was behind a bush, and Dad was (nearly) behind the big tree. " +
        "Raju says you're the best seeker in the garden!";

    public override void Build(PuzzleScene scene)
    {
        Say(scene.raju, "raju", "I counted to 20, but I can't find anyone! Can you help me find Rohan, Meera and Dad?");
        Say(scene.rohan, "rohan", "Phew, you found me! That compost bin is a bit smelly!");
        Say(scene.meera, "meera", "Oh no, my hair bow gave me away! Good spotting!");
        Say(scene.dad, "dad", "You found me! I suppose I'm a bit wider than this tree trunk!");

        // Rohan: crouching behind the compost bin by the west fence, his head and bat poking up
        FindGames.Hide(scene.game, scene.rohan, new Vector3(-7.25f, -0.42f, 6.15f), 180f,
            FindSpot.Create("Rohan behind the compost bin", new Vector3(-7.25f, 0.6f, 5.75f), new Vector3(1.1f, 1.3f, 1.5f), "", "Found Rohan behind the compost bin!",
                FindGames.Step(scene.game, "Rohan", "Look at the compost bin near the shed. Is that a cricket bat poking up behind it?")));

        // Meera: crouching behind a bush by the back fence, her hair bow showing over the top
        FindGames.Hide(scene.game, scene.meera, new Vector3(0.1f, -0.2f, 9.78f), 180f,
            FindSpot.Create("Meera behind the bush", new Vector3(0.1f, 0.65f, 9.55f), new Vector3(1.3f, 1.3f, 0.9f), "", "Found Meera behind the bush!",
                FindGames.Step(scene.game, "Meera", "Look at the bushes along the back fence. Can you see a hair bow sticking up?")));

        // Dad: "hiding" behind the big tree near the house - but he's much wider than its trunk!
        FindGames.Hide(scene.game, scene.dad, new Vector3(-7.15f, 0f, -3.8f), 90f,
            FindSpot.Create("Dad behind the tree", new Vector3(-6.95f, 0.95f, -3.8f), new Vector3(1.0f, 1.9f, 1.1f), "", "Found Dad behind the big tree!",
                FindGames.Step(scene.game, "Dad", "Look at the big tree near the house. Is someone much wider than the tree trunk?")));
    }
}

// ================= What Changed? =================

// Garden puzzle 9: "What Changed?" - look round the garden for 30 seconds (it's bigger than the kitchen), then close
// your eyes: 4 things change - a colour, something gone, something moved, something new.
public class GardenWhatChangedPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "GardenWhatChanged/";
    const float LookSeconds = 30f;
    static readonly Vector3 GnomeNewSpot = new Vector3(1.15f, 0f, 3.95f);
    static readonly Vector3 BallSpot = new Vector3(-1.1f, 0.15f, -1.9f);

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game in the garden! You have 30 seconds to look all round the garden and remember everything you see.\n\n" +
        "Then close your eyes... and 4 things will change! When you open them, find each thing that changed and click it.\n\n" +
        "Look at colours, at where things are, and at things that are new or gone. Ready? Press Start!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The swing seat turned blue, the hose vanished, Mr. Whiskers the gnome went to visit the bird bath, " +
        "and a big beach ball appeared on the lawn. You spotted them all!";

    public override void Build(PuzzleScene scene)
    {
        Say(scene.raju, "raju", "I know every corner of this garden. Let's see if you can remember it too!");
        Say(scene.meera, "meera", "Look at everything really carefully before you close your eyes!");
        Say(scene.rohan, "rohan", "Don't forget to look behind you too!");
        Say(scene.dad, "dad", "Some changes are big and some are small. Take your time!");

        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();
        game.lookSeconds = LookSeconds;

        // 1. The swing seat changes from red to blue
        Transform seat = FindGames.FindPart("Swing", "Swing Seat", GardenBuilder.SwingCentre + new Vector3(0f, 0.45f, 0f));
        game.AddChange(Spot(scene.game, "the swing", GardenBuilder.SwingCentre + new Vector3(0f, 0.7f, 0f), new Vector3(1.0f, 1.0f, 0.8f),
            "Yes! The swing seat was RED - now it's BLUE!", "Look at the swing. Did something change colour?"),
            () => { if (seat != null) seat.GetComponent<Renderer>().material.color = new Color(0.2f, 0.4f, 0.9f); });

        // 2. The hose vanishes from its reel by the tap
        game.AddChange(Spot(scene.game, "the hose", new Vector3(GardenBuilder.TapPosition.x, 0.45f, -5.95f), new Vector3(0.8f, 0.8f, 0.6f),
            "Yes! The green hose has VANISHED from its reel!", "Look at the house wall, by the garden tap. Is something missing?"),
            () => { if (GardenBuilder.HoseCoil != null) GardenBuilder.HoseCoil.gameObject.SetActive(false); });

        // 3. Mr. Whiskers the gnome walks from the tulip bed to the bird bath
        game.AddChange(Spot(scene.game, "the gnome", GnomeNewSpot + new Vector3(0f, 0.35f, 0f), new Vector3(0.6f, 0.8f, 0.6f),
            "Yes! Mr. Whiskers the gnome lives in the tulip bed - now he's by the bird bath!", "Mr. Whiskers the gnome lives in the tulip bed. Is he still there?"),
            () => { if (GardenBuilder.Gnome != null) GardenBuilder.Gnome.SetPositionAndRotation(GnomeNewSpot, Quaternion.Euler(0f, 200f, 0f)); });

        // 4. A big beach ball appears on the lawn
        GameObject ball = BuildBeachBall(BallSpot);
        ball.SetActive(false);
        game.AddChange(Spot(scene.game, "the beach ball", BallSpot, new Vector3(0.5f, 0.5f, 0.5f),
            "Yes! That beach ball wasn't there before - it's NEW!", "Look at the lawn near the house. Is there something that wasn't there before?"),
            () => ball.SetActive(true));
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "", text, FindGames.Step(game, name, hint));
    }

    // A beach ball with coloured stripes (red, yellow, blue, white)
    static GameObject BuildBeachBall(Vector3 position)
    {
        GameObject ball = new GameObject("Beach Ball");
        ball.transform.position = position;
        Color[] stripes = { new Color(0.9f, 0.15f, 0.15f), new Color(1f, 0.85f, 0.15f), new Color(0.2f, 0.45f, 0.9f), Color.white };
        Shapes.Part(PrimitiveType.Sphere, "Beach Ball", Vector3.zero, Vector3.one * 0.3f, Color.white, ball.transform, false, 0.6f);
        for (int i = 0; i < stripes.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Beach Ball Stripe", Vector3.zero, new Vector3(0.302f, 0.302f, 0.1f), stripes[i], new Vector3(0f, i * 45f, 0f), ball.transform, false, 0.6f);
        return ball;
    }
}

// ================= Sound Detective =================

// Garden puzzle 11: "Sound Detective" - four sounds, one at a time: Dad's phone ringing on the bench, the garden tap
// dripping, Rohan's squeaky duck in the bird bath, and a frog croaking by the pond.
public class GardenSoundsPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "GardenSounds/";
    static readonly Color DuckYellow = new Color(1f, 0.85f, 0.15f);
    static readonly Color FrogGreen = new Color(0.3f, 0.65f, 0.2f);

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, drip, squeak, croak! Strange sounds keep coming from different places in the garden.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Dad's ringing phone on the bench, the dripping garden tap, Rohan's squeaky duck in the bird " +
        "bath and a little frog by the pond. You're a real sound detective!";

    public override void Build(PuzzleScene scene)
    {
        Say(scene.rohan, "rohan", "Do you hear that? Something keeps making noises!");
        Say(scene.meera, "meera", "Follow your ears! The sound gets louder when you get closer.");
        Say(scene.dad, "dad", "If you can't hear it, watch the hot and cold words at the top!");
        Say(scene.raju, "raju", "A garden is full of sounds, if you listen carefully.");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Dad's phone ringing on the bench by the pond
        Vector3 phone = new Vector3(GardenBuilder.BenchSeat.x, 0.465f, GardenBuilder.BenchSeat.z - 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Phone", phone + new Vector3(0f, 0.008f, 0f), new Vector3(0.075f, 0.012f, 0.15f), new Color(0.1f, 0.1f, 0.12f), null, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Phone Screen", phone + new Vector3(0f, 0.0145f, 0f), new Vector3(0.065f, 0.002f, 0.13f), new Color(0.3f, 0.8f, 0.4f), null, false, 0.9f);
        Shapes.Glow(screen, new Color(0.15f, 0.45f, 0.2f));
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Dad's phone, ringing on the bench!",
            "The ringing comes from the bench beside the pond."), Load("ring"), "a phone ringing");

        // 2. The garden tap on the house wall, dripping
        Vector3 tap = GardenBuilder.TapPosition;
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", tap + new Vector3(0f, -0.13f, 0.02f), new Vector3(0.015f, 0.025f, 0.015f), new Color(0.6f, 0.8f, 0.95f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping tap", tap + new Vector3(0f, -0.05f, 0.1f), new Vector3(0.5f, 0.5f, 0.4f), "Found it: the garden tap, going drip... drip... drip!",
            "The dripping comes from the garden tap on the wall of the house."), Load("drip"), "something dripping");

        // 3. Rohan's squeaky toy duck, floating in the bird bath
        Vector3 duck = new Vector3(1.7f, 0.86f, 4.4f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Paint", duck + new Vector3(0f, 0.03f, 0f), new Vector3(0.1f, 0.07f, 0.12f), DuckYellow, null, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Paint", duck + new Vector3(0f, 0.09f, -0.035f), Vector3.one * 0.06f, DuckYellow, null, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Duck Beak Paint", duck + new Vector3(0f, 0.085f, -0.07f), new Vector3(0.03f, 0.012f, 0.03f), new Color(1f, 0.5f, 0.1f), null, false, 0.5f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.05f, 0f), new Vector3(0.65f, 0.4f, 0.65f), "Found it: Rohan's squeaky toy duck, having a bath in the bird bath!",
            "The squeaking comes from the middle of the lawn - look in the bird bath."), Load("squeak"), "something squeaking");

        // 4. A little frog sitting on the grass at the edge of the pond
        Vector3 frog = new Vector3(-4.0f, 0f, -0.05f);
        BuildFrog(frog);
        hunt.AddSound(Sound(scene.game, "the croaking frog", frog + new Vector3(0f, 0.12f, 0f), new Vector3(0.4f, 0.3f, 0.35f), "Found it: a little green frog, sitting by the pond!",
            "The croaking comes from the edge of the pond, on the side nearest the house."), Load("croak"), "something croaking");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        return FindSpot.Create(name, position, size, "What's making that sound?", text, FindGames.Step(game, name, hint));
    }

    // A small green frog facing the lawn (south): a round body, two bulging eyes and folded legs
    static void BuildFrog(Vector3 spot)
    {
        Transform frog = new GameObject("Frog").transform;
        frog.SetPositionAndRotation(spot, Quaternion.Euler(0f, 180f, 0f));
        Shapes.Part(PrimitiveType.Sphere, "Frog Body", new Vector3(0f, 0.05f, 0f), new Vector3(0.12f, 0.08f, 0.14f), FrogGreen, frog, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Frog Eye", new Vector3(side * 0.035f, 0.1f, 0.04f), Vector3.one * 0.035f, FrogGreen, frog, false, 0.6f);
            Shapes.Part(PrimitiveType.Sphere, "Frog Pupil", new Vector3(side * 0.035f, 0.108f, 0.054f), Vector3.one * 0.015f, Color.black, frog, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Frog Leg", new Vector3(side * 0.065f, 0.025f, -0.03f), new Vector3(0.05f, 0.035f, 0.09f), FrogGreen * 0.85f, frog, false, 0.5f);
            Shapes.Part(PrimitiveType.Sphere, "Frog Foot", new Vector3(side * 0.04f, 0.01f, 0.065f), new Vector3(0.03f, 0.015f, 0.035f), FrogGreen * 0.85f, frog, false, 0.5f);
        }
    }
}

// ================= Crack the Code =================

// Garden puzzle 13: "Raju's Seed Box" - Raju locked his special seed box with 3 number wheels.
//   1. Read Raju's note (on the bench, next to the box): it says where each number is hiding.
//   2. Find the 3 clues round the garden, and work out each number yourself:
//        1st = how many PUMPKINS in the pumpkin patch (3), 2nd = how many LEGS the swing has (4),
//        3rd = how many CHAIRS at the patio table (2)
//   3. Turn the wheels to 3-4-2 and press OPEN (a wrong try costs a star).
public class RajusSeedBoxPuzzle : GardenPuzzle
{
    protected override string VoiceFolder => "GardenCode/";
    static readonly Color BoxGreen = new Color(0.25f, 0.5f, 0.3f);
    static readonly int[] Code = { 3, 4, 2 };
    const string NoteText =
        "RAJU'S SECRET CODE\n1st: how many PUMPKINS\nin the pumpkin patch?\n2nd: how many LEGS\ndoes the swing have?\n3rd: how many CHAIRS\nat the patio table?";

    // The box and its note lie on the bench by the pond (the lock faces east, towards the lawn)
    static readonly Vector3 BoxSpot = new Vector3(GardenBuilder.BenchSeat.x, 0.465f, GardenBuilder.BenchSeat.z + 0.3f);
    static readonly Vector3 NoteSpot = new Vector3(GardenBuilder.BenchSeat.x, 0.467f, GardenBuilder.BenchSeat.z - 0.3f);

    public override string Title => "Raju's Seed Box";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Raju has locked his special seed box with a 3-number code - and he's challenged you to open it!\n\n" +
        "First read his note, on the bench by the pond. It tells you where each number is hiding in the garden. " +
        "Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack Raju's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The box is open! The code was 3 - 4 - 2: three pumpkins, four swing legs and two chairs. " +
        "Inside are Raju's special sunflower seeds - and he says you can plant them yourself!";

    public override void Build(PuzzleScene scene)
    {
        Say(scene.raju, "raju", "I locked my special seed box! The clues are on the note next to it, on the bench.");
        Say(scene.rohan, "rohan", "I tried 1-2-3... it's still locked!");
        Say(scene.meera, "meera", "Count really carefully - every number is somewhere in the garden!");
        Say(scene.dad, "dad", "Read Raju's note first. It tells you where to look.");

        // The green seed box (seed packets inside), its lock facing east towards the lawn
        CodeLock codeLock = FindGames.BuildCodeBox("Seed Box", BoxSpot, -90f, new Vector3(0.38f, 0.2f, 0.28f), BoxGreen, Code, box =>
        {
            Color[] packets = { new Color(1f, 0.8f, 0.2f), new Color(0.95f, 0.45f, 0.15f), new Color(0.9f, 0.3f, 0.4f) };
            for (int i = 0; i < packets.Length; i++)
                Shapes.Part(PrimitiveType.Cube, "Seed Packet Paper", new Vector3(-0.1f + i * 0.1f, 0.15f, 0f), new Vector3(0.08f, 0.1f, 0.015f), packets[i], new Vector3(-15f, 0f, 0f), box, false, 0.2f);
        });

        TaskStep noteStep = FindGames.Step(scene.game, "Raju's note", "Raju's note is on the bench beside the pond, next to the green seed box.");
        TaskStep[] clueSteps =
        {
            FindGames.Step(scene.game, "1st number: the pumpkins", "The 1st number: count ALL the pumpkins in the pumpkin patch - big ones AND small ones. Look under the leaves!"),
            FindGames.Step(scene.game, "2nd number: the swing", "The 2nd number: look at the swing. How many wooden legs hold it up?"),
            FindGames.Step(scene.game, "3rd number: the chairs", "The 3rd number: count the chairs at the round patio table, near the house."),
        };
        codeLock.openStep = FindGames.Step(scene.game, "open the box", "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.");

        FindSpot[] clues =
        {
            FindSpot.Create("the pumpkin patch", GardenBuilder.PumpkinPatchCentre + new Vector3(0f, 0.4f, 0f), new Vector3(2.6f, 0.8f, 3.3f), "Count the pumpkins",
                "The pumpkin patch! Count ALL the pumpkins, big and small - that's the 1st number of the code.", clueSteps[0]),
            FindSpot.Create("the swing", GardenBuilder.SwingCentre + new Vector3(0f, 1.05f, 0f), new Vector3(2.0f, 2.2f, 1.4f), "Count the swing's legs",
                "The swing! How many legs hold it up? That's the 2nd number of the code.", clueSteps[1]),
            FindSpot.Create("the patio chairs", GardenBuilder.PatioTableTop + new Vector3(0f, -0.3f, 0f), new Vector3(2.2f, 0.9f, 1.0f), "Count the chairs",
                "The patio table! How many chairs are round it? That's the 3rd number of the code.", clueSteps[2]),
        };
        foreach (FindSpot clue in clues) clue.Active = false;

        // Raju's note: reading it is the first step, and switches the clues on (its writing is read from the lawn side)
        FindGames.BuildCodeNote("Raju's Code Note", NoteSpot, -90f, NoteText, noteStep,
            () => { foreach (FindSpot clue in clues) clue.Active = true; });

        // If the player cracks the code without finding every clue, those steps count as done too
        codeLock.opened = () =>
        {
            foreach (FindSpot clue in clues) clue.Active = false;
            if (!noteStep.IsDone) scene.game.OnTaskStepDone(noteStep);
            foreach (TaskStep step in clueSteps)
                if (!step.IsDone) scene.game.OnTaskStepDone(step);
        };
    }
}

using System.Collections.Generic;
using UnityEngine;

// Five new kinds of game in the kitchen (all easy, all task puzzles - not mysteries):
//   DeliveryHelperPuzzle - Delivery Helper: bring each person the thing they ask for
//   KitchenHideSeekPuzzle - Hide and Seek: find Rohan, Meera and Dad from what gives them away
//   WhatChangedPuzzle     - What Changed?: remember the kitchen, close your eyes, find the 4 changes
//   SoundDetectivePuzzle  - Sound Detective: follow each sound to the thing making it
//   CrackTheCodePuzzle    - Crack the Code: work out the 3 numbers of Dad's biscuit tin lock
// Nobody did anything wrong in any of them, so nobody blushes at the end.

// ================= Helpers the kitchen games share =================
static class KitchenGameHelp
{
    // A part of the kitchen with this name, inside the object with this name, nearest to "near" (or null)
    public static Transform FindPart(string groupName, string partName, Vector3 near)
    {
        GameObject group = GameObject.Find(groupName);
        if (group == null) return null;
        Transform best = null;
        float bestDistance = 0.3f;
        foreach (Transform part in group.GetComponentsInChildren<Transform>())
        {
            if (part.name != partName) continue;
            float distance = Vector3.Distance(part.position, near);
            if (distance < bestDistance) { bestDistance = distance; best = part; }
        }
        return best;
    }

    // A person looks pleased for a moment
    public static void Smile(SuspectNPC person, float seconds = 3f)
    {
        FaceExpression face = person.GetComponent<FaceExpression>();
        if (face != null) face.Flash(Mood.Happy, seconds);
    }

    // Turn a person to face a spot
    public static void Face(SuspectNPC person, Vector3 spot)
    {
        Vector3 to = spot - person.transform.position;
        to.y = 0f;
        if (to.sqrMagnitude > 0.001f) person.transform.rotation = Quaternion.LookRotation(to);
    }
}

// ================= Delivery Helper =================

// Kitchen puzzle 5: "Kitchen Helper" - everyone needs something. Talk to them to hear what they need, find it, and
// bring it to them. Each person is a place that takes exactly their thing.
public class DeliveryHelperPuzzle : Puzzle
{
    const string VoiceFolder = "DeliveryHelper/";

    public override string Title => "Kitchen Helper";
    public override bool IsTask => true;
    public override string TaskCounterText => "Deliveries";
    public override string Story =>
        "Everyone in the kitchen needs a little help today - and you're the helper!\n\n" +
        "Click on Dad, Meera and Rohan to hear what each of them needs. Then find it, pick it up, and click on the person " +
        "to give it to them.\n\nCan you make everyone happy?";
    public override string Question => "Can you help everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Well done, super helper! Dad has his newspaper, Meera has her library book and Rohan has his cricket ball. " +
        "Everyone is smiling - thanks to you!";

    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Hello, helper! Could you bring me my newspaper? I left it on the sofa.");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "I need my library book! I think I left it on the kitchen counter.");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Have you seen my cricket ball? It rolled under the dining table!");

        PutBackTask task = new GameObject("Delivery Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Who asked for it? Click on that person to give it to them!";

        // The three people (each one takes their own thing), and the three things
        PutBackOutline dad = MakePerson(task, scene.dad, scene.dadMug, "Dad");
        PutBackOutline meera = MakePerson(task, scene.meera, scene.meeraRightPalm, "Meera");
        PutBackOutline rohan = MakePerson(task, scene.rohan, scene.rohanRightPalm, "Rohan");

        GameObject paper = new GameObject("Delivery - newspaper");
        paper.transform.SetPositionAndRotation(new Vector3(2.7f, 0.6f, 4.3f), Quaternion.Euler(0f, 20f, 0f));
        Recyclables.Build(Recyclable.Newspaper, paper.transform);
        AddThing(scene.game, task, paper, "the newspaper", new Vector3(0.34f, 0.08f, 0.26f), dad, scene.dad, "Thank you! Now I can read the cricket news.", "Dad's newspaper is on the sofa, in the living corner.");

        GameObject book = new GameObject("Delivery - library book");
        book.transform.SetPositionAndRotation(new Vector3(-4.45f, 0.93f, 0.2f), Quaternion.Euler(0f, 70f, 0f));
        Shapes.Part(PrimitiveType.Cube, "Library Book Cover", Vector3.zero, new Vector3(0.22f, 0.035f, 0.16f), new Color(0.2f, 0.45f, 0.8f), book.transform, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Library Book Pages", new Vector3(0.005f, 0f, 0f), new Vector3(0.21f, 0.028f, 0.152f), Color.white, book.transform, false, 0.1f);
        AddThing(scene.game, task, book, "the library book", new Vector3(0.28f, 0.1f, 0.22f), meera, scene.meera, "My book! Thank you so much!", "Meera's library book is on the kitchen counter, near the coffee machine.");

        GameObject ball = new GameObject("Delivery - cricket ball");
        ball.transform.position = new Vector3(0.25f, 0.036f, 0.35f);
        PeopleBuilder.BuildCricketBall(ball.transform, Vector3.zero);
        AddThing(scene.game, task, ball, "the cricket ball", new Vector3(0.18f, 0.18f, 0.18f), rohan, scene.rohan, "My ball! You're the best!", "Rohan's cricket ball is on the floor under the dining table.");

        // The tip for giving something to the wrong person
        task.wrongPlaceTip = (item, person) =>
            person.placeName + " didn't ask for " + item.itemName + ". Click on " + person.placeName + " with empty hands to hear what they need!";
    }

    // A person you can hand things to: a clickable box round them. With empty hands, clicking them lets them talk.
    static PutBackOutline MakePerson(PutBackTask task, SuspectNPC person, Vector3 handInBody, string name)
    {
        GameObject box = new GameObject("Place - " + name);
        box.transform.SetParent(person.transform, false);
        box.transform.localPosition = new Vector3(0f, 0.9f, 0f);
        PutBackOutline place = box.AddComponent<PutBackOutline>();
        place.task = task;
        place.placeName = name;
        place.holdingPrompt = "Give {0} to " + name;
        place.emptyHandsPrompt = "Talk to " + name;
        place.onEmptyHands = person.Interact; // they say what they need (with their voice)

        Transform hand = new GameObject("Hand").transform;
        hand.SetParent(person.transform, false);
        hand.localPosition = handInBody;
        place.hangPoint = null;
        place.Setup(new Vector3(0.8f, 1.9f, 0.8f), Vector3.zero);
        place.door = null;
        box.AddComponent<DeliveryHand>().hand = hand;
        return place;
    }

    // One thing someone needs: picked up, and given to them (it goes into their hand, and they say thank you)
    static void AddThing(GameManager game, PutBackTask task, GameObject thing, string name, Vector3 size, PutBackOutline person, SuspectNPC who, string thanks, string hint)
    {
        PutBackItem item = thing.AddComponent<PutBackItem>();
        item.itemName = name;
        item.home = person;
        item.target = person.GetComponent<DeliveryHand>().hand;
        item.hideOnArrival = true;
        item.task = task;
        item.landed = () =>
        {
            UIManager.Instance.ShowSpeech(who, thanks);
            KitchenGameHelp.Smile(who);
        };
        item.Setup(size);
        person.accepts.Add(item);
        item.step = new TaskStep(name + " for " + person.placeName, hint);
        game.RegisterTaskStep(item.step);
    }
}

// The spot in a person's hand where a delivered thing goes
public class DeliveryHand : MonoBehaviour
{
    public Transform hand;
}

// ================= Hide and Seek =================

// Kitchen puzzle 7: "Hide and Seek" - Rohan, Meera and Dad are hiding. Something gives each of them away:
// Rohan's head and cricket bat poke out of a big cardboard box, Meera's feet show under a curtain, and Dad is far
// too big to hide behind the bookshelf! Their names are hidden until they are found.
public class KitchenHideSeekPuzzle : Puzzle
{
    const string VoiceFolder = "HideSeek/";
    static readonly Color Cardboard = new Color(0.72f, 0.55f, 0.35f);
    static readonly Color CurtainYellow = new Color(0.98f, 0.85f, 0.4f);

    public override string Title => "Hide and Seek";
    public override bool IsTask => true;
    public override string TaskCounterText => "People found";
    public override string Story =>
        "Rohan, Meera and Dad are playing hide and seek in the kitchen - and it's YOUR turn to find them!\n\n" +
        "Look carefully for anything that gives them away: something sticking out, feet that show, a tummy that's too big " +
        "to hide! When you spot someone, click on their hiding place.\n\nReady or not, here you come!";
    public override string Question => "Can you find everyone?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Found you all! Rohan was in the cardboard box, Meera was behind the curtain, and Dad was (nearly) behind the bookshelf. " +
        "Now it's your turn to hide!";

    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Aww, you found me! I thought this box was the perfect hiding place!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Hee hee! My feet gave me away, didn't they?");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "Found me! I guess I'm a bit too big to hide behind a bookshelf!");

        // Rohan: in a big cardboard box by the fridge, his head and bat poking out
        Vector3 boxSpot = new Vector3(-3.6f, 0f, -3.35f);
        BuildCardboardBox(boxSpot);
        Hide(scene, scene.rohan, boxSpot + new Vector3(0f, -0.42f, 0f), 90f,
            FindSpot.Create("Rohan's box", boxSpot + new Vector3(0f, 0.6f, 0f), new Vector3(0.9f, 1.3f, 0.9f), "", "Found Rohan in the cardboard box!",
                Step(scene.game, "Rohan", "Look by the fridge. Is that a cricket bat sticking out of a big box?")));

        // Meera: behind a long curtain by the window, her feet showing underneath
        Vector3 curtainSpot = new Vector3(4.45f, 0f, -0.65f);
        BuildCurtain(curtainSpot);
        Hide(scene, scene.meera, curtainSpot + new Vector3(0.27f, 0f, 0f), -90f,
            FindSpot.Create("Meera's curtain", curtainSpot + new Vector3(0.15f, 1.0f, 0f), new Vector3(0.6f, 2.0f, 1.1f), "", "Found Meera behind the curtain!",
                Step(scene.game, "Meera", "Look at the curtains by the window. Can you see two little feet underneath one?")));

        // Dad: "hiding" behind the bookshelf - but he's much too big!
        Vector3 dadSpot = new Vector3(4.6f, 0f, 2.75f);
        Hide(scene, scene.dad, dadSpot, 180f,
            FindSpot.Create("Dad behind the bookshelf", dadSpot + new Vector3(0f, 0.95f, 0f), new Vector3(0.8f, 1.9f, 0.8f), "", "Found Dad behind the bookshelf!",
                Step(scene.game, "Dad", "Look next to the bookshelf by the window. Is that Dad's tummy sticking out?")));
    }

    static TaskStep Step(GameManager game, string who, string hint)
    {
        TaskStep step = new TaskStep(who, hint);
        game.RegisterTaskStep(step);
        return step;
    }

    // Put a person in their hiding place (with their name hidden); finding them makes them turn round and say something
    static void Hide(PuzzleScene scene, SuspectNPC person, Vector3 position, float yaw, FindSpot spot)
    {
        person.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        person.nameHidden = true;
        spot.found = () =>
        {
            person.nameHidden = false;
            KitchenGameHelp.Face(person, scene.game.Player.transform.position);
            person.Interact(); // "You found me!"
            KitchenGameHelp.Smile(person, 4f);
        };
    }

    // A big open cardboard box (four sides, no lid)
    static void BuildCardboardBox(Vector3 spot)
    {
        const float Size = 0.75f, Height = 0.85f;
        Transform box = new GameObject("Big Cardboard Box").transform;
        box.position = spot;
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Cardboard Box Paper", new Vector3(side * Size / 2f, Height / 2f, 0f), new Vector3(0.02f, Height, Size), Cardboard, box, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Cardboard Box Paper", new Vector3(0f, Height / 2f, side * Size / 2f), new Vector3(Size, Height, 0.02f), Cardboard, box, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Cardboard Flap Paper", new Vector3(side * (Size / 2f + 0.12f), Height - 0.02f, 0f), new Vector3(0.25f, 0.015f, Size), Cardboard * 0.95f, new Vector3(0f, 0f, side * -30f), box, false, 0.1f);
        }
    }

    // A long yellow curtain pulled across in front of the window, hanging a little above the floor
    static void BuildCurtain(Vector3 spot)
    {
        Shapes.Part(PrimitiveType.Cube, "Curtain", spot + new Vector3(0f, 1.3f, 0f), new Vector3(0.05f, 2.1f, 0.9f), CurtainYellow, null, false, 0.1f);
        Shapes.Part(PrimitiveType.Cylinder, "Curtain Rail", spot + new Vector3(0.2f, 2.38f, 0f), new Vector3(0.025f, 0.5f, 0.025f), Color.white, new Vector3(90f, 0f, 0f), null, false, 0.6f);
    }
}

// ================= What Changed? =================

// Kitchen puzzle 9: "What Changed?" - look round the kitchen for 20 seconds, then close your eyes: 4 things change.
// Click each one. The changes are big and clear (easy): a colour, a time, something gone, something moved.
public class WhatChangedPuzzle : Puzzle
{
    const string VoiceFolder = "WhatChanged/";

    public override string Title => "What Changed?";
    public override bool IsTask => true;
    public override string TaskCounterText => "Changes found";
    public override string Story =>
        "A memory game! You have 20 seconds to look all round the kitchen and remember everything you see.\n\n" +
        "Then close your eyes... and 4 things will change! When you open them, find each thing that changed and click it.\n\n" +
        "Look at colours, times, and where things are. Ready? Press Start, and the 20 seconds begin!";
    public override string Question => "Can you spot what changed?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Amazing memory! The vase turned red, the clock jumped from 2:00 to 6:30, the pot vanished from " +
        "the stove and a chair moved. You spotted them all - a true detective's eyes!";

    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "I know exactly where everything is in this kitchen... I think!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Look at everything really carefully before you close your eyes!");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I'm going to remember EVERYTHING. Well... most things.");

        KitchenBuilder.BuildFlowerVase();
        WhatChanged game = new GameObject("What Changed Game").AddComponent<WhatChanged>();

        // 1. The flower vase on the table changes from blue to red
        Transform vase = KitchenGameHelp.FindPart("Flower Vase", "Vase", new Vector3(-0.55f, KitchenBuilder.TableHeight + 0.1f, 0.25f));
        game.AddChange(Spot(scene.game, "the vase", new Vector3(-0.55f, KitchenBuilder.TableHeight + 0.2f, 0.25f), new Vector3(0.4f, 0.55f, 0.4f),
            "Yes! The flower vase was BLUE - now it's RED!", "Look at the dining table. Did something change colour?"),
            () => { if (vase != null) vase.GetComponent<Renderer>().material.color = new Color(0.9f, 0.15f, 0.15f); });

        // 2. The clock changes from 2:00 to 6:30
        game.AddChange(Spot(scene.game, "the clock", new Vector3(0f, 2.2f, 4.8f), new Vector3(0.6f, 0.6f, 0.3f),
            "Yes! The clock said 2:00 - now it says 6:30!", "Look up at the clock on the wall. What time did it show before?"),
            () => KitchenBuilder.SetClockTime(6, 30));

        // 3. The red pot disappears from the stove
        Transform pot = KitchenGameHelp.FindPart("Kitchen Counter", "Pot", new Vector3(-4.45f, 1.01f, 1.05f));
        Transform potLid = KitchenGameHelp.FindPart("Kitchen Counter", "Pot Lid", new Vector3(-4.45f, 1.095f, 1.05f));
        game.AddChange(Spot(scene.game, "the stove", new Vector3(-4.55f, 1.05f, 0.95f), new Vector3(0.6f, 0.4f, 0.7f),
            "Yes! The red cooking pot has VANISHED from the stove!", "Look at the stove on the kitchen counter. Is something missing?"),
            () => { if (pot != null) pot.gameObject.SetActive(false); if (potLid != null) potLid.gameObject.SetActive(false); });

        // 4. A chair moves away from the table
        Transform chair = KitchenGameHelp.FindPart("Dining Area", "Chair", new Vector3(1.15f, 0f, 0f));
        Vector3 newChairSpot = new Vector3(1.9f, 0f, -1.3f);
        game.AddChange(Spot(scene.game, "the chair", newChairSpot + new Vector3(0f, 0.5f, 0f), new Vector3(0.7f, 1.1f, 0.7f),
            "Yes! That chair was at the table - now it has moved away!", "Look at the chairs round the dining table. Is one in a strange place?"),
            () => { if (chair != null) chair.SetPositionAndRotation(newChairSpot, Quaternion.Euler(0f, 40f, 0f)); });
    }

    static FindSpot Spot(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        TaskStep step = new TaskStep(name, hint);
        game.RegisterTaskStep(step);
        return FindSpot.Create(name, position, size, "", text, step);
    }
}

// ================= Sound Detective =================

// Kitchen puzzle 11: "Sound Detective" - four sounds, one at a time: a ringing phone, a dripping tap, a ticking alarm
// clock and a squeaky toy duck. Follow each sound (it gets louder as you get closer, and the hot-and-cold line helps).
public class SoundDetectivePuzzle : Puzzle
{
    const string VoiceFolder = "SoundDetective/";

    public override string Title => "Sound Detective";
    public override bool IsTask => true;
    public override string TaskCounterText => "Sounds found";
    public override string Story =>
        "Ring, drip, tick, squeak! Strange sounds keep coming from different places in the kitchen.\n\n" +
        "Listen carefully: the sound gets LOUDER as you get closer. The words at the top of the screen help too - Cold, Warm, " +
        "Hot... VERY HOT! When you find what's making the sound, click it. Then listen for the next one!\n\n" +
        "Turn your sound on for this one!";
    public override string Question => "Can you find every sound?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "Super ears! You found Dad's ringing phone, the dripping tap, the ticking alarm clock under the sofa and Rohan's squeaky " +
        "duck in the plant pot. You're a real sound detective!";

    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "Do you hear that? Something keeps making noises!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Follow your ears! The sound gets louder when you get closer.");
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "If you can't hear it, watch the hot and cold words at the top!");

        SoundHunt hunt = new GameObject("Sound Hunt").AddComponent<SoundHunt>();

        // 1. Dad's phone ringing on a chair at the table
        Vector3 phone = new Vector3(-1.15f, 0.5f, 0f);
        Shapes.Part(PrimitiveType.Cube, "Phone", phone + new Vector3(0f, 0.008f, 0f), new Vector3(0.075f, 0.012f, 0.15f), new Color(0.1f, 0.1f, 0.12f), null, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Phone Screen", phone + new Vector3(0f, 0.0145f, 0f), new Vector3(0.065f, 0.002f, 0.13f), new Color(0.3f, 0.8f, 0.4f), null, false, 0.9f);
        Shapes.Glow(screen, new Color(0.15f, 0.45f, 0.2f));
        hunt.AddSound(Sound(scene.game, "the ringing phone", phone + new Vector3(0f, 0.1f, 0f), new Vector3(0.45f, 0.35f, 0.45f), "Found it: Dad's phone, ringing on a chair!",
            "The ringing comes from one of the chairs at the dining table."), Load("ring"), "a phone ringing");

        // 2. The kitchen tap, dripping into the sink
        Vector3 tap = new Vector3(-4.6f, 1.05f, 2.2f);
        Shapes.Part(PrimitiveType.Sphere, "Water Drip", new Vector3(-4.61f, 1.05f, 2.2f), new Vector3(0.015f, 0.025f, 0.015f), new Color(0.6f, 0.8f, 0.95f), null, false, 1f);
        hunt.AddSound(Sound(scene.game, "the dripping tap", tap, new Vector3(0.5f, 0.45f, 0.7f), "Found it: the kitchen tap, going drip... drip... drip!",
            "The dripping comes from the kitchen sink, on the counter."), Load("drip"), "something dripping");

        // 3. An alarm clock ticking under the sofa
        Vector3 clock = new Vector3(3.9f, 0f, 4.35f);
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Paint", clock + new Vector3(0f, 0.07f, 0f), new Vector3(0.11f, 0.02f, 0.11f), new Color(0.85f, 0.15f, 0.15f), new Vector3(90f, 0f, 0f), null, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Face", clock + new Vector3(0f, 0.07f, -0.021f), new Vector3(0.09f, 0.002f, 0.09f), Color.white, new Vector3(90f, 0f, 0f), null, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Alarm Clock Bell Paint", clock + new Vector3(side * 0.04f, 0.135f, 0f), Vector3.one * 0.035f, new Color(0.9f, 0.8f, 0.3f), null, false, 0.8f);
        hunt.AddSound(Sound(scene.game, "the ticking clock", clock + new Vector3(0f, 0.1f, -0.1f), new Vector3(0.45f, 0.3f, 0.45f), "Found it: an alarm clock, hiding under the sofa!",
            "The ticking comes from the living corner - look low down, under the sofa."), Load("tick"), "something ticking");

        // 4. Rohan's squeaky toy duck in the plant pot
        Vector3 duck = new Vector3(4.4f, 0.4f, -4.4f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Paint", duck + new Vector3(0f, 0.04f, 0f), new Vector3(0.1f, 0.07f, 0.12f), new Color(1f, 0.85f, 0.15f), null, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Paint", duck + new Vector3(0f, 0.1f, -0.035f), Vector3.one * 0.06f, new Color(1f, 0.85f, 0.15f), null, false, 0.7f);
        Shapes.Part(PrimitiveType.Cube, "Duck Beak Paint", duck + new Vector3(0f, 0.095f, -0.07f), new Vector3(0.03f, 0.012f, 0.03f), new Color(1f, 0.5f, 0.1f), null, false, 0.5f);
        hunt.AddSound(Sound(scene.game, "the squeaky duck", duck + new Vector3(0f, 0.15f, 0f), new Vector3(0.5f, 0.5f, 0.5f), "Found it: Rohan's squeaky toy duck, in the plant pot!",
            "The squeaking comes from the corner by the window - look in the big plant pot."), Load("squeak"), "something squeaking");
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Sounds/Effects/" + name);

    static FindSpot Sound(GameManager game, string name, Vector3 position, Vector3 size, string text, string hint)
    {
        TaskStep step = new TaskStep(name, hint);
        game.RegisterTaskStep(step);
        return FindSpot.Create(name, position, size, "What's making that sound?", text, step);
    }
}

// ================= Crack the Code =================

// Kitchen puzzle 13: "Crack the Code" - Dad's secret biscuit tin has a lock with 3 number wheels.
//   1. Read Dad's note (next to the tin): it says where each number is hiding.
//   2. Find the 3 clues round the kitchen, and work out each number yourself:
//        1st = how many ORANGE fruits in the fruit bowl (2), 2nd = the clock's hour (4), 3rd = chairs at the table (3)
//   3. Turn the wheels to 2-4-3 and press OPEN. The wheels never say if they are right - only OPEN does,
//      and a wrong try costs a star, so guessing doesn't pay.
public class CrackTheCodePuzzle : Puzzle
{
    const string VoiceFolder = "CrackTheCode/";
    static readonly Vector3 TinSpot = new Vector3(0.35f, KitchenBuilder.TableHeight, -0.05f);
    static readonly Color TinBlue = new Color(0.2f, 0.4f, 0.75f);
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color ButtonRed = new Color(0.85f, 0.2f, 0.2f);

    // The code
    static readonly int[] Code = { 2, 4, 3 };
    static readonly string[] WheelNames = { "the first wheel", "the middle wheel", "the last wheel" };
    const string NoteText =
        "DAD'S SECRET CODE\n1st: how many ORANGES\nin the fruit bowl?\n2nd: what HOUR does\nthe clock show?\n3rd: how many CHAIRS\nround the table?";

    public override string Title => "Crack the Code";
    public override bool IsTask => true;
    public override string TaskCounterText => "Steps done";
    public override string Story =>
        "Dad's secret biscuit tin has a lock with 3 number wheels - and he's challenged you to open it!\n\n" +
        "First read his note, next to the tin on the dining table. It tells you where each number is hiding in the kitchen. " +
        "Find each clue and work out its number.\n\n" +
        "Then click the wheels to set the code, and press the red OPEN button. Careful - every wrong try loses a star, " +
        "so don't guess!";
    public override string Question => "Can you crack Dad's code?";
    public override string Culprit => "Nobody";
    public override string SolvedText =>
        "CLICK! The tin is open! The code was 2 - 4 - 3: two oranges, 4:00 on the clock and three chairs. " +
        "Dad's chocolate biscuits are yours - share them with Rohan and Meera!";

    public override void Build(PuzzleScene scene)
    {
        KitchenBuilder.SetupSuspect(scene.dad, StarterProps.LoadVoice(VoiceFolder + "dad"), "My secret biscuit tin has a number lock. The clues are on the note next to it!");
        KitchenBuilder.SetupSuspect(scene.rohan, StarterProps.LoadVoice(VoiceFolder + "rohan"), "I tried lots of numbers... it's still locked!");
        KitchenBuilder.SetupSuspect(scene.meera, StarterProps.LoadVoice(VoiceFolder + "meera"), "Read Dad's note, and count really carefully!");

        KitchenBuilder.SetClockTime(Code[1], 0); // the clock shows the middle number

        CodeLock codeLock = BuildTin();
        BuildLock(codeLock, scene.game);

        // The steps: read the note, find the 3 clues, then open the tin (the clues can only be found once the note is read)
        TaskStep noteStep = Step(scene.game, "Dad's note", "Dad's note is on the dining table, next to the blue biscuit tin.");
        TaskStep[] clueSteps =
        {
            Step(scene.game, "1st number: the oranges", "The 1st number: look in the fruit bowl on the kitchen counter and count only the ORANGE fruits."),
            Step(scene.game, "2nd number: the clock", "The 2nd number: look up at the clock on the wall. Which hour does the short hand point to?"),
            Step(scene.game, "3rd number: the chairs", "The 3rd number: count the chairs round the dining table."),
        };
        codeLock.openStep = Step(scene.game, "open the tin", "Set the wheels to your 3 numbers (1st, 2nd, 3rd), then press the red OPEN button.");

        FindSpot[] clues =
        {
            Clue("the fruit bowl", new Vector3(-4.55f, 1.0f, 2.75f), new Vector3(0.45f, 0.35f, 0.45f), "Count the oranges",
                "The fruit bowl! Count only the ORANGE fruits - that's the 1st number of the code.", clueSteps[0]),
            Clue("the clock", new Vector3(0f, 2.2f, 4.8f), new Vector3(0.6f, 0.6f, 0.3f), "Read the clock",
                "The clock! Which hour does it show? That's the 2nd number of the code.", clueSteps[1]),
            Clue("the chairs", new Vector3(-1.15f, 0.5f, 0f), new Vector3(0.55f, 1.0f, 0.55f), "Count the chairs",
                "The chairs! How many chairs are round the dining table? That's the 3rd number of the code.", clueSteps[2]),
        };
        foreach (FindSpot clue in clues) clue.Active = false;

        // Dad's note: reading it is the first step, and switches the clues on. After that it can be read again any time.
        Vector3 noteSpot = TinSpot + new Vector3(0.45f, 0.002f, -0.05f);
        Transform note = SchoolProps.FlatOn(null, "Dad's Code Note", noteSpot, 0f);
        Shapes.Part(PrimitiveType.Cube, "Note Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.24f, 0.3f, 0.003f), new Color(1f, 0.96f, 0.6f), note, false, 0.1f);
        SchoolProps.Write(note, NoteText, Vector2.zero, 0.022f, new Color(0.1f, 0.25f, 0.55f));
        Vector3 noteBox = new Vector3(0.26f, 0.08f, 0.32f);
        FindSpot readNote = FindSpot.Create("Dad's note", noteSpot + new Vector3(0f, 0.03f, 0f), noteBox, "Read Dad's note", NoteText.Replace("\n", " "), noteStep);
        readNote.found = () =>
        {
            foreach (FindSpot clue in clues) clue.Active = true;
            ReadableSign reader = new GameObject("Dad's Note Reader").AddComponent<ReadableSign>();
            reader.transform.position = noteSpot + new Vector3(0f, 0.03f, 0f);
            reader.Setup("Read Dad's note", NoteText.Replace("\n", " "), noteBox, Vector3.zero);
        };

        // If the player cracks the code without finding every clue, those steps count as done too
        codeLock.opened = () =>
        {
            foreach (FindSpot clue in clues) clue.Active = false;
            if (!noteStep.IsDone) scene.game.OnTaskStepDone(noteStep);
            foreach (TaskStep step in clueSteps)
                if (!step.IsDone) scene.game.OnTaskStepDone(step);
        };
    }

    static TaskStep Step(GameManager game, string name, string hint)
    {
        TaskStep step = new TaskStep(name, hint);
        game.RegisterTaskStep(step);
        return step;
    }

    static FindSpot Clue(string name, Vector3 position, Vector3 size, string prompt, string text, TaskStep step)
    {
        return FindSpot.Create(name, position, size, prompt, text, step);
    }

    // The blue tin on the dining table, with its lid hinged at the back and biscuits inside
    static CodeLock BuildTin()
    {
        Transform tin = new GameObject("Biscuit Tin").transform;
        tin.position = TinSpot;
        Shapes.Part(PrimitiveType.Cube, "Biscuit Tin", new Vector3(0f, 0.1f, 0f), new Vector3(0.38f, 0.2f, 0.28f), TinBlue, tin, false, 0.7f);
        Transform lid = new GameObject("Tin Lid Hinge").transform;
        lid.SetParent(tin, false);
        lid.localPosition = new Vector3(0f, 0.2f, 0.14f);
        Shapes.Part(PrimitiveType.Cube, "Biscuit Tin Lid", new Vector3(0f, 0.015f, -0.14f), new Vector3(0.4f, 0.03f, 0.3f), TinBlue * 1.15f, lid, false, 0.7f);
        for (int i = 0; i < 5; i++) // the biscuits inside
            Shapes.Part(PrimitiveType.Cylinder, "Biscuit Cookie", new Vector3(-0.12f + i * 0.06f, 0.18f, (i % 2) * 0.05f - 0.02f), new Vector3(0.06f, 0.008f, 0.06f), new Color(0.45f, 0.25f, 0.12f), tin, false, 0.3f);
        CodeLock codeLock = tin.gameObject.AddComponent<CodeLock>();
        codeLock.lid = lid;
        return codeLock;
    }

    // The gold lock on the front of the tin: three number wheels and a red OPEN button
    static void BuildLock(CodeLock codeLock, GameManager game)
    {
        Transform face = SchoolProps.OnSurface(codeLock.transform, "Lock Face", new Vector3(0f, 0.1f, -0.142f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Lock Gold", new Vector3(0.02f, 0f, 0.005f), new Vector3(0.34f, 0.13f, 0.012f), Gold, face, false, 0.85f);
        for (int i = 0; i < Code.Length; i++)
        {
            Vector3 at = new Vector3(-0.11f + i * 0.075f, 0f, -0.002f);
            Shapes.Part(PrimitiveType.Cube, "Lock Wheel Paint", at, new Vector3(0.06f, 0.08f, 0.012f), Color.white, face, false, 0.4f);
            TextMesh number = SchoolProps.Write(face, "0", new Vector2(at.x, at.y), 0.055f, new Color(0.15f, 0.15f, 0.2f));
            number.transform.localPosition += new Vector3(0f, 0f, -0.008f);

            CodeWheel wheel = new GameObject("Code Wheel " + (i + 1)).AddComponent<CodeWheel>();
            wheel.transform.SetParent(face, false);
            wheel.transform.localPosition = at;
            wheel.numberText = number;
            wheel.wheelName = WheelNames[i];
            wheel.Setup(new Vector3(0.07f, 0.1f, 0.08f), 0);
            codeLock.AddWheel(wheel, Code[i]);
        }

        // The red OPEN button, to the right of the wheels
        Vector3 buttonAt = new Vector3(0.13f, 0f, -0.004f);
        GameObject button = Shapes.Part(PrimitiveType.Cylinder, "Open Button Paint", buttonAt, new Vector3(0.06f, 0.008f, 0.06f), ButtonRed, new Vector3(90f, 0f, 0f), face, false, 0.6f);
        TextMesh label = SchoolProps.Write(face, "OPEN", new Vector2(buttonAt.x, buttonAt.y), 0.016f, Color.white);
        label.transform.localPosition += new Vector3(0f, 0f, -0.012f);
        codeLock.buttonPaint = button.GetComponent<Renderer>();
        CodeLockButton press = new GameObject("Open Button").AddComponent<CodeLockButton>();
        press.transform.SetParent(face, false);
        press.transform.localPosition = buttonAt;
        press.codeLock = codeLock;
        press.Setup(new Vector3(0.07f, 0.08f, 0.08f));
    }
}

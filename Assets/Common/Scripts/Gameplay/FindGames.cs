using UnityEngine;

// FindGames has the building blocks that the "new kinds of game" share in every place (kitchen, garden...):
//   Delivery Helper - people you hand things to (DeliveryReceiver) and the things they need (AddDelivery)
//   Hide and Seek   - putting a person in a hiding place (Hide)
//   Crack the Code  - a box with a number lock and an OPEN button (BuildCodeBox), and the note with the clues (BuildCodeNote)
// plus small helpers: find a part of the place by name, make someone smile, turn someone round, make a task step.
public static class FindGames
{
    static readonly Color Gold = new Color(0.95f, 0.78f, 0.3f);
    static readonly Color ButtonRed = new Color(0.85f, 0.2f, 0.2f);
    static readonly Color NotePaper = new Color(1f, 0.96f, 0.6f);
    static readonly Color NoteInk = new Color(0.1f, 0.25f, 0.55f);

    // ================= Small helpers =================

    // A part with this name, inside the object with this name, nearest to "near" (or null if none is close)
    public static Transform FindPart(string groupName, string partName, Vector3 near, float within = 0.3f)
    {
        GameObject group = GameObject.Find(groupName);
        if (group == null) return null;
        Transform best = null;
        float bestDistance = within;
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

    // Make a task step (shown in the Hints panel with its hint) and add it to the game
    public static TaskStep Step(GameManager game, string name, string hint)
    {
        TaskStep step = new TaskStep(name, hint);
        game.RegisterTaskStep(step);
        return step;
    }

    // ================= Delivery Helper =================

    // The task that handles carrying things. Giving something to the wrong person shows a friendly tip.
    public static PutBackTask NewDeliveryTask(GameManager game)
    {
        PutBackTask task = new GameObject("Delivery Task").AddComponent<PutBackTask>();
        task.Setup(game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Who asked for it? Click on that person to give it to them!";
        task.wrongPlaceTip = (item, person) =>
            person.placeName + " didn't ask for " + item.itemName + ". Click on " + person.placeName + " with empty hands to hear what they need!";
        return task;
    }

    // A person you can hand things to: a clickable box round them. With empty hands, clicking them lets them talk.
    // handInBody = where their hand is (in their body space): a delivered thing goes there.
    public static PutBackOutline DeliveryReceiver(PutBackTask task, SuspectNPC person, Vector3 handInBody, string name)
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

    // One thing someone needs: picked up, and given to them (it goes into their hand, and they say thank you).
    // size = its clickable box.
    public static void AddDelivery(GameManager game, PutBackTask task, GameObject thing, string name, Vector3 size,
        PutBackOutline receiver, SuspectNPC who, string thanks, string hint)
    {
        PutBackItem item = thing.AddComponent<PutBackItem>();
        item.itemName = name;
        item.home = receiver;
        item.target = receiver.GetComponent<DeliveryHand>().hand;
        item.hideOnArrival = true;
        item.task = task;
        item.landed = () =>
        {
            UIManager.Instance.ShowSpeech(who, thanks);
            Smile(who);
        };
        item.landedQuietly = () => { }; // continuing a saved game: no "thank you" again
        item.Setup(size);
        receiver.accepts.Add(item);
        item.step = Step(game, name + " for " + receiver.placeName, hint);
    }

    // ================= Hide and Seek =================

    // Put a person in their hiding place (with their name hidden). Finding them (clicking the spot) makes them
    // turn round, say their line ("You found me!") and smile.
    public static void Hide(GameManager game, SuspectNPC person, Vector3 position, float yaw, FindSpot spot)
    {
        person.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        person.nameHidden = true;
        spot.found = () =>
        {
            person.nameHidden = false;
            Face(person, game.Player.transform.position);
            person.Interact();
            Smile(person, 4f);
        };
        spot.foundQuietly = () => person.nameHidden = false; // continuing a saved game: found, but no "You found me!" again
    }

    // ================= Crack the Code =================

    // A box with a lid hinged at the back and a gold number lock on its front: one wheel per number of the code,
    // and a red OPEN button. yaw = which way the box turns (0 = its front with the lock faces south, -Z).
    // fillInside(box) adds what is inside (it is shown when the lid opens). Returns the lock.
    public static CodeLock BuildCodeBox(string name, Vector3 position, float yaw, Vector3 size, Color color, int[] code,
        System.Action<Transform> fillInside)
    {
        Transform box = new GameObject(name).transform;
        box.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        Shapes.Part(PrimitiveType.Cube, name, new Vector3(0f, size.y / 2f, 0f), size, color, box, false, 0.7f);
        Transform lid = new GameObject("Lid Hinge").transform;
        lid.SetParent(box, false);
        lid.localPosition = new Vector3(0f, size.y, size.z / 2f);
        Shapes.Part(PrimitiveType.Cube, name + " Lid", new Vector3(0f, 0.015f, -size.z / 2f), new Vector3(size.x + 0.02f, 0.03f, size.z + 0.02f), color * 1.15f, lid, false, 0.7f);
        fillInside?.Invoke(box);

        CodeLock codeLock = box.gameObject.AddComponent<CodeLock>();
        codeLock.lid = lid;

        // The gold lock plate on the front, with the wheels in a row and the button on the right
        float wheelGap = 0.075f;
        float plateWidth = wheelGap * code.Length + 0.11f;
        Transform face = SchoolProps.OnSurface(box, "Lock Face", new Vector3(0f, size.y / 2f, -size.z / 2f - 0.002f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Lock Gold", new Vector3(0f, 0f, 0.005f), new Vector3(plateWidth, 0.13f, 0.012f), Gold, face, false, 0.85f);
        float firstX = -plateWidth / 2f + 0.05f;
        for (int i = 0; i < code.Length; i++)
        {
            Vector3 at = new Vector3(firstX + i * wheelGap, 0f, -0.002f);
            Shapes.Part(PrimitiveType.Cube, "Lock Wheel Paint", at, new Vector3(0.06f, 0.08f, 0.012f), Color.white, face, false, 0.4f);
            TextMesh number = SchoolProps.Write(face, "0", new Vector2(at.x, at.y), 0.055f, new Color(0.15f, 0.15f, 0.2f));
            number.transform.localPosition += new Vector3(0f, 0f, -0.008f);

            CodeWheel wheel = new GameObject("Code Wheel " + (i + 1)).AddComponent<CodeWheel>();
            wheel.transform.SetParent(face, false);
            wheel.transform.localPosition = at;
            wheel.numberText = number;
            wheel.wheelName = WheelName(i, code.Length);
            wheel.Setup(new Vector3(0.07f, 0.1f, 0.08f), 0);
            codeLock.AddWheel(wheel, code[i]);
        }

        Vector3 buttonAt = new Vector3(plateWidth / 2f - 0.045f, 0f, -0.004f);
        GameObject button = Shapes.Part(PrimitiveType.Cylinder, "Open Button Paint", buttonAt, new Vector3(0.06f, 0.008f, 0.06f), ButtonRed, new Vector3(90f, 0f, 0f), face, false, 0.6f);
        TextMesh label = SchoolProps.Write(face, "OPEN", new Vector2(buttonAt.x, buttonAt.y), 0.016f, Color.white);
        label.transform.localPosition += new Vector3(0f, 0f, -0.012f);
        codeLock.buttonPaint = button.GetComponent<Renderer>();
        CodeLockButton press = new GameObject("Open Button").AddComponent<CodeLockButton>();
        press.transform.SetParent(face, false);
        press.transform.localPosition = buttonAt;
        press.codeLock = codeLock;
        press.Setup(new Vector3(0.07f, 0.08f, 0.08f));
        return codeLock;
    }

    // "the first wheel", "the middle wheel", "the last wheel" (or "wheel 2" when there are more)
    static string WheelName(int index, int count)
    {
        if (index == 0) return "the first wheel";
        if (index == count - 1) return "the last wheel";
        return count == 3 ? "the middle wheel" : "wheel " + (index + 1);
    }

    // The note with the code's clues, lying flat (yaw = which way the top of the writing points, 0 = north).
    // Reading it is a task step (readStep); after that it can be read again any time. onRead runs the first time.
    public static FindSpot BuildCodeNote(string name, Vector3 position, float yaw, string text, TaskStep readStep, System.Action onRead)
    {
        Transform note = SchoolProps.FlatOn(null, name, position, yaw);
        Shapes.Part(PrimitiveType.Cube, "Note Paper", new Vector3(0f, 0f, -0.001f), new Vector3(0.24f, 0.3f, 0.003f), NotePaper, note, false, 0.1f);
        SchoolProps.Write(note, text, Vector2.zero, 0.022f, NoteInk);

        string words = text.Replace("\n", " ");
        Vector3 box = Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.26f, 0.08f, 0.32f);
        box = new Vector3(Mathf.Abs(box.x), box.y, Mathf.Abs(box.z));
        FindSpot read = FindSpot.Create(name, position + new Vector3(0f, 0.03f, 0f), box, "Read the note", words, readStep);
        read.found = () =>
        {
            ReadableSign reader = new GameObject(name + " Reader").AddComponent<ReadableSign>();
            reader.transform.position = position + new Vector3(0f, 0.03f, 0f);
            reader.Setup("Read the note", words, box, Vector3.zero);
            onRead?.Invoke();
        };
        return read;
    }
}

// One clue of a "Crack the Code" game: where it is, what the player sees, and its step's name and hint
public struct CodeClue
{
    public string name;        // e.g. "the slide"
    public Vector3 position;   // the middle of its clickable box
    public Vector3 size;       // the size of its clickable box
    public string prompt;      // shown when looked at, e.g. "Count the steps"
    public string foundText;   // shown when clicked
    public string stepName;    // e.g. "2nd number: the slide"
    public string hint;        // the Hints panel tip
}

// More shared building blocks: the whole "Crack the Code" set-up, and small props used by several games
public static class FindGameProps
{
    // Set up the steps of a "Crack the Code" game: read the note (it switches the clues on), find each clue, open
    // the lock. If the player cracks the code without finding every clue, those steps count as done too.
    public static void CodeHunt(GameManager game, CodeLock codeLock, string noteName, Vector3 notePosition, float noteYaw,
        string noteText, string noteHint, string openHint, CodeClue[] clueInfo)
    {
        TaskStep noteStep = FindGames.Step(game, noteName, noteHint);
        FindSpot[] clues = new FindSpot[clueInfo.Length];
        TaskStep[] clueSteps = new TaskStep[clueInfo.Length];
        for (int i = 0; i < clueInfo.Length; i++)
        {
            CodeClue c = clueInfo[i];
            clueSteps[i] = FindGames.Step(game, c.stepName, c.hint);
            clues[i] = FindSpot.Create(c.name, c.position, c.size, c.prompt, c.foundText, clueSteps[i]);
            clues[i].Active = false;
        }
        codeLock.openStep = FindGames.Step(game, "open it", openHint);

        FindGames.BuildCodeNote(noteName, notePosition, noteYaw, noteText, noteStep,
            () => { foreach (FindSpot clue in clues) clue.Active = true; });

        codeLock.opened = () =>
        {
            foreach (FindSpot clue in clues) clue.Active = false;
            if (!noteStep.IsDone) game.OnTaskStepDone(noteStep);
            foreach (TaskStep step in clueSteps)
                if (!step.IsDone) game.OnTaskStepDone(step);
        };
    }

    // A mobile phone lying flat, its screen glowing (as if ringing)
    public static void Phone(Vector3 spot, float yaw = 0f)
    {
        Transform phone = new GameObject("Phone").transform;
        phone.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
        Shapes.Part(PrimitiveType.Cube, "Phone", new Vector3(0f, 0.008f, 0f), new Vector3(0.075f, 0.012f, 0.15f), new Color(0.1f, 0.1f, 0.12f), phone, false, 0.8f);
        GameObject screen = Shapes.Part(PrimitiveType.Cube, "Phone Screen", new Vector3(0f, 0.0145f, 0f), new Vector3(0.065f, 0.002f, 0.13f), new Color(0.3f, 0.8f, 0.4f), phone, false, 0.9f);
        Shapes.Glow(screen, new Color(0.15f, 0.45f, 0.2f));
    }

    // A classic yellow rubber duck: round body, raised tail, round head, wide orange beak, black eyes and wings.
    // yaw = which way its beak points (0 = north, +Z; 180 = south, towards the usual player start).
    // size 1 = about 15 cm wide and 17 cm tall.
    public static void RubberDuck(Vector3 spot, float yaw = 180f, float size = 1f)
    {
        Color yellow = new Color(1f, 0.85f, 0.15f);
        Color wingYellow = new Color(0.95f, 0.72f, 0.1f);
        Color orange = new Color(1f, 0.5f, 0.1f);
        Color black = new Color(0.08f, 0.08f, 0.1f);
        Transform duck = new GameObject("Rubber Duck").transform;
        duck.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
        duck.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Body Paint", new Vector3(0f, 0.05f, 0f), new Vector3(0.13f, 0.09f, 0.16f), yellow, duck, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Tail Paint", new Vector3(0f, 0.08f, -0.07f), new Vector3(0.06f, 0.07f, 0.05f), yellow, new Vector3(-30f, 0f, 0f), duck, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Head Paint", new Vector3(0f, 0.125f, 0.045f), Vector3.one * 0.085f, yellow, duck, false, 0.7f);
        Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Beak Paint", new Vector3(0f, 0.115f, 0.093f), new Vector3(0.06f, 0.022f, 0.05f), orange, duck, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Wing Paint", new Vector3(side * 0.06f, 0.06f, -0.01f), new Vector3(0.02f, 0.05f, 0.09f), wingYellow, new Vector3(-10f, 0f, 0f), duck, false, 0.7f);
            Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Eye Paint", new Vector3(side * 0.026f, 0.142f, 0.076f), Vector3.one * 0.018f, black, duck, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Rubber Duck Eye Shine Paint", new Vector3(side * 0.023f, 0.147f, 0.084f), Vector3.one * 0.006f, Color.white, duck, false, 0.9f);
        }
    }

    // A classic red alarm clock: round body on two feet, a white face with hour marks and two black hands,
    // and two shiny bells on top with the little hammer between them. Its face looks along yaw.
    // size 1 = about 15 cm wide and 23 cm tall.
    public static void AlarmClock(Vector3 spot, float yaw, float size = 1f)
    {
        Color red = new Color(0.85f, 0.15f, 0.15f);
        Color bell = new Color(0.95f, 0.8f, 0.3f);
        Color black = new Color(0.08f, 0.08f, 0.1f);
        Transform clock = new GameObject("Alarm Clock").transform;
        clock.SetPositionAndRotation(spot, Quaternion.Euler(0f, yaw, 0f));
        clock.localScale = Vector3.one * size;

        const float centreY = 0.105f;
        const float faceZ = 0.032f; // just in front of the body
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Body Paint", new Vector3(0f, centreY, 0f), new Vector3(0.15f, 0.03f, 0.15f), red, new Vector3(90f, 0f, 0f), clock, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Face Paint", new Vector3(0f, centreY, faceZ), new Vector3(0.125f, 0.002f, 0.125f), Color.white, new Vector3(90f, 0f, 0f), clock, false, 0.4f);

        // Hour marks at 12, 3, 6 and 9
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI / 2f;
            Vector3 mark = new Vector3(-Mathf.Sin(a) * 0.048f, centreY + Mathf.Cos(a) * 0.048f, faceZ + 0.002f);
            Shapes.Part(PrimitiveType.Cube, "Alarm Clock Mark Paint", mark, new Vector3(0.01f, 0.01f, 0.002f), black, new Vector3(0f, 0f, -i * 90f), clock, false, 0.4f);
        }

        // The hands: the short one points to 10, the long one to 2 (the classic clock picture)
        ClockHand(clock, centreY, faceZ + 0.003f, 300f, 0.03f, 0.009f, black);  // hour hand, towards 10
        ClockHand(clock, centreY, faceZ + 0.004f, 60f, 0.045f, 0.007f, black);  // minute hand, towards 2
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Pin Paint", new Vector3(0f, centreY, faceZ + 0.005f), new Vector3(0.012f, 0.002f, 0.012f), red, new Vector3(90f, 0f, 0f), clock, false, 0.6f);

        // Two bells tilted outwards, and the hammer between them
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Alarm Clock Bell Paint", new Vector3(side * 0.05f, 0.19f, -0.005f), new Vector3(0.06f, 0.045f, 0.06f), bell, new Vector3(0f, 0f, -side * 30f), clock, false, 0.85f);
            Shapes.Part(PrimitiveType.Sphere, "Alarm Clock Foot Paint", new Vector3(side * 0.045f, 0.022f, 0f), new Vector3(0.03f, 0.03f, 0.03f), black, clock, false, 0.5f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Alarm Clock Hammer Paint", new Vector3(0f, 0.195f, -0.005f), new Vector3(0.006f, 0.02f, 0.006f), black, clock, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Alarm Clock Hammer Paint", new Vector3(0f, 0.218f, -0.005f), Vector3.one * 0.016f, bell, clock, false, 0.85f);
    }

    // One clock hand, from the centre of the face out towards a clock angle (0 = 12 o'clock, 90 = 3, clockwise
    // as seen by someone looking at the face: their right is the clock's -X)
    static void ClockHand(Transform clock, float centreY, float z, float angle, float length, float width, Color color)
    {
        float a = angle * Mathf.Deg2Rad;
        Vector3 middle = new Vector3(-Mathf.Sin(a) * length / 2f, centreY + Mathf.Cos(a) * length / 2f, z);
        Shapes.Part(PrimitiveType.Cube, "Alarm Clock Hand Paint", middle, new Vector3(width, length, 0.002f), color, new Vector3(0f, 0f, angle), clock, false, 0.4f);
    }

    // A white football with black patches (returns it, so it can be picked up or hidden)
    public static GameObject Football(Vector3 position, string name = "Football")
    {
        GameObject ball = new GameObject(name);
        ball.transform.position = position;
        Shapes.Part(PrimitiveType.Sphere, "Football", Vector3.zero, Vector3.one * 0.22f, Color.white, ball.transform, false, 0.4f);
        Vector3[] patches = { Vector3.up, Vector3.forward, Vector3.back, Vector3.left, Vector3.right, new Vector3(0.6f, -0.6f, 0.5f) };
        foreach (Vector3 dir in patches)
            Shapes.Part(PrimitiveType.Sphere, "Football Patch", dir.normalized * 0.095f, Vector3.one * 0.06f, new Color(0.1f, 0.1f, 0.1f), ball.transform, false, 0.4f);
        return ball;
    }

    // A beach ball with red, yellow, blue and white stripes (returns it)
    public static GameObject BeachBall(Vector3 position, float size = 0.3f, string name = "Beach Ball")
    {
        GameObject ball = new GameObject(name);
        ball.transform.position = position;
        Color[] stripes = { new Color(0.9f, 0.15f, 0.15f), new Color(1f, 0.85f, 0.15f), new Color(0.2f, 0.45f, 0.9f), Color.white };
        Shapes.Part(PrimitiveType.Sphere, "Beach Ball", Vector3.zero, Vector3.one * size, Color.white, ball.transform, false, 0.6f);
        for (int i = 0; i < stripes.Length; i++)
            Shapes.Part(PrimitiveType.Sphere, "Beach Ball Stripe", Vector3.zero, new Vector3(size * 1.007f, size * 1.007f, size / 3f), stripes[i], new Vector3(0f, i * 45f, 0f), ball.transform, false, 0.6f);
        return ball;
    }

    // A water bottle standing up, with a coloured body and a white cap (returns it)
    public static GameObject WaterBottle(Vector3 position, Color color, string name = "Water Bottle")
    {
        GameObject bottle = new GameObject(name);
        bottle.transform.position = position;
        Shapes.Part(PrimitiveType.Cylinder, "Bottle", new Vector3(0f, 0.1f, 0f), new Vector3(0.07f, 0.1f, 0.07f), color, bottle.transform, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.215f, 0f), new Vector3(0.045f, 0.02f, 0.045f), Color.white, bottle.transform, false, 0.5f);
        return bottle;
    }

    // A book lying flat (cover colour, white pages) (returns it)
    public static GameObject Book(Vector3 position, float yaw, Color cover, string name = "Book")
    {
        GameObject book = new GameObject(name);
        book.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        Shapes.Part(PrimitiveType.Cube, "Book Cover", new Vector3(0f, 0.018f, 0f), new Vector3(0.22f, 0.035f, 0.16f), cover, book.transform, false, 0.3f);
        Shapes.Part(PrimitiveType.Cube, "Book Pages", new Vector3(0.005f, 0.018f, 0f), new Vector3(0.21f, 0.028f, 0.152f), Color.white, book.transform, false, 0.1f);
        return book;
    }

    // Every part with one of these names inside the object called groupName, within "within" metres of "near"
    public static System.Collections.Generic.List<Renderer> Parts(string groupName, string[] partNames, Vector3 near, float within)
    {
        var found = new System.Collections.Generic.List<Renderer>();
        GameObject group = GameObject.Find(groupName);
        if (group == null) return found;
        foreach (Renderer part in group.GetComponentsInChildren<Renderer>())
            if (System.Array.IndexOf(partNames, part.name) >= 0 && Vector3.Distance(part.transform.position, near) < within)
                found.Add(part);
        return found;
    }

    // Paint every one of these parts a new colour
    public static void Paint(System.Collections.Generic.List<Renderer> parts, Color color)
    {
        foreach (Renderer part in parts) part.material.color = color;
    }
}

// The spot in a person's hand where a delivered thing goes
public class DeliveryHand : MonoBehaviour
{
    public Transform hand;
}

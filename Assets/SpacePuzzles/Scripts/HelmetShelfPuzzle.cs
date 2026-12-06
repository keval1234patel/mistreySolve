using System.Collections.Generic;
using UnityEngine;

// Space puzzle 2: "Helmets Back on the Shelf!" - an easy task puzzle (not a mystery): matching colours.
// Everyone tried on the space helmets for photos, and now they're all over the station! Each helmet has a coloured ring
// round its neck - blue, orange, green or red - and the helmet shelf by the airlock has a painted spot of each colour.
// The player finds each helmet and puts it on the spot of the same colour.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class HelmetShelfPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "HelmetShelf/";

    // One helmet: whose it is, its ring colour (and the colour's name), where it was left, and its hint
    struct HelmetInfo
    {
        public string name;
        public string colourName;
        public Color colour;
        public Vector3 spot;
        public float yaw;
        public string hint;
    }

    static readonly HelmetInfo[] HelmetsToFind =
    {
        new HelmetInfo { name = "Commander Asha's helmet", colourName = "BLUE", colour = SpacePeople.CommanderBlue, spot = SpaceBuilder.ObservationBench + new Vector3(0.4f, SpaceBuilder.BenchSeatY, 0f), yaw = 10f,
            hint = "Commander Asha's helmet is on the bench in front of the big window." },
        new HelmetInfo { name = "Dr. Osei's helmet", colourName = "ORANGE", colour = SpacePeople.ScienceOrange, spot = SpaceBuilder.LabTop(-9.6f), yaw = 0f,
            hint = "Dr. Osei's helmet is on the lab bench in the science lab." },
        new HelmetInfo { name = "Chef Marco's helmet", colourName = "GREEN", colour = SpacePeople.CookGreen, spot = SpaceBuilder.DiningTableTop + new Vector3(0f, 0f, 0.45f), yaw = -40f,
            hint = "Chef Marco's helmet is on the dining table in the galley." },
        new HelmetInfo { name = "the visitors' helmet", colourName = "RED", colour = new Color(0.85f, 0.15f, 0.15f), spot = new Vector3(-11.8f, 0f, -3.7f), yaw = 60f,
            hint = "The visitors' helmet is on the floor in the space garden." },
    };

    const float SpotGap = 0.8f;      // the painted spots are this far apart along the shelf

    public override string Title => "Helmets Back on the Shelf!";

    public override bool IsTask => true;

    public override string TaskCounterText => "Helmets back";

    public override string Story =>
        "Everyone tried on the space helmets for photos - and now the helmets are all over the station! Commander Asha needs them " +
        "back on their shelf before the next space walk.\n\n" +
        "Every helmet has a coloured ring round its neck: BLUE, ORANGE, GREEN or RED. The helmet shelf by the airlock has a painted " +
        "spot of each colour. Find each helmet and put it on the spot of the same colour!";

    public override string Question => "Can you put the helmets back?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Every helmet is back on its own coloured spot, ready for the next space walk. Commander Asha gives you a shiny " +
        "space-explorer sticker!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Asha, new Vector3(1.6f, 0f, -6.6f)),
        new CastSpot(SpacePeople.Rohan, InTheMiddle),
        new CastSpot(SpacePeople.Meera, AtGreenhouse),
        new CastSpot(SpacePeople.Dadi, AtWindow),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        foreach (Transform helmet in SpaceBuilder.Helmets) helmet.gameObject.SetActive(false); // they're all over the station

        // What each person says (in SpacePuzzles/Resources/HelmetShelf)
        Say(Person(scene, SpacePeople.Asha), "asha", "Every helmet has a coloured ring. Put each one on the spot of the same colour, please!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "I wore ALL the helmets for my photos. One after the other!");
        Say(Person(scene, SpacePeople.Meera), "meera", "I think I saw a red helmet in the space garden!");
        Say(Person(scene, SpacePeople.Dadi), "dadi", "Look at the colour round the bottom of each helmet, beta.");

        PutBackTask task = new GameObject("Helmet Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Look at the colour of the helmet's ring - then click the spot of the same colour on the helmet shelf!";

        Dictionary<PutBackItem, HelmetInfo> helmetOf = new Dictionary<PutBackItem, HelmetInfo>();
        for (int i = 0; i < HelmetsToFind.Length; i++)
        {
            PutBackOutline spot = BuildSpot(task, HelmetsToFind[i], i);
            helmetOf[AddHelmet(scene.game, task, HelmetsToFind[i], spot, i)] = HelmetsToFind[i];
        }

        // The tip for the wrong spot
        task.wrongPlaceTip = (item, place) =>
            helmetOf.TryGetValue(item, out HelmetInfo h)
                ? "Look at the ring round " + item.itemName + ": it's " + h.colourName + "! Put it on the " + h.colourName + " spot."
                : "Look at the colour of the helmet's ring!";
    }

    // The middle of painted spot number "index" on the helmet shelf
    static Vector3 SpotCentre(int index) => new Vector3(2.4f + index * SpotGap, SpaceBuilder.HelmetShelfY, SpaceBuilder.HelmetShelfZ);

    // One painted spot on the helmet shelf: it glows when the right helmet is held near it
    static PutBackOutline BuildSpot(PutBackTask task, HelmetInfo h, int index)
    {
        Vector3 centre = SpotCentre(index);
        GameObject paint = Shapes.Part(PrimitiveType.Cylinder, "Spot Paint", centre + new Vector3(0f, 0.003f, 0f), new Vector3(0.36f, 0.003f, 0.36f), h.colour, null, false, 0.4f);
        PutBackOutline spot = new GameObject("Place - the " + h.colourName.ToLower() + " spot").AddComponent<PutBackOutline>();
        spot.transform.position = centre + new Vector3(0f, 0.2f, 0f);
        spot.task = task;
        spot.placeName = "the " + h.colourName + " spot";
        spot.paint = new[] { paint.GetComponent<Renderer>() };
        spot.holdingPrompt = "Put {0} on the " + h.colourName + " spot";
        spot.emptyHandsPrompt = "The " + h.colourName + " spot";
        spot.emptyHandsText = "This is the " + h.colourName + " spot. Find the helmet with a " + h.colourName + " ring!";
        spot.Setup(new Vector3(0.7f, 0.4f, 0.4f), Vector3.zero);
        return spot;
    }

    // One helmet, left somewhere on the station; it belongs on its coloured spot
    static PutBackItem AddHelmet(GameManager game, PutBackTask task, HelmetInfo h, PutBackOutline spot, int index)
    {
        GameObject holder = new GameObject("Helmet - " + h.name);
        holder.transform.SetPositionAndRotation(h.spot + new Vector3(0f, 0.16f, 0f), Quaternion.Euler(0f, h.yaw, 0f));
        SpaceProps.Helmet(holder.transform, new Vector3(0f, -0.16f, 0f), 0f, h.colour);

        Transform target = new GameObject("Shelf Spot").transform;
        target.position = SpotCentre(index) + new Vector3(0f, 0.16f, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = h.name;
        item.home = spot;
        item.target = target;
        item.task = task;
        item.Setup(new Vector3(0.38f, 0.38f, 0.38f));
        spot.accepts.Add(item);

        item.step = new TaskStep(h.name + " (" + h.colourName + " ring)", h.hint);
        game.RegisterTaskStep(item.step);
        return item;
    }
}

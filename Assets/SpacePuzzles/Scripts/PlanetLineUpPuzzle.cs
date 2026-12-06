using System.Collections.Generic;
using UnityEngine;

// Space puzzle 17: "Planets in a Row!" - a medium task puzzle (not a mystery): reading and putting things in order.
// Dr. Osei's model of the Solar System got knocked over, and its eight planets rolled all over the station. Each planet
// has a little name tag. The stands by the big window are numbered 1 to 8, and a poster on the wall shows the planets
// in order from the Sun (1 Mercury, 2 Venus, 3 Earth, 4 Mars, 5 Jupiter, 6 Saturn, 7 Uranus, 8 Neptune).
// The player reads each planet's tag, finds its number on the poster, and puts it on that stand.
// Nobody did anything wrong, so nobody blushes: everyone just smiles at the end.
public class PlanetLineUpPuzzle : SpacePuzzle
{
    protected override string VoiceFolder => "PlanetLineUp/";

    // Where each planet rolled to (in the order of the planets: Mercury first), and its hint
    static readonly Vector3[] RolledTo =
    {
        new Vector3(-12.0f, 0f, -3.5f),                                     // Mercury: in the space garden
        SpaceBuilder.LabTop(-9.6f),                                         // Venus: on the lab bench
        SpaceBuilder.CaptainChair + new Vector3(0f, 0.545f, 0f),            // Earth: on the commander's chair
        SpaceBuilder.MissionTableTop + new Vector3(0.6f, 0f, 0.5f),         // Mars: on the mission table
        new Vector3(8.6f, 0f, 1.6f),                                        // Jupiter: on the floor near the galley
        SpaceBuilder.PodMattress(0) + new Vector3(0.3f, 0f, 0.3f),          // Saturn: in pod 1
        SpaceBuilder.GalleyTop(-1.9f),                                      // Uranus: on Chef Marco's counter
        new Vector3(-1.4f, 0f, -7.3f),                                      // Neptune: by the airlock door
    };

    static readonly string[] Hints =
    {
        "Mercury rolled into the space garden, by the plant racks.",
        "Venus is on the lab bench in the science lab.",
        "Earth is on the commander's chair, by the control desk.",
        "Mars is on the mission table, under the spinning hologram.",
        "Jupiter, the biggest, rolled across the floor towards the galley.",
        "Saturn, with its rings, rolled into one of the sleeping pods.",
        "Uranus is on Chef Marco's counter in the galley.",
        "Neptune rolled all the way to the airlock door.",
    };

    public override string Title => "Planets in a Row!";

    public override PuzzleDifficulty Difficulty => PuzzleDifficulty.Medium;

    public override bool IsTask => true;

    public override string TaskCounterText => "Planets in place";

    public override string Story =>
        "Oh no! Dr. Osei's model of the Solar System was knocked over, and all eight planets rolled away across the station!\n\n" +
        "The planet stands by the big window are numbered 1 to 8. The poster on the wall, to the right of the window, shows the " +
        "planets in order from the Sun. Every planet has a little name tag: read it, find that planet's number on the poster, and " +
        "put it on the stand with that number.\n\nClick a planet to pick it up, then click its stand.";

    public override string Question => "Can you put the planets in order?";

    // Not a mystery: nobody did anything wrong, so nobody blushes - everyone just smiles at the end
    public override string Culprit => "Nobody";

    public override string SolvedText =>
        "Well done! Mercury, Venus, Earth, Mars, Jupiter, Saturn, Uranus and Neptune are all in a row, in order from the Sun. " +
        "Dr. Osei says you know the Solar System better than most astronauts!";

    public override CastSpot[] Cast => new[]
    {
        new CastSpot(SpacePeople.Osei, AtTelescope),
        new CastSpot(SpacePeople.Meera, new Vector3(-3.2f, 0f, 5.4f)),
        new CastSpot(SpacePeople.Asha, AtControlDesk),
        new CastSpot(SpacePeople.Rohan, AtDiningTable),
    };

    // Set up the station for this puzzle
    public override void Build(PuzzleScene scene)
    {
        SpaceBuilder.PlanetModels.gameObject.SetActive(false); // the planets have rolled away
        BuildPoster();

        // What each person says (in SpacePuzzles/Resources/PlanetLineUp)
        Say(Person(scene, SpacePeople.Osei), "osei", "My Solar System! Read each planet's name, then look at the poster to find its number.");
        Say(Person(scene, SpacePeople.Meera), "meera", "I know this! My Very Excellent Mother Just Served Us Noodles. That's the order of the planets!");
        Say(Person(scene, SpacePeople.Asha), "asha", "Earth is number 3. That's where we all come from!");
        Say(Person(scene, SpacePeople.Rohan), "rohan", "Saturn is the one with rings. I saw it roll into the sleeping pods!");

        PutBackTask task = new GameObject("Planet Task").AddComponent<PutBackTask>();
        task.Setup(scene.game.Player.GetComponentInChildren<Camera>().transform);
        task.pickUpTip = "Read the planet's name tag, find its number on the poster - then click the stand with that number!";

        Dictionary<PutBackItem, int> numberOf = new Dictionary<PutBackItem, int>();
        for (int i = 0; i < SpaceBuilder.Planets.Length; i++)
        {
            PutBackOutline stand = BuildStandPlace(task, i);
            numberOf[AddPlanet(scene.game, task, i, stand)] = i + 1;
        }

        // The tip for the wrong stand
        task.wrongPlaceTip = (item, place) =>
            numberOf.TryGetValue(item, out int number)
                ? "That's " + place.placeName + ". Look at the poster: " + Capitalised(item.itemName) + " is number " + number + "!"
                : "Look at the poster to find the planet's number!";
    }

    // The poster on the north wall, right of the window: the planets in order from the Sun
    static void BuildPoster()
    {
        Transform poster = SchoolProps.OnSurface(null, "Planet Poster", new Vector3(11f, 2.1f, SpaceBuilder.MaxZ - 0.02f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Poster Paper", new Vector3(0f, 0f, -0.003f), new Vector3(1.8f, 2.2f, 0.006f), new Color(0.06f, 0.08f, 0.2f), poster, false, 0.2f);
        SchoolProps.Write(poster, "PLANETS IN ORDER\nFROM THE SUN", new Vector2(0f, 0.85f), 0.1f, new Color(1f, 0.85f, 0.3f)).transform.localPosition += new Vector3(0f, 0f, -0.008f);
        for (int i = 0; i < SpaceBuilder.Planets.Length; i++)
        {
            SpaceBuilder.PlanetInfo p = SpaceBuilder.Planets[i];
            float y = 0.5f - i * 0.2f;
            Shapes.Part(PrimitiveType.Sphere, "Poster Planet", new Vector3(-0.55f, y, -0.01f), Vector3.one * Mathf.Min(0.16f, p.size * 0.5f), p.colour, poster, false, 0.4f);
            SchoolProps.Write(poster, (i + 1) + "   " + p.name.ToUpper(), new Vector2(0.15f, y), 0.09f, Color.white).transform.localPosition += new Vector3(0f, 0f, -0.008f);
        }
    }

    // One numbered stand as a place: it takes only its own planet
    static PutBackOutline BuildStandPlace(PutBackTask task, int index)
    {
        Vector3 spot = SpaceBuilder.PlanetStandSpot(index);
        Transform stand = SpaceBuilder.PlanetStands[index];
        PutBackOutline place = new GameObject("Place - stand " + (index + 1)).AddComponent<PutBackOutline>();
        place.transform.position = spot + new Vector3(0f, 0.5f, 0f);
        place.task = task;
        place.placeName = "stand " + (index + 1);
        place.paint = stand.GetComponentsInChildren<Renderer>();
        place.holdingPrompt = "Put {0} on stand " + (index + 1);
        place.emptyHandsPrompt = "Planet stand " + (index + 1);
        place.emptyHandsText = "This is stand " + (index + 1) + ". Which planet is number " + (index + 1) + " on the poster?";
        place.Setup(new Vector3(0.6f, 1.0f, 0.6f), Vector3.zero);
        return place;
    }

    // One planet with its name tag, lying where it rolled; it belongs on its numbered stand
    static PutBackItem AddPlanet(GameManager game, PutBackTask task, int index, PutBackOutline stand)
    {
        SpaceBuilder.PlanetInfo p = SpaceBuilder.Planets[index];
        GameObject holder = new GameObject("Planet - " + p.name);
        holder.transform.position = RolledTo[index] + new Vector3(0f, p.size / 2f, 0f);
        SpaceProps.Planet(holder.transform, Vector3.zero, p.size, p.colour, p.band, p.rings);
        Transform tag = SchoolProps.OnSurface(holder.transform, "Planet Tag", new Vector3(0f, -p.size / 2f + 0.035f, -p.size / 2f - 0.03f), Vector3.back);
        Shapes.Part(PrimitiveType.Cube, "Tag Card", new Vector3(0f, 0f, -0.001f), new Vector3(0.14f, 0.05f, 0.003f), Color.white, tag, false, 0.2f);
        SchoolProps.Write(tag, p.name.ToUpper(), Vector2.zero, 0.028f, Color.black).transform.localPosition += new Vector3(0f, 0f, -0.002f);

        Transform target = new GameObject("Stand Spot").transform;
        target.position = SpaceBuilder.PlanetStandSpot(index) + new Vector3(0f, SpaceBuilder.PlanetStandTopY + p.size / 2f, 0f);

        PutBackItem item = holder.AddComponent<PutBackItem>();
        item.itemName = p.name;
        item.home = stand;
        item.target = target;
        item.task = task;
        float box = Mathf.Max(0.25f, p.size + 0.06f) * (p.rings ? 1.8f : 1f);
        item.Setup(new Vector3(box, Mathf.Max(0.25f, p.size + 0.08f), box));
        stand.accepts.Add(item);

        item.step = new TaskStep(p.name + " (number " + (index + 1) + ")", Hints[index]);
        game.RegisterTaskStep(item.step);
        return item;
    }

    // "the moon" -> "The moon"
    static string Capitalised(string text) => string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
}

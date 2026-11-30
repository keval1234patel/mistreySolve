using UnityEngine;

// Where one person stands in a school puzzle, and (if wanted) what they look at.
// Without a lookAt they turn to face the player's starting spot.
public struct CastSpot
{
    public string name;      // one of the names in SchoolPeople, e.g. SchoolPeople.Gopal
    public Vector3 position; // where they stand (metres)
    public Vector3 lookAt;   // the spot they turn to face
    public bool hasLookAt;   // false = face the player's start

    public CastSpot(string name, Vector3 position)
    {
        this.name = name;
        this.position = position;
        lookAt = Vector3.zero;
        hasLookAt = false;
    }

    public CastSpot(string name, Vector3 position, Vector3 lookAt)
    {
        this.name = name;
        this.position = position;
        this.lookAt = lookAt;
        hasLookAt = true;
    }
}

// SchoolPuzzle is the base of every "School Day Secrets" puzzle. Unlike the kitchen and the garden,
// each school puzzle chooses its own four suspects (from the seven school characters) and where
// they stand, and where the player starts. The voice and drawing helpers come from PlacePuzzle.
public abstract class SchoolPuzzle : PlacePuzzle
{
    // The four people in this puzzle and where they stand (the answer buttons list them in this order)
    public abstract CastSpot[] Cast { get; }

    // Where the player starts, and which way they look (degrees: 0 = north, 90 = east, -90 = west, 180 = south)
    public virtual Vector3 PlayerStart => SchoolBuilder.VerandaStart;
    public virtual float PlayerFacing => 90f;

    // One of this puzzle's people, by name (e.g. Person(scene, SchoolPeople.Aarav))
    protected static SuspectNPC Person(PuzzleScene scene, string name) => scene.people[name];

    // The centre of a person's right hand, in their body space
    protected static Vector3 RightPalm(PuzzleScene scene, string name) => scene.rightPalms[name];

    // A clickable clue area attached to a person (moves with them), e.g. on their hands or shoes
    protected static Transform ClueOnPerson(PuzzleScene scene, string name, string clueName, Vector3 localPosition, Vector3 size)
    {
        return ClueBuilder.MakeClueArea(clueName, Person(scene, name).transform, localPosition, size, Vector3.zero);
    }
}

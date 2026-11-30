using System.Collections.Generic;
using UnityEngine;

// Where one person stands in a puzzle, and (if wanted) what they look at.
// Without a lookAt they turn to face the player's starting spot.
public struct CastSpot
{
    public string name;      // the person's name, e.g. SchoolPeople.Gopal or PartyPeople.Dadi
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

// Builds one person by name, standing at a spot and facing another; rightPalm = centre of their right hand
public delegate SuspectNPC PersonMaker(string name, Vector3 position, Vector3 lookAt, out Vector3 rightPalm);

// CastPuzzle is the base of puzzles that choose their OWN four suspects from a bigger group of
// characters (the school and the birthday party), say where each one stands, and where the player starts.
// The voice and drawing helpers come from PlacePuzzle.
public abstract class CastPuzzle : PlacePuzzle
{
    // The four people in this puzzle and where they stand (the answer buttons list them in this order)
    public abstract CastSpot[] Cast { get; }

    // Where the player starts, and which way they look (degrees: 0 = north, 90 = east, -90 = west, 180 = south)
    public abstract Vector3 PlayerStart { get; }
    public virtual float PlayerFacing => 0f;

    // One of this puzzle's people, by name
    protected static SuspectNPC Person(PuzzleScene scene, string name) => scene.people[name];

    // The centre of a person's right hand, in their body space
    protected static Vector3 RightPalm(PuzzleScene scene, string name) => scene.rightPalms[name];

    // A clickable clue area attached to a person (moves with them), e.g. on their hands or shoes
    protected static Transform ClueOnPerson(PuzzleScene scene, string name, string clueName, Vector3 localPosition, Vector3 size)
    {
        return ClueBuilder.MakeClueArea(clueName, Person(scene, name).transform, localPosition, size, Vector3.zero);
    }

    // Put the puzzle's people in the place and the player at the start (used by the place builders).
    // Returns the PuzzleScene the puzzle's Build() gets.
    public PuzzleScene PlaceCastAndPlayer(GameManager game, PersonMaker makePerson)
    {
        PuzzleScene scene = new PuzzleScene { game = game };
        List<SuspectNPC> suspects = new List<SuspectNPC>();
        foreach (CastSpot spot in Cast)
        {
            Vector3 lookAt = spot.hasLookAt ? spot.lookAt : PlayerStart;
            SuspectNPC person = makePerson(spot.name, spot.position, lookAt, out Vector3 rightPalm);
            scene.people[spot.name] = person;
            scene.rightPalms[spot.name] = rightPalm;
            suspects.Add(person);
        }
        game.Suspects = suspects.ToArray();
        game.Player = PeopleBuilder.BuildPlayer(PlayerStart, PlayerFacing);
        return scene;
    }
}

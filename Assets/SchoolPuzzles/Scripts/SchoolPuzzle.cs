using UnityEngine;

// SchoolPuzzle is the base of every "School Day Secrets" puzzle. Unlike the kitchen and the garden,
// each school puzzle chooses its own four suspects (from the seven school characters) and where
// they stand, and where the player starts (see CastPuzzle). The voice and drawing helpers come from PlacePuzzle.
public abstract class SchoolPuzzle : CastPuzzle
{
    // Unless a puzzle says otherwise, the player starts on the veranda, looking east along it
    public override Vector3 PlayerStart => SchoolBuilder.VerandaStart;
    public override float PlayerFacing => 90f;

}

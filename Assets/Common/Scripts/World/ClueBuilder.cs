using UnityEngine;

// ClueBuilder has small helpers that any puzzle can use to make its clues.
// A clue is usually an empty "clickable area" (a BoxCollider) with the clue's
// visible pieces inside it, plus a ClueObject script that holds its text and hint.
public static class ClueBuilder
{
    // Create an empty object with a BoxCollider used as the clue's "clickable area".
    // Make the area bigger than small clue pieces (and let it poke out in front of a
    // person's body collider), so the player can easily aim at it.
    //   position   = where the clue sits, in the parent's space (parent can be null for the room)
    //   areaSize   = size of the clickable box
    //   areaOffset = how far the box's centre is moved from the clue's position
    public static Transform MakeClueArea(string name, Transform parent, Vector3 position, Vector3 areaSize, Vector3 areaOffset)
    {
        Transform area = new GameObject(name).transform;
        area.SetParent(parent, false);
        area.localPosition = position;

        BoxCollider box = area.gameObject.AddComponent<BoxCollider>();
        box.size = areaSize;
        box.center = areaOffset;
        return area;
    }

    // Turn an object into a clue.
    //   text = what the player reads when they inspect it
    //   hint = where to look, shown in the Hints panel if the player gets stuck
    public static ClueObject AddClue(GameObject target, string text, string hint)
    {
        ClueObject clue = target.AddComponent<ClueObject>(); // this also registers it with the GameManager
        clue.clueText = text;
        clue.hintText = hint;
        return clue;
    }
}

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

    // Make a long trail on the floor (footprints, drips, crumbs...) clickable ALL the way along, not just in one spot.
    // A thin, flat click area is laid along each leg of the trail (from path[0] to path[1], path[1] to path[2]...),
    // as children of the clue, so clicking any footprint or drip anywhere on the trail finds the clue.
    //   width  = how wide the click strip is (a little wider than the trail, so it's easy to hit)
    public static void CoverTrail(Transform clue, Vector3[] path, float width)
    {
        const float StripHeight = 0.2f;   // low and flat, so the player can still walk over the trail
        for (int i = 0; i + 1 < path.Length; i++)
        {
            Vector3 a = new Vector3(path[i].x, 0f, path[i].z), b = new Vector3(path[i + 1].x, 0f, path[i + 1].z);
            Vector3 along = b - a;
            if (along.sqrMagnitude < 0.0001f) continue;
            Transform strip = new GameObject("Trail Click Area").transform;
            strip.SetParent(clue, false);
            strip.SetPositionAndRotation((a + b) / 2f + new Vector3(0f, path[i].y + StripHeight / 2f, 0f), Quaternion.LookRotation(along));
            strip.gameObject.AddComponent<BoxCollider>().size = new Vector3(width, StripHeight, along.magnitude + width / 2f);
        }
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

using UnityEngine;

// ClueSparkle: the middle step of the hints ("make the next clue sparkle"). Little bursts of golden sparkles
// keep popping out of one clue, so the player can see WHERE it is but still has to walk there and find it.
// It follows the clue (a clue on a person moves with them) and stops by itself once the clue is found.
public class ClueSparkle : MonoBehaviour
{
    const float SecondsBetweenBursts = 0.7f;

    ClueObject clue;
    float nextBurst;

    // The one sparkling now (only one clue sparkles at a time)
    static ClueSparkle current;

    // Start sparkling at a clue (any older sparkle is stopped first)
    public static void Begin(ClueObject clue)
    {
        if (current != null) Destroy(current.gameObject);
        GameObject sparkle = new GameObject("Clue Sparkle");
        current = sparkle.AddComponent<ClueSparkle>();
        current.clue = clue;
    }

    // The middle of a clue in the world: the middle of its clickable box (or of what it looks like)
    public static Vector3 CentreOf(ClueObject clue)
    {
        Collider box = clue.GetComponent<Collider>();
        if (box != null && box.enabled) return box.bounds.center;
        Renderer look = clue.GetComponentInChildren<Renderer>();
        return look != null ? look.bounds.center : clue.transform.position;
    }

    // Every frame: a new burst now and then, only while the player is exploring
    void Update()
    {
        if (clue == null || clue.IsFound) { Destroy(gameObject); return; }
        GameManager game = GameManager.Instance;
        if (game == null || game.State != GameState.Playing || Time.time < nextBurst) return;
        nextBurst = Time.time + SecondsBetweenBursts;
        SparkleBurst.Spawn(CentreOf(clue));
    }
}

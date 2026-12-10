using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// WalkPaths lets a tap-to-walk go AROUND furniture instead of stopping at it (phones only).
// When a puzzle's place has been built, the walkable floor is worked out from the colliders in the scene (a "nav mesh",
// made in code, so nothing is added to the app). A tap then asks for a route: a list of corners to walk through.
// If no route can be found, the walk simply goes in a straight line, as before.
public static class WalkPaths
{
    const float SnapToFloor = 1.5f;      // how far from a point to look for walkable floor (metres)
    const float SnapTarget = 2.5f;       // a tapped person or thing stands on (or above) the floor: look a bit further

    static NavMeshDataInstance instance;
    static NavMeshData data;
    static readonly NavMeshPath path = new NavMeshPath();

    static AsyncOperation building;

    public static bool Ready => data != null && instance.valid && (building == null || building.isDone);

    // Work out the walkable floor for this place. body = the player (its size decides how close to things it can walk).
    public static void Build(CharacterController body)
    {
        Clear();

        // Everything solid in the scene, except the player themselves and see-through trigger boxes
        List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
        Bounds area = new Bounds(body.transform.position, Vector3.one);
        bool any = false;
        foreach (Collider c in Object.FindObjectsByType<Collider>())
        {
            if (c.isTrigger || !c.enabled || c.transform.IsChildOf(body.transform)) continue;
            area.Encapsulate(c.bounds);
            any = true;
        }
        if (!any) return;
        area.Expand(2f);

        NavMeshBuilder.CollectSources(area, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), sources);
        sources.RemoveAll(s => s.component == null
                                || s.component.transform.IsChildOf(body.transform)
                                || (s.component is Collider col && col.isTrigger));

        // The player's size: how wide and tall they are, how high a step they can climb
        NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
        settings.agentRadius = Mathf.Max(0.2f, body.radius);
        settings.agentHeight = Mathf.Max(1f, body.height);
        settings.agentClimb = Mathf.Max(0.1f, body.stepOffset);
        settings.agentSlope = body.slopeLimit;

        // Worked out in the background, so a big place (the beach) doesn't make a slow phone stop for a moment.
        // Until it is ready, a tap walks in a straight line.
        data = new NavMeshData(settings.agentTypeID);
        instance = NavMesh.AddNavMeshData(data);
        building = NavMeshBuilder.UpdateNavMeshDataAsync(data, settings, sources, area);
    }

    // Forget the walkable floor (when the scene is reloaded for another puzzle)
    public static void Clear()
    {
        if (instance.valid) instance.Remove();
        instance = default;
        data = null;
        building = null;
    }

    // A route from "from" to (near) "to": the corners to walk through, the last one at the end.
    // False = no route (walk in a straight line instead).
    public static bool TryRoute(Vector3 from, Vector3 to, List<Vector3> corners)
    {
        corners.Clear();
        if (!Ready) return false;
        if (!NavMesh.SamplePosition(from, out NavMeshHit start, SnapToFloor, NavMesh.AllAreas)) return false;
        // Look for the floor under the tapped point (a thing on a table or a wall: the floor next to it). If it can't be
        // reached (on top of a table), the route ends at the nearest spot that can.
        Vector3 floorUnder = new Vector3(to.x, start.position.y, to.z);
        if (!NavMesh.SamplePosition(floorUnder, out NavMeshHit end, SnapTarget, NavMesh.AllAreas)) return false;
        if (!NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path)) return false;
        if (path.status == NavMeshPathStatus.PathInvalid || path.corners.Length < 2) return false;
        for (int i = 1; i < path.corners.Length; i++) corners.Add(path.corners[i]); // the first corner is where we stand
        return true;
    }
}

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

        // A finer floor map than usual (6 squares across the player's half width, not 3): otherwise narrow gaps the
        // player does fit through (between the staff room's chairs and the wall) count as closed
        settings.overrideVoxelSize = true;
        settings.voxelSize = settings.agentRadius / 6f;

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
    // toIsFloor = "to" is a spot on the floor itself, maybe higher or lower than the player (the sand below the pier):
    // look for the floor right there, not at the player's own height
    public static bool TryRoute(Vector3 from, Vector3 to, List<Vector3> corners, bool toIsFloor = false)
    {
        corners.Clear();
        if (!Ready) return false;
        if (!NavMesh.SamplePosition(from, out NavMeshHit start, SnapToFloor, NavMesh.AllAreas)) return false;
        // Look for the floor under the tapped point (a thing on a table or a wall: the floor next to it). If it can't be
        // reached (on top of a table), the route ends at the nearest spot that can.
        Vector3 floorUnder = toIsFloor ? to : new Vector3(to.x, start.position.y, to.z);
        if (!NavMesh.SamplePosition(floorUnder, out NavMeshHit end, SnapTarget, NavMesh.AllAreas)) return false;
        if (!NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path)) return false;
        if (path.status == NavMeshPathStatus.PathInvalid || path.corners.Length < 2) return false;
        for (int i = 1; i < path.corners.Length; i++) corners.Add(path.corners[i]); // the first corner is where we stand
        return true;
    }

    // Can the player walk all the way from "from" to this spot on the floor? (False while the floor isn't worked out yet)
    public static bool CanReachFloor(Vector3 from, Vector3 floorSpot)
    {
        if (!Ready) return false;
        if (!NavMesh.SamplePosition(from, out NavMeshHit start, SnapToFloor, NavMesh.AllAreas)) return false;
        if (!NavMesh.SamplePosition(floorSpot, out NavMeshHit end, 0.5f, NavMesh.AllAreas)) return false;
        return NavMesh.CalculatePath(start.position, end.position, NavMesh.AllAreas, path)
               && path.status == NavMeshPathStatus.PathComplete;
    }

    // ---------- A route to a thing the player must be able to SEE at the end ----------
    // The nearest floor to a thing can be on the other side of a wall (the next room!). So the route to a thing ends
    // where nothing is in the way of looking at it, if there is such a spot.
    const float EyeHeight = 1.6f;
    const float NearThing = 0.1f;        // something this close to the thing is what it lies on or in: not in the way
    const float FirstRing = 0.5f, RingStep = 0.4f, LastRing = 2.9f; // look for a spot in rings round the thing
    const int SpotsPerRing = 16;
    const float SnapSpot = 0.25f;

    // Like TryRoute, but to a place from where "thing" can be seen (or the same route as TryRoute if there is none)
    public static bool TryRouteToSee(Vector3 from, Vector3 to, Vector3 thing, List<Vector3> corners)
    {
        bool found = TryRoute(from, to, corners);
        if (!found || CanSee(corners[corners.Count - 1], thing)) return found;

        if (!NavMesh.SamplePosition(from, out NavMeshHit start, SnapToFloor, NavMesh.AllAreas)) return found;
        for (float ring = FirstRing; ring <= LastRing; ring += RingStep)
            for (int i = 0; i < SpotsPerRing; i++)
            {
                float angle = i * Mathf.PI * 2f / SpotsPerRing;
                Vector3 spot = new Vector3(thing.x + Mathf.Cos(angle) * ring, start.position.y, thing.z + Mathf.Sin(angle) * ring);
                if (!NavMesh.SamplePosition(spot, out NavMeshHit floor, SnapSpot, NavMesh.AllAreas)) continue;
                if (!CanSee(floor.position, thing)) continue;
                if (!NavMesh.CalculatePath(start.position, floor.position, NavMesh.AllAreas, path)) continue;
                if (path.status != NavMeshPathStatus.PathComplete || path.corners.Length < 2) continue;
                corners.Clear();
                for (int k = 1; k < path.corners.Length; k++) corners.Add(path.corners[k]);
                return true;
            }
        return found;
    }

    // Can someone standing here look at this point, with no wall or furniture in the way? (People and clues don't count)
    static readonly RaycastHit[] inTheWay = new RaycastHit[16];
    public static bool CanSee(Vector3 feet, Vector3 point)
    {
        Vector3 eye = feet + Vector3.up * EyeHeight;
        Vector3 look = point - eye;
        int count = Physics.RaycastNonAlloc(eye, look.normalized, inTheWay, look.magnitude, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if ((inTheWay[i].point - point).sqrMagnitude < NearThing * NearThing) continue;
            if (inTheWay[i].collider.GetComponentInParent<Interactable>() != null) continue;
            if (inTheWay[i].collider is CharacterController) continue; // the player themselves
            return false;
        }
        return true;
    }
}

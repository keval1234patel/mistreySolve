using System.Collections.Generic;
using UnityEngine;

// PlantSculpture collects many small plant parts of the same colour (leaves, petals, stalks, seeds...)
// and joins them into one shape, so a whole plant is only a few objects and quick to draw on a phone.
// Used by StrawberryPlants, GardenPlants and PlacePlants.
public class PlantSculpture
{
    readonly List<Vector3> points = new List<Vector3>();
    readonly List<int> triangles = new List<int>();

    public bool IsEmpty => points.Count == 0;

    // Turn everything collected into one object
    public GameObject Place(string name, Vector3 position, Color color, Transform parent, float smoothness)
    {
        return Shapes.MeshPart(name, ToMesh(name), position, color, parent, smoothness);
    }

    // Everything collected, as one mesh (for shapes that are used many times)
    public Mesh ToMesh(string name)
    {
        Mesh mesh = new Mesh { name = name };
        if (points.Count > 65000) mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.SetVertices(points);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // ================= Small helpers =================

    // The flat direction for an angle (0 = north, 90 = east)
    public static Vector3 Direction(float angle) => Quaternion.Euler(0f, angle, 0f) * Vector3.forward;

    // Points along a smooth curve from start to end that bends towards "pull"
    public static Vector3[] Arch(Vector3 start, Vector3 pull, Vector3 end)
    {
        Vector3[] curve = new Vector3[10];
        for (int i = 0; i < curve.Length; i++)
        {
            float t = i / (float)(curve.Length - 1);
            curve[i] = Vector3.Lerp(Vector3.Lerp(start, pull, t), Vector3.Lerp(pull, end, t), t);
        }
        return curve;
    }

    // ================= Leaves, petals and stalks =================

    // One toothed leaflet growing along the facing's forward direction. It is folded a little along
    // its middle and bends down at the tip.
    public void AddLeaflet(Vector3 start, Quaternion facing, float length, float halfWidth)
    {
        const int Rows = 15; // every other row is the tip of a tooth
        Vector3[][] rows = new Vector3[Rows][];
        for (int r = 0; r < Rows; r++)
        {
            float t = r / (float)(Rows - 1);
            // Narrow at the stalk, widest past the middle, rounded at the end
            float half = halfWidth * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(t, 1.25f) * 0.97f + 0.02f), 0.75f);
            bool tooth = r % 2 == 1;
            float edge = half * (tooth ? 1.08f : 0.86f);
            float forward = t * length;
            float bend = -length * 0.22f * t * t;
            rows[r] = new[]
            {
                new Vector3(-edge, bend + half * 0.3f, forward + (tooth ? length * 0.025f : 0f)),
                new Vector3(-half * 0.5f, bend + half * 0.28f, forward),
                new Vector3(0f, bend, forward),
                new Vector3(half * 0.5f, bend + half * 0.28f, forward),
                new Vector3(edge, bend + half * 0.3f, forward + (tooth ? length * 0.025f : 0f)),
            };
        }
        AddSheet(rows, start, facing);
    }

    // One smooth petal (round end) or cap leaf (pointed end, curling up)
    public void AddPetal(Vector3 start, Quaternion facing, float length, float halfWidth, bool pointed)
    {
        const int Rows = 6;
        Vector3[][] rows = new Vector3[Rows][];
        for (int r = 0; r < Rows; r++)
        {
            float t = r / (float)(Rows - 1);
            float half = pointed
                ? halfWidth * Mathf.Sqrt(Mathf.Max(0f, 1f - t)) * (0.75f + t * 0.5f)
                : halfWidth * Mathf.Pow(Mathf.Sin(Mathf.PI * (0.06f + t * 0.88f)), 0.6f);
            float bend = pointed ? length * (-0.75f * t + 0.75f * t * t) : length * 0.12f * t * t;
            rows[r] = new[]
            {
                new Vector3(-half, bend, t * length),
                new Vector3(0f, bend + halfWidth * 0.15f, t * length),
                new Vector3(half, bend, t * length),
            };
        }
        AddSheet(rows, start, facing);
    }

    // A thin sheet that can be seen from both sides
    void AddSheet(Vector3[][] rows, Vector3 start, Quaternion facing)
    {
        int across = rows[0].Length;
        for (int side = 0; side < 2; side++)
        {
            int first = points.Count;
            foreach (Vector3[] row in rows)
                foreach (Vector3 point in row) points.Add(start + facing * point);
            for (int r = 0; r < rows.Length - 1; r++)
                for (int i = 0; i < across - 1; i++)
                {
                    int a = first + r * across + i, b = a + 1, c = a + across, d = c + 1;
                    if (side == 0) triangles.AddRange(new[] { a, c, b, b, c, d });
                    else triangles.AddRange(new[] { a, b, c, b, d, c });
                }
        }
    }

    // A thin round stalk through the points
    public void AddTube(Vector3[] path, float startRadius, float endRadius, int sides = 5)
    {
        int first = points.Count;
        for (int i = 0; i < path.Length; i++)
        {
            Vector3 along = path[Mathf.Min(i + 1, path.Length - 1)] - path[Mathf.Max(i - 1, 0)];
            Quaternion frame = Quaternion.FromToRotation(Vector3.up, along);
            float radius = Mathf.Lerp(startRadius, endRadius, i / (float)(path.Length - 1));
            for (int s = 0; s < sides; s++) points.Add(path[i] + frame * Direction(s * 360f / sides) * radius);
        }
        JoinRings(first, path.Length, sides);
    }

    // A round shape like a berry: a ring of points at each height along "axis"
    public void AddTurned(Vector3 start, Vector3 axis, float[] heights, float[] widths)
    {
        const int Sides = 14;
        Quaternion frame = Quaternion.FromToRotation(Vector3.up, axis);
        int first = points.Count;
        for (int i = 0; i < heights.Length; i++)
            for (int s = 0; s < Sides; s++)
                points.Add(start + axis * heights[i] + frame * Direction(s * 360f / Sides) * widths[i]);
        JoinRings(first, heights.Length, Sides);
    }

    // Half a ball, with its round side towards "up"
    public void AddDome(Vector3 start, Vector3 up, float radius, float height)
    {
        float[] heights = new float[4], widths = new float[4];
        for (int i = 0; i < heights.Length; i++)
        {
            float angle = i / (float)(heights.Length - 1) * Mathf.PI * 0.5f;
            heights[i] = Mathf.Sin(angle) * height;
            widths[i] = Mathf.Cos(angle) * radius;
        }
        AddTurned(start, up, heights, widths);
    }

    // A tiny pointed seed standing out of the berry's skin
    public void AddSeed(Vector3 spot, Vector3 outward, Vector3 along, float size)
    {
        Vector3 across = Vector3.Cross(outward, along).normalized;
        int first = points.Count;
        points.Add(spot + outward * size * 0.45f);
        points.Add(spot - along * size);
        points.Add(spot + across * size * 0.6f);
        points.Add(spot + along * size);
        points.Add(spot - across * size * 0.6f);
        for (int i = 0; i < 4; i++) triangles.AddRange(new[] { first, first + 1 + (i + 1) % 4, first + 1 + i });
    }

    // Join rings of points into a round surface facing outwards
    void JoinRings(int first, int rings, int sides)
    {
        for (int r = 0; r < rings - 1; r++)
            for (int s = 0; s < sides; s++)
            {
                int a = first + r * sides + s, b = first + r * sides + (s + 1) % sides, c = a + sides, d = b + sides;
                triangles.AddRange(new[] { a, b, c, b, d, c });
            }
    }

    // A long leaf or petal that curves as it grows. It starts tilted up by "startTilt" degrees and ends at "endTilt".
    //   widest  = where it is widest (0 = at the start, 1 = at the tip)
    //   tip     = how wide the very end is, compared with the widest part (0 = pointed)
    //   cup     = how much the sides curl up (negative = down)
    //   ruffle  = how wavy the edge is (0 = smooth), like a lettuce leaf
    public void AddCurvedLeaf(Vector3 start, float angle, float startTilt, float endTilt, float length, float halfWidth,
        float widest, float tip, float cup, float ruffle = 0f, int rowCount = 7, int across = 3, float waveStart = 0f)
    {
        Vector3[][] rows = new Vector3[rowCount][];
        Vector3 middle = Vector3.zero;
        for (int r = 0; r < rowCount; r++)
        {
            float t = r / (float)(rowCount - 1);
            float tilt = Mathf.Lerp(startTilt, endTilt, t) * Mathf.Deg2Rad;
            if (r > 0) middle += new Vector3(0f, Mathf.Sin(tilt), Mathf.Cos(tilt)) * (length / (rowCount - 1));
            Vector3 normal = new Vector3(0f, Mathf.Cos(tilt), -Mathf.Sin(tilt));

            // The outline: grows to its widest point, then narrows towards the tip
            float shape = t < widest
                ? Mathf.Lerp(0.3f, 1f, Mathf.Sin(t / widest * Mathf.PI * 0.5f))
                : Mathf.Lerp(tip, 1f, Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((t - widest) / (1f - widest), 2f))));
            float half = halfWidth * shape;

            rows[r] = new Vector3[across];
            for (int i = 0; i < across; i++)
            {
                float u = i / (float)(across - 1) * 2f - 1f; // -1 = left edge, 1 = right edge
                float wave = Mathf.Sin(waveStart + t * 11f + u * 2f) * ruffle * u * u + Mathf.Sin(waveStart * 2f + u * 6f) * ruffle * t * t * t;
                rows[r][i] = middle + new Vector3(u * half, 0f, 0f) + normal * (cup * half * u * u + wave * halfWidth);
            }
        }
        AddSheet(rows, start, Quaternion.Euler(0f, angle, 0f));
    }

    // A broad leaf with five rounded lobes and a notch where the stalk joins, like a pumpkin or ivy leaf.
    // It lies in the facing's flat plane, with its tip pointing forward.
    //   lobes = how deep the lobes are, droop = how far the edge hangs down (as a part of the size)
    public void AddLobedLeaf(Vector3 centre, Quaternion facing, float radius, float lobes, float droop, int pointsRound = 30, bool bothSides = true)
    {
        const int Rings = 3;
        for (int side = 0; side < (bothSides ? 2 : 1); side++)
        {
            int first = points.Count;
            points.Add(centre);
            for (int ring = 1; ring <= Rings; ring++)
                for (int p = 0; p < pointsRound; p++)
                    points.Add(centre + facing * LobedPoint(p * 360f / pointsRound, ring / (float)Rings, radius, lobes, droop, p % 2 == 0));

            for (int p = 0; p < pointsRound; p++)
            {
                int next = (p + 1) % pointsRound;
                AddTriangle(first, first + 1 + p, first + 1 + next, side == 1);
                for (int ring = 0; ring < Rings - 1; ring++)
                {
                    int a = first + 1 + ring * pointsRound + p, b = first + 1 + ring * pointsRound + next;
                    AddTriangle(a, a + pointsRound, b, side == 1);
                    AddTriangle(b, a + pointsRound, b + pointsRound, side == 1);
                }
            }
        }
    }

    // Pale veins on a lobed leaf (use the same numbers as for the leaf): one along every lobe
    public void AddLobedVeins(Vector3 centre, Quaternion facing, float radius, float lobes, float droop, float thickness)
    {
        for (int lobe = -2; lobe <= 2; lobe++)
        {
            Vector3[] path = new Vector3[4];
            for (int i = 0; i < path.Length; i++)
                path[i] = centre + facing * (LobedPoint(lobe * 72f, i / 3f * 0.85f, radius, lobes, droop, false) + Vector3.up * thickness * 0.3f);
            AddTube(path, thickness, thickness * 0.3f);
        }
    }

    // One point of a lobed leaf: angle = direction from the tip, along = 0 (middle) to 1 (edge)
    static Vector3 LobedPoint(float angle, float along, float radius, float lobes, float droop, bool tooth)
    {
        float lobe = Mathf.Cos(angle * 5f * Mathf.Deg2Rad);                  // 1 in the middle of a lobe, -1 between two
        float fromBack = (180f - Mathf.Abs(Mathf.DeltaAngle(0f, angle))) / 24f;
        float notch = 1f - 0.6f * Mathf.Exp(-fromBack * fromBack);           // the gap where the stalk joins
        float reach = radius * along * (1f + lobes * lobe * along) * notch * (tooth && along > 0.95f ? 1.05f : 1f);
        float height = radius * (0.1f * Mathf.Sin(along * Mathf.PI) - droop * along * along - 0.07f * lobe * along);
        return PlantSculpture.Direction(angle) * reach + Vector3.up * height;
    }

    // A flat round lily pad with a narrow slit and a slightly raised edge
    public void AddLilyPad(Vector3 centre, float radius, float turn)
    {
        const int Points = 28;
        const float Slit = 16f; // half the width of the slit, in degrees
        int first = points.Count;
        points.Add(centre);
        for (int p = 0; p <= Points; p++)
        {
            Vector3 out1 = Direction(turn + Slit + p * (360f - 2f * Slit) / Points);
            points.Add(centre + out1 * radius * 0.88f);
            points.Add(centre + out1 * radius + Vector3.up * radius * 0.05f);
        }
        for (int p = 0; p < Points; p++)
        {
            int a = first + 1 + p * 2;
            AddTriangle(first, a, a + 2, false);
            AddTriangle(a, a + 1, a + 2, false);
            AddTriangle(a + 2, a + 1, a + 3, false);
        }
    }

    // A thin blade of grass: wide at the bottom, pointed at the top, bending over towards "angle"
    public void AddBlade(Vector3 bottom, float angle, float height, float halfWidth, float bend)
    {
        const int Rows = 4;
        Vector3[][] rows = new Vector3[Rows][];
        for (int r = 0; r < Rows; r++)
        {
            float t = r / (float)(Rows - 1);
            float half = halfWidth * (1f - t * t * 0.95f);
            float along = bend * t * t;
            rows[r] = new[] { new Vector3(-half, height * t, along), new Vector3(half, height * t, along) };
        }
        AddSheet(rows, bottom, Quaternion.Euler(0f, angle, 0f));
    }

    // One small folded leaf, pointing along the facing's forward direction (for hedges). Seen from above only.
    public void AddDiamondLeaf(Vector3 start, Quaternion facing, float length)
    {
        int first = points.Count;
        points.Add(start);
        points.Add(start + facing * new Vector3(-0.3f, 0.1f, 0.45f) * length);
        points.Add(start + facing * Vector3.forward * length);
        points.Add(start + facing * new Vector3(0.3f, 0.1f, 0.45f) * length);
        AddTriangle(first, first + 1, first + 2, false);
        AddTriangle(first, first + 2, first + 3, false);
    }

    // One flower: a ring of petals and a round middle
    public static void AddFlower(PlantSculpture petals, PlantSculpture middles, Vector3 position, Vector3 up, int petalCount, float petalLength, float petalHalfWidth)
    {
        Quaternion frame = Quaternion.FromToRotation(Vector3.up, up);
        for (int i = 0; i < petalCount; i++)
            petals.AddPetal(position, frame * Quaternion.Euler(-12f, i * 360f / petalCount, 0f), petalLength, petalHalfWidth, false);
        middles.AddDome(position + up * 0.001f, up, petalLength * 0.36f, petalLength * 0.3f);
    }

    // One triangle, or its other side
    void AddTriangle(int a, int b, int c, bool flip)
    {
        triangles.Add(a);
        triangles.Add(flip ? c : b);
        triangles.Add(flip ? b : c);
    }
}

using System.Collections.Generic;
using UnityEngine;

// CakeBuilder makes realistic-looking chocolate cake out of layers:
// sponge, cream filling, sponge, shiny frosting, with cream swirls and strawberries on top.
// Unity has no "half cylinder" shape, so we build that mesh ourselves (CreateSectorMesh).
public static class CakeBuilder
{
    // ---------- Cake colours ----------
    static readonly Color SpongeColor = new Color(0.33f, 0.17f, 0.08f);    // chocolate sponge
    static readonly Color FillingColor = new Color(0.96f, 0.87f, 0.72f);   // vanilla cream filling
    static readonly Color FrostingColor = new Color(0.2f, 0.09f, 0.03f);   // dark chocolate frosting
    static readonly Color CreamColor = new Color(0.99f, 0.96f, 0.9f);      // whipped cream swirls
    static readonly Color StrawberryColor = new Color(0.85f, 0.08f, 0.15f);
    static readonly Color LeafColor = new Color(0.2f, 0.6f, 0.2f);
    static readonly Color PlateColor = new Color(0.97f, 0.97f, 0.97f);
    static readonly Color SilverColor = new Color(0.8f, 0.82f, 0.85f);

    // Shininess values: frosting is glossy, sponge is dry
    const float FrostingShine = 0.75f;
    const float SpongeShine = 0.05f;

    // The curved edge of the cake is drawn with one flat piece per this many degrees
    const float DegreesPerSegment = 6f;

    // ================= Whole scenes =================

    // The half-eaten cake on a cake stand, plus a knife and crumbs. tableTop = centre of the table surface.
    public static void BuildTableCake(Vector3 tableTop)
    {
        GameObject root = new GameObject("Half-Eaten Chocolate Cake");
        root.transform.position = tableTop;
        Transform t = root.transform;

        // Cake stand: base, short stem and a wide plate
        Shapes.Part(PrimitiveType.Cylinder, "Stand Base", new Vector3(0f, 0.006f, 0f), new Vector3(0.2f, 0.006f, 0.2f), PlateColor, t, true, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Stand Stem", new Vector3(0f, 0.05f, 0f), new Vector3(0.06f, 0.04f, 0.06f), PlateColor, t, false, 0.8f);
        Shapes.Part(PrimitiveType.Cylinder, "Stand Plate", new Vector3(0f, 0.095f, 0f), new Vector3(0.52f, 0.006f, 0.52f), PlateColor, t, true, 0.8f);

        // Only the back half is left (angles -90 to 90 = the half pointing away from the player),
        // so the cut face with its layers looks toward the player's starting spot
        const float CakeRadius = 0.2f;
        float topY = BuildLayers(t, new Vector3(0f, 0.101f, 0f), CakeRadius, -90f, 180f);

        DecorateTop(t, CakeRadius, topY, -90f, 180f, 7);

        // A few crumbs left on the stand plate where the missing half used to be
        for (int i = 0; i < 6; i++)
        {
            Vector3 pos = new Vector3(-0.12f + i * 0.05f, 0.105f, -0.06f - (i % 3) * 0.04f);
            Shapes.Part(PrimitiveType.Cube, "Crumb", pos, Vector3.one * (0.012f + (i % 2) * 0.006f), SpongeColor,
                new Vector3(0f, i * 40f, 0f), t, false, SpongeShine);
        }

        // A cake knife with a chocolate smear lying beside the stand
        Shapes.Part(PrimitiveType.Cube, "Knife Blade", new Vector3(0.36f, 0.004f, -0.12f), new Vector3(0.03f, 0.004f, 0.2f), SilverColor, new Vector3(0f, 20f, 0f), t, false, 0.9f);
        Shapes.Part(PrimitiveType.Cube, "Knife Handle", new Vector3(0.4f, 0.008f, -0.25f), new Vector3(0.035f, 0.015f, 0.1f), Color.black, new Vector3(0f, 20f, 0f), t, false);
        Shapes.Part(PrimitiveType.Cube, "Knife Smear", new Vector3(0.355f, 0.007f, -0.09f), new Vector3(0.025f, 0.002f, 0.08f), FrostingColor, new Vector3(0f, 20f, 0f), t, false, FrostingShine);
    }

    // ================= Cake pieces =================

    // Stack the four cake layers and return the height of the top
    static float BuildLayers(Transform parent, Vector3 bottom, float radius, float startDeg, float sweepDeg)
    {
        float y = bottom.y;
        y = AddLayer(parent, "Sponge (bottom)", bottom, y, radius, radius * 0.25f, SpongeColor, SpongeShine, startDeg, sweepDeg);
        y = AddLayer(parent, "Cream Filling", bottom, y, radius, radius * 0.07f, FillingColor, 0.3f, startDeg, sweepDeg);
        y = AddLayer(parent, "Sponge (top)", bottom, y, radius, radius * 0.25f, SpongeColor, SpongeShine, startDeg, sweepDeg);
        y = AddLayer(parent, "Frosting", bottom, y, radius * 1.03f, radius * 0.08f, FrostingColor, FrostingShine, startDeg, sweepDeg);

        // Chocolate drips running down the curved side
        int drips = Mathf.Max(1, Mathf.RoundToInt(sweepDeg / 20f));
        for (int i = 0; i < drips; i++)
        {
            float angle = startDeg + sweepDeg * (i + 0.5f) / drips;
            Vector3 dir = Direction(angle);
            float length = radius * (0.25f + 0.15f * (i % 2));
            Vector3 pos = new Vector3(bottom.x, y - length * 0.5f, bottom.z) + dir * radius * 1.0f;
            Shapes.Part(PrimitiveType.Sphere, "Drip", pos, new Vector3(radius * 0.12f, length, radius * 0.12f), FrostingColor, parent, false, FrostingShine);
        }
        return y;
    }

    // Add one layer and return the height where the next layer starts
    static float AddLayer(Transform parent, string name, Vector3 bottom, float y, float radius, float height,
        Color color, float shine, float startDeg, float sweepDeg)
    {
        Mesh mesh = CreateSectorMesh(radius, height, startDeg, sweepDeg);
        Shapes.MeshPart(name, mesh, new Vector3(bottom.x, y, bottom.z), color, parent, shine);
        return y + height;
    }

    // Cream swirls around the edge of the top, with a strawberry on every other swirl
    static void DecorateTop(Transform parent, float radius, float topY, float startDeg, float sweepDeg, int swirlCount)
    {
        float swirlSize = radius * 0.2f;
        for (int i = 0; i < swirlCount; i++)
        {
            float angle = startDeg + sweepDeg * (i + 0.5f) / swirlCount;
            Vector3 pos = Direction(angle) * radius * 0.78f + Vector3.up * topY;

            // A swirl = a big cream blob with a smaller blob on top
            Shapes.Part(PrimitiveType.Sphere, "Cream Swirl", pos + Vector3.up * swirlSize * 0.3f, new Vector3(swirlSize, swirlSize * 0.7f, swirlSize), CreamColor, parent, false, 0.3f);
            Shapes.Part(PrimitiveType.Sphere, "Cream Tip", pos + Vector3.up * swirlSize * 0.65f, Vector3.one * swirlSize * 0.55f, CreamColor, parent, false, 0.3f);

            if (i % 2 == 0)
            {
                Vector3 berryPos = pos + Vector3.up * swirlSize * 1.05f;
                Shapes.Part(PrimitiveType.Sphere, "Strawberry", berryPos, new Vector3(swirlSize * 0.7f, swirlSize * 0.85f, swirlSize * 0.7f), StrawberryColor, parent, false, 0.6f);
                Shapes.Part(PrimitiveType.Sphere, "Strawberry Leaf", berryPos + Vector3.up * swirlSize * 0.4f, new Vector3(swirlSize * 0.5f, swirlSize * 0.12f, swirlSize * 0.5f), LeafColor, parent, false);
            }
        }

        // Chocolate shavings sprinkled in the middle of the top
        int shavings = Mathf.Max(3, swirlCount * 2);
        for (int i = 0; i < shavings; i++)
        {
            float angle = startDeg + sweepDeg * (i + 0.5f) / shavings;
            float distance = radius * (0.2f + 0.35f * ((i * 7) % 5) / 5f); // spread them out without randomness
            Vector3 pos = Direction(angle) * distance + Vector3.up * (topY + 0.002f);
            Shapes.Part(PrimitiveType.Cube, "Shaving", pos, new Vector3(radius * 0.08f, radius * 0.02f, radius * 0.03f), SpongeColor * 0.6f,
                new Vector3(0f, i * 53f, 0f), parent, false, 0.4f);
        }
    }

    // A direction on the flat ground for an angle in degrees (0 = forward/+Z, 90 = right/+X)
    static Vector3 Direction(float degrees)
    {
        float r = degrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r));
    }

    // ================= Mesh building =================

    // Build a "piece of a cylinder": like a cake cut from the centre.
    // sweepDeg = 180 gives half a cake, 40 gives one slice. The flat cut faces are included.
    public static Mesh CreateSectorMesh(float radius, float height, float startDeg, float sweepDeg)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector3> normals = new List<Vector3>();
        List<int> triangles = new List<int>();

        int segments = Mathf.Max(3, Mathf.CeilToInt(sweepDeg / DegreesPerSegment));
        Vector3 up = Vector3.up * height;
        Vector3 bottomCentre = Vector3.zero;
        Vector3 topCentre = up;

        // Go around the curve one small segment at a time
        for (int i = 0; i < segments; i++)
        {
            Vector3 d0 = Direction(startDeg + sweepDeg * i / segments);
            Vector3 d1 = Direction(startDeg + sweepDeg * (i + 1) / segments);
            Vector3 b0 = d0 * radius, b1 = d1 * radius; // bottom edge points
            Vector3 t0 = b0 + up, t1 = b1 + up;           // top edge points

            AddTriangle(vertices, normals, triangles, topCentre, t0, t1, Vector3.up, Vector3.up, Vector3.up);             // top
            AddTriangle(vertices, normals, triangles, bottomCentre, b0, b1, Vector3.down, Vector3.down, Vector3.down);    // bottom
            AddTriangle(vertices, normals, triangles, b0, b1, t1, d0, d1, d1);                                            // curved side
            AddTriangle(vertices, normals, triangles, b0, t1, t0, d0, d1, d0);
        }

        // The two flat "cut" faces where the knife went through
        if (sweepDeg < 360f)
        {
            AddCutFace(vertices, normals, triangles, startDeg, radius, up, -1f);
            AddCutFace(vertices, normals, triangles, startDeg + sweepDeg, radius, up, 1f);
        }

        Mesh mesh = new Mesh { name = "Cake Sector" };
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    // One flat rectangle from the centre of the cake to its edge at the given angle.
    // side = -1 for the starting cut, +1 for the ending cut (decides which way it faces)
    static void AddCutFace(List<Vector3> v, List<Vector3> n, List<int> t, float angle, float radius, Vector3 up, float side)
    {
        Vector3 edge = Direction(angle) * radius;
        Vector3 normal = Direction(angle + 90f) * side; // points out of the cake, sideways from the cut
        AddTriangle(v, n, t, Vector3.zero, edge, edge + up, normal, normal, normal);
        AddTriangle(v, n, t, Vector3.zero, edge + up, up, normal, normal, normal);
    }

    // Add one triangle. Unity only draws the "front" of a triangle, so if the corners
    // are in the wrong order for the normal we were given, we swap two of them.
    static void AddTriangle(List<Vector3> v, List<Vector3> n, List<int> t,
        Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), na + nb + nc) < 0f)
        {
            (b, c) = (c, b);
            (nb, nc) = (nc, nb);
        }

        t.Add(v.Count); v.Add(a); n.Add(na);
        t.Add(v.Count); v.Add(b); n.Add(nb);
        t.Add(v.Count); v.Add(c); n.Add(nc);
    }
}

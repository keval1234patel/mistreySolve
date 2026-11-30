using UnityEngine;

// SmoothMesh makes smooth, rounded body shapes that Unity's basic shapes cannot: a tube that is
// wider in some places and narrower in others, like a real arm, leg or body.
// The shape is described by "rings" going up along Y: each ring has a height, a width (X) and a
// depth (Z), and can sit a little forward or back. The rings are joined into one smooth surface,
// with a flat lid on each end.
public static class SmoothMesh
{
    // One ring of the shape
    public struct Ring
    {
        public float y;        // height of the ring
        public float halfWidth; // half its size across (X)
        public float halfDepth; // half its size front to back (Z)
        public float forward;  // how far forward (+Z) its middle sits

        public Ring(float y, float halfWidth, float halfDepth, float forward = 0f)
        {
            this.y = y;
            this.halfWidth = halfWidth;
            this.halfDepth = halfDepth;
            this.forward = forward;
        }
    }

    // How many points go round each ring (more = rounder, but more work for the computer)
    const int PointsRound = 16;

    // Build a smooth tube through the rings (from the lowest to the highest)
    public static Mesh Loft(Ring[] rings)
    {
        int ringCount = rings.Length;
        int sideVertices = ringCount * (PointsRound + 1);            // +1: the seam point is repeated
        Vector3[] vertices = new Vector3[sideVertices + 2 * (PointsRound + 1)];
        Vector3[] normals = new Vector3[vertices.Length];
        Vector2[] uvs = new Vector2[vertices.Length];
        int[] triangles = new int[(ringCount - 1) * PointsRound * 6 + 2 * PointsRound * 3];

        // The side: points round every ring, with normals pointing straight out (so it looks smooth)
        for (int r = 0; r < ringCount; r++)
        {
            Ring ring = rings[r];
            for (int p = 0; p <= PointsRound; p++)
            {
                float angle = p * Mathf.PI * 2f / PointsRound;
                float cos = Mathf.Cos(angle), sin = Mathf.Sin(angle);
                int v = r * (PointsRound + 1) + p;
                vertices[v] = new Vector3(cos * ring.halfWidth, ring.y, ring.forward + sin * ring.halfDepth);
                normals[v] = new Vector3(cos / Mathf.Max(ring.halfWidth, 0.0001f), 0f, sin / Mathf.Max(ring.halfDepth, 0.0001f)).normalized;
                uvs[v] = new Vector2(p / (float)PointsRound, r / (float)(ringCount - 1));
            }
        }

        int t = 0;
        for (int r = 0; r < ringCount - 1; r++)
            for (int p = 0; p < PointsRound; p++)
            {
                int a = r * (PointsRound + 1) + p, b = a + 1, c = a + PointsRound + 1, d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }

        // Flat lids on the bottom and the top (usually hidden inside a joint)
        t = AddLid(rings[0], sideVertices, false, vertices, normals, uvs, triangles, t);
        AddLid(rings[ringCount - 1], sideVertices + PointsRound + 1, true, vertices, normals, uvs, triangles, t);

        Mesh mesh = new Mesh { name = "Smooth Shape" };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        mesh.RecalculateTangents(); // needed for the bumpy cloth texture
        return mesh;
    }

    // One flat lid: a middle point and the ring's edge points, joined like slices of a pie
    static int AddLid(Ring ring, int first, bool top, Vector3[] vertices, Vector3[] normals, Vector2[] uvs, int[] triangles, int t)
    {
        Vector3 up = top ? Vector3.up : Vector3.down;
        vertices[first] = new Vector3(0f, ring.y, ring.forward);
        normals[first] = up;
        uvs[first] = new Vector2(0.5f, 0.5f);
        for (int p = 0; p < PointsRound; p++)
        {
            float angle = p * Mathf.PI * 2f / PointsRound;
            int v = first + 1 + p;
            vertices[v] = new Vector3(Mathf.Cos(angle) * ring.halfWidth, ring.y, ring.forward + Mathf.Sin(angle) * ring.halfDepth);
            normals[v] = up;
            uvs[v] = new Vector2(0.5f + Mathf.Cos(angle) * 0.5f, 0.5f + Mathf.Sin(angle) * 0.5f);
        }
        for (int p = 0; p < PointsRound; p++)
        {
            int a = first + 1 + p, b = first + 1 + (p + 1) % PointsRound;
            triangles[t++] = first;
            triangles[t++] = top ? b : a;
            triangles[t++] = top ? a : b;
        }
        return t;
    }

    // A round, tapered limb from "start" to "end" (like an arm or a leg), wider at the start.
    // The shape is added as a coloured part of the parent, pointing from start to end.
    public static GameObject Limb(string name, Transform parent, Vector3 start, Vector3 end, float startRadius, float endRadius, Color color, float smoothness)
    {
        float length = Vector3.Distance(start, end);
        float middleRadius = Mathf.Lerp(startRadius, endRadius, 0.3f) * 1.05f; // a little fuller near the top, like a muscle
        Mesh mesh = Loft(new[]
        {
            new Ring(0f, startRadius, startRadius),
            new Ring(length * 0.3f, middleRadius, middleRadius),
            new Ring(length, endRadius, endRadius),
        });
        GameObject part = Shapes.MeshPart(name, mesh, start, color, parent, smoothness);
        part.transform.localRotation = Quaternion.FromToRotation(Vector3.up, end - start);
        return part;
    }
}

using UnityEngine;

// Shapes contains small helper functions for creating coloured shapes from code.
// Every builder script (kitchen, characters, cake) uses these so the code stays short.
public static class Shapes
{
    // How shiny objects are by default (0 = matte like cloth, 1 = mirror-like)
    public const float DefaultSmoothness = 0.15f;

    // Unity's default material, copied for every new object so each can have its own colour
    static Material baseMaterial;

    // Create one coloured primitive (cube, sphere, cylinder, capsule).
    // position is local to the parent when a parent is given.
    // keepCollider = true gives it a BoxCollider (for walls, furniture, clues);
    // false means it is only for looks (faces, hair, small decorations).
    public static GameObject Part(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color,
        Transform parent = null, bool keepCollider = true, float smoothness = DefaultSmoothness)
    {
        GameObject obj = GameObject.CreatePrimitive(type);
        obj.name = name;
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.transform.localScale = scale;

        obj.GetComponent<Renderer>().material = MakeMaterial(color, smoothness);

        // Swap the default collider for a box (a squashed cylinder's capsule collider
        // would turn into a big invisible ball), or remove it completely
        Object.DestroyImmediate(obj.GetComponent<Collider>());
        if (keepCollider) obj.AddComponent<BoxCollider>();

        return obj;
    }

    // Same as Part, but also rotated (angles in degrees)
    public static GameObject Part(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color,
        Vector3 rotation, Transform parent = null, bool keepCollider = true, float smoothness = DefaultSmoothness)
    {
        GameObject obj = Part(type, name, position, scale, color, parent, keepCollider, smoothness);
        obj.transform.localRotation = Quaternion.Euler(rotation);
        return obj;
    }

    // Create an object from a custom mesh (used for the cake layers)
    public static GameObject MeshPart(string name, Mesh mesh, Vector3 position, Color color,
        Transform parent, float smoothness = DefaultSmoothness)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;
        obj.AddComponent<MeshFilter>().mesh = mesh;
        obj.AddComponent<MeshRenderer>().material = MakeMaterial(color, smoothness);
        return obj;
    }

    // Make an object glow softly in a colour (for lamps, eyes of light, screens)
    public static void Glow(GameObject obj, Color color)
    {
        Material m = obj.GetComponent<Renderer>().material;
        m.EnableKeyword("_EMISSION"); // the Standard shader needs this keyword to glow
        m.SetColor("_EmissionColor", color);
    }

    // Create a new material with a colour and shininess
    static Material MakeMaterial(Color color, float smoothness)
    {
        Material m = new Material(GetBaseMaterial());
        m.color = color;
        m.SetFloat("_Glossiness", smoothness); // "_Glossiness" is the Standard shader's smoothness slider
        return m;
    }

    // Grab Unity's built-in default material once (from a temporary cube) and remember it
    static Material GetBaseMaterial()
    {
        if (baseMaterial == null)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseMaterial = temp.GetComponent<Renderer>().sharedMaterial;
            Object.DestroyImmediate(temp);
        }
        return baseMaterial;
    }
}

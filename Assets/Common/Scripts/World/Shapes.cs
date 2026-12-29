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

    // The object's own material, to change its look.
    // Every Part already gets its own copy (see MakeMaterial), so outside Play mode (editor tools such as
    // the character photo exporter) we use it directly: asking for ".material" there makes Unity copy it
    // again and print a "leak materials" message. In the game itself this is exactly ".material", as before.
    public static Material OwnMaterial(Renderer renderer)
    {
        return Application.isPlaying ? renderer.material : renderer.sharedMaterial;
    }

    // Make an object glow softly in a colour (for lamps, eyes of light, screens)
    public static void Glow(GameObject obj, Color color)
    {
        Material m = OwnMaterial(obj.GetComponent<Renderer>());
        m.EnableKeyword("_EMISSION"); // the Standard shader needs this keyword to glow
        m.SetColor("_EmissionColor", color);
    }

    // Make an object see-through, like glass. alpha = how solid it looks (0 = invisible, 1 = solid).
    // This switches the Standard shader to its "Fade" mode.
    public static void SeeThrough(GameObject obj, float alpha)
    {
        Material m = OwnMaterial(obj.GetComponent<Renderer>());
        Color c = m.color;
        c.a = alpha;
        m.color = c;
        m.SetFloat("_Mode", 2f); // 2 = Fade
        m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetInt("_ZWrite", 0); // see-through things must not hide what is behind them
        m.DisableKeyword("_ALPHATEST_ON");
        m.EnableKeyword("_ALPHABLEND_ON");
        m.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    // ================= Writing (3D text) =================

    // Font size used to build the letters (bigger = sharper letters; the world size is set separately)
    const int TextFontSize = 64;

    // Unity's built-in font, and one material shared by every piece of writing
    static Font textFont;
    static Material textMaterial;

    // Write some text in the world, e.g. a sign, a name on a lunch box or a page in a register.
    //   position     = where the middle of the text goes (local to the parent)
    //   letterHeight = how tall one line of text is, in metres
    // The text faces along the parent's -Z side: it reads correctly when you look along the parent's +Z.
    // "\n" starts a new line.
    public static TextMesh Text(Transform parent, string text, Vector3 position, float letterHeight, Color color,
        TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        GameObject obj = new GameObject("Text: " + text.Replace("\n", " "));
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = position;

        TextMesh mesh = obj.AddComponent<TextMesh>();
        mesh.font = GetTextFont();
        mesh.fontSize = TextFontSize;
        mesh.characterSize = letterHeight / (TextFontSize * 0.1f); // one line is about fontSize x characterSize / 10 tall
        mesh.anchor = anchor;
        mesh.alignment = anchor == TextAnchor.MiddleLeft || anchor == TextAnchor.UpperLeft ? TextAlignment.Left : TextAlignment.Center;
        mesh.color = color;
        mesh.text = text;

        // Make sure the letters are in the font's picture, then use our shared material
        mesh.font.RequestCharactersInTexture(text, TextFontSize);
        MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
        if (renderer == null) renderer = obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = GetTextMaterial();
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return mesh;
    }

    // Unity's built-in font (loaded once)
    static Font GetTextFont()
    {
        if (textFont == null)
        {
            textFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            // When the font's letter picture grows, our material must use the new picture
            Font.textureRebuilt += font => { if (font == textFont && textMaterial != null) textMaterial.mainTexture = font.material.mainTexture; };
        }
        return textFont;
    }

    // The material for writing. Our own small shader (Common/Resources/Text3D.shader) hides text behind
    // walls like a normal object. If it cannot be found, the font's own material is used instead
    // (that one also works, but its text shows through walls).
    static Material GetTextMaterial()
    {
        if (textMaterial == null)
        {
            Font font = GetTextFont();
            Shader shader = Shader.Find("SolveMystery/Text3D");
            textMaterial = shader != null ? new Material(shader) : new Material(font.material);
            textMaterial.mainTexture = font.material.mainTexture;
        }
        return textMaterial;
    }

    // Create a new material with a colour and shininess
    static Material MakeMaterial(Color color, float smoothness)
    {
        Material m = new Material(GetBaseMaterial());
        m.color = color;
        m.SetFloat("_Glossiness", smoothness); // "_Glossiness" is the Standard shader's smoothness slider
        return m;
    }

    // Get a plain Standard-shader material once and remember it.
    // It comes from Resources/StandardShader: those small material files make sure Unity puts the
    // Standard shader into the built game. (The places are built by code, so without them nothing
    // in the build uses Standard, Unity leaves it out, and on a phone everything turns pink.)
    // If that file is missing, Unity's built-in default material is used instead (from a temporary cube).
    static Material GetBaseMaterial()
    {
        if (baseMaterial == null) baseMaterial = Resources.Load<Material>("StandardShader/Standard");
        if (baseMaterial == null)
        {
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseMaterial = temp.GetComponent<Renderer>().sharedMaterial;
            Object.DestroyImmediate(temp);
        }
        return baseMaterial;
    }
}

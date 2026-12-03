using UnityEngine;

// The six kitchen tools of "Put It Back!"
public enum KitchenTool { FryingPan, RollingPin, Ladle, Whisk, BigSpoon, SmallSpoon }

// KitchenTools builds Dad's kitchen tools from simple shapes. The same function builds a real tool or its
// painted outline for the tool board (the outline is the same shapes, painted dark and squashed flat),
// so every outline always matches its tool exactly.
// Each tool is built hanging up: its length runs up and down (Y), its head at the bottom, its handle at the top,
// and it is thin from front to back (Z).
public static class KitchenTools
{
    // ---------- Colours ----------
    public static readonly Color PaintColor = new Color(0.22f, 0.17f, 0.14f);   // the outlines painted on the board
    static readonly Color PanBlack = new Color(0.16f, 0.16f, 0.18f);
    static readonly Color Steel = new Color(0.8f, 0.82f, 0.86f);
    static readonly Color SpoonWood = new Color(0.72f, 0.5f, 0.3f);
    static readonly Color PinWood = new Color(0.88f, 0.72f, 0.5f);
    static readonly Color HandleRed = new Color(0.75f, 0.18f, 0.15f);

    // The size of the small spoon compared with the big one (the tricky pair!)
    const float SmallSpoonScale = 0.62f;

    // ---------- About each tool ----------

    // Its name in messages, e.g. "the ladle"
    public static string NameOf(KitchenTool tool)
    {
        switch (tool)
        {
            case KitchenTool.FryingPan: return "the frying pan";
            case KitchenTool.RollingPin: return "the rolling pin";
            case KitchenTool.Ladle: return "the ladle";
            case KitchenTool.Whisk: return "the whisk";
            case KitchenTool.BigSpoon: return "the big wooden spoon";
            default: return "the small wooden spoon";
        }
    }

    // What its outline looks like, in words a child can picture
    public static string ShapeOf(KitchenTool tool)
    {
        switch (tool)
        {
            case KitchenTool.FryingPan: return "a big circle with a long handle";
            case KitchenTool.RollingPin: return "a long bar with a little knob at each end";
            case KitchenTool.Ladle: return "a small round bowl on a long, thin stick";
            case KitchenTool.Whisk: return "a balloon shape on a short handle";
            case KitchenTool.BigSpoon: return "a LONG spoon shape";
            default: return "a SHORT spoon shape";
        }
    }

    // How long it is, from end to end (metres)
    public static float LengthOf(KitchenTool tool) => SizeOf(tool).y;

    // The box it fits in: width (X), length (Y) and thickness (Z), in metres
    public static Vector3 SizeOf(KitchenTool tool)
    {
        switch (tool)
        {
            case KitchenTool.FryingPan: return new Vector3(0.3f, 0.52f, 0.05f);
            case KitchenTool.RollingPin: return new Vector3(0.07f, 0.54f, 0.07f);
            case KitchenTool.Ladle: return new Vector3(0.12f, 0.46f, 0.07f);
            case KitchenTool.Whisk: return new Vector3(0.11f, 0.4f, 0.11f);
            case KitchenTool.BigSpoon: return new Vector3(0.08f, 0.42f, 0.035f);
            default: return new Vector3(0.08f, 0.42f, 0.035f) * SmallSpoonScale;
        }
    }

    // ---------- Building ----------

    // Build a tool inside "parent" (centred on it). painted = its flat, dark outline for the board.
    // Returns the parts' renderers (the outline's parts glow when the player holds a tool).
    public static Renderer[] Build(KitchenTool tool, Transform parent, bool painted)
    {
        Transform holder = new GameObject(painted ? "Outline Paint" : "Tool Parts").transform;
        holder.SetParent(parent, false);
        if (painted) holder.localScale = new Vector3(1f, 1f, 0.02f); // squashed flat onto the board

        switch (tool)
        {
            case KitchenTool.FryingPan: BuildFryingPan(holder, painted); break;
            case KitchenTool.RollingPin: BuildRollingPin(holder, painted); break;
            case KitchenTool.Ladle: BuildLadle(holder, painted); break;
            case KitchenTool.Whisk: BuildWhisk(holder, painted); break;
            case KitchenTool.BigSpoon: BuildSpoon(holder, painted, 1f); break;
            default: BuildSpoon(holder, painted, SmallSpoonScale); break;
        }
        return holder.GetComponentsInChildren<Renderer>();
    }

    // One part of a tool (or of its painted outline: then always the paint colour, named so it is never textured)
    static GameObject Part(Transform holder, bool painted, PrimitiveType shape, string name, Vector3 position, Vector3 size, Color colour, Vector3 rotation, float shine)
    {
        return Shapes.Part(shape, painted ? "Outline Paint" : name, position, size, painted ? PaintColor : colour, rotation, holder, false, painted ? 0.1f : shine);
    }

    // A frying pan: a round pan (facing out from the board) with a long black handle at the top
    static void BuildFryingPan(Transform holder, bool painted)
    {
        Part(holder, painted, PrimitiveType.Cylinder, "Frying Pan Metal", new Vector3(0f, -0.11f, 0f), new Vector3(0.3f, 0.02f, 0.3f), PanBlack, new Vector3(90f, 0f, 0f), 0.6f);
        if (!painted)
            Part(holder, false, PrimitiveType.Cylinder, "Frying Pan Inside Metal", new Vector3(0f, -0.11f, 0.021f), new Vector3(0.26f, 0.002f, 0.26f), PanBlack * 1.4f, new Vector3(90f, 0f, 0f), 0.8f);
        Part(holder, painted, PrimitiveType.Cube, "Frying Pan Handle", new Vector3(0f, 0.15f, 0f), new Vector3(0.04f, 0.22f, 0.025f), PanBlack, Vector3.zero, 0.4f);
    }

    // A rolling pin: a long wooden bar with a small knob (handle) at each end
    static void BuildRollingPin(Transform holder, bool painted)
    {
        Part(holder, painted, PrimitiveType.Cylinder, "Rolling Pin Wood", Vector3.zero, new Vector3(0.07f, 0.17f, 0.07f), PinWood, Vector3.zero, 0.3f);
        for (int end = -1; end <= 1; end += 2)
            Part(holder, painted, PrimitiveType.Cylinder, "Rolling Pin Handle", new Vector3(0f, end * 0.22f, 0f), new Vector3(0.035f, 0.05f, 0.035f), HandleRed, Vector3.zero, 0.5f);
    }

    // A ladle: a small round steel bowl on a long thin stick, with a round end to hang it by
    static void BuildLadle(Transform holder, bool painted)
    {
        Part(holder, painted, PrimitiveType.Sphere, "Ladle Bowl Steel", new Vector3(0f, -0.17f, 0f), new Vector3(0.12f, 0.12f, 0.07f), Steel, Vector3.zero, 0.85f);
        Part(holder, painted, PrimitiveType.Cube, "Ladle Stick Steel", new Vector3(0f, 0.05f, 0f), new Vector3(0.025f, 0.32f, 0.015f), Steel, Vector3.zero, 0.85f);
        Part(holder, painted, PrimitiveType.Sphere, "Ladle End Steel", new Vector3(0f, 0.2f, 0f), new Vector3(0.04f, 0.04f, 0.015f), Steel, Vector3.zero, 0.85f);
    }

    // A whisk: a short red handle with a balloon of steel wire loops below it
    static void BuildWhisk(Transform holder, bool painted)
    {
        Part(holder, painted, PrimitiveType.Cylinder, "Whisk Handle", new Vector3(0f, 0.13f, 0f), new Vector3(0.035f, 0.07f, 0.035f), HandleRed, Vector3.zero, 0.5f);
        // The wire loops: three thin ovals turned to different angles (the outline needs only one: it is flat)
        int loops = painted ? 1 : 3;
        for (int i = 0; i < loops; i++)
            Part(holder, painted, PrimitiveType.Sphere, "Whisk Wire Steel", new Vector3(0f, -0.07f, 0f), new Vector3(0.11f, 0.26f, 0.006f), Steel, new Vector3(0f, i * 60f, 0f), 0.9f);
    }

    // A wooden spoon (size 1 = the big one, smaller = the small one): an oval bowl and a long handle
    static void BuildSpoon(Transform holder, bool painted, float size)
    {
        Part(holder, painted, PrimitiveType.Sphere, "Wooden Spoon Bowl Wood", new Vector3(0f, -0.14f, 0f) * size, new Vector3(0.08f, 0.12f, 0.035f) * size, SpoonWood, Vector3.zero, 0.3f);
        Part(holder, painted, PrimitiveType.Cube, "Wooden Spoon Handle Wood", new Vector3(0f, 0.07f, 0f) * size, new Vector3(0.03f, 0.3f, 0.018f) * size, SpoonWood, Vector3.zero, 0.3f);
    }
}

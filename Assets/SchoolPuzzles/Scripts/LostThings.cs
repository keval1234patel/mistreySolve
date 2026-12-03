using UnityEngine;

// The eight things from the Lost Property box in "Lost Property Rescue!", two for each child
public enum LostThing { RohanBottle, RohanCap, MeeraPencilCase, MeeraHairBow, AaravFootball, AaravBottle, PriyaNotebook, PriyaGlassesCase }

// LostThings builds the lost things from simple shapes. Every one of them has a round coloured sticker with its
// owner's first letter on it (the same colour as the owner's cubby). Each thing is centred on its parent.
public static class LostThings
{
    // ---------- The four owners: their names, sticker colours and colour words ----------
    public static readonly string[] Owners = { SchoolPeople.Rohan, SchoolPeople.Meera, SchoolPeople.Aarav, SchoolPeople.Priya };
    public static readonly Color[] OwnerColours = { new Color(0.2f, 0.45f, 0.92f), new Color(1f, 0.45f, 0.72f), new Color(1f, 0.8f, 0.12f), new Color(0.6f, 0.35f, 0.88f) };
    public static readonly string[] ColourWords = { "BLUE", "PINK", "YELLOW", "PURPLE" };

    // ---------- Colours of the things ----------
    static readonly Color BottleGreen = new Color(0.3f, 0.72f, 0.62f);
    static readonly Color CapNavy = new Color(0.12f, 0.2f, 0.45f);
    static readonly Color CaseRed = new Color(0.85f, 0.25f, 0.3f);
    static readonly Color NotebookCover = new Color(0.25f, 0.55f, 0.85f);
    static readonly Color GlassesCase = new Color(0.2f, 0.2f, 0.22f);
    const float StickerSize = 0.05f;

    // Whose it is (0 = Rohan, 1 = Meera, 2 = Aarav, 3 = Priya)
    public static int OwnerOf(LostThing thing) => (int)thing / 2;

    // Its name in messages, e.g. "the water bottle"
    public static string NameOf(LostThing thing)
    {
        switch (thing)
        {
            case LostThing.RohanBottle:
            case LostThing.AaravBottle: return "the water bottle";
            case LostThing.RohanCap: return "the cricket cap";
            case LostThing.MeeraPencilCase: return "the pencil case";
            case LostThing.MeeraHairBow: return "the hair bow";
            case LostThing.AaravFootball: return "the football";
            case LostThing.PriyaNotebook: return "the notebook";
            default: return "the glasses case";
        }
    }

    // The box it fits in (metres)
    public static Vector3 SizeOf(LostThing thing)
    {
        switch (thing)
        {
            case LostThing.RohanBottle:
            case LostThing.AaravBottle: return new Vector3(0.08f, 0.24f, 0.08f);
            case LostThing.RohanCap: return new Vector3(0.2f, 0.1f, 0.26f);
            case LostThing.MeeraPencilCase: return new Vector3(0.22f, 0.06f, 0.09f);
            case LostThing.MeeraHairBow: return new Vector3(0.14f, 0.05f, 0.08f);
            case LostThing.AaravFootball: return new Vector3(0.22f, 0.22f, 0.22f);
            case LostThing.PriyaNotebook: return new Vector3(0.21f, 0.025f, 0.15f);
            default: return new Vector3(0.17f, 0.05f, 0.07f);
        }
    }

    // Build one thing inside "parent", with its owner's sticker
    public static void Build(LostThing thing, Transform parent)
    {
        int owner = OwnerOf(thing);
        switch (thing)
        {
            case LostThing.RohanBottle:
            case LostThing.AaravBottle:
                // Two bottles that look exactly the same: only the sticker is different!
                Shapes.Part(PrimitiveType.Cylinder, "Water Bottle", new Vector3(0f, -0.02f, 0f), new Vector3(0.07f, 0.09f, 0.07f), BottleGreen, parent, false, 0.7f);
                Shapes.Part(PrimitiveType.Cylinder, "Bottle Cap", new Vector3(0f, 0.095f, 0f), new Vector3(0.05f, 0.025f, 0.05f), Color.white, parent, false, 0.5f);
                Sticker(parent, owner, new Vector3(0f, -0.02f, -0.036f), Vector3.back);
                break;
            case LostThing.RohanCap:
                Shapes.Part(PrimitiveType.Sphere, "Cap Cloth", new Vector3(0f, -0.01f, 0.03f), new Vector3(0.19f, 0.13f, 0.2f), CapNavy, parent, false, 0.2f);
                Shapes.Part(PrimitiveType.Cube, "Cap Peak Cloth", new Vector3(0f, -0.045f, -0.09f), new Vector3(0.17f, 0.01f, 0.1f), CapNavy * 0.9f, parent, false, 0.2f);
                Sticker(parent, owner, new Vector3(0f, 0.01f, -0.06f), new Vector3(0f, 0.5f, -1f).normalized);
                break;
            case LostThing.MeeraPencilCase:
                Shapes.Part(PrimitiveType.Capsule, "Pencil Case Cloth", Vector3.zero, new Vector3(0.06f, 0.11f, 0.08f), CaseRed, new Vector3(0f, 0f, 90f), parent, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Pencil Case Zip", new Vector3(0f, 0.028f, 0f), new Vector3(0.18f, 0.006f, 0.01f), new Color(0.9f, 0.85f, 0.3f), parent, false, 0.8f);
                Sticker(parent, owner, new Vector3(0.05f, 0f, -0.041f), Vector3.back);
                break;
            case LostThing.MeeraHairBow:
                for (int side = -1; side <= 1; side += 2)
                    Shapes.Part(PrimitiveType.Sphere, "Hair Bow Ribbon", new Vector3(side * 0.04f, 0f, 0f), new Vector3(0.07f, 0.045f, 0.06f), OwnerColours[1] * 0.9f, new Vector3(0f, 0f, side * 15f), parent, false, 0.5f);
                Sticker(parent, owner, new Vector3(0f, 0f, -0.032f), Vector3.back);
                break;
            case LostThing.AaravFootball:
                Shapes.Part(PrimitiveType.Sphere, "Football", Vector3.zero, Vector3.one * 0.21f, Color.white, parent, false, 0.4f);
                for (int i = 0; i < 5; i++)
                {
                    Vector3 patch = Quaternion.Euler(i * 72f, i * 40f, 0f) * new Vector3(0f, 0f, 0.1f);
                    Shapes.Part(PrimitiveType.Sphere, "Football Patch", patch, new Vector3(0.06f, 0.06f, 0.02f), new Color(0.1f, 0.1f, 0.1f), Quaternion.LookRotation(patch).eulerAngles, parent, false, 0.4f);
                }
                Sticker(parent, owner, new Vector3(0f, 0.03f, -0.104f), Vector3.back);
                break;
            case LostThing.PriyaNotebook:
                Shapes.Part(PrimitiveType.Cube, "Notebook Cover Paper", Vector3.zero, new Vector3(0.21f, 0.02f, 0.15f), NotebookCover, parent, false, 0.3f);
                Shapes.Part(PrimitiveType.Cube, "Notebook Pages Paper", new Vector3(0.004f, 0f, 0f), new Vector3(0.205f, 0.016f, 0.146f), Color.white, parent, false, 0.1f);
                Sticker(parent, owner, new Vector3(-0.05f, 0.011f, 0f), Vector3.up);
                break;
            default:
                Shapes.Part(PrimitiveType.Capsule, "Glasses Case", Vector3.zero, new Vector3(0.05f, 0.085f, 0.065f), GlassesCase, new Vector3(0f, 0f, 90f), parent, false, 0.6f);
                Sticker(parent, owner, new Vector3(0f, 0f, -0.034f), Vector3.back);
                break;
        }
    }

    // A round coloured sticker with the owner's first letter, on a surface facing "outward"
    static void Sticker(Transform parent, int owner, Vector3 spot, Vector3 outward)
    {
        Transform face = SchoolProps.OnSurface(parent, "Sticker", spot, outward);
        Shapes.Part(PrimitiveType.Cylinder, "Sticker Label", new Vector3(0f, 0f, 0.001f), new Vector3(StickerSize, 0.002f, StickerSize), OwnerColours[owner], new Vector3(90f, 0f, 0f), face, false, 0.4f);
        SchoolProps.Write(face, Owners[owner].Substring(0, 1), Vector2.zero, 0.032f, Color.white);
    }
}

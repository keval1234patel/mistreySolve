using System.Collections.Generic;
using UnityEngine;

// SurfaceDresser gives the shapes of a place real textures, right after the place is built:
// brick walls get bricks, the lawn gets grass, desks get wood grain, clothes get fabric, shoes get
// leather, and so on. It works for every category (kitchen, garden, school) and every character,
// because it decides by the NAME the builders gave each part ("Fence Panel", "Desk Top", "Shoe Sole"...)
// and, where a name could mean two things (a wooden or a metal "Leg"), by its colour.
// Everything keeps its own colour; the texture only adds real detail.
// Things it does not recognise, small details, glowing things, glass and writing stay as they are.
public static class SurfaceDresser
{
    // Textures are switched OFF: every place keeps its plain colours (the texture pictures were removed
    // to keep the game small). To use textures again, put the pictures back in Common/Resources/Textures
    // (as 2D textures) and set this to true.
    static readonly bool TexturesEnabled = false;

    // Parts smaller than this (their biggest side, in metres) stay plain: a texture would be too small to see
    const float SmallestPart = 0.06f;

    // How close a colour must be to a character's skin colour to count as skin
    const float SkinColourTolerance = 0.03f;

    // A colour with less colour than this (0 = grey, 1 = bright) counts as grey: steel, iron or concrete...
    const float GreySaturation = 0.13f;

    // ...unless it is lighter than this (then it is white paint, like a white door or window frame)
    const float WhitePaintBrightness = 0.88f;

    // Metal parts get a little of the metallic look
    const float MetalShine = 0.35f;

    // Words that mean "leave this part plain": food, toys, paper, glass, water, marks, faces...
    static readonly HashSet<string> Skip = new HashSet<string>
    {
        "Glass", "Water", "Puddle", "Lens", "Light", "Lamp", "Glow", "Cloud", "Shine", "Smoke", "Blocker",
        "Line", "Print", "Mark", "Smudge", "Blob", "Foam", "Paint", "Milk", "Juice", "Coffee", "Drip", "Splash",
        "Paper", "Page", "Pages", "Note", "Chart", "Notice", "Sticker", "Label", "Sign", "Card", "Book", "Books", "Map",
        "Sea", "Land", "Planet", "Element", "Clock", "Hand", "Picture", "Photo", "Writing", "Words", "Headline", "Newspaper",
        "Calendar", "Blackboard", "Cork", "Screen", "Sketchbook", "Register",
        "Cake", "Cream", "Icing", "Chocolate", "Cookie", "Crumb", "Bread", "Toast", "Honey", "Jam", "Fruit", "Apples",
        "Lemon", "Lemonade", "Strawberry", "Lettuce", "Pumpkin", "Cereal", "Biscuit", "Salt", "Sugar", "Powder", "Flake",
        "Gnome", "Fish", "Kitten", "Fur", "Skull", "Bone", "Vertebra", "Jaw", "Trophy", "Gold", "Ball", "Football", "Patch",
        "Balloon", "Present", "Ribbon", "Bow", "Kite", "Flower", "Petal", "Tulip", "Daisy", "Reed", "Bulrush", "Lily",
        "Weed", "Stem", "Snowflake", "Chalk", "Pen", "Pencil", "Mug", "Cup", "Saucer", "Plate", "Bowl", "Vase", "Bottle",
        "Jar", "Tin", "Sponge", "Soap", "Soapy", "Bucket", "Cobweb", "Seam", "Sticky", "Tape", "Duster", "Hole", "Crater",
        "Teeth", "Eye", "Iris", "Pupil", "Lip", "Mouth", "Cheek", "Ear", "Nose", "Eyebrow", "Eyelid", "Face", "Chin",
        "Hair", "Fringe", "Sideburn", "Ponytail", "Plait", "Bun", "Moustache", "Beard", "Bindi", "Button", "Glasses",
        "Badge", "Crest", "Whistle", "Key", "Keys", "Bangle", "Buckle", "Laces", "Zip", "Stud", "Wet", "Tie", "Knot",
        "Check", "Pleat", "Border", "Hem", "Cuff", "Collar", "Drawstring", "Pocket", "Flap", "Shaving", "Bulb", "Thread",
        "Tyre", "Wheel", "Volcano", "Mountain", "Model",
    };

    // Whole names that stay plain (dark window panes that are not called "Glass")
    static readonly HashSet<string> SkipNames = new HashSet<string> { "House Window", "Neighbour Window", "Door Window", "Tube", "Hose To Tap" };

    // Whole names that need a special answer
    static readonly Dictionary<string, SurfaceKind> ExactNames = new Dictionary<string, SurfaceKind>
    {
        { "Bed Edge", SurfaceKind.Wood }, { "Bed Side", SurfaceKind.Wood }, { "Bed Plank Top", SurfaceKind.Wood },
        { "Floor", SurfaceKind.Polished }, { "Floor Slab", SurfaceKind.Concrete }, { "Dais", SurfaceKind.WoodFloor },
        { "Countertop", SurfaceKind.Granite }, { "Tree Ring", SurfaceKind.Concrete }, { "Veranda Edge", SurfaceKind.Concrete },
        { "Principal Chair Seat", SurfaceKind.Leather }, { "Principal Chair Back", SurfaceKind.Leather },
        { "Table Cloth Front", SurfaceKind.Cloth }, { "School Flag", SurfaceKind.Cloth }, { "Hanging Jacket", SurfaceKind.Cloth },
        { "Folded Jumper", SurfaceKind.Cloth }, { "Folded Towel", SurfaceKind.Cloth }, { "Black Bench Top", SurfaceKind.Granite },
        { "Window Sill", SurfaceKind.Concrete }, { "Door Step", SurfaceKind.Concrete }, { "Gutter", SurfaceKind.Metal },
        { "Cabin Roof", SurfaceKind.Concrete }, { "Roof Slab", SurfaceKind.Concrete }, { "Shed Roof", SurfaceKind.Asphalt },
        { "Wall Cupboards", SurfaceKind.Wood }, { "Wood Floor", SurfaceKind.WoodFloor }, { "Door Leaf", SurfaceKind.Wood }, { "Mud on Mat", SurfaceKind.Soil },
        { "Cap Top", SurfaceKind.Cloth }, { "Cap Band", SurfaceKind.Cloth }, { "Cap Peak", SurfaceKind.Cloth },
        { "Crown", SurfaceKind.Cloth }, { "Crown Top", SurfaceKind.Cloth }, { "Brim", SurfaceKind.Cloth },
        { "Box Wall", SurfaceKind.Wood }, { "Tray Floor", SurfaceKind.Metal }, { "Tray Side", SurfaceKind.Metal }, { "Water Cooler", SurfaceKind.Metal }, { "Gate Arch", SurfaceKind.Wood },
        { "Pond Bottom", SurfaceKind.Soil }, { "Compost Heap", SurfaceKind.Soil }, { "Soil Heap", SurfaceKind.Soil },
    };

    // Words that point to a kind, checked in this order (so "Shed Back Wall" is planks, not plaster)
    static readonly (string word, SurfaceKind kind)[] WordRules =
    {
        // Clear materials
        ("Brick", SurfaceKind.Brick), ("Mortar", SurfaceKind.Brick),
        ("Shed", SurfaceKind.Planks), ("Fence", SurfaceKind.Planks), ("Gable", SurfaceKind.Planks), ("Deck", SurfaceKind.Planks),
        ("Countertop", SurfaceKind.Granite),
        ("Fridge", SurfaceKind.Metal), ("Freezer", SurfaceKind.Metal), ("Steel", SurfaceKind.Metal), ("Metal", SurfaceKind.Metal), ("Grill", SurfaceKind.Metal),
        ("Locker", SurfaceKind.Metal), ("Cooler", SurfaceKind.Metal), ("Kettle", SurfaceKind.Metal), ("Sink", SurfaceKind.Metal),
        ("Tap", SurfaceKind.Metal), ("Pipe", SurfaceKind.Metal), ("Drainpipe", SurfaceKind.Metal), ("Stove", SurfaceKind.Metal),
        ("Filing", SurfaceKind.Metal), ("Bell", SurfaceKind.Metal), ("Striker", SurfaceKind.Metal), ("Microscope", SurfaceKind.Metal),
        ("Ladder", SurfaceKind.Metal), ("Slide", SurfaceKind.Metal), ("See-saw", SurfaceKind.Metal), ("Barrow", SurfaceKind.Metal),
        ("Wheelbarrow", SurfaceKind.Metal),
        ("Rug", SurfaceKind.Carpet), ("Carpet", SurfaceKind.Carpet), ("Mat", SurfaceKind.Carpet),
        ("Curtain", SurfaceKind.Cloth), ("Cushion", SurfaceKind.Cloth), ("Sofa", SurfaceKind.Cloth), ("Towel", SurfaceKind.Cloth),
        ("Blanket", SurfaceKind.Cloth), ("Cloth", SurfaceKind.Cloth), ("Sack", SurfaceKind.Cloth), ("Bag", SurfaceKind.Cloth),
        ("Jacket", SurfaceKind.Cloth), ("Net", SurfaceKind.Cloth), ("Runner", SurfaceKind.Cloth), ("Strap", SurfaceKind.Cloth),
        ("Leather", SurfaceKind.Leather), ("Shoe", SurfaceKind.Leather), ("Boot", SurfaceKind.Leather),
        ("Trunk", SurfaceKind.Bark), ("Branch", SurfaceKind.Bark), ("Bark", SurfaceKind.Bark),
        ("Leaves", SurfaceKind.Leaves), ("Leaf", SurfaceKind.Leaves), ("Bush", SurfaceKind.Leaves), ("Hedge", SurfaceKind.Leaves),
        ("Vine", SurfaceKind.Leaves),
        ("Lawn", SurfaceKind.Grass), ("Grass", SurfaceKind.Grass), ("Tuft", SurfaceKind.Grass),
        ("Sand", SurfaceKind.Sand), ("Soil", SurfaceKind.Soil), ("Compost", SurfaceKind.Soil), ("Mud", SurfaceKind.Soil),
        ("Dust", SurfaceKind.Dirt),
        ("Gravel", SurfaceKind.Gravel), ("Pebble", SurfaceKind.Gravel),
        ("Road", SurfaceKind.Asphalt),
        ("Stone", SurfaceKind.Rock), ("Rock", SurfaceKind.Rock), ("Boulder", SurfaceKind.Rock),
        ("Path", SurfaceKind.Concrete), ("Footpath", SurfaceKind.Concrete), ("Patio", SurfaceKind.Concrete), ("Slab", SurfaceKind.Concrete),
        ("Plinth", SurfaceKind.Concrete), ("Step", SurfaceKind.Concrete), ("Platform", SurfaceKind.Concrete), ("Edge", SurfaceKind.Concrete),
        ("Floor", SurfaceKind.Polished), ("Tile", SurfaceKind.Polished),
        ("Roof", SurfaceKind.RoofTiles),
        // Walls and buildings
        ("Wall", SurfaceKind.Plaster), ("Pillar", SurfaceKind.Plaster), ("Parapet", SurfaceKind.Plaster), ("Ceiling", SurfaceKind.Plaster),
        ("Beam", SurfaceKind.Plaster), ("House", SurfaceKind.Plaster),
        // Things that can be wooden or metal: a grey one becomes metal (see CanBeMetal)
        ("Cupboard", SurfaceKind.Wood), ("Cupboards", SurfaceKind.Wood), ("Cabinet", SurfaceKind.Wood), ("Cabinets", SurfaceKind.Wood),
        ("Gate", SurfaceKind.Planks), ("Leg", SurfaceKind.Wood), ("Pole", SurfaceKind.Wood), ("Post", SurfaceKind.Wood),
        ("Rail", SurfaceKind.Wood), ("Frame", SurfaceKind.Wood), ("Stand", SurfaceKind.Wood), ("Bracket", SurfaceKind.Wood),
        ("Hook", SurfaceKind.Wood), ("Handle", SurfaceKind.Wood), ("Bar", SurfaceKind.Wood), ("Arm", SurfaceKind.Wood),
        ("Blade", SurfaceKind.Wood),
        // Wooden things
        ("Desk", SurfaceKind.Wood), ("Table", SurfaceKind.Wood), ("Chair", SurfaceKind.Wood), ("Bench", SurfaceKind.Wood),
        ("Seat", SurfaceKind.Wood), ("Shelf", SurfaceKind.Wood), ("Bookshelf", SurfaceKind.Wood), ("Door", SurfaceKind.Wood),
        ("Shutter", SurfaceKind.Wood), ("Panel", SurfaceKind.Wood), ("Stool", SurfaceKind.Wood), ("Board", SurfaceKind.Wood),
        ("Plank", SurfaceKind.Wood), ("Drawer", SurfaceKind.Wood), ("Drawers", SurfaceKind.Wood),
        ("Crate", SurfaceKind.Wood), ("Rack", SurfaceKind.Wood), ("Ledge", SurfaceKind.Wood), ("Skirting", SurfaceKind.Wood),
        ("Window", SurfaceKind.Wood), ("Stick", SurfaceKind.Wood), ("Bat", SurfaceKind.Wood), ("Splice", SurfaceKind.Wood),
        // Very general words, only used when nothing above matched
        ("Top", SurfaceKind.Wood), ("Side", SurfaceKind.Wood), ("Back", SurfaceKind.Wood), ("Slat", SurfaceKind.Wood),
        ("Brace", SurfaceKind.Wood), ("Ridge", SurfaceKind.Wood),
    };

    // Kinds that become metal instead when the part is grey (a grey "Leg" is a steel leg)
    static readonly HashSet<SurfaceKind> CanBeMetal = new HashSet<SurfaceKind> { SurfaceKind.Wood, SurfaceKind.Planks };

    // Character clothes on the legs: trousers (blue ones look like denim)
    static readonly HashSet<string> LegClothes = new HashSet<string> { "Shin", "Knee", "Thigh", "Hips" };

    // Things characters hold, by the name of their group (they are not clothes)
    static readonly HashSet<string> HeldThings = new HashSet<string> { "Cricket Bat", "Rake", "Bamboo Stick", "School Keys" };

    // The loaded textures, so each picture is only loaded once
    static readonly Dictionary<SurfaceKind, Texture2D[]> loaded = new Dictionary<SurfaceKind, Texture2D[]>();
    static Shader realSurface;

    // Dress every shape in the place. Called by the GameManager right after a place and its puzzle are built.
    public static void DressScene()
    {
        if (!TexturesEnabled) return;
        if (!FindShader()) return;
        foreach (MeshRenderer renderer in Object.FindObjectsByType<MeshRenderer>()) Dress(renderer);
    }

    // Dress just one object and everything in it (used for things made after the place, like the photo copies of people)
    public static void DressObject(GameObject root)
    {
        if (!TexturesEnabled) return;
        if (!FindShader()) return;
        foreach (MeshRenderer renderer in root.GetComponentsInChildren<MeshRenderer>()) Dress(renderer);
    }

    // Find the real-surface shader (false if it is missing: then everything keeps its plain colours)
    static bool FindShader()
    {
        if (realSurface == null) realSurface = Shader.Find("SolveMystery/RealSurface");
        if (realSurface == null) Debug.LogWarning("SurfaceDresser: the RealSurface shader was not found, so the place keeps its plain colours.");
        return realSurface != null;
    }

    // Give one shape its texture, if it should have one
    static void Dress(MeshRenderer renderer)
    {
        if (!renderer.enabled) return;
        Material material = renderer.sharedMaterial;
        if (!IsPlainColourMaterial(material)) return;
        if (Biggest(renderer.transform.lossyScale) < SmallestPart) return;

        SuspectNPC person = renderer.GetComponentInParent<SuspectNPC>();
        SurfaceKind? kind = person != null ? KindForCharacterPart(renderer.transform, person, material.color)
                                           : KindForObject(renderer.name, material.color);
        if (kind.HasValue) Apply(renderer, kind.Value);
    }

    // True for the plain coloured materials our builders make (not glass, glowing things, writing or the sky)
    static bool IsPlainColourMaterial(Material material)
    {
        if (material == null || material.shader == null) return false;
        if (material.shader.name != "Standard") return false;                    // writing, the sky, special shaders
        if (material.renderQueue >= 2500) return false;                          // see-through things like glass
        if (material.IsKeywordEnabled("_EMISSION")) return false;                // glowing lights, windows, clouds
        return true;
    }

    // Which texture an object in the place gets (null = stay plain)
    static SurfaceKind? KindForObject(string name, Color color)
    {
        if (SkipNames.Contains(name)) return null;
        if (ExactNames.TryGetValue(name, out SurfaceKind exact)) return exact;

        string[] words = name.Split(' ');
        foreach (string word in words)
            if (Skip.Contains(word)) return null;

        // The ground is grass where it is green and soil elsewhere
        if (name == "Ground") return IsGreenish(color) ? SurfaceKind.Grass : SurfaceKind.Soil;

        foreach ((string word, SurfaceKind kind) in WordRules)
        {
            if (System.Array.IndexOf(words, word) < 0) continue;
            if (CanBeMetal.Contains(kind) && IsGrey(color)) return SurfaceKind.Metal;
            return kind;
        }
        return null; // not recognised: leave it plain
    }

    // Which texture a part of a character gets: clothes become fabric, shoes leather, skin and faces stay smooth
    static SurfaceKind? KindForCharacterPart(Transform part, SuspectNPC person, Color color)
    {
        // Held things (a cricket bat, a rake, a stick) are dressed like objects
        for (Transform t = part.parent; t != null && t != person.transform; t = t.parent)
        {
            if (HeldThings.Contains(t.name)) return KindForObject(part.name, color);
            if (t.name.StartsWith("Clue")) return null; // clue marks on people (mud, chalk, paint) stay as they are
        }

        if (IsSameColour(color, person.skinColor)) return null; // skin, hands, bare legs
        string[] words = part.name.Split(' ');
        foreach (string word in words)
            if (Skip.Contains(word)) return null;

        if (part.name.Contains("Shoe") || part.name.Contains("Sole") || part.name.Contains("Boot") || part.name == "Belt") return SurfaceKind.Leather;
        if (LegClothes.Contains(part.name) || part.name == "Pants Hem") return IsBluish(color) ? SurfaceKind.Denim : SurfaceKind.Cloth;
        return SurfaceKind.Cloth; // shirts, sleeves, hoodies, saris, overalls, hats, caps, skirts
    }

    // Switch a part to the real-surface shader with its texture, keeping its own colour and shine
    static void Apply(MeshRenderer renderer, SurfaceKind kind)
    {
        Texture2D[] textures = Load(kind);
        if (textures == null) return;
        SurfaceTexture info = SurfaceTextures.All[kind];

        Material material = renderer.sharedMaterial; // every part already has its own material (see Shapes)
        float smoothness = material.GetFloat("_Glossiness");
        material.shader = realSurface;
        material.SetTexture("_MainTex", textures[0]);
        material.SetTexture("_BumpTex", textures[1]);
        material.SetColor("_TexAverage", info.average);
        material.SetFloat("_TileSize", info.tileSize);
        material.SetFloat("_Strength", info.strength);
        material.SetFloat("_Desaturate", info.desaturate);
        material.SetFloat("_BumpStrength", info.bump);
        material.SetFloat("_Glossiness", smoothness);
        material.SetFloat("_Metallic", kind == SurfaceKind.Metal ? MetalShine : 0f);
    }

    // The picture and the normal map of a kind, loaded once from Common/Resources/Textures
    static Texture2D[] Load(SurfaceKind kind)
    {
        if (loaded.TryGetValue(kind, out Texture2D[] textures)) return textures;
        string file = SurfaceTextures.All[kind].fileName;
        Texture2D albedo = Resources.Load<Texture2D>("Textures/" + file + "_albedo");
        Texture2D normal = Resources.Load<Texture2D>("Textures/" + file + "_normal");
        textures = albedo != null && normal != null ? new[] { albedo, normal } : null;
        if (textures == null) Debug.LogWarning("SurfaceDresser: texture not found in Resources/Textures: " + file);
        loaded[kind] = textures;
        return textures;
    }

    // ---------- Small colour helpers ----------

    static float Biggest(Vector3 v) => Mathf.Max(Mathf.Abs(v.x), Mathf.Max(Mathf.Abs(v.y), Mathf.Abs(v.z)));

    // Grey (steel, iron): almost no colour, and not as light as white paint
    static bool IsGrey(Color c)
    {
        Color.RGBToHSV(c, out _, out float saturation, out float brightness);
        return saturation < GreySaturation && brightness < WhitePaintBrightness;
    }
    static bool IsGreenish(Color c) => c.g > c.r && c.g > c.b;
    static bool IsBluish(Color c) => c.b > c.r + 0.08f;

    static bool IsSameColour(Color a, Color b)
    {
        return Mathf.Abs(a.r - b.r) < SkinColourTolerance && Mathf.Abs(a.g - b.g) < SkinColourTolerance && Mathf.Abs(a.b - b.b) < SkinColourTolerance;
    }
}

using UnityEngine;

// PartyProps builds the things at Meera's birthday party: balloons, wrapped presents, the birthday cake
// (whole, or with one slice missing), party hats, paper plates and cups, folded name cards, a board of
// party photos with the time on each, a puppy, the magician's top hat and toy rabbit, and a few more.
// PartyBuilder uses them to decorate the house, and the puzzles use them for their clues.
// Positions are local to the parent (or world positions when the parent is null), in metres.
// (For writing on things it uses the helpers in SchoolProps: OnSurface, FlatOn, Write, Note...)
public static class PartyProps
{
    // ---------- Colours ----------
    public static readonly Color[] PartyColors =
    {
        new Color(0.95f, 0.2f, 0.3f), new Color(1f, 0.78f, 0.15f), new Color(0.2f, 0.55f, 0.95f),
        new Color(0.3f, 0.8f, 0.45f), new Color(0.85f, 0.4f, 0.9f), new Color(1f, 0.55f, 0.2f),
    };
    public static readonly Color IcingPink = new Color(1f, 0.72f, 0.82f);
    public static readonly Color IcingBlue = new Color(0.45f, 0.7f, 1f);
    static readonly Color Sponge = new Color(0.98f, 0.85f, 0.55f);    // vanilla sponge
    static readonly Color Jam = new Color(0.8f, 0.1f, 0.2f);          // strawberry jam filling
    static readonly Color CakeWhite = new Color(0.99f, 0.97f, 0.93f);
    static readonly Color Black = new Color(0.05f, 0.05f, 0.06f);

    // ================= Balloons =================

    // One shiny balloon with a little knot and a string hanging down "stringLength" metres
    public static Transform Balloon(Transform parent, Vector3 position, Color color, float stringLength)
    {
        Transform balloon = new GameObject("Balloon").transform;
        balloon.SetParent(parent, false);
        balloon.localPosition = position;
        Shapes.Part(PrimitiveType.Sphere, "Balloon Skin", Vector3.zero, new Vector3(0.27f, 0.32f, 0.27f), color, balloon, false, 0.85f);
        Shapes.Part(PrimitiveType.Sphere, "Balloon Knot", new Vector3(0f, -0.165f, 0f), Vector3.one * 0.025f, color * 0.85f, balloon, false, 0.6f);
        if (stringLength > 0f)
            Shapes.Part(PrimitiveType.Cube, "Balloon String", new Vector3(0f, -0.17f - stringLength / 2f, 0f), new Vector3(0.004f, stringLength, 0.004f), Color.white, balloon, false);
        return balloon;
    }

    // A bunch of helium balloons floating together, their strings tied to one spot ("anchor") on the floor or a chair
    public static Transform BalloonBunch(Transform parent, Vector3 anchor, int count, float height, int seed)
    {
        Transform bunch = new GameObject("Balloon Bunch").transform;
        bunch.SetParent(parent, false);
        bunch.localPosition = anchor;
        System.Random random = new System.Random(seed);
        for (int i = 0; i < count; i++)
        {
            float angle = i * Mathf.PI * 2f / count + (float)random.NextDouble() * 0.5f;
            Vector3 top = new Vector3(Mathf.Cos(angle) * 0.17f, height + (float)random.NextDouble() * 0.25f, Mathf.Sin(angle) * 0.17f);
            Balloon(bunch, top, PartyColors[(i + seed) % PartyColors.Length], 0f);
            Vector3 along = (top + Vector3.down * 0.17f);
            Shapes.Part(PrimitiveType.Cube, "Balloon String", along / 2f, new Vector3(0.004f, along.magnitude, 0.004f), Color.white,
                Quaternion.FromToRotation(Vector3.up, along).eulerAngles, bunch, false);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Balloon Weight", new Vector3(0f, 0.03f, 0f), new Vector3(0.08f, 0.03f, 0.08f), PartyColors[seed % PartyColors.Length], bunch, false, 0.7f);
        return bunch;
    }

    // Shreds of a popped balloon lying on the floor
    public static void PoppedBalloon(Transform parent, Vector3 position, Color color, int seed)
    {
        System.Random random = new System.Random(seed);
        for (int i = 0; i < 5; i++)
        {
            Vector3 spot = position + new Vector3(((float)random.NextDouble() - 0.5f) * 0.35f, 0.004f, ((float)random.NextDouble() - 0.5f) * 0.35f);
            Shapes.Part(PrimitiveType.Cube, "Balloon Shred", spot, new Vector3(0.04f + (float)random.NextDouble() * 0.05f, 0.004f, 0.03f), color, new Vector3(0f, (float)random.NextDouble() * 180f, 0f), parent, false, 0.7f);
        }
        Shapes.Part(PrimitiveType.Sphere, "Balloon Knot", position + new Vector3(0.05f, 0.012f, 0f), Vector3.one * 0.025f, color * 0.85f, parent, false, 0.6f);
    }

    // ================= Presents =================

    // A wrapped present: a box in shiny paper, a ribbon both ways round it and a bow on top
    public static Transform Present(Transform parent, Vector3 position, Vector3 size, Color paper, Color ribbon, float yaw)
    {
        Transform present = new GameObject("Present").transform;
        present.SetParent(parent, false);
        present.localPosition = position;
        present.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Present Box", new Vector3(0f, size.y / 2f, 0f), size, paper, present, true, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Present Ribbon", new Vector3(0f, size.y / 2f, 0f), new Vector3(size.x + 0.004f, size.y + 0.004f, 0.03f), ribbon, present, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Present Ribbon", new Vector3(0f, size.y / 2f, 0f), new Vector3(0.03f, size.y + 0.004f, size.z + 0.004f), ribbon, present, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Present Bow", new Vector3(side * 0.035f, size.y + 0.02f, 0f), new Vector3(0.06f, 0.035f, 0.035f), ribbon, new Vector3(0f, 0f, side * -25f), present, false, 0.6f);
        return present;
    }

    // A little gift tag with writing, lying flat ("yaw" = which way the top of the writing points)
    public static Transform GiftTag(Transform parent, Vector3 position, float yaw, string text)
    {
        Transform tag = SchoolProps.FlatOn(parent, "Gift Tag", position, yaw);
        Shapes.Part(PrimitiveType.Cube, "Tag Card", new Vector3(0f, 0f, -0.001f), new Vector3(0.1f, 0.06f, 0.002f), new Color(1f, 0.97f, 0.88f), tag, false);
        Shapes.Part(PrimitiveType.Sphere, "Tag Hole", new Vector3(-0.04f, 0f, -0.002f), new Vector3(0.008f, 0.008f, 0.001f), new Color(0.6f, 0.5f, 0.4f), tag, false);
        SchoolProps.Write(tag, text, new Vector2(0.005f, 0f), 0.012f, new Color(0.7f, 0.1f, 0.2f));
        return tag;
    }

    // ================= The birthday cake =================

    // Meera's birthday cake on a glass stand: two vanilla sponges with strawberry jam, pink icing,
    // white piped swirls, sprinkles, candles and "MEERA" on top.
    // sliceMissing = one slice has already been cut out (the cut faces the player's side: -Z).
    public static Transform BirthdayCake(Transform parent, Vector3 tableTop, bool sliceMissing)
    {
        Transform cake = new GameObject("Birthday Cake").transform;
        cake.SetParent(parent, false);
        cake.localPosition = tableTop;
        const float Radius = 0.17f;

        // The cake stand
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand Base", new Vector3(0f, 0.01f, 0f), new Vector3(0.16f, 0.01f, 0.16f), Color.white, cake, true, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand Stem", new Vector3(0f, 0.05f, 0f), new Vector3(0.04f, 0.04f, 0.04f), Color.white, cake, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Cake Stand Plate", new Vector3(0f, 0.095f, 0f), new Vector3(0.42f, 0.006f, 0.42f), Color.white, cake, false, 0.9f);

        // The layers (a slice of 45 degrees is missing when cut: the gap points towards -Z)
        float start = sliceMissing ? 202.5f : 0f;
        float sweep = sliceMissing ? 315f : 360f;
        float y = 0.1f;
        y = CakeLayer(cake, "Cake Sponge", y, Radius, 0.06f, Sponge, start, sweep);
        y = CakeLayer(cake, "Cake Jam", y, Radius, 0.012f, Jam, start, sweep);
        y = CakeLayer(cake, "Cake Sponge", y, Radius, 0.06f, Sponge, start, sweep);
        y = CakeLayer(cake, "Cake Icing", y, Radius * 1.03f, 0.018f, IcingPink, start, sweep);
        float top = y;

        // White piped swirls round the edge, colourful sprinkles, and the candles
        for (int i = 0; i < 12; i++)
        {
            float angle = i * 30f;
            if (sliceMissing && angle > 157f && angle < 203f) continue; // no swirls over the missing slice
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Sphere, "Icing Swirl", dir * Radius * 0.85f + Vector3.up * (top + 0.012f), new Vector3(0.04f, 0.03f, 0.04f), CakeWhite, cake, false, 0.4f);
        }
        for (int i = 0; i < 18; i++)
        {
            float angle = i * 47f % 360f;
            if (sliceMissing && angle > 155f && angle < 205f) continue;
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Shapes.Part(PrimitiveType.Cube, "Sprinkle", dir * Radius * (0.25f + (i % 4) * 0.12f) + Vector3.up * (top + 0.002f), new Vector3(0.012f, 0.004f, 0.004f), PartyColors[i % PartyColors.Length], new Vector3(0f, i * 37f, 0f), cake, false, 0.5f);
        }
        for (int i = 0; i < 5; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 72f + 36f, 0f) * Vector3.forward;
            Vector3 candle = dir * Radius * 0.45f + Vector3.up * (top + 0.035f);
            Shapes.Part(PrimitiveType.Cylinder, "Candle", candle, new Vector3(0.012f, 0.035f, 0.012f), PartyColors[i % PartyColors.Length], cake, false, 0.4f);
            Shapes.Part(PrimitiveType.Cylinder, "Candle Wick", candle + Vector3.up * 0.04f, new Vector3(0.002f, 0.006f, 0.002f), Black, cake, false);
        }
        Transform name = SchoolProps.FlatOn(cake, "Cake Name", new Vector3(0f, top + 0.003f, 0.03f), 0f);
        SchoolProps.Write(name, "MEERA", Vector2.zero, 0.04f, new Color(0.85f, 0.15f, 0.4f));
        return cake;
    }

    // One round layer of cake (or the part of it left after a slice was cut)
    static float CakeLayer(Transform parent, string name, float y, float radius, float height, Color color, float start, float sweep)
    {
        Mesh mesh = CakeBuilder.CreateSectorMesh(radius, height, start, sweep);
        Shapes.MeshPart(name, mesh, new Vector3(0f, y, 0f), color, parent, 0.3f);
        return y + height;
    }

    // ================= Table things =================

    // A colourful paper plate (with a few crumbs if "crumbs" is true)
    public static void PaperPlate(Transform parent, Vector3 position, Color color, bool crumbs)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Paper Plate", position + new Vector3(0f, 0.004f, 0f), new Vector3(0.2f, 0.004f, 0.2f), color, parent, false, 0.3f);
        Shapes.Part(PrimitiveType.Cylinder, "Plate Middle", position + new Vector3(0f, 0.0085f, 0f), new Vector3(0.15f, 0.001f, 0.15f), Color.Lerp(color, Color.white, 0.6f), parent, false, 0.3f);
        if (crumbs) SchoolProps.Blobs(parent, position + new Vector3(0f, 0.012f, 0f), new Vector3(0.1f, 0.004f, 0.1f), 7, 0.012f, Sponge, 0.2f, 7);
    }

    // A paper party cup
    public static void PartyCup(Transform parent, Vector3 position, Color color)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Party Cup", position + new Vector3(0f, 0.05f, 0f), new Vector3(0.07f, 0.05f, 0.07f), color, parent, false, 0.4f);
        Shapes.Part(PrimitiveType.Cylinder, "Cup Juice", position + new Vector3(0f, 0.088f, 0f), new Vector3(0.062f, 0.002f, 0.062f), new Color(1f, 0.6f, 0.1f), parent, false, 0.8f);
    }

    // A folded name card standing on a table. "facing" = the direction its writing faces (towards the reader).
    public static Transform NameCard(Transform parent, Vector3 position, Vector3 facing, string name, Color card)
    {
        Transform holder = new GameObject("Name Card " + name).transform;
        holder.SetParent(parent, false);
        holder.localPosition = position;
        holder.localRotation = Quaternion.LookRotation(-facing);
        Shapes.Part(PrimitiveType.Cube, "Name Card", new Vector3(0f, 0.035f, 0f), new Vector3(0.14f, 0.07f, 0.004f), card, new Vector3(-12f, 0f, 0f), holder, false, 0.2f);
        Transform words = new GameObject("Card Words").transform;
        words.SetParent(holder, false);
        words.localPosition = new Vector3(0f, 0.035f, -0.006f);
        words.localRotation = Quaternion.Euler(-12f, 0f, 0f);
        Shapes.Text(words, name, Vector3.zero, 0.024f, new Color(0.15f, 0.15f, 0.35f));
        return holder;
    }

    // A cone-shaped party hat with stripes and a pom-pom on top
    public static Transform PartyHat(Transform parent, Vector3 position, Color color, Vector3 rotation)
    {
        Transform hat = new GameObject("Party Hat").transform;
        hat.SetParent(parent, false);
        hat.localPosition = position;
        hat.localRotation = Quaternion.Euler(rotation);
        Mesh cone = SmoothMesh.Loft(new[]
        {
            new SmoothMesh.Ring(0f, 0.07f, 0.07f),
            new SmoothMesh.Ring(0.1f, 0.038f, 0.038f),
            new SmoothMesh.Ring(0.19f, 0.004f, 0.004f),
        });
        Shapes.MeshPart("Hat Cone", cone, Vector3.zero, color, hat, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Stripe", new Vector3(0f, 0.06f, 0f), new Vector3(0.105f, 0.008f, 0.105f), Color.white, hat, false, 0.5f);
        Shapes.Part(PrimitiveType.Sphere, "Hat Pom-pom", new Vector3(0f, 0.2f, 0f), Vector3.one * 0.035f, Color.white, hat, false, 0.1f);
        return hat;
    }

    // ================= Photos with times on them =================

    // One instant photo: white frame, a little picture inside, and the time written underneath.
    // drawing: "cake", "cake cut", "presents", "presents gap", "party" - a simple picture of what was photographed.
    public static void Photo(Transform board, Vector2 centre, string time, string drawing)
    {
        const float W = 0.2f, H = 0.24f;
        Shapes.Part(PrimitiveType.Cube, "Photo Frame", new Vector3(centre.x, centre.y, -0.003f), new Vector3(W, H, 0.003f), Color.white, board, false, 0.3f);
        Vector2 picture = centre + new Vector2(0f, 0.025f);
        Shapes.Part(PrimitiveType.Cube, "Photo Picture", new Vector3(picture.x, picture.y, -0.005f), new Vector3(W * 0.85f, H * 0.62f, 0.001f), new Color(0.95f, 0.85f, 0.7f), board, false, 0.3f);
        switch (drawing)
        {
            case "cake":
            case "cake cut":
                Shapes.Part(PrimitiveType.Cube, "Photo Cake", new Vector3(picture.x, picture.y - 0.02f, -0.006f), new Vector3(0.1f, 0.05f, 0.001f), IcingPink, board, false);
                for (int i = 0; i < 5; i++)
                    Shapes.Part(PrimitiveType.Cube, "Photo Candle", new Vector3(picture.x - 0.04f + i * 0.02f, picture.y + 0.015f, -0.006f), new Vector3(0.005f, 0.02f, 0.001f), PartyColors[i], board, false);
                if (drawing == "cake cut") // a slice-shaped gap in the front of the cake
                    Shapes.Part(PrimitiveType.Cube, "Photo Missing Slice", new Vector3(picture.x + 0.025f, picture.y - 0.02f, -0.0065f), new Vector3(0.025f, 0.05f, 0.001f), new Color(0.95f, 0.85f, 0.7f), board, false);
                break;
            case "presents":
            case "presents gap":
                for (int i = 0; i < 4; i++)
                {
                    if (drawing == "presents gap" && i == 1) continue; // the big present is missing
                    float size = i == 1 ? 0.05f : 0.032f;
                    Shapes.Part(PrimitiveType.Cube, "Photo Present", new Vector3(picture.x - 0.06f + i * 0.04f, picture.y - 0.045f + size / 2f, -0.006f), new Vector3(size, size, 0.001f), PartyColors[i + 1], board, false);
                }
                break;
            default: // smiling party guests
                for (int i = 0; i < 3; i++)
                {
                    Shapes.Part(PrimitiveType.Sphere, "Photo Face", new Vector3(picture.x - 0.05f + i * 0.05f, picture.y, -0.006f), new Vector3(0.035f, 0.035f, 0.001f), new Color(0.8f, 0.6f, 0.45f), board, false);
                    Shapes.Part(PrimitiveType.Cube, "Photo Body", new Vector3(picture.x - 0.05f + i * 0.05f, picture.y - 0.04f, -0.006f), new Vector3(0.035f, 0.035f, 0.001f), PartyColors[i + 2], board, false);
                }
                break;
        }
        SchoolProps.Write(board, time, centre + new Vector2(0f, -H * 0.38f), 0.028f, new Color(0.15f, 0.15f, 0.35f)).transform.localPosition += new Vector3(0f, 0f, -0.002f);
    }

    // ================= Animals and magic things =================

    // A small brown-and-white puppy standing, with a wagging-ready tail. yaw = which way it looks.
    public static Transform Puppy(Transform parent, Vector3 position, float yaw)
    {
        Color fur = new Color(0.6f, 0.4f, 0.22f);
        Transform puppy = new GameObject("Puppy").transform;
        puppy.SetParent(parent, false);
        puppy.localPosition = position;
        puppy.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Capsule, "Puppy Body", new Vector3(0f, 0.2f, 0f), new Vector3(0.16f, 0.15f, 0.16f), fur, new Vector3(90f, 0f, 0f), puppy, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Puppy Chest", new Vector3(0f, 0.19f, 0.1f), new Vector3(0.13f, 0.13f, 0.1f), Color.white, puppy, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Puppy Head", new Vector3(0f, 0.31f, 0.17f), new Vector3(0.14f, 0.13f, 0.14f), fur, puppy, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Puppy Snout", new Vector3(0f, 0.29f, 0.25f), new Vector3(0.07f, 0.06f, 0.08f), Color.white, puppy, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Puppy Nose", new Vector3(0f, 0.305f, 0.29f), Vector3.one * 0.025f, Black, puppy, false, 0.8f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Puppy Ear", new Vector3(side * 0.07f, 0.32f, 0.15f), new Vector3(0.04f, 0.1f, 0.06f), fur * 0.7f, new Vector3(0f, 0f, side * 25f), puppy, false);
            Shapes.Part(PrimitiveType.Sphere, "Puppy Eye", new Vector3(side * 0.035f, 0.335f, 0.235f), Vector3.one * 0.02f, Black, puppy, false, 0.9f);
            for (int end = -1; end <= 1; end += 2)
                Shapes.Part(PrimitiveType.Capsule, "Puppy Leg", new Vector3(side * 0.05f, 0.07f, end * 0.09f), new Vector3(0.045f, 0.07f, 0.045f), end > 0 ? Color.white : fur, puppy, false);
        }
        Shapes.Part(PrimitiveType.Capsule, "Puppy Tail", new Vector3(0f, 0.27f, -0.15f), new Vector3(0.025f, 0.07f, 0.025f), fur, new Vector3(-40f, 0f, 0f), puppy, false);
        return puppy;
    }

    // Small muddy paw prints, one after another from "from" to "to"
    public static void PawPrints(Transform parent, Vector3 from, Vector3 to, int count, Color mud)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 spot = Vector3.Lerp(from, to, i / (float)Mathf.Max(1, count - 1)) + new Vector3((i % 2) * 0.06f - 0.03f, 0f, 0f);
            Shapes.Part(PrimitiveType.Sphere, "Paw Print", spot + Vector3.up * 0.003f, new Vector3(0.04f, 0.003f, 0.035f), mud, parent, false, 0.2f);
            for (int toe = -1; toe <= 1; toe++)
                Shapes.Part(PrimitiveType.Sphere, "Paw Toe", spot + new Vector3(toe * 0.016f, 0.003f, 0.03f), new Vector3(0.013f, 0.003f, 0.013f), mud, parent, false, 0.2f);
        }
    }

    // The magician's top hat, upside down or the right way up, with a red band
    public static Transform TopHat(Transform parent, Vector3 position, bool upsideDown)
    {
        Color felt = new Color(0.08f, 0.08f, 0.1f);
        Transform hat = new GameObject("Magician's Top Hat").transform;
        hat.SetParent(parent, false);
        hat.localPosition = position + (upsideDown ? new Vector3(0f, 0.24f, 0f) : Vector3.zero);
        hat.localRotation = upsideDown ? Quaternion.Euler(180f, 0f, 0f) : Quaternion.identity;
        Shapes.Part(PrimitiveType.Cylinder, "Hat Brim", new Vector3(0f, 0.003f, 0f), new Vector3(0.34f, 0.006f, 0.34f), felt, hat, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Crown", new Vector3(0f, 0.12f, 0f), new Vector3(0.22f, 0.12f, 0.22f), felt, hat, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Hat Band", new Vector3(0f, 0.03f, 0f), new Vector3(0.225f, 0.025f, 0.225f), new Color(0.7f, 0.08f, 0.12f), hat, false, 0.4f);
        if (upsideDown) Shapes.Part(PrimitiveType.Cylinder, "Hat Inside", new Vector3(0f, 0.239f, 0f), new Vector3(0.2f, 0.002f, 0.2f), new Color(0.6f, 0.1f, 0.15f), hat, false);
        return hat;
    }

    // A white toy rabbit sitting up, with long ears
    public static void ToyRabbit(Transform parent, Vector3 position, float yaw)
    {
        Transform rabbit = new GameObject("Toy Rabbit").transform;
        rabbit.SetParent(parent, false);
        rabbit.localPosition = position;
        rabbit.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Color fur = new Color(0.97f, 0.97f, 0.95f);
        Shapes.Part(PrimitiveType.Sphere, "Rabbit Body", new Vector3(0f, 0.07f, 0f), new Vector3(0.12f, 0.14f, 0.12f), fur, rabbit, false, 0.1f);
        Shapes.Part(PrimitiveType.Sphere, "Rabbit Head", new Vector3(0f, 0.17f, 0.02f), Vector3.one * 0.09f, fur, rabbit, false, 0.1f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Capsule, "Rabbit Ear", new Vector3(side * 0.02f, 0.25f, 0f), new Vector3(0.03f, 0.06f, 0.015f), fur, new Vector3(0f, 0f, side * -10f), rabbit, false);
            Shapes.Part(PrimitiveType.Sphere, "Rabbit Eye", new Vector3(side * 0.02f, 0.18f, 0.06f), Vector3.one * 0.012f, new Color(0.9f, 0.3f, 0.4f), rabbit, false, 0.8f);
        }
    }

    // A magic wand: black with white tips, lying down
    public static Transform Wand(Transform parent, Vector3 position, float yaw)
    {
        Transform wand = new GameObject("Magic Wand").transform;
        wand.SetParent(parent, false);
        wand.localPosition = position;
        wand.localRotation = Quaternion.Euler(0f, yaw, 90f);
        Shapes.Part(PrimitiveType.Cylinder, "Wand Stick", Vector3.zero, new Vector3(0.014f, 0.17f, 0.014f), Black, wand, false, 0.7f);
        for (int end = -1; end <= 1; end += 2)
            Shapes.Part(PrimitiveType.Cylinder, "Wand Tip", new Vector3(0f, end * 0.155f, 0f), new Vector3(0.016f, 0.02f, 0.016f), Color.white, wand, false, 0.7f);
        return wand;
    }
}

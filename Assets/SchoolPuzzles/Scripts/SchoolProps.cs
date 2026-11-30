using UnityEngine;

// SchoolProps builds the small things found in a school: chairs, wall clocks, notes and registers
// with real writing on them, school bags, lunch boxes, a football, paper planes, a teacup, trophies,
// a science-fair volcano, Mr. Bones the skeleton, and a kitten. SchoolBuilder uses them to fill the
// rooms, and the puzzles use them for their clues.
// Positions are local to the parent (or world positions when the parent is null), in metres.
public static class SchoolProps
{
    // ---------- Colours ----------
    public static readonly Color Paper = new Color(0.97f, 0.96f, 0.92f);
    public static readonly Color Ink = new Color(0.1f, 0.12f, 0.35f);       // blue-black pen
    public static readonly Color PencilGrey = new Color(0.3f, 0.3f, 0.32f);
    public static readonly Color ChalkWhite = new Color(0.95f, 0.95f, 0.92f);
    public static readonly Color Bone = new Color(0.92f, 0.89f, 0.8f);
    public static readonly Color Gold = new Color(0.95f, 0.75f, 0.25f);
    public static readonly Color FoamPink = new Color(1f, 0.55f, 0.75f);
    static readonly Color Wood = new Color(0.6f, 0.42f, 0.25f);
    static readonly Color DarkHole = new Color(0.12f, 0.1f, 0.09f);
    static readonly Color Steel = new Color(0.72f, 0.74f, 0.77f);
    static readonly Color Black = new Color(0.04f, 0.04f, 0.04f);

    // ================= Writing and drawing on surfaces =================

    // A holder lying on a surface whose outside points along "outward" (e.g. a wall facing +X).
    // Things put in it at local (x, y) are drawn on the surface: x = to the right and y = up,
    // as seen by someone looking at the surface; small negative z = just in front of it.
    public static Transform OnSurface(Transform parent, string name, Vector3 point, Vector3 outward)
    {
        Transform holder = new GameObject(name).transform;
        holder.SetParent(parent, false);
        holder.localPosition = point;
        holder.localRotation = Quaternion.LookRotation(-outward, Mathf.Abs(outward.y) > 0.9f ? Vector3.forward : Vector3.up);
        return holder;
    }

    // A holder lying flat on a table or the floor, readable by someone standing at its "bottom" edge.
    // yaw = which way the top of the writing points (0 = north, +Z).
    public static Transform FlatOn(Transform parent, string name, Vector3 point, float yaw)
    {
        Transform holder = new GameObject(name).transform;
        holder.SetParent(parent, false);
        holder.localPosition = point;
        holder.localRotation = Quaternion.Euler(90f, yaw, 0f); // its +Z points down, its "up" points along yaw
        return holder;
    }

    // A straight line drawn on a surface holder (chalk, pen, paint), from a to b
    public static void Line(Transform surface, Vector2 a, Vector2 b, float width, Color color, float depth = 0.003f)
    {
        Vector2 along = b - a;
        if (along.sqrMagnitude < 0.0000001f) return; // nothing to draw
        float angle = Mathf.Atan2(along.y, along.x) * Mathf.Rad2Deg;
        Vector2 middle = (a + b) / 2f;
        Shapes.Part(PrimitiveType.Cube, "Line", new Vector3(middle.x, middle.y, -depth / 2f), new Vector3(along.magnitude + width * 0.6f, width, depth),
            color, new Vector3(0f, 0f, angle), surface, false, 0.05f);
    }

    // A circle (or an oval: radiusY can differ) drawn on a surface holder
    public static void Circle(Transform surface, Vector2 centre, float radius, float width, Color color, int segments = 16, float radiusY = -1f)
    {
        if (radiusY < 0f) radiusY = radius;
        for (int i = 0; i < segments; i++)
        {
            float a1 = i * Mathf.PI * 2f / segments, a2 = (i + 1) * Mathf.PI * 2f / segments;
            Line(surface, centre + new Vector2(Mathf.Cos(a1) * radius, Mathf.Sin(a1) * radiusY),
                          centre + new Vector2(Mathf.Cos(a2) * radius, Mathf.Sin(a2) * radiusY), width, color);
        }
    }

    // Writing on a surface holder at (x, y)
    public static TextMesh Write(Transform surface, string text, Vector2 position, float letterHeight, Color color, TextAnchor anchor = TextAnchor.MiddleCenter)
    {
        return Shapes.Text(surface, text, new Vector3(position.x, position.y, -0.004f), letterHeight, color, anchor);
    }

    // A cat face with big round glasses, drawn with lines (the blackboard drawing and Priya's sketch).
    // size = how wide the face is.
    public static void DrawCatWithGlasses(Transform surface, Vector2 centre, float size, Color line, Color glasses, float width)
    {
        float r = size / 2f;
        Circle(surface, centre, r, width, line, 20, r * 0.85f);                                   // face
        for (int side = -1; side <= 1; side += 2)
        {
            Vector2 earBase1 = centre + new Vector2(side * r * 0.85f, r * 0.45f);
            Vector2 earBase2 = centre + new Vector2(side * r * 0.25f, r * 0.82f);
            Vector2 earTip = centre + new Vector2(side * r * 0.8f, r * 1.25f);
            Line(surface, earBase1, earTip, width, line);                                          // pointy ears
            Line(surface, earTip, earBase2, width, line);
            Circle(surface, centre + new Vector2(side * r * 0.38f, r * 0.15f), r * 0.27f, width, glasses, 12); // round glasses
            for (int w = -1; w <= 1; w++)                                                           // whiskers
                Line(surface, centre + new Vector2(side * r * 0.25f, -r * 0.3f), centre + new Vector2(side * r * 1.15f, -r * 0.25f + w * r * 0.15f), width * 0.7f, line);
        }
        Line(surface, centre + new Vector2(-r * 0.11f, r * 0.15f), centre + new Vector2(r * 0.11f, r * 0.15f), width, glasses); // glasses bridge
        Line(surface, centre + new Vector2(-r * 0.07f, -r * 0.18f), centre + new Vector2(r * 0.07f, -r * 0.18f), width * 1.4f, line); // nose
        Line(surface, centre + new Vector2(0f, -r * 0.2f), centre + new Vector2(-r * 0.15f, -r * 0.42f), width, line);              // smile
        Line(surface, centre + new Vector2(0f, -r * 0.2f), centre + new Vector2(r * 0.15f, -r * 0.42f), width, line);
    }

    // ================= Furniture =================

    // A plain wooden school chair. yaw = which way someone sitting on it faces (0 = north, +Z).
    public static Transform Chair(Transform parent, Vector3 position, float yaw, Color color)
    {
        Transform chair = new GameObject("Chair").transform;
        chair.SetParent(parent, false);
        chair.localPosition = position;
        chair.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Seat", new Vector3(0f, 0.45f, 0f), new Vector3(0.42f, 0.04f, 0.42f), color, chair);
        Shapes.Part(PrimitiveType.Cube, "Back Rest", new Vector3(0f, 0.82f, -0.19f), new Vector3(0.42f, 0.2f, 0.03f), color, chair, false);
        for (int x = -1; x <= 1; x += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Back Post", new Vector3(x * 0.19f, 0.68f, -0.19f), new Vector3(0.035f, 0.46f, 0.035f), color * 0.9f, chair, false);
            for (int z = -1; z <= 1; z += 2)
                Shapes.Part(PrimitiveType.Cube, "Leg", new Vector3(x * 0.19f, 0.22f, z * 0.19f), new Vector3(0.035f, 0.44f, 0.035f), color * 0.9f, chair, false);
        }
        return chair;
    }

    // ================= Wall clock =================

    // A round wall clock whose hands can be moved (puzzles about times use it)
    public class WallClock
    {
        public Transform hourHand, minuteHand;
        public float radius;

        // Point the hands at a time, e.g. Set(12, 40)
        public void Set(int hours, int minutes)
        {
            float minuteAngle = minutes * 6f;                       // 360 degrees / 60 minutes
            float hourAngle = (hours % 12) * 30f + minutes * 0.5f;  // 360 / 12 hours, plus a little for the minutes
            hourHand.localRotation = Quaternion.Euler(0f, 0f, -hourAngle);   // turning clockwise as seen from the front
            minuteHand.localRotation = Quaternion.Euler(0f, 0f, -minuteAngle);
        }
    }

    // A wall clock on a surface facing "outward": white face, black rim, hour marks and two hands
    public static WallClock BuildWallClock(Transform parent, Vector3 centre, Vector3 outward, float radius, int hours, int minutes)
    {
        Transform clock = OnSurface(parent, "Wall Clock", centre, outward);
        Shapes.Part(PrimitiveType.Cylinder, "Clock Rim", new Vector3(0f, 0f, -0.02f), new Vector3(radius * 2.2f, 0.02f, radius * 2.2f), Black, new Vector3(90f, 0f, 0f), clock, false, 0.6f);
        Shapes.Part(PrimitiveType.Cylinder, "Clock Face", new Vector3(0f, 0f, -0.042f), new Vector3(radius * 2f, 0.003f, radius * 2f), Color.white, new Vector3(90f, 0f, 0f), clock, false, 0.4f);
        for (int i = 0; i < 12; i++)
        {
            float a = i * 30f * Mathf.Deg2Rad;
            Vector2 mark = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * radius * 0.82f;
            float markSize = i % 3 == 0 ? radius * 0.16f : radius * 0.08f; // 12, 3, 6 and 9 have longer marks
            Shapes.Part(PrimitiveType.Cube, "Hour Mark", new Vector3(mark.x, mark.y, -0.046f), new Vector3(radius * 0.04f, markSize, 0.003f), Black, new Vector3(0f, 0f, -i * 30f), clock, false);
        }

        // Each hand turns around the middle of the clock (its pivot), pointing up at 12 o'clock
        WallClock result = new WallClock { radius = radius };
        result.hourHand = ClockHand(clock, "Hour Hand", radius * 0.5f, radius * 0.07f, -0.05f);
        result.minuteHand = ClockHand(clock, "Minute Hand", radius * 0.78f, radius * 0.045f, -0.054f);
        Shapes.Part(PrimitiveType.Cylinder, "Clock Pin", new Vector3(0f, 0f, -0.056f), new Vector3(radius * 0.1f, 0.004f, radius * 0.1f), Black, new Vector3(90f, 0f, 0f), clock, false);
        result.Set(hours, minutes);
        return result;
    }

    // One clock hand: a thin black bar on a pivot in the middle of the clock
    static Transform ClockHand(Transform clock, string name, float length, float width, float depth)
    {
        Transform pivot = new GameObject(name).transform;
        pivot.SetParent(clock, false);
        pivot.localPosition = new Vector3(0f, 0f, depth);
        Shapes.Part(PrimitiveType.Cube, name + " Bar", new Vector3(0f, length / 2f, 0f), new Vector3(width, length, 0.004f), Black, pivot, false);
        return pivot;
    }

    // ================= Paper things =================

    // A sheet of paper lying flat, with some writing on it. yaw = which way the top of the page points.
    public static Transform Note(Transform parent, Vector3 position, float yaw, Vector2 size, string text, float letterHeight, Color ink)
    {
        Transform note = FlatOn(parent, "Note", position, yaw);
        Shapes.Part(PrimitiveType.Cube, "Paper", new Vector3(0f, 0f, -0.001f), new Vector3(size.x, size.y, 0.002f), Paper, note, false, 0.05f);
        Write(note, text, Vector2.zero, letterHeight, ink);
        return note;
    }

    // An open book or register lying on a table: a coloured cover, two white pages, and lines of
    // writing on the right-hand page. yaw = which way the top of the pages points.
    public static Transform OpenBook(Transform parent, Vector3 position, float yaw, Color cover, string[] rightPageLines, float letterHeight, Color ink, float pageWidth = 0.2f, float pageHeight = 0.28f)
    {
        Transform book = FlatOn(parent, "Open Book", position, yaw);
        // (In this holder, smaller z = higher up: the cover lies on the table, the pages lie on the cover)
        Shapes.Part(PrimitiveType.Cube, "Book Cover", new Vector3(0f, 0f, -0.004f), new Vector3(pageWidth * 2.1f, pageHeight * 1.05f, 0.008f), cover, book, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Page", new Vector3(side * pageWidth / 2f, 0f, -0.014f), new Vector3(pageWidth * 0.98f, pageHeight, 0.012f), Paper, book, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Spine Fold", new Vector3(0f, 0f, -0.0205f), new Vector3(0.004f, pageHeight, 0.002f), Paper * 0.8f, book, false);
        Transform pages = new GameObject("Page Surface").transform; // the top of the pages, for the lines and the writing
        pages.SetParent(book, false);
        pages.localPosition = new Vector3(0f, 0f, -0.02f);

        // Ruled lines on both pages, then the writing on the right page, top to bottom
        for (int i = 0; i < 9; i++)
            for (int side = -1; side <= 1; side += 2)
                Line(pages, new Vector2(side * 0.01f, pageHeight * 0.4f - i * pageHeight * 0.1f), new Vector2(side * pageWidth * 0.95f, pageHeight * 0.4f - i * pageHeight * 0.1f), 0.0015f, new Color(0.6f, 0.7f, 0.9f), 0.001f);
        for (int i = 0; i < rightPageLines.Length; i++)
            Write(pages, rightPageLines[i], new Vector2(pageWidth * 0.08f, pageHeight * 0.37f - i * letterHeight * 1.5f), letterHeight, ink, TextAnchor.MiddleLeft);
        return book;
    }

    // A closed exercise book lying flat, with a name label on its cover
    public static Transform ClosedBook(Transform parent, Vector3 position, float yaw, Color cover, string label)
    {
        Transform book = FlatOn(parent, "Exercise Book", position, yaw);
        Shapes.Part(PrimitiveType.Cube, "Book", new Vector3(0f, 0f, -0.006f), new Vector3(0.17f, 0.23f, 0.012f), cover, book, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Name Label", new Vector3(0f, 0.04f, -0.0125f), new Vector3(0.12f, 0.05f, 0.001f), Paper, book, false);
        Transform coverTop = new GameObject("Cover").transform;
        coverTop.SetParent(book, false);
        coverTop.localPosition = new Vector3(0f, 0f, -0.013f);
        if (label != "") Write(coverTop, label, new Vector2(0f, 0.04f), 0.018f, Ink);
        return book;
    }

    // A folded paper plane. rotation = which way it points and how it is tipped (degrees).
    public static Transform PaperPlane(Transform parent, Vector3 position, Vector3 rotation, Color color)
    {
        Transform plane = new GameObject("Paper Plane").transform;
        plane.SetParent(parent, false);
        plane.localPosition = position;
        plane.localRotation = Quaternion.Euler(rotation);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Wing", new Vector3(side * 0.035f, 0.012f, -0.01f), new Vector3(0.07f, 0.002f, 0.2f), color, new Vector3(0f, side * 10f, side * -12f), plane, false, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Keel", new Vector3(0f, -0.002f, -0.02f), new Vector3(0.003f, 0.03f, 0.17f), color * 0.95f, plane, false);
        // A few blue lines show it was a page from an exercise book
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Page Line", new Vector3(0.035f, 0.0135f, -0.06f + i * 0.04f), new Vector3(0.05f, 0.0008f, 0.002f), new Color(0.55f, 0.65f, 0.9f), new Vector3(0f, 10f, -12f), plane, false);
        return plane;
    }

    // ================= Bags, boxes and other things children carry =================

    // A school bag standing up, with a front pocket, a top handle and shoulder straps at the back.
    // yaw = which way its front faces.
    public static Transform SchoolBag(Transform parent, Vector3 position, float yaw, Color color)
    {
        Transform bag = new GameObject("School Bag").transform;
        bag.SetParent(parent, false);
        bag.localPosition = position;
        bag.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Bag Body", new Vector3(0f, 0.19f, 0f), new Vector3(0.3f, 0.36f, 0.14f), color, bag, false, 0.2f);
        Shapes.Part(PrimitiveType.Capsule, "Bag Top", new Vector3(0f, 0.37f, 0f), new Vector3(0.14f, 0.15f, 0.14f), color, new Vector3(0f, 0f, 90f), bag, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Front Pocket", new Vector3(0f, 0.12f, 0.08f), new Vector3(0.24f, 0.16f, 0.04f), color * 0.8f, bag, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Zip", new Vector3(0f, 0.2f, 0.1f), new Vector3(0.2f, 0.008f, 0.004f), Black, bag, false);
        Shapes.Part(PrimitiveType.Cube, "Handle", new Vector3(0f, 0.47f, 0f), new Vector3(0.08f, 0.02f, 0.02f), Black, bag, false);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Strap", new Vector3(side * 0.08f, 0.2f, -0.08f), new Vector3(0.04f, 0.34f, 0.015f), Black, bag, false);
        return bag;
    }

    // A plastic lunch box with a lighter lid, side clips and a name sticker on top (empty name = no sticker)
    public static Transform LunchBox(Transform parent, Vector3 position, float yaw, Color color, string name)
    {
        Transform box = new GameObject("Lunch Box").transform;
        box.SetParent(parent, false);
        box.localPosition = position;
        box.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cube, "Box", new Vector3(0f, 0.035f, 0f), new Vector3(0.2f, 0.07f, 0.13f), color, box, false, 0.5f);
        Shapes.Part(PrimitiveType.Cube, "Lid", new Vector3(0f, 0.078f, 0f), new Vector3(0.21f, 0.018f, 0.14f), Color.Lerp(color, Color.white, 0.35f), box, false, 0.6f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Cube, "Clip", new Vector3(side * 0.106f, 0.065f, 0f), new Vector3(0.008f, 0.03f, 0.05f), Color.white, box, false, 0.5f);
        if (name != "")
        {
            Shapes.Part(PrimitiveType.Cube, "Name Sticker", new Vector3(0f, 0.088f, 0f), new Vector3(0.12f, 0.002f, 0.05f), Color.white, box, false);
            Transform words = FlatOn(box, "Sticker Words", new Vector3(0f, 0.09f, 0f), 0f);
            Write(words, name, Vector2.zero, 0.028f, new Color(0.85f, 0.1f, 0.1f));
        }
        return box;
    }

    // A black-and-white football (white ball with twelve black patches)
    public static Transform Football(Transform parent, Vector3 position, float radius = 0.11f)
    {
        Transform ball = new GameObject("Football").transform;
        ball.SetParent(parent, false);
        ball.localPosition = position;
        Shapes.Part(PrimitiveType.Sphere, "Ball", Vector3.zero, Vector3.one * radius * 2f, Color.white, ball, false, 0.5f);

        // The patches sit on the 12 corners of an icosahedron (the shape a real football is made from)
        const float Phi = 1.618f;
        Vector3[] corners =
        {
            new Vector3(0, 1, Phi), new Vector3(0, -1, Phi), new Vector3(0, 1, -Phi), new Vector3(0, -1, -Phi),
            new Vector3(1, Phi, 0), new Vector3(-1, Phi, 0), new Vector3(1, -Phi, 0), new Vector3(-1, -Phi, 0),
            new Vector3(Phi, 0, 1), new Vector3(-Phi, 0, 1), new Vector3(Phi, 0, -1), new Vector3(-Phi, 0, -1),
        };
        foreach (Vector3 corner in corners)
        {
            Vector3 dir = corner.normalized;
            Shapes.Part(PrimitiveType.Sphere, "Patch", dir * radius * 0.93f, new Vector3(radius * 0.62f, radius * 0.62f, radius * 0.18f), Black,
                Quaternion.LookRotation(dir).eulerAngles, ball, false, 0.5f);
        }
        return ball;
    }

    // A cup of tea on a saucer
    public static Transform Teacup(Transform parent, Vector3 position, Color cupColor)
    {
        Transform cup = new GameObject("Teacup").transform;
        cup.SetParent(parent, false);
        cup.localPosition = position;
        Shapes.Part(PrimitiveType.Cylinder, "Saucer", new Vector3(0f, 0.004f, 0f), new Vector3(0.14f, 0.004f, 0.14f), cupColor, cup, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Cup", new Vector3(0f, 0.04f, 0f), new Vector3(0.075f, 0.035f, 0.075f), cupColor, cup, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Tea", new Vector3(0f, 0.072f, 0f), new Vector3(0.066f, 0.002f, 0.066f), new Color(0.55f, 0.33f, 0.18f), cup, false, 0.8f);
        Shapes.Part(PrimitiveType.Cube, "Cup Handle", new Vector3(0.045f, 0.045f, 0f), new Vector3(0.015f, 0.04f, 0.012f), cupColor, cup, false, 0.7f);
        return cup;
    }

    // A piece of chalk lying down
    public static void Chalk(Transform parent, Vector3 position, float yaw, Color color)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Chalk", position, new Vector3(0.011f, 0.03f, 0.011f), color, new Vector3(90f, yaw, 0f), parent, false, 0.05f);
    }

    // A long torch (flashlight): black body with a silver head
    public static Transform Torch(Transform parent, Vector3 position, float yaw)
    {
        Transform torch = new GameObject("Torch").transform;
        torch.SetParent(parent, false);
        torch.localPosition = position;
        torch.localRotation = Quaternion.Euler(0f, yaw, 0f);
        Shapes.Part(PrimitiveType.Cylinder, "Torch Body", new Vector3(0f, 0.025f, 0f), new Vector3(0.04f, 0.1f, 0.04f), Black, new Vector3(90f, 0f, 0f), torch, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Torch Head", new Vector3(0f, 0.025f, 0.12f), new Vector3(0.06f, 0.025f, 0.06f), Steel, new Vector3(90f, 0f, 0f), torch, false, 0.9f);
        GameObject lens = Shapes.Part(PrimitiveType.Cylinder, "Torch Lens", new Vector3(0f, 0.025f, 0.146f), new Vector3(0.05f, 0.002f, 0.05f), new Color(1f, 0.97f, 0.85f), new Vector3(90f, 0f, 0f), torch, false, 0.9f);
        Shapes.Glow(lens, new Color(0.3f, 0.3f, 0.25f));
        return torch;
    }

    // A small flat saucer of milk
    public static void SaucerOfMilk(Transform parent, Vector3 position)
    {
        Shapes.Part(PrimitiveType.Cylinder, "Saucer", position + new Vector3(0f, 0.006f, 0f), new Vector3(0.15f, 0.006f, 0.15f), new Color(0.85f, 0.88f, 0.95f), parent, false, 0.7f);
        Shapes.Part(PrimitiveType.Cylinder, "Milk", position + new Vector3(0f, 0.013f, 0f), new Vector3(0.12f, 0.002f, 0.12f), new Color(0.98f, 0.98f, 0.96f), parent, false, 0.9f);
    }

    // ================= Trophies =================

    // A gold cup trophy on a black base. withBat = the cricket trophy (a little gold bat and ball on the lid).
    public static Transform Trophy(Transform parent, Vector3 position, float size, Color metal, bool withBat)
    {
        Transform trophy = new GameObject(withBat ? "Cricket Trophy" : "Trophy").transform;
        trophy.SetParent(parent, false);
        trophy.localPosition = position;
        trophy.localScale = Vector3.one * size;
        Shapes.Part(PrimitiveType.Cube, "Trophy Base", new Vector3(0f, 0.04f, 0f), new Vector3(0.12f, 0.08f, 0.12f), Black, trophy, false, 0.6f);
        Shapes.Part(PrimitiveType.Cube, "Name Plate", new Vector3(0f, 0.04f, 0.061f), new Vector3(0.08f, 0.03f, 0.002f), metal, trophy, false, 0.9f);
        Shapes.Part(PrimitiveType.Cylinder, "Trophy Stem", new Vector3(0f, 0.12f, 0f), new Vector3(0.025f, 0.04f, 0.025f), metal, trophy, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Trophy Knob", new Vector3(0f, 0.165f, 0f), new Vector3(0.045f, 0.03f, 0.045f), metal, trophy, false, 0.9f);
        Shapes.Part(PrimitiveType.Sphere, "Cup Bottom", new Vector3(0f, 0.22f, 0f), new Vector3(0.12f, 0.1f, 0.12f), metal, trophy, false, 0.95f);
        Shapes.Part(PrimitiveType.Cylinder, "Cup", new Vector3(0f, 0.27f, 0f), new Vector3(0.13f, 0.055f, 0.13f), metal, trophy, false, 0.95f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Capsule, "Handle", new Vector3(side * 0.085f, 0.26f, 0f), new Vector3(0.018f, 0.05f, 0.018f), metal, new Vector3(0f, 0f, side * -20f), trophy, false, 0.95f);
        if (withBat)
        {
            Shapes.Part(PrimitiveType.Cube, "Gold Bat", new Vector3(0.02f, 0.38f, 0f), new Vector3(0.025f, 0.13f, 0.008f), metal, new Vector3(0f, 0f, -20f), trophy, false, 0.95f);
            Shapes.Part(PrimitiveType.Sphere, "Gold Ball", new Vector3(-0.035f, 0.345f, 0f), Vector3.one * 0.03f, metal, trophy, false, 0.95f);
        }
        return trophy;
    }

    // A wooden shield trophy (a plaque with a gold disc), standing up
    public static void ShieldTrophy(Transform parent, Vector3 position, float yaw)
    {
        Transform shield = new GameObject("Shield Trophy").transform;
        shield.SetParent(parent, false);
        shield.localPosition = position;
        shield.localRotation = Quaternion.Euler(-8f, yaw, 0f); // leaning back a little
        Shapes.Part(PrimitiveType.Cube, "Plaque", new Vector3(0f, 0.12f, 0f), new Vector3(0.16f, 0.22f, 0.02f), new Color(0.45f, 0.25f, 0.12f), shield, false, 0.5f);
        Shapes.Part(PrimitiveType.Cylinder, "Gold Disc", new Vector3(0f, 0.14f, 0.012f), new Vector3(0.1f, 0.003f, 0.1f), Gold, new Vector3(90f, 0f, 0f), shield, false, 0.9f);
    }

    // ================= Science fair volcano =================

    // A paper-and-clay volcano model on a green board with little trees. erupted = pink foam has
    // bubbled out of the top and run down the sides onto the board.
    public static Transform Volcano(Transform parent, Vector3 position, bool erupted)
    {
        Transform volcano = new GameObject("Volcano Model").transform;
        volcano.SetParent(parent, false);
        volcano.localPosition = position;
        Color rock = new Color(0.45f, 0.32f, 0.22f);

        Shapes.Part(PrimitiveType.Cube, "Model Board", new Vector3(0f, 0.01f, 0f), new Vector3(0.5f, 0.02f, 0.4f), new Color(0.3f, 0.55f, 0.25f), volcano, false, 0.1f);
        // The mountain: layers that get smaller towards the top
        for (int i = 0; i < 6; i++)
        {
            float width = 0.32f - i * 0.045f;
            Color shade = rock * (1f - i * 0.04f);
            shade.a = 1f;
            Shapes.Part(PrimitiveType.Cylinder, "Mountain Layer", new Vector3(0f, 0.035f + i * 0.04f, 0f), new Vector3(width, 0.022f, width), shade, volcano, false, 0.1f);
        }
        Shapes.Part(PrimitiveType.Cylinder, "Crater", new Vector3(0f, 0.27f, 0f), new Vector3(0.07f, 0.005f, 0.07f), DarkHole, volcano, false);
        for (int i = 0; i < 4; i++) // little paper trees round the bottom
        {
            Vector3 spot = new Vector3(i < 2 ? -0.2f : 0.2f, 0.02f, i % 2 == 0 ? -0.14f : 0.14f);
            Shapes.Part(PrimitiveType.Cylinder, "Tree Trunk", spot + new Vector3(0f, 0.02f, 0f), new Vector3(0.01f, 0.02f, 0.01f), Wood, volcano, false);
            Shapes.Part(PrimitiveType.Sphere, "Tree Top", spot + new Vector3(0f, 0.06f, 0f), new Vector3(0.05f, 0.06f, 0.05f), new Color(0.15f, 0.45f, 0.15f), volcano, false);
        }

        if (erupted)
        {
            // Foam spilling over the crater and running down every side, then a pink puddle on the board
            System.Random random = new System.Random(77); // same pattern every time
            for (int i = 0; i < 12; i++)
                Shapes.Part(PrimitiveType.Sphere, "Foam", new Vector3(((float)random.NextDouble() - 0.5f) * 0.08f, 0.28f + (float)random.NextDouble() * 0.03f, ((float)random.NextDouble() - 0.5f) * 0.08f),
                    Vector3.one * (0.04f + (float)random.NextDouble() * 0.03f), FoamPink, volcano, false, 0.6f);
            for (int stream = 0; stream < 5; stream++)
            {
                Vector3 dir = Quaternion.Euler(0f, stream * 72f + 20f, 0f) * Vector3.forward;
                for (int step = 0; step < 6; step++)
                {
                    float height = 0.26f - step * 0.042f;
                    float outFrom = 0.04f + step * 0.023f;
                    Shapes.Part(PrimitiveType.Sphere, "Foam Drip", dir * outFrom + Vector3.up * height, new Vector3(0.04f, 0.025f, 0.04f), FoamPink, volcano, false, 0.6f);
                }
            }
            Shapes.Part(PrimitiveType.Cylinder, "Foam Puddle", new Vector3(0.02f, 0.023f, 0f), new Vector3(0.46f, 0.004f, 0.36f), FoamPink * 0.95f, volcano, false, 0.6f);
        }
        return volcano;
    }

    // ================= Mr. Bones, the science lab skeleton =================

    // A plastic school skeleton. Standing = hung on its stand with wheels (where it lives in the lab);
    // seated = sitting on a chair, as if it were the teacher. yaw = which way it faces.
    // Returns the skeleton; skullTop = the top of its skull (in its own space), for putting a cap on.
    public static Transform Skeleton(Transform parent, Vector3 position, float yaw, bool seated, out Vector3 skullTop)
    {
        Transform skeleton = new GameObject("Mr. Bones").transform;
        skeleton.SetParent(parent, false);
        skeleton.localPosition = position;
        skeleton.localRotation = Quaternion.Euler(0f, yaw, 0f);

        // Joint positions (metres, in the skeleton's own space: +Z = forward)
        float hipY = seated ? 0.5f : 0.92f;
        Vector3 pelvis = new Vector3(0f, hipY, 0f);
        Vector3 chestTop = pelvis + new Vector3(0f, 0.42f, 0f);
        Vector3 skull = chestTop + new Vector3(0f, 0.25f, 0.01f);
        skullTop = skull + new Vector3(0f, 0.11f, 0f);

        // Skull with dark eye holes, a nose hole, a jaw and teeth
        Shapes.Part(PrimitiveType.Sphere, "Skull", skull, new Vector3(0.18f, 0.21f, 0.2f), Bone, skeleton, false, 0.4f);
        Shapes.Part(PrimitiveType.Sphere, "Jaw", skull + new Vector3(0f, -0.1f, 0.03f), new Vector3(0.12f, 0.06f, 0.11f), Bone, skeleton, false, 0.4f);
        for (int side = -1; side <= 1; side += 2)
            Shapes.Part(PrimitiveType.Sphere, "Eye Hole", skull + new Vector3(side * 0.04f, 0.015f, 0.085f), new Vector3(0.05f, 0.045f, 0.03f), DarkHole, skeleton, false);
        Shapes.Part(PrimitiveType.Sphere, "Nose Hole", skull + new Vector3(0f, -0.035f, 0.098f), new Vector3(0.022f, 0.03f, 0.015f), DarkHole, skeleton, false);
        Shapes.Part(PrimitiveType.Cube, "Teeth", skull + new Vector3(0f, -0.075f, 0.085f), new Vector3(0.07f, 0.02f, 0.01f), Color.white, skeleton, false, 0.6f);

        // Backbone from the neck down to the hips
        for (int i = 0; i < 12; i++)
        {
            Vector3 bone = Vector3.Lerp(skull + new Vector3(0f, -0.13f, -0.02f), pelvis + new Vector3(0f, 0.05f, -0.03f), i / 11f);
            Shapes.Part(PrimitiveType.Sphere, "Vertebra", bone, new Vector3(0.045f, 0.03f, 0.045f), Bone, skeleton, false, 0.4f);
        }

        // Rib cage: six curved ribs going round from the backbone, plus the breastbone at the front
        for (int r = 0; r < 6; r++)
        {
            float ribY = chestTop.y - 0.05f - r * 0.045f;
            float width = 0.13f - Mathf.Abs(r - 2f) * 0.01f;
            for (int s = 1; s < 10; s++) // a ring with a gap at the back, where the backbone is
            {
                float a1 = (s / 10f) * Mathf.PI * 2f, a2 = ((s + 1) / 10f) * Mathf.PI * 2f;
                Vector3 p1 = new Vector3(Mathf.Sin(a1) * width, ribY, -Mathf.Cos(a1) * width * 0.75f);
                Vector3 p2 = new Vector3(Mathf.Sin(a2) * width, ribY, -Mathf.Cos(a2) * width * 0.75f);
                BoneBetween(skeleton, p1, p2, 0.008f);
            }
        }
        BoneBetween(skeleton, new Vector3(0f, chestTop.y - 0.04f, 0.1f), new Vector3(0f, chestTop.y - 0.25f, 0.09f), 0.014f);

        // Hip bones and collar bones
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Sphere, "Hip Bone", pelvis + new Vector3(side * 0.08f, 0f, 0f), new Vector3(0.12f, 0.1f, 0.07f), Bone, skeleton, false, 0.4f);
            BoneBetween(skeleton, chestTop + new Vector3(0f, 0f, 0.06f), chestTop + new Vector3(side * 0.17f, 0.01f, 0f), 0.01f);
        }

        // Arms and legs: long bones with round joints
        for (int side = -1; side <= 1; side += 2)
        {
            Vector3 shoulder = chestTop + new Vector3(side * 0.18f, 0f, 0f);
            Vector3 elbow = shoulder + new Vector3(side * 0.03f, -0.28f, seated ? 0.06f : 0f);
            Vector3 wrist = elbow + (seated ? new Vector3(0f, -0.05f, 0.24f) : new Vector3(side * 0.01f, -0.25f, 0.03f));
            Limb(skeleton, shoulder, elbow, wrist, 0.014f);
            for (int f = 0; f < 4; f++) // fingers
                BoneBetween(skeleton, wrist + new Vector3(side * 0.005f, 0f, (f - 1.5f) * 0.012f), wrist + (seated ? new Vector3(0f, -0.02f, 0.07f) : new Vector3(0f, -0.07f, 0.01f)) + new Vector3(0f, 0f, (f - 1.5f) * 0.012f), 0.004f);

            Vector3 hip = pelvis + new Vector3(side * 0.09f, -0.03f, 0f);
            Vector3 knee = seated ? hip + new Vector3(0f, 0f, 0.42f) : hip + new Vector3(0f, -0.42f, 0.01f);
            Vector3 ankle = seated ? knee + new Vector3(0f, -0.42f, 0.02f) : knee + new Vector3(0f, -0.4f, -0.01f);
            Limb(skeleton, hip, knee, ankle, 0.018f);
            Shapes.Part(PrimitiveType.Sphere, "Knee Cap", knee + new Vector3(0f, 0f, 0.025f), Vector3.one * 0.035f, Bone, skeleton, false, 0.4f);
            Shapes.Part(PrimitiveType.Cube, "Foot", ankle + new Vector3(0f, -0.03f, 0.06f), new Vector3(0.06f, 0.025f, 0.16f), Bone, skeleton, false, 0.4f);
        }

        // Standing in the lab: a metal pole behind the backbone holding the skull up, on a stand with wheels
        if (!seated)
        {
            Color metal = Steel;
            Shapes.Part(PrimitiveType.Cylinder, "Stand Pole", new Vector3(0f, 0.85f, -0.08f), new Vector3(0.025f, 0.85f, 0.025f), metal, skeleton, false, 0.8f);
            Shapes.Part(PrimitiveType.Cube, "Stand Arm", new Vector3(0f, skull.y + 0.12f, -0.04f), new Vector3(0.02f, 0.02f, 0.1f), metal, skeleton, false, 0.8f);
            for (int leg = 0; leg < 5; leg++)
            {
                Vector3 dir = Quaternion.Euler(0f, leg * 72f, 0f) * Vector3.forward;
                Vector3 centre = new Vector3(0f, 0.05f, -0.08f);
                Shapes.Part(PrimitiveType.Cube, "Stand Leg", centre + dir * 0.15f, new Vector3(0.03f, 0.02f, 0.3f), metal, Quaternion.LookRotation(dir).eulerAngles, skeleton, false, 0.8f);
                Shapes.Part(PrimitiveType.Sphere, "Wheel", centre + dir * 0.29f + Vector3.down * 0.025f, Vector3.one * 0.05f, Black, skeleton, false);
            }
        }
        return skeleton;
    }

    // Two bones joined at a joint (upper arm + forearm, or thigh + shin), with round knobs at the ends
    static void Limb(Transform parent, Vector3 top, Vector3 joint, Vector3 end, float radius)
    {
        BoneBetween(parent, top, joint, radius);
        BoneBetween(parent, joint, end, radius * 0.85f);
        foreach (Vector3 knob in new[] { top, joint, end })
            Shapes.Part(PrimitiveType.Sphere, "Joint", knob, Vector3.one * radius * 2.6f, Bone, parent, false, 0.4f);
    }

    // A thin bone from a to b
    static void BoneBetween(Transform parent, Vector3 a, Vector3 b, float radius)
    {
        Vector3 along = b - a;
        if (along.sqrMagnitude < 0.000001f) return;
        Shapes.Part(PrimitiveType.Cylinder, "Bone", (a + b) / 2f, new Vector3(radius * 2f, along.magnitude / 2f, radius * 2f), Bone,
            Quaternion.FromToRotation(Vector3.up, along).eulerAngles, parent, false, 0.4f);
    }

    // ================= A kitten =================

    // A small ginger kitten sitting down, with white paws, a curled tail and green eyes. yaw = which way it looks.
    public static Transform Kitten(Transform parent, Vector3 position, float yaw)
    {
        Color fur = new Color(0.92f, 0.55f, 0.2f);
        Color stripe = new Color(0.75f, 0.38f, 0.1f);
        Transform kitten = new GameObject("Kitten").transform;
        kitten.SetParent(parent, false);
        kitten.localPosition = position;
        kitten.localRotation = Quaternion.Euler(0f, yaw, 0f);

        Shapes.Part(PrimitiveType.Sphere, "Body", new Vector3(0f, 0.07f, -0.02f), new Vector3(0.12f, 0.13f, 0.15f), fur, kitten, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Chest", new Vector3(0f, 0.08f, 0.04f), new Vector3(0.08f, 0.09f, 0.06f), Color.white, kitten, false, 0.2f);
        Shapes.Part(PrimitiveType.Sphere, "Head", new Vector3(0f, 0.17f, 0.04f), new Vector3(0.1f, 0.09f, 0.09f), fur, kitten, false, 0.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Part(PrimitiveType.Cube, "Ear", new Vector3(side * 0.03f, 0.215f, 0.04f), new Vector3(0.03f, 0.03f, 0.01f), fur, new Vector3(0f, 0f, 45f), kitten, false);
            Shapes.Part(PrimitiveType.Sphere, "Eye", new Vector3(side * 0.022f, 0.18f, 0.083f), new Vector3(0.02f, 0.022f, 0.01f), new Color(0.4f, 0.75f, 0.2f), kitten, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Pupil", new Vector3(side * 0.022f, 0.18f, 0.088f), new Vector3(0.006f, 0.016f, 0.004f), Black, kitten, false, 0.9f);
            Shapes.Part(PrimitiveType.Sphere, "Front Paw", new Vector3(side * 0.025f, 0.012f, 0.06f), new Vector3(0.03f, 0.024f, 0.04f), Color.white, kitten, false);
            Shapes.Part(PrimitiveType.Sphere, "Back Leg", new Vector3(side * 0.05f, 0.03f, -0.03f), new Vector3(0.04f, 0.06f, 0.08f), fur, kitten, false);
        }
        Shapes.Part(PrimitiveType.Sphere, "Nose", new Vector3(0f, 0.163f, 0.086f), new Vector3(0.012f, 0.008f, 0.006f), new Color(0.95f, 0.5f, 0.55f), kitten, false);
        for (int i = 0; i < 3; i++)
            Shapes.Part(PrimitiveType.Cube, "Fur Stripe", new Vector3(0f, 0.12f - i * 0.03f, -0.07f), new Vector3(0.1f, 0.01f, 0.04f), stripe, kitten, false);
        Shapes.Part(PrimitiveType.Capsule, "Tail", new Vector3(0.06f, 0.02f, -0.07f), new Vector3(0.025f, 0.07f, 0.025f), fur, new Vector3(90f, 40f, 0f), kitten, false);
        return kitten;
    }

    // ================= Little helpers =================

    // Little blobs of something (foam, mud, paint, hair) scattered round a spot
    public static void Blobs(Transform parent, Vector3 centre, Vector3 spread, int count, float size, Color color, float shine, int seed)
    {
        System.Random random = new System.Random(seed); // same pattern every time
        for (int i = 0; i < count; i++)
        {
            Vector3 offset = new Vector3(
                ((float)random.NextDouble() - 0.5f) * spread.x,
                ((float)random.NextDouble() - 0.5f) * spread.y,
                ((float)random.NextDouble() - 0.5f) * spread.z);
            float s = size * (0.7f + 0.6f * (float)random.NextDouble());
            Shapes.Part(PrimitiveType.Sphere, "Blob", centre + offset, new Vector3(s, s * 0.7f, s), color, parent, false, shine);
        }
    }
}

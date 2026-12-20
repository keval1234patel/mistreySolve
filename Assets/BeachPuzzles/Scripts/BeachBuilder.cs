using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// BeachBuilder creates a sunny beach on a summer afternoon. Every "Beach Holiday Mysteries" puzzle happens here.
// Positions are in metres; X = east, Z = north. The player starts on the promenade, looking north over the sand
// to the sparkling sea.
//   South: the road with a cafe, a surf shop and a hotel, then the promenade with palm trees, benches and
//          Uncle Joe's ice-cream van
//   The sand: five painted beach huts, the sandcastle contest and the judges' table, the family's picnic under a
//          striped umbrella, the lifeguard tower with its swim flags and tide board, beach cricket, and rock pools
//   The sea: waves rolling up the sand, the wooden pier, Captain Pinto's rowing boat, sailing boats,
//          and a red-and-white lighthouse on a rocky island
// Seagulls glide and bob, crabs scuttle, palms sway and a kite dances in the sky (BeachMotion).
// This file builds the sky, the sand, the sea and the town; BeachPlaces.cs builds the places on the sand.
public static partial class BeachBuilder
{
    // ---------- Sizes ----------
    public const float ShoreZ = 12f;                 // where the sea meets the sand
    const float WetSandZ = 9.4f;                     // the wet, darker sand starts here
    const float PromenadeNorthZ = -4f, PromenadeSouthZ = -11f;
    const float BeachHalfWidth = 19f;                // the beach runs from x = -19 to 19

    // ---------- Colours ----------
    static readonly Color SeaBlue = new Color(0.08f, 0.5f, 0.62f);
    static readonly Color SeaShallow = new Color(0.2f, 0.72f, 0.72f);
    static readonly Color SeaMiddle = new Color(0.1f, 0.6f, 0.7f);   // between the turquoise shallows and the deep blue
    static readonly Color WaveWater = new Color(0.6f, 0.88f, 0.9f);
    static readonly Color Paving = new Color(0.86f, 0.8f, 0.7f);
    static readonly Color RailBlue = new Color(0.2f, 0.5f, 0.8f);

    // ---------- Places that puzzles use ----------
    public static readonly Vector3 OnThePromenade = new Vector3(0f, 0f, -8f);   // the default player start

    // ---------- The moving things (set up every time the beach is built) ----------
    public static BeachMotion Motion { get; private set; }

    // Random numbers with a fixed start, so the beach looks the same every time
    static System.Random random;
    static float Rand(float min, float max) => min + (float)random.NextDouble() * (max - min);

    // Build the whole beach and the puzzle's four people, then let the puzzle add its clues
    public static void Build(GameManager game, Puzzle puzzle)
    {
        random = new System.Random(77);
        BeachPuzzle beachPuzzle = (BeachPuzzle)puzzle;
        Motion = new GameObject("Beach Motion").AddComponent<BeachMotion>();
        Motion.shoreZ = ShoreZ;
        swimFlags.Clear();
        hutDoors.Clear();

        BuildSkyAndSun();
        BuildSandAndSea();
        BuildPromenade();
        BuildTown();
        BuildLighthouse();
        BuildSeaLife();
        BuildScenery();

        BuildBeachHuts();
        BuildIceCreamVan();
        BuildLifeguardTower();
        BuildSandcastleContest();
        BuildPicnic();
        BuildCricket();
        BuildRockPools();
        BuildPier();
        BuildPintosBoat();

        PuzzleScene scene = beachPuzzle.PlaceCastAndPlayer(game, BeachPeople.Build);
        UseSkyOnCamera(game.Player);
        puzzle.Build(scene);
    }

    // ================= Sky and sun =================

    // ---------- How bright the beach is (kept a little soft, so the pale sand does not dazzle) ----------
    const float SunBrightness = 0.85f;    // the sun's strength (was 1.25, then 1.0: still too bright on the sand)
    const float SkyBrightness = 1.0f;     // the sky picture's brightness (was 1.35, then 1.1)
    const float AmbientBrightness = 0.85f; // the soft light everywhere, from the sky and the sand (1 = the old level)
    const float CloudGlow = 0.2f;         // how much the clouds light up by themselves

    // A sunny summer afternoon: a warm, golden sun high in the southern sky (behind you as you look at the sea),
    // a deep blue sky with fluffy white clouds, and soft light bouncing up off the sand
    static void BuildSkyAndSun()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.54f, 0.65f, 0.82f) * AmbientBrightness;      // soft blue light from the sky
        RenderSettings.ambientEquatorColor = new Color(0.68f, 0.65f, 0.58f) * AmbientBrightness;  // from the horizon
        RenderSettings.ambientGroundColor = new Color(0.6f, 0.52f, 0.4f) * AmbientBrightness;     // warm light bounced off the sand

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0035f;
        RenderSettings.fogColor = new Color(0.75f, 0.86f, 0.95f);

        Light sun = new GameObject("Summer Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = SunBrightness;
        sun.color = new Color(1f, 0.93f, 0.82f); // a warm, golden afternoon sun
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 0.75f;
        sun.transform.rotation = Quaternion.Euler(52f, 20f, 0f);
        QualitySettings.shadowDistance = 45f;
        RenderSettings.sun = sun;

        Shader skyShader = Shader.Find("Skybox/Procedural");
        if (skyShader != null)
        {
            Material sky = new Material(skyShader);
            sky.SetFloat("_SunSize", 0.04f);
            sky.SetFloat("_AtmosphereThickness", 0.8f);
            sky.SetColor("_SkyTint", new Color(0.4f, 0.58f, 0.9f)); // a deeper holiday blue
            sky.SetColor("_GroundColor", new Color(0.55f, 0.65f, 0.7f));
            sky.SetFloat("_Exposure", SkyBrightness);
            RenderSettings.skybox = sky;
        }

        // Fluffy white clouds (AmbientLife drifts the "Clouds" group slowly round the sky)
        Transform clouds = new GameObject("Clouds").transform;
        for (int i = 0; i < 12; i++)
        {
            float angle = Rand(0f, Mathf.PI * 2f);
            float distance = Rand(70f, 120f);
            Vector3 centre = new Vector3(Mathf.Cos(angle) * distance, Rand(38f, 55f), Mathf.Sin(angle) * distance);
            for (int p = 0; p < 5; p++)
            {
                Vector3 puff = centre + new Vector3(Rand(-6f, 6f), Rand(-1.2f, 1.5f), Rand(-3f, 3f));
                GameObject part = Shapes.Part(PrimitiveType.Sphere, "Cloud Puff", puff, new Vector3(Rand(7f, 11f), Rand(3.5f, 5f), Rand(5f, 8f)), Color.white, clouds, false, 0f);
                Shapes.Glow(part, new Color(CloudGlow, CloudGlow * 1.05f, CloudGlow * 1.15f)); // a soft, slightly blue-white glow
                part.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    // Use the sky on the player's camera (or a summer blue if the sky could not be made)
    static void UseSkyOnCamera(PlayerController player)
    {
        Camera cam = player.GetComponentInChildren<Camera>();
        if (RenderSettings.skybox != null && RenderSettings.skybox.shader.name == "Skybox/Procedural")
            cam.clearFlags = CameraClearFlags.Skybox;
        else
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.75f, 0.95f);
        }
    }

    // ================= Sand and sea =================

    // Golden sand, darker wet sand near the water, the sea (turquoise near the shore, deeper blue further out),
    // the waves that run up the sand with their white foam, and sparkles of sunlight on the water
    static void BuildSandAndSea()
    {
        Transform beach = new GameObject("Sand and Sea").transform;
        Shapes.Part(PrimitiveType.Cube, "Beach Sand", new Vector3(0f, -0.05f, 10f), new Vector3(160f, 0.1f, 50f), BeachProps.SandColor, beach, true, 0.05f);
        Shapes.Part(PrimitiveType.Cube, "Wet Sand", new Vector3(0f, 0.002f, (WetSandZ + ShoreZ + 1f) / 2f), new Vector3(160f, 0.006f, ShoreZ + 1f - WetSandZ), BeachProps.WetSandColor, beach, false, 0.55f);
        for (int i = 0; i < 60; i++) // little ripples and bumps in the dry sand
            Shapes.Part(PrimitiveType.Sphere, "Sand Ripple", new Vector3(Rand(-18f, 18f), 0f, Rand(-3.5f, 9f)), new Vector3(Rand(0.6f, 1.6f), 0.03f, Rand(0.2f, 0.4f)), BeachProps.SandColor * 0.97f, new Vector3(0f, Rand(-15f, 15f), 0f), beach, false, 0.05f);

        // The sea
        Transform sea = new GameObject("Sea").transform;
        sea.SetParent(beach, false);
        Motion.sea = sea;
        Shapes.Part(PrimitiveType.Cube, "Sea Water", new Vector3(0f, -0.03f, ShoreZ + 110f), new Vector3(500f, 0.1f, 220f), SeaBlue, sea, false, 0.93f);
        Shapes.Part(PrimitiveType.Cube, "Sea Water Shallow", new Vector3(0f, -0.02f, ShoreZ + 5.05f), new Vector3(500f, 0.1f, 10f), SeaShallow, sea, false, 0.93f);
        // A middle band, so the sea fades gently from turquoise to deep blue instead of changing all at once
        Shapes.Part(PrimitiveType.Cube, "Sea Water Middle", new Vector3(0f, -0.025f, ShoreZ + 19f), new Vector3(500f, 0.1f, 18f), SeaMiddle, sea, false, 0.93f);
        for (int i = 0; i < 50; i++) // sparkles of sunlight on the water
        {
            GameObject sparkle = Shapes.Part(PrimitiveType.Sphere, "Sea Sparkle", new Vector3(Rand(-30f, 30f), 0.05f, ShoreZ + Rand(3f, 45f)), Vector3.one * 0.1f, Color.white, sea, false, 1f);
            Shapes.Glow(sparkle, Color.white * 1.2f);
            sparkle.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Motion.sparkles.Add(sparkle.transform);
        }

        // The waves: a thin sheet of clear water that runs up the sand, and three lines of white foam
        GameObject wash = Shapes.Part(PrimitiveType.Cube, "Wave Water", new Vector3(0f, 0.012f, ShoreZ + 0.4f), new Vector3(160f, 0.02f, 2.2f), WaveWater, beach, false, 0.95f);
        Shapes.SeeThrough(wash, 0.4f);
        Motion.wash = wash.transform;
        Motion.washMaterial = wash.GetComponent<Renderer>().material;
        for (int i = 0; i < 3; i++)
        {
            GameObject foam = Shapes.Part(PrimitiveType.Cube, "Wave Foam", new Vector3(0f, 0.026f + i * 0.002f, ShoreZ - 0.6f + i * 0.45f), new Vector3(160f, 0.012f, 0.3f), Color.white, beach, false, 0.4f);
            foam.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            Motion.foam.Add(foam.transform);
        }

        // Invisible walls: you can paddle at the edge, but not swim out to sea; and not wander off the ends of the beach
        Blocker(beach, new Vector3(-16.15f, 1f, ShoreZ + 0.9f), new Vector3(49.7f, 2f, 0.2f)); // up to the pier...
        Blocker(beach, new Vector3(26.65f, 1f, ShoreZ + 0.9f), new Vector3(28.7f, 2f, 0.2f)); // ...and on from it (the pier is open)
        Blocker(beach, new Vector3(-BeachHalfWidth, 1f, 1f), new Vector3(0.2f, 2f, 26f));
        Blocker(beach, new Vector3(BeachHalfWidth, 1f, 1f), new Vector3(0.2f, 2f, 26f));
    }

    // An invisible wall
    static void Blocker(Transform parent, Vector3 centre, Vector3 size)
    {
        GameObject wall = Shapes.Part(PrimitiveType.Cube, "Blocker", centre, size, Color.clear, parent, true);
        wall.GetComponent<Renderer>().enabled = false;
    }

    // ================= Promenade and town =================

    // The promenade: pale paving with a kerb down to the sand, palm trees, lamp posts, benches facing the sea,
    // and a blue railing along the road side
    static void BuildPromenade()
    {
        Transform prom = new GameObject("Promenade").transform;
        float depth = PromenadeNorthZ - PromenadeSouthZ;
        Shapes.Part(PrimitiveType.Cube, "Promenade Path", new Vector3(0f, 0.015f, (PromenadeNorthZ + PromenadeSouthZ) / 2f), new Vector3(160f, 0.03f, depth), Paving, prom, false, 0.2f);
        Shapes.Part(PrimitiveType.Cube, "Promenade Kerb Edge", new Vector3(0f, 0.05f, PromenadeNorthZ), new Vector3(160f, 0.1f, 0.25f), Paving * 0.9f, prom, false, 0.2f);
        for (float x = -40f; x < 40f; x += 1.2f) // the paving slabs' lines
            Shapes.Part(PrimitiveType.Cube, "Paving Line", new Vector3(x, 0.031f, (PromenadeNorthZ + PromenadeSouthZ) / 2f), new Vector3(0.02f, 0.002f, depth), Paving * 0.85f, prom, false);

        // The blue railing along the road side, with an invisible wall
        for (int r = 0; r < 2; r++)
            Shapes.Part(PrimitiveType.Cube, "Promenade Rail", new Vector3(0f, 0.5f + r * 0.45f, PromenadeSouthZ + 0.1f), new Vector3(160f, 0.05f, 0.05f), RailBlue, prom, false, 0.6f);
        for (float x = -40f; x <= 40f; x += 2f)
            Shapes.Part(PrimitiveType.Cylinder, "Promenade Rail Post", new Vector3(x, 0.5f, PromenadeSouthZ + 0.1f), new Vector3(0.06f, 0.5f, 0.06f), RailBlue, prom, false, 0.6f);
        Blocker(prom, new Vector3(0f, 1f, PromenadeSouthZ), new Vector3(160f, 2f, 0.2f));

        // Palm trees along the edge of the sand, lamp posts and benches facing the sea
        float[] palmX = { -17f, -12.4f, -7.6f, 1.6f, 12.6f, 17f };
        foreach (float x in palmX)
            BeachProps.PalmTree(prom, new Vector3(x, 0f, -5.0f + Rand(-0.3f, 0.3f)), Rand(5f, 6.5f), Rand(-30f, 30f));
        for (float x = -16f; x <= 16f; x += 8f)
            CarnivalProps.LampPost(prom, new Vector3(x, 0f, PromenadeSouthZ + 0.7f), false);
        foreach (float x in new[] { -12f, -4f, 12f })
            CarnivalProps.Bench(prom, new Vector3(x, 0f, PromenadeSouthZ + 1.4f), 180f);
        CarnivalProps.Bin(prom, new Vector3(-8f, 0f, PromenadeSouthZ + 0.8f), new Color(0.2f, 0.5f, 0.75f));
        CarnivalProps.Bin(prom, new Vector3(3f, 0f, PromenadeSouthZ + 0.8f), new Color(0.2f, 0.5f, 0.75f));
    }

    // Across the road: a pastel row of buildings - the beach cafe, the surf shop and a hotel - with striped awnings
    static void BuildTown()
    {
        Transform town = new GameObject("Seaside Town").transform;
        Shapes.Part(PrimitiveType.Cube, "Road", new Vector3(0f, 0.005f, PromenadeSouthZ - 4f), new Vector3(160f, 0.01f, 7f), new Color(0.32f, 0.32f, 0.34f), town, false, 0.1f);
        for (float x = -40f; x < 40f; x += 4f)
            Shapes.Part(PrimitiveType.Cube, "Road Line", new Vector3(x, 0.012f, PromenadeSouthZ - 4f), new Vector3(2f, 0.003f, 0.12f), Color.white, town, false);
        Shapes.Part(PrimitiveType.Cube, "Footpath", new Vector3(0f, 0.06f, PromenadeSouthZ - 8.3f), new Vector3(160f, 0.12f, 1.6f), Paving, town, false, 0.1f);

        string[] names = { "SEA VIEW HOTEL", "BEACH CAFE", "SURF SHOP", "SHELLS & GIFTS", "FISH & CHIPS", "SUNNY B&B" };
        Color[] paints = { new Color(0.98f, 0.85f, 0.6f), new Color(0.6f, 0.85f, 0.9f), new Color(1f, 0.7f, 0.7f), new Color(0.75f, 0.9f, 0.7f), new Color(0.95f, 0.95f, 0.75f), new Color(0.85f, 0.75f, 0.95f) };
        for (int i = 0; i < names.Length; i++)
        {
            float width = 9f, height = Rand(6f, 10f);
            Vector3 front = new Vector3(-27f + i * 10.5f, 0f, PromenadeSouthZ - 9.5f);
            Shapes.Part(PrimitiveType.Cube, "Town House", front + new Vector3(0f, height / 2f, -3f), new Vector3(width, height, 6f), paints[i], town, false, 0.1f);
            Shapes.Part(PrimitiveType.Cube, "Town House Roof", front + new Vector3(0f, height + 0.15f, -3f), new Vector3(width + 0.3f, 0.3f, 6.3f), Color.white, town, false, 0.2f);
            for (int s = 0; s < 6; s++) // a striped awning over the shop window
                Shapes.Part(PrimitiveType.Cube, "Awning Cloth", front + new Vector3(-3.75f + s * 1.5f, 2.9f, 0.5f), new Vector3(1.5f, 0.05f, 1.1f), s % 2 == 0 ? BeachProps.BeachColors[i % 6] : Color.white, new Vector3(20f, 0f, 0f), town, false, 0.2f);
            GameObject window = Shapes.Part(PrimitiveType.Cube, "Shop Window", front + new Vector3(0f, 1.4f, 0.01f), new Vector3(5f, 1.8f, 0.05f), new Color(0.55f, 0.7f, 0.8f), town, false, 0.9f);
            Shapes.Glow(window, new Color(0.15f, 0.17f, 0.18f));
            for (int w = 0; w < 3; w++)
                if (height > 6.5f)
                    Shapes.Part(PrimitiveType.Cube, "House Window", front + new Vector3(-3f + w * 3f, height - 2f, 0.01f), new Vector3(1.4f, 1.2f, 0.05f), new Color(0.55f, 0.7f, 0.8f), town, false, 0.9f);
            CarnivalProps.Sign(town, front + new Vector3(0f, 3.8f, 0.05f), Vector3.forward, new Vector2(4.5f, 0.7f), names[i], Color.white, paints[i] * 0.5f, 0.38f);
        }
        // Green hills behind the town
        for (int i = 0; i < 5; i++)
            Shapes.Part(PrimitiveType.Sphere, "Hill Grass", new Vector3(-60f + i * 30f, -6f, -55f), new Vector3(50f, 28f, 30f), new Color(0.4f, 0.6f, 0.3f), town, false, 0.05f);
    }

    // ================= Out at sea =================

    // A red-and-white lighthouse on a little rocky island, with a lamp that turns round and round
    static void BuildLighthouse()
    {
        Transform island = new GameObject("Lighthouse Island").transform;
        island.localPosition = new Vector3(-26f, 0f, 34f);
        for (int i = 0; i < 7; i++)
            Shapes.Part(PrimitiveType.Sphere, "Island Rock", new Vector3(Rand(-4f, 4f), Rand(-0.5f, 0.5f), Rand(-3f, 3f)), new Vector3(Rand(3f, 6f), Rand(2f, 3.5f), Rand(3f, 6f)), new Color(0.45f, 0.42f, 0.38f), island, false, 0.1f);
        const float Height = 13f;
        const int Bands = 6;
        for (int b = 0; b < Bands; b++)
        {
            float y = 1f + (b + 0.5f) * Height / Bands;
            float radius = 1.6f - b * 0.12f;
            Shapes.Part(PrimitiveType.Cylinder, "Lighthouse Wall", new Vector3(0f, y, 0f), new Vector3(radius * 2f, Height / Bands / 2f, radius * 2f), b % 2 == 0 ? Color.white : new Color(0.85f, 0.12f, 0.12f), island, false, 0.3f);
        }
        float top = 1f + Height;
        Shapes.Part(PrimitiveType.Cylinder, "Lighthouse Gallery", new Vector3(0f, top + 0.1f, 0f), new Vector3(2.6f, 0.1f, 2.6f), new Color(0.15f, 0.15f, 0.17f), island, false, 0.5f);
        GameObject lampRoom = Shapes.Part(PrimitiveType.Cylinder, "Lighthouse Lamp Room", new Vector3(0f, top + 0.8f, 0f), new Vector3(1.6f, 0.6f, 1.6f), new Color(1f, 0.95f, 0.7f), island, false, 0.9f);
        Shapes.Glow(lampRoom, new Color(0.8f, 0.7f, 0.35f));
        Shapes.Part(PrimitiveType.Sphere, "Lighthouse Roof", new Vector3(0f, top + 1.5f, 0f), new Vector3(1.9f, 1f, 1.9f), new Color(0.85f, 0.12f, 0.12f), island, false, 0.4f);

        // The turning lamp: two soft beams of light pointing out in opposite directions
        Transform lamp = new GameObject("Lighthouse Lamp").transform;
        lamp.SetParent(island, false);
        lamp.localPosition = new Vector3(0f, top + 0.8f, 0f);
        Motion.lighthouseLamp = lamp;
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject beam = Shapes.Part(PrimitiveType.Cylinder, "Lighthouse Beam", new Vector3(side * 4f, 0f, 0f), new Vector3(0.7f, 4f, 0.7f), new Color(1f, 0.95f, 0.7f), new Vector3(0f, 0f, 90f), lamp, false, 0f);
            Shapes.Glow(beam, new Color(0.6f, 0.55f, 0.3f));
            Shapes.SeeThrough(beam, 0.18f);
            beam.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    // Sailing boats out at sea, a kite in the sky, crabs on the wet sand and seagulls standing about
    static void BuildSeaLife()
    {
        Transform life = new GameObject("Sea Life").transform;
        Motion.boats.Add(BeachProps.Sailboat(life, new Vector3(-8f, 0f, 42f), 70f, new Color(0.95f, 0.3f, 0.3f)));
        Motion.boats.Add(BeachProps.Sailboat(life, new Vector3(20f, 0f, 55f), -60f, new Color(0.25f, 0.55f, 0.95f)));
        Motion.boats.Add(BeachProps.Sailboat(life, new Vector3(-34f, 0f, 70f), 100f, new Color(1f, 0.8f, 0.2f)));

        // The kite, flying high on a long string tied to a stake in the sand
        Vector3 stake = new Vector3(2.6f, 0f, 9.0f);
        Shapes.Part(PrimitiveType.Cylinder, "Kite Stake", stake + new Vector3(0f, 0.2f, 0f), new Vector3(0.04f, 0.2f, 0.04f), new Color(0.6f, 0.42f, 0.26f), life, false, 0.2f);
        Vector3 kitePlace = new Vector3(6f, 13f, 26f);
        Motion.kite = BeachProps.Kite(life, kitePlace);
        CarnivalProps.Piece(life, "Kite String", stake + new Vector3(0f, 0.4f, 0f), kitePlace, 0.008f, Color.white, 0.1f);

        // Crabs on the wet sand and by the rocks
        Vector3[] crabSpots = { new Vector3(-6f, 0f, 10.4f), new Vector3(6.5f, 0f, 10.9f), new Vector3(-14.2f, 0f, 4.2f), new Vector3(14f, 0f, 10.6f) };
        for (int i = 0; i < crabSpots.Length; i++)
            Motion.crabs.Add(BeachProps.Crab(life, crabSpots[i], i * 50f));

        // Seagulls standing about: one on the sand near the picnic (hoping for crumbs), one by the water
        BeachProps.Seagull(life, new Vector3(6.2f, 0f, 5.6f), -120f, true, out _, out _);
        BeachProps.Seagull(life, new Vector3(-9f, 0f, 10.6f), 30f, true, out _, out _);

        // Shells and starfish dotted along the wet sand
        for (int i = 0; i < 18; i++)
            BeachProps.Shell(life, new Vector3(Rand(-17f, 17f), 0.01f, Rand(WetSandZ - 1f, ShoreZ - 0.8f)), BeachProps.BeachColors[i % 6] * 0.5f + Color.white * 0.45f, Rand(0f, 360f));
        BeachProps.Starfish(life, new Vector3(-3.5f, 0.005f, 10.2f), new Color(1f, 0.55f, 0.25f), 20f);
        BeachProps.Starfish(life, new Vector3(8f, 0.005f, 9.8f), new Color(0.95f, 0.4f, 0.5f), 70f);
    }

    // ================= Extra scenery (to make the beach prettier) =================

    // Pretty things that are not part of any puzzle: green headlands and little islands on the horizon,
    // flags fluttering along the promenade, flower planters, tufts of beach grass, more umbrellas and a beach ball
    static void BuildScenery()
    {
        Transform scenery = new GameObject("Beach Scenery").transform;
        BuildHeadlands(scenery);
        BuildPromenadeFlowers(scenery);
        BuildBeachGrass(scenery);

        // Two more striped umbrellas with towels, where other families are sunbathing (out of everyone's way)
        BeachProps.Umbrella(scenery, new Vector3(-10.4f, 0f, 7.6f), BeachProps.BeachColors[0], Color.white, 6f);
        BeachProps.Towel(scenery, new Vector3(-10.4f, 0f, 6.9f), 15f, new Vector2(0.9f, 1.8f), BeachProps.BeachColors[3], Color.white);
        BeachProps.Umbrella(scenery, new Vector3(9.0f, 0f, 0.4f), BeachProps.BeachColors[2], BeachProps.BeachColors[5], -5f);
        BeachProps.Towel(scenery, new Vector3(9.0f, 0f, -0.3f), -10f, new Vector2(0.9f, 1.8f), BeachProps.BeachColors[1], new Color(1f, 0.95f, 0.6f));
        BeachBall(scenery, new Vector3(-8.6f, 0.2f, 8.4f));
    }

    // Green, rocky headlands at both ends of the bay and two small islands far out at sea
    // (the soft haze makes them look far away)
    static void BuildHeadlands(Transform parent)
    {
        Color grass = new Color(0.36f, 0.58f, 0.3f), rock = new Color(0.55f, 0.5f, 0.44f);
        foreach (float side in new[] { -1f, 1f })
        {
            for (int i = 0; i < 4; i++)
            {
                // Each headland is a row of hills getting lower as it runs out to sea, sitting on a rocky cliff
                Vector3 hill = new Vector3(side * (62f + i * 6f), -4f - i * 2f, 20f + i * 18f);
                Shapes.Part(PrimitiveType.Sphere, "Headland Rock", hill + new Vector3(0f, -1f, 0f), new Vector3(34f, 18f - i * 2f, 26f), rock, parent, false, 0.05f);
                Shapes.Part(PrimitiveType.Sphere, "Headland Grass", hill + new Vector3(0f, 2.5f, -1f), new Vector3(32f, 17f - i * 2f, 24f), grass * Rand(0.9f, 1.1f), parent, false, 0.05f);
            }
        }

        // Two little islands far away, each with a couple of palm trees
        Vector3[] islands = { new Vector3(28f, -1.2f, 95f), new Vector3(48f, -1.2f, 110f) };
        foreach (Vector3 island in islands)
        {
            Shapes.Part(PrimitiveType.Sphere, "Island Sand", island, new Vector3(14f, 3.4f, 9f), BeachProps.SandColor, parent, false, 0.05f);
            Shapes.Part(PrimitiveType.Sphere, "Island Grass", island + new Vector3(0f, 1f, 0f), new Vector3(9f, 3f, 6f), grass, parent, false, 0.05f);
            BeachProps.PalmTree(parent, island + new Vector3(-1.5f, 2.2f, 0f), 5f, 20f);
            BeachProps.PalmTree(parent, island + new Vector3(1.8f, 2.2f, 0.5f), 4.2f, -25f);
        }
    }

    // Bright flags strung from lamp post to lamp post along the promenade, and planters full of flowers
    static void BuildPromenadeFlowers(Transform parent)
    {
        const float FlagHeight = 3.05f;                 // the string is tied just under the lamps
        const float LampZ = PromenadeSouthZ + 0.7f;     // where the lamp posts stand
        const float LampGap = 8f;                       // the distance between two lamp posts
        for (float x = -16f; x < 16f; x += LampGap)
            CarnivalProps.Bunting(parent, new Vector3(x, FlagHeight, LampZ), new Vector3(x + LampGap, FlagHeight, LampZ), 14, 0.45f);

        // Flower planters by the railing (between the benches, bins and lamp posts)
        Color[] flowers = { new Color(0.95f, 0.3f, 0.6f), new Color(1f, 0.85f, 0.2f), new Color(1f, 0.45f, 0.25f), new Color(0.85f, 0.4f, 0.95f) };
        float[] planterX = { -14f, -6f, 0.6f, 14f };
        for (int i = 0; i < planterX.Length; i++)
        {
            Vector3 spot = new Vector3(planterX[i], 0f, PromenadeSouthZ + 0.6f);
            Shapes.Part(PrimitiveType.Cube, "Planter Wood", spot + new Vector3(0f, 0.25f, 0f), new Vector3(1.2f, 0.5f, 0.5f), new Color(0.55f, 0.38f, 0.24f), parent, true, 0.2f);
            Shapes.Part(PrimitiveType.Cube, "Planter Soil", spot + new Vector3(0f, 0.49f, 0f), new Vector3(1.1f, 0.03f, 0.42f), new Color(0.3f, 0.2f, 0.12f), parent, false, 0.05f);
            for (int skip = 0; skip < 4 * 2 + 12 * 3; skip++) Rand(0f, 1f); // keeps every other thing on the beach where it is
            for (int b = 0; b < 4; b++) // four leafy plants, each full of flowers of its own colour
                GardenPlants.BuildFlowerClump("Planter Bush Leaves", parent, spot + new Vector3(-0.405f + b * 0.27f, 0.6f, b % 2 * 0.04f - 0.02f), new Vector3(0.17f, 0.14f, 0.18f), 70, 0.042f, 12, 0.035f, flowers[(i + b) % flowers.Length], 30 + i * 4 + b);
        }
    }

    // Tufts of tall beach grass along the top of the sand, by the promenade kerb
    static void BuildBeachGrass(Transform parent)
    {
        const int Tufts = 22;
        Color grass = new Color(0.5f, 0.56f, 0.28f);
        System.Random bladeRandom = new System.Random(22);
        PlantSculpture dark = new PlantSculpture(), light = new PlantSculpture();
        for (int t = 0; t < Tufts; t++)
        {
            Vector3 tuft = new Vector3(Rand(-18f, 18f), 0f, PromenadeNorthZ + Rand(0.3f, 0.9f));
            for (int skip = 0; skip < 5 * 5; skip++) Rand(0f, 1f); // keeps every other thing on the beach where it is
            PlacePlants.AddTallGrass(dark, light, tuft, 0.42f, 0.09f, 22, bladeRandom);
        }
        dark.Place("Beach Grass Blades", Vector3.zero, grass, parent, 0.1f);
        light.Place("Beach Grass Blades", Vector3.zero, grass * 1.35f, parent, 0.1f);
    }

    // A beach ball: a white ball with coloured stripes running from top to bottom
    static void BeachBall(Transform parent, Vector3 position)
    {
        const float Size = 0.4f;
        Transform ball = new GameObject("Beach Ball").transform;
        ball.SetParent(parent, false);
        ball.localPosition = position;
        Shapes.Part(PrimitiveType.Sphere, "Beach Ball White", Vector3.zero, Vector3.one * Size, Color.white, ball, true, 0.7f);
        for (int i = 0; i < 3; i++) // each thin disc pokes out on two opposite sides of the ball, making two stripes
            Shapes.Part(PrimitiveType.Sphere, "Beach Ball Stripe", Vector3.zero, new Vector3(Size * 1.01f, Size * 1.01f, Size * 0.35f), BeachProps.BeachColors[i * 2], new Vector3(0f, i * 60f, 0f), ball, false, 0.7f);
    }
}

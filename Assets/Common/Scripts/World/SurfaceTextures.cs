using System.Collections.Generic;
using UnityEngine;

// The kinds of real surface the game can show (see SurfaceDresser for which object gets which)
public enum SurfaceKind
{
    Brick,
    Plaster,
    Wood,
    Planks,
    WoodFloor,
    Grass,
    Soil,
    Dirt,
    Concrete,
    Gravel,
    Polished,
    Asphalt,
    Bark,
    Leaves,
    RoofTiles,
    Rock,
    Cloth,
    Denim,
    Leather,
    Metal,
    Carpet,
    Granite,
    Sand,
}

// One real texture: its picture and bumpiness map (in Common/Resources/Textures), its average colour,
// how many metres one copy of the picture covers, and how it is mixed with an object's own colour.
public class SurfaceTexture
{
    public readonly string fileName;   // "Brick" -> Textures/Brick_albedo and Textures/Brick_normal
    public readonly Color average;     // the picture's average colour (the shader divides by it, so objects keep their own colour)
    public readonly float tileSize;    // metres covered by one copy of the picture (its real size)
    public readonly float desaturate;  // 1 = use only the picture's light and dark (keeps the object's colour), 0 = keep the picture's colours
    public readonly float strength;    // how strong the detail is (0 = plain colour, 1 = full detail)
    public readonly float bump;        // how strong the bumps from the normal map are

    public SurfaceTexture(string fileName, Color average, float tileSize, float desaturate, float strength, float bump)
    {
        this.fileName = fileName;
        this.average = average;
        this.tileSize = tileSize;
        this.desaturate = desaturate;
        this.strength = strength;
        this.bump = bump;
    }
}

// The list of every texture. MADE BY A SCRIPT from the downloaded pictures: if you change a picture,
// update its average colour here too.
// All textures are from Poly Haven (polyhaven.com) and are CC0: free to use for anything, no credit needed.
public static class SurfaceTextures
{
    public static readonly Dictionary<SurfaceKind, SurfaceTexture> All = new Dictionary<SurfaceKind, SurfaceTexture>
    {
        { SurfaceKind.Brick, new SurfaceTexture("Brick", new Color(0.5605f, 0.4046f, 0.3187f), 1.4f, 0.0f, 1.0f, 1.0f) }, // red_brick: brick walls
        { SurfaceKind.Plaster, new SurfaceTexture("Plaster", new Color(0.5565f, 0.5314f, 0.4809f), 1.0f, 1.0f, 0.7f, 0.8f) }, // white_plaster_02: painted walls, ceilings, pillars
        { SurfaceKind.Wood, new SurfaceTexture("Wood", new Color(0.2587f, 0.1892f, 0.1291f), 0.6f, 0.5f, 0.9f, 0.6f) }, // fine_grained_wood: furniture, doors, frames (painted wood keeps its paint colour)
        { SurfaceKind.Planks, new SurfaceTexture("Planks", new Color(0.3785f, 0.2979f, 0.2284f), 1.8f, 0.4f, 1.0f, 1.0f) }, // weathered_brown_planks: fences, the shed, garden gate
        { SurfaceKind.WoodFloor, new SurfaceTexture("WoodFloor", new Color(0.5023f, 0.3758f, 0.2596f), 1.7f, 0.3f, 1.0f, 0.8f) }, // wood_floor: wooden floors
        { SurfaceKind.Grass, new SurfaceTexture("Grass", new Color(0.5935f, 0.5161f, 0.3508f), 2.0f, 0.3f, 1.0f, 1.0f) }, // leafy_grass: lawns and grassy ground
        { SurfaceKind.Soil, new SurfaceTexture("Soil", new Color(0.3053f, 0.2708f, 0.2189f), 1.3f, 0.0f, 1.0f, 1.0f) }, // brown_mud_02: flower beds, vegetable beds, spilled soil
        { SurfaceKind.Dirt, new SurfaceTexture("Dirt", new Color(0.4759f, 0.3945f, 0.2391f), 3.0f, 0.2f, 1.0f, 1.0f) }, // park_dirt: the dusty school playground
        { SurfaceKind.Concrete, new SurfaceTexture("Concrete", new Color(0.4733f, 0.4357f, 0.3596f), 2.0f, 1.0f, 0.8f, 0.8f) }, // concrete_floor_02: paths, patio slabs, steps, plinths
        { SurfaceKind.Gravel, new SurfaceTexture("Gravel", new Color(0.3153f, 0.2453f, 0.1726f), 2.0f, 0.0f, 1.0f, 1.0f) }, // gravel: gravel paths
        { SurfaceKind.Polished, new SurfaceTexture("Polished", new Color(0.696f, 0.6158f, 0.4776f), 1.5f, 1.0f, 0.45f, 0.3f) }, // marble_01: polished floors and floor tiles
        { SurfaceKind.Asphalt, new SurfaceTexture("Asphalt", new Color(0.3556f, 0.3531f, 0.3325f), 3.0f, 1.0f, 0.9f, 1.0f) }, // asphalt_02: roads and roofing felt
        { SurfaceKind.Bark, new SurfaceTexture("Bark", new Color(0.3797f, 0.3444f, 0.2656f), 1.0f, 0.0f, 1.0f, 1.2f) }, // bark_brown_02: tree trunks and branches
        { SurfaceKind.Leaves, new SurfaceTexture("Leaves", new Color(0.5643f, 0.4446f, 0.2384f), 3.001f, 0.6f, 1.0f, 1.0f) }, // forest_leaves_02: tree crowns, bushes, hedges
        { SurfaceKind.RoofTiles, new SurfaceTexture("RoofTiles", new Color(0.5828f, 0.3185f, 0.1728f), 2.5f, 0.4f, 1.0f, 1.0f) }, // clay_roof_tiles_02: tiled roofs
        { SurfaceKind.Rock, new SurfaceTexture("Rock", new Color(0.4349f, 0.3779f, 0.319f), 2.0f, 0.5f, 1.0f, 1.0f) }, // rock_surface: stones and rocks
        { SurfaceKind.Cloth, new SurfaceTexture("Cloth", new Color(0.7608f, 0.6692f, 0.6157f), 0.264f, 1.0f, 0.8f, 0.7f) }, // cotton_jersey: clothes, curtains, cushions, bags
        { SurfaceKind.Denim, new SurfaceTexture("Denim", new Color(0.3076f, 0.4451f, 0.5572f), 0.1f, 1.0f, 0.9f, 0.7f) }, // denim_fabric: trousers and jeans
        { SurfaceKind.Leather, new SurfaceTexture("Leather", new Color(0.3174f, 0.178f, 0.0625f), 0.4f, 1.0f, 0.8f, 0.7f) }, // brown_leather: shoes, belts, leather chairs
        { SurfaceKind.Metal, new SurfaceTexture("Metal", new Color(0.2435f, 0.1993f, 0.1118f), 0.5f, 1.0f, 0.5f, 0.5f) }, // metal_plate: steel cupboards, lockers, gates, taps
        { SurfaceKind.Carpet, new SurfaceTexture("Carpet", new Color(0.2081f, 0.1845f, 0.1449f), 0.6f, 1.0f, 0.6f, 0.8f) }, // dirty_carpet: rugs, carpets, door mats
        { SurfaceKind.Granite, new SurfaceTexture("Granite", new Color(0.3052f, 0.3071f, 0.3082f), 2.3f, 1.0f, 0.8f, 0.5f) }, // granite_tile: kitchen worktops
        { SurfaceKind.Sand, new SurfaceTexture("Sand", new Color(0.6495f, 0.5873f, 0.4374f), 1.5f, 0.3f, 1.0f, 1.0f) }, // sand_01: the beach
    };
}

using UnityEngine;

// How a category's place feels: the sounds and music you hear there, how warm its light looks,
// whether it is outdoors (birds, wind in the trees, drifting clouds) and where sunbeams with
// floating dust are. Each category sets its own (see KitchenCategory, GardenCategory, SchoolCategory),
// and PlaceFinisher brings it all to life after the place is built.
public class PlaceMood
{
    // Name of the sounds in Common/Resources/Sounds: "kitchen" uses ambience_kitchen.wav and music_kitchen.wav
    public string SoundTheme = "kitchen";

    // True for outdoor places: birds fly over and the wind moves the leaves
    public bool Outdoors;

    // How warm (golden) the light looks: 0 = neutral, 0.1 = a cosy afternoon glow
    public float Warmth = 0.04f;

    // Boxes (in metres) where tiny specks of dust float in the light, like in sunbeams. Empty = none.
    public Bounds[] DustAreas = new Bounds[0];
}

using UnityEngine;

// PlaceLabel makes a coloured sign with a word on it, like "COLD FOOD" on the fridge or "GLASS" on a
// recycling bin. The sign has room on its left for a little picture, which the puzzle draws itself
// (see IconSpot). Used by the "put things in their place" puzzles (the sign glows while you hold something).
public static class PlaceLabel
{
    const float PlateThickness = 0.008f;

    // Make a sign at "spot" (in the parent's space), facing "outward", with white words on the right.
    // size = width and height of the sign (metres). Returns the sign; "plate" is its coloured board.
    public static Transform Make(Transform parent, string name, Vector3 spot, Vector3 outward, string words, Color colour,
        Vector2 size, float letterHeight, out Renderer plate)
    {
        return Make(parent, name, spot, outward, words, colour, size, letterHeight, Color.white, out plate);
    }

    // The same sign with words in a chosen colour (dark words on a bright yellow sign are easier to read)
    public static Transform Make(Transform parent, string name, Vector3 spot, Vector3 outward, string words, Color colour,
        Vector2 size, float letterHeight, Color wordsColour, out Renderer plate)
    {
        Transform sign = SchoolProps.OnSurface(parent, name, spot, outward);
        GameObject board = Shapes.Part(PrimitiveType.Cube, "Label Sign Paint", new Vector3(0f, 0f, PlateThickness / 2f),
            new Vector3(size.x, size.y, PlateThickness), colour, sign, false, 0.3f);
        SchoolProps.Write(sign, words, new Vector2(size.x * 0.12f, 0f), letterHeight, wordsColour);
        plate = board.GetComponent<Renderer>();
        return sign;
    }

    // Where the little picture goes on a sign of this size (on the left, just in front of the board)
    public static Vector3 IconSpot(Vector2 size) => new Vector3(-size.x * 0.35f, 0f, -0.003f);
}

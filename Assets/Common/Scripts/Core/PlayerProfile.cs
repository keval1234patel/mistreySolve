using System.Text;
using UnityEngine;

// PlayerProfile remembers the player's detective nickname ("Riya" -> "Detective Riya").
// It is asked for once, the first time the game starts, and can be skipped or changed later.
// Like the puzzle progress, it is kept only on this device (PlayerPrefs) and is never sent anywhere.
public static class PlayerProfile
{
    // Save names, next to the puzzle progress ("MysteryGame.Kitchen.PuzzlesSolved"...)
    const string NicknameKey = "MysteryGame.Nickname";
    const string AskedKey = "MysteryGame.NicknameAsked";

    // Longest nickname allowed (letters), so it fits on every screen
    public const int MaxLength = 12;

    // The nickname, or "" when the player skipped it
    public static string Nickname => PlayerPrefs.GetString(NicknameKey, "");

    public static bool HasNickname => Nickname != "";

    // True once the player has answered the question (saved a name or pressed Skip), so it is not asked again
    public static bool WasAsked => PlayerPrefs.GetInt(AskedKey, 0) == 1;

    // How the game calls the player: "Detective Riya", or just "Detective" without a nickname
    public static string DetectiveName => HasNickname ? "Detective " + Nickname : "Detective";

    // Save a nickname (it is cleaned first; an empty one counts as skipping)
    public static void Save(string typed)
    {
        PlayerPrefs.SetString(NicknameKey, Clean(typed));
        PlayerPrefs.SetInt(AskedKey, 1);
        PlayerPrefs.Save(); // write to disk now, in case the game is closed suddenly
    }

    // The player pressed Skip: no nickname, and do not ask again
    public static void Skip()
    {
        Save("");
    }

    // Keep only letters and single spaces, at most MaxLength characters, starting with a capital letter.
    // Numbers and symbols are left out, so kids are not tempted to type phone numbers or other details.
    public static string Clean(string typed)
    {
        if (string.IsNullOrEmpty(typed)) return "";
        StringBuilder name = new StringBuilder();
        foreach (char c in typed)
        {
            if (name.Length >= MaxLength) break;
            if (char.IsLetter(c)) name.Append(c);
            else if (c == ' ' && name.Length > 0 && name[name.Length - 1] != ' ') name.Append(' ');
        }
        string result = name.ToString().Trim();
        if (result.Length > 0) result = char.ToUpper(result[0]) + result.Substring(1);
        return result;
    }
}

using System.Collections.Generic;
using UnityEngine;

// MoodDirector decides how everyone in a puzzle feels, so their faces tell a story while you play:
//   - at the start, people are happy - except the ones who are upset about what happened (their line starts
//     "My...!" or "Our...!", or sounds sad), and the culprit, who puts on a cheeky "who, me?" smile
//   - some people are calm by nature (the strict principal, the busy teacher, the watchful lifeguard)
//   - as the player finds more clues, the culprit gets worried (with a sweat drop), and scared when every clue is found
//   - when a clue is found ON someone, they look surprised for a moment
//   - when someone owns up ("ask again"), they look embarrassed
//   - when the player accuses the wrong person, that person looks hurt for a few seconds;
//     when the puzzle is solved, the culprit blushes and everyone else smiles
public static class MoodDirector
{
    const float SurpriseSeconds = 1.8f;
    const float HurtSeconds = 4f;

    // People who are calm and serious by nature (they smile less)
    static readonly HashSet<string> CalmPeople = new HashSet<string> { "Mr. Kapoor", "Mrs. Sharma", "Kiran" };

    // Words that show someone is upset about what happened
    static readonly string[] UpsetStarts = { "My ", "Our ", "Oh no", "Arre! My", "Ugh", "Poor " };
    static readonly string[] UpsetWords = { "gone!", "is gone", "has gone", "vanished", "nearly in tears", "ruined", "Ugh", "missing!", "stolen" };

    // Set everyone's mood when a puzzle starts
    public static void Begin(GameManager game)
    {
        if (game.Suspects == null || game.CurrentPuzzle == null) return;
        HashSet<string> culprits = new HashSet<string>(game.CurrentPuzzle.Culprits);
        foreach (SuspectNPC person in game.Suspects)
        {
            FaceExpression face = FaceOf(person);
            if (face == null) continue;
            if (culprits.Contains(person.suspectName)) face.SetResting(Mood.Cheeky);
            else if (SoundsUpset(person.dialogue)) face.SetResting(Mood.Sad);
            else face.SetResting(CalmPeople.Contains(person.suspectName) ? Mood.Calm : Mood.Happy);
        }
    }

    // Called every time a clue is found: the culprit gets more and more nervous
    public static void CluesChanged(GameManager game)
    {
        if (game.Suspects == null || game.CurrentPuzzle == null || game.TotalClues == 0) return;
        float found = game.CluesFound / (float)game.TotalClues;
        HashSet<string> culprits = new HashSet<string>(game.CurrentPuzzle.Culprits);
        foreach (SuspectNPC person in game.Suspects)
        {
            if (!culprits.Contains(person.suspectName)) continue;
            FaceExpression face = FaceOf(person);
            if (face == null || face.restingMood == Mood.Embarrassed) continue; // already owned up
            if (found >= 1f) face.SetResting(Mood.Scared);
            else if (found >= 0.5f) face.SetResting(Mood.Worried);
        }
    }

    // A clue was found on this person: a quick look of surprise
    public static void ClueFoundOn(SuspectNPC person)
    {
        FaceExpression face = FaceOf(person);
        if (face != null) face.Flash(Mood.Surprised, SurpriseSeconds);
    }

    // This person has just owned up ("ask again")
    public static void OwnedUp(SuspectNPC person)
    {
        FaceExpression face = FaceOf(person);
        if (face != null) face.SetResting(Mood.Embarrassed);
    }

    // The player accused someone: wrongly accused people look hurt; when it's right, the culprit blushes and everyone smiles
    public static void Accused(GameManager game, string[] chosen, bool correct)
    {
        if (game.Suspects == null) return;
        HashSet<string> picked = new HashSet<string>(chosen);
        HashSet<string> culprits = new HashSet<string>(game.CurrentPuzzle.Culprits);
        foreach (SuspectNPC person in game.Suspects)
        {
            FaceExpression face = FaceOf(person);
            if (face == null) continue;
            if (correct)
                face.SetResting(culprits.Contains(person.suspectName) ? Mood.Embarrassed : Mood.Happy);
            else if (picked.Contains(person.suspectName) && !culprits.Contains(person.suspectName))
                face.Flash(Mood.Sad, HurtSeconds);
        }
    }

    // True if a line sounds upset ("My sandcastle!", "Our lovely hut!", "...it's gone!")
    static bool SoundsUpset(string line)
    {
        if (string.IsNullOrEmpty(line)) return false;
        foreach (string start in UpsetStarts)
            if (line.StartsWith(start)) return true;
        foreach (string word in UpsetWords)
            if (line.Contains(word)) return true;
        return false;
    }

    static FaceExpression FaceOf(SuspectNPC person) => person != null ? person.GetComponent<FaceExpression>() : null;
}

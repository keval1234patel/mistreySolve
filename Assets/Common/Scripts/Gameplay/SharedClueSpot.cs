using UnityEngine;

// One place in the scene that holds more than one clue (for example a trail of boot prints
// that has two different things to notice). Each time the player clicks it, it shows the
// next clue in turn: first, second, first, second... so the player never has to guess
// which exact spot hides which clue.
//
// The clues themselves are normal ClueObjects (so they still count, and still have their own
// hints), but they have no clickable box of their own: this spot's boxes are clicked instead.
public class SharedClueSpot : Interactable
{
    // The clues found here, in the order they are shown
    ClueObject[] clues;

    // Which clue the next click will show
    int nextClue;

    // Awake runs as soon as the spot is created: no prompt, so it does not stand out (just like a clue)
    void Awake()
    {
        promptText = "";
    }

    // Give this spot its clues. The first click shows clues[0], the next one clues[1], and so on, then round again.
    public void SetClues(params ClueObject[] cluesInOrder)
    {
        clues = cluesInOrder;
        nextClue = 0;

        // Each clue (except the last) tells the player to look again while the next one is still hidden
        for (int i = 0; i < clues.Length - 1; i++)
            clues[i].moreToFindHere = clues[i + 1];
    }

    // Called when the player presses E (or clicks) on this spot: show the next clue, then move on to the one after it
    public override void Interact()
    {
        if (clues == null || clues.Length == 0) return; // nothing set up yet

        ClueObject clue = clues[nextClue];
        clue.Interact(); // counts it as found (the first time) and shows its text

        nextClue = (nextClue + 1) % clues.Length; // go round: after the last clue comes the first again
    }
}

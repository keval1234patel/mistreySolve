using System;
using System.Collections.Generic;

// AnswerBook: finds the "Show answer" words (see AnswerGuide) for a puzzle. Each category keeps its own
// guides in a <Category>Answers file next to its puzzles; this puts them all together.
// Puzzles with no guide (the task puzzles, like put-away and treasure hunts) get null, so they show no "Show answer".
public static class AnswerBook
{
    static Dictionary<Type, AnswerGuide> all;

    // The answer for one puzzle (null if it has none)
    public static AnswerGuide For(Puzzle puzzle)
    {
        if (all == null)
        {
            all = new Dictionary<Type, AnswerGuide>();
            foreach (Dictionary<Type, AnswerGuide> category in new[]
            {
                KitchenAnswers.Guides, GardenAnswers.Guides, SchoolAnswers.Guides, PartyAnswers.Guides, BeachAnswers.Guides,
                CarnivalAnswers.Guides, RailwayAnswers.Guides, SpaceAnswers.Guides, ZooAnswers.Guides, MuseumAnswers.Guides,
            })
                foreach (KeyValuePair<Type, AnswerGuide> guide in category) all[guide.Key] = guide.Value;
        }
        return all.TryGetValue(puzzle.GetType(), out AnswerGuide found) ? found : null;
    }
}

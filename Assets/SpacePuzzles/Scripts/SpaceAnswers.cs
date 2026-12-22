using System;
using System.Collections.Generic;

// SpaceAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every space station mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class SpaceAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(MissingMoonRockPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera borrowed the moon rock from its case. She took it to her sleeping pod to study it with her magnifying glass.",
            clues: new[]
            {
                new ClueMeaning("The empty case", "It has a small, dusty fingerprint on it, from a child's finger."),
                new ClueMeaning("The dusty footprints", "Small prints go from the lab to the sleeping pods."),
                new ClueMeaning("Meera's pod", "The moon rock is there, with her magnifying glass and her notes."),
            },
            steps: new[]
            {
                "The fingerprint and the footprints are small, so it was a child.",
                "Follow the prints to the sleeping pods.",
                "Meera says she was studying in her pod. She was studying the moon rock!",
            }),

        [typeof(SpacePizzaPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan played space cricket and got very hungry. He ate the whole space pizza by the window bench.",
            clues: new[]
            {
                new ClueMeaning("The empty tray", "The pizza for the party is gone."),
                new ClueMeaning("The pizza pouch and the ball", "The empty pouch is next to a red cricket ball. Rohan plays cricket."),
                new ClueMeaning("Sauce on Rohan's fingers", "Red tomato sauce, from the pizza."),
            },
            steps: new[]
            {
                "The cricket ball by the pouch points to Rohan.",
                "Rohan says space cricket makes you very hungry.",
                "His fingers have pizza sauce on them!",
            }),

        [typeof(MissingHelmetPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad always wanted to be an astronaut. He borrowed Commander Asha's helmet to take a photo in front of the Earth.",
            clues: new[]
            {
                new ClueMeaning("The coffee ring on the shelf", "Someone put down a mug of coffee when they took the helmet. Dad drinks coffee."),
                new ClueMeaning("The coffee drips", "They go from the shelf to the big window."),
                new ClueMeaning("The helmet on the bench", "It is by the window, next to a newspaper. Someone posed for a photo there."),
            },
            steps: new[]
            {
                "Who has coffee? Dad.",
                "Follow the drips to the big window.",
                "Dad says he was enjoying the view. The helmet is right by the window!",
            }),

        [typeof(TomatoMysteryPuzzle)] = new AnswerGuide(
            who: "Chef Marco",
            whatHappened: "Chef Marco saw the ripe tomatoes and could not wait. He picked them all with his kitchen scissors, for a space salad.",
            clues: new[]
            {
                new ClueMeaning("The cut stems", "They were cut neatly with kitchen scissors."),
                new ClueMeaning("The juice drips", "They go from the space garden to the galley, the kitchen."),
                new ClueMeaning("The bowl on Marco's counter", "The tomatoes and the green kitchen scissors are there."),
            },
            steps: new[]
            {
                "Kitchen scissors cut the stems. Who works in the kitchen? Chef Marco.",
                "Follow the drips to the galley.",
                "Marco says he is cooking a special lunch. With the tomatoes!",
            }),

        [typeof(DiscoStationPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "Dadi wanted a cup of tea. She looked for a tea button on the control desk, and pressed PARTY LIGHTS by mistake.",
            clues: new[]
            {
                new ClueMeaning("The pressed button", "Someone pressed PARTY LIGHTS, probably by mistake."),
                new ClueMeaning("Dadi's glasses case", "It is purple and says DADI. She was at the control desk."),
                new ClueMeaning("The note about tea", "\"Which button makes TEA?\". Someone wanted tea."),
            },
            steps: new[]
            {
                "Dadi says she only wanted a cup of tea.",
                "The note asks which button makes tea.",
                "Her glasses case is on the control desk!",
            }),

        [typeof(RobotFootballPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan wanted someone to play football with. At 9:45 he changed Bolt's settings to FOOTBALL MODE.",
            clues: new[]
            {
                new ClueMeaning("Bolt's screen", "It says FOOTBALL MODE. Someone changed it."),
                new ClueMeaning("The football", "It has a name on it: ROHAN."),
                new ClueMeaning("Bolt's dock", "The mode was changed at 9:45, and a red cricket ball is on the pad."),
                new ClueMeaning("The note in Rohan's pod", "\"HOW TO TEACH BOLT FOOTBALL\". This is the proof!"),
                new ClueMeaning("Dr. Osei's toolbox (the trick!)", "He fixes lots of things, like the telescope. It does not mean he changed Bolt."),
            },
            steps: new[]
            {
                "The football has Rohan's name on it.",
                "His cricket ball is on Bolt's dock.",
                "The note in Rohan's pod tells you how he did it!",
            }),

        [typeof(StarMapPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera borrowed the star map to copy the stars into her drawing pad, with gold glitter.",
            clues: new[]
            {
                new ClueMeaning("The empty tube", "The star map was taken out."),
                new ClueMeaning("The glitter trail", "Gold glitter stars go from the desk to the sleeping pods."),
                new ClueMeaning("Meera's pod", "The star map is there, with a glittery drawing pad."),
                new ClueMeaning("Meera's glittery hand", "Her hand has the same gold glitter as the floor."),
                new ClueMeaning("Dr. Osei's notes (the trick!)", "He wanted the map, but wanting it is not taking it."),
            },
            steps: new[]
            {
                "Follow the glitter to the sleeping pods.",
                "The map is in Meera's pod.",
                "Meera asks \"Do you like glitter?\". Her hand is covered in it!",
            }),

        [typeof(StickyDeskPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom was writing the holiday plan at the control desk, with a plum juice. The hologram made her jump, and she spilled it.",
            clues: new[]
            {
                new ClueMeaning("The sticky buttons", "Purple juice that smells of plums."),
                new ClueMeaning("The plum juice pouch", "It is empty, on the commander's chair."),
                new ClueMeaning("The holiday plan", "It is in teal ink, with a purple juice drip. Mom plans the holiday."),
                new ClueMeaning("The teal thread", "It is from a teal scarf. Mom wears a teal scarf."),
                new ClueMeaning("Rohan's sticky hands (the trick!)", "They are sticky with golden honey, not purple juice."),
            },
            steps: new[]
            {
                "Mom says space holidays need a lot of planning.",
                "The holiday plan is at the desk, with a juice drip on it.",
                "The teal thread on the chair is from Mom's scarf!",
            }),

        [typeof(EarlyAlarmPuzzle)] = new AnswerGuide(
            who: "Dr. Osei",
            whatHappened: "Dr. Osei saw that the Sun would rise over the Earth at 5:15. He wanted everyone to see it, so late at night he changed the alarm to 5:00.",
            clues: new[]
            {
                new ClueMeaning("The screen", "The alarm was changed at 11:40 pm. Someone was up late."),
                new ClueMeaning("Dr. Osei's notebook", "At 11:30 pm he wrote about the sunrise. But he said he was asleep by 10:00!"),
                new ClueMeaning("The orange slippers", "They say OSEI, and they are by the control desk."),
                new ClueMeaning("The tablet", "It shows \"ALARM SETTINGS - Dr. Osei\"."),
                new ClueMeaning("Rohan's alarm (the trick!)", "It is for 5:00 pm, in the afternoon, not 5:00 in the morning."),
            },
            steps: new[]
            {
                "The alarm was changed at 11:40 pm.",
                "Dr. Osei says he slept from 10:00. But his notebook says 11:30 pm!",
                "His slippers and tablet are at the desk. Ask him again!",
            }),

        [typeof(IceCreamMysteryPuzzle)] = new AnswerGuide(
            who: "Commander Asha and Dadi",
            whatHappened: "Commander Asha and Dadi could not sleep. They had a midnight feast by the big window, watching the Earth, and ate all the ice cream.",
            clues: new[]
            {
                new ClueMeaning("The freezer log", "The ice cream went between 11:00 pm and 7:00 am."),
                new ClueMeaning("The night log", "At 11:30 pm the Commander and a guest were at the window."),
                new ClueMeaning("The empty packets", "Nine packets and two spoons. Two people had a feast."),
                new ClueMeaning("The shawl on the bench", "Cream with a red border. Dadi wears a shawl like that."),
                new ClueMeaning("The gold badge", "It says COMMANDER. Asha was here."),
                new ClueMeaning("Rohan's chocolate (the trick!)", "It is from pudding. The ice cream was strawberry pink."),
            },
            steps: new[]
            {
                "Asha says she slept at 10:00. But the night log says she was at the window at 11:30 pm.",
                "Two spoons means two people.",
                "The shawl is Dadi's, and the badge is Asha's. Ask Asha again!",
            }),
    };
}

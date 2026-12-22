using System;
using System.Collections.Generic;

// KitchenAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every kitchen mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class KitchenAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(MissingCakePuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera could not wait for the party. She ate half of Mom's chocolate cake, and made a big mess on herself.",
            clues: new[]
            {
                new ClueMeaning("Cake on Meera's hoodie", "Chocolate cake fell on her while she was eating it."),
                new ClueMeaning("Crumbs around Meera's mouth", "You get crumbs on your mouth when you eat cake."),
                new ClueMeaning("Chocolate on Meera's fingers", "She touched the frosting. It is still on her fingers."),
            },
            steps: new[]
            {
                "Look closely at all three people.",
                "Rohan's shirt is clean, and Dad only made coffee.",
                "All the cake mess is on Meera!",
            }),

        [typeof(BrokenVasePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan played cricket inside the house. His ball hit Mom's vase, and the vase broke. The water splashed on his T-shirt.",
            clues: new[]
            {
                new ClueMeaning("The wet cricket ball", "It is wet with vase water, so this ball hit the vase. Rohan plays cricket."),
                new ClueMeaning("Rohan's wet T-shirt", "The water and the pink petal came from the vase. He was right next to it!"),
            },
            steps: new[]
            {
                "A cricket ball broke the vase. Who plays cricket? Rohan.",
                "Meera heard a crash and then something bouncing. That was the ball.",
                "Rohan says he was in the garden. But his shirt is wet with vase water!",
            }),

        [typeof(MuddyFootprintsPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad was working in the garden. He walked in with muddy shoes to make his coffee, and left his trowel by the coffee machine.",
            clues: new[]
            {
                new ClueMeaning("The big footprints", "They are grown-up size. They go from the garden door to the coffee machine."),
                new ClueMeaning("Rohan's grass stains (the trick!)", "Grass is green, not brown like mud. And Rohan's shoes are clean."),
                new ClueMeaning("Dad's muddy shoes", "His shoes have fresh mud. But he said he was not outside!"),
                new ClueMeaning("The muddy trowel", "A garden tool is by the coffee machine. That is Dad's coffee spot."),
            },
            steps: new[]
            {
                "The prints are big, so a grown-up made them. That is Dad.",
                "The prints go to the coffee machine, and Dad was making coffee.",
                "Dad says he was not outside. But his shoes are muddy!",
            }),

        [typeof(CookieJarPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera pulled a chair to the fridge and stood on it to reach the cookie jar. She took some cookies and hid one in her pocket.",
            clues: new[]
            {
                new ClueMeaning("The open cookie jar", "It is up high. A child would need something to stand on."),
                new ClueMeaning("The chair by the fridge", "It has small pink shoe marks. A child in pink shoes stood on it."),
                new ClueMeaning("Dad's biscuits (the trick!)", "Dad eats plain biscuits, not chocolate-chip cookies. And he is tall, so he needs no chair."),
                new ClueMeaning("The cookie in Meera's pocket", "This is the proof. She has a chocolate-chip cookie!"),
            },
            steps: new[]
            {
                "The jar is too high for a child. So look for something to stand on.",
                "The shoe marks on the chair are small and pink, like Meera's shoes.",
                "Meera says she does not know where the cookies are. But one is in her pocket!",
            }),

        [typeof(SpilledMilkPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan took his shoes off at the door. He went to the fridge in his socks and spilled the milk. Then he walked away.",
            clues: new[]
            {
                new ClueMeaning("The milk puddle", "The carton is empty on the floor. Someone spilled it all."),
                new ClueMeaning("The wet prints", "They have no shoe pattern. Someone walked in socks."),
                new ClueMeaning("Meera's dry cereal (the trick!)", "Meera never got any milk. So she did not spill it."),
                new ClueMeaning("Rohan's wet socks", "His socks are wet with milk. His shoes are by the door."),
            },
            steps: new[]
            {
                "The prints were made in socks. Who has no shoes on? Rohan.",
                "Dad drinks black coffee, with no milk.",
                "Rohan says he did not go near the fridge. But his socks are wet with milk!",
            }),

        [typeof(BurntToastPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad put toast in the toaster. Then he read his newspaper in the kitchen and forgot about the toast. It burnt, and the smoke alarm went off.",
            clues: new[]
            {
                new ClueMeaning("The warm toaster", "The dial is turned all the way up. That is why the toast burnt."),
                new ClueMeaning("The newspaper", "It is right next to the toaster, with a coffee ring on it. Someone read it here."),
                new ClueMeaning("Dad's coffee mug", "It makes the same ring as the one on the newspaper. So Dad read it by the toaster."),
                new ClueMeaning("Meera's crumbs (the trick!)", "The wrapper shows they are from a cereal bar, not toast."),
                new ClueMeaning("Rohan's sandwich (the trick!)", "The bread is soft and white. It was never toasted."),
            },
            steps: new[]
            {
                "Meera heard the toaster, then newspaper pages, then the alarm.",
                "Who reads the newspaper? The mug ring says it was Dad.",
                "Dad says he was in the living room. Ask him again after you find the newspaper!",
            }),

        [typeof(OpenFridgePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan came home at 3:00. He took some ice cream and left the fridge open. Nobody else was home yet.",
            clues: new[]
            {
                new ClueMeaning("The open fridge", "The ice cream has melted. That takes about 30 minutes."),
                new ClueMeaning("The kitchen clock", "It is 3:30 now. 30 minutes ago was 3:00. So the fridge was opened at 3:00."),
                new ClueMeaning("Rohan's bus ticket", "His bus got home at 3:00. He was home when the fridge was opened."),
                new ClueMeaning("Meera's bowl (the trick!)", "It is clean and dry, from yesterday. Nobody used it today."),
            },
            steps: new[]
            {
                "Work out the time: 3:30 take away 30 minutes is 3:00.",
                "Who was home at 3:00? Meera came at 3:20 and Dad at 3:15.",
                "Rohan says he got home 5 minutes ago. But his ticket says 3:00!",
            }),

        [typeof(LemonadePuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "It was a hot day. Meera drank Mom's lemonade on the sofa while she read. Then she said Rohan did it.",
            clues: new[]
            {
                new ClueMeaning("The empty jug", "Someone drank all the lemonade."),
                new ClueMeaning("The glass on the sofa", "It still has lemonade in it. Meera reads on the sofa."),
                new ClueMeaning("The lemon slice on the rug", "It fell by the sofa, where Meera was drinking."),
                new ClueMeaning("Rohan's glass", "It is dry and dusty. Rohan did not drink anything today."),
                new ClueMeaning("Rohan's sticky fingers (the trick!)", "They are sticky from honey on his toast, not lemonade."),
            },
            steps: new[]
            {
                "Rohan and Meera blame each other. So look at their glasses.",
                "Rohan's glass is dry. Meera's glass still has lemonade in it.",
                "Everything points to the sofa, where Meera reads!",
            }),

        [typeof(BirthdayPresentPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Tomorrow is Dad's birthday. Meera took Mom's scissors, paper and tape to wrap a present for him. She hid it in the sofa. It's a secret!",
            clues: new[]
            {
                new ClueMeaning("The open craft box", "The scissors, paper and tape are gone. Someone wanted to wrap something."),
                new ClueMeaning("Paper scraps on the rug", "Someone did the wrapping here, by the sofa."),
                new ClueMeaning("The calendar", "Tomorrow is Dad's birthday. This is why it happened."),
                new ClueMeaning("Tape on Meera's hoodie", "It has the same shiny red paper on it. Meera did the wrapping."),
                new ClueMeaning("The present in the sofa", "The tag says \"To Dad, love Meera\". This is the proof!"),
            },
            steps: new[]
            {
                "The calendar tells you why: it is Dad's birthday tomorrow.",
                "The paper scraps match the tape on Meera's hoodie.",
                "Find the present. The tag has Meera's name on it!",
            }),

        [typeof(KitchenMixUpPuzzle)] = new AnswerGuide(
            who: "Rohan and Meera",
            whatHappened: "It was a team prank! Rohan swapped the sugar and the salt with a funnel. Meera wrote the prank note. Dad got salty coffee.",
            clues: new[]
            {
                new ClueMeaning("The sugar jar", "It has tiny grains in it. That is salt, not sugar!"),
                new ClueMeaning("The salt shaker", "It has big sparkly crystals. That is the sugar. They were swapped."),
                new ClueMeaning("The funnel in Rohan's pocket", "It has white powder on it. Rohan poured the salt into the jar."),
                new ClueMeaning("The prank note", "It is written in purple glitter pen."),
                new ClueMeaning("Meera's glitter pen", "It is the same purple as the note. Meera wrote it."),
            },
            steps: new[]
            {
                "The sugar and the salt were swapped. You need a funnel to do that.",
                "Rohan has the funnel. Ask him again after you find it.",
                "Meera's pen matches the note. So two people did it!",
            }),
    };
}

using System;
using System.Collections.Generic;

// CarnivalAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every carnival mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class CarnivalAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(CandyFlossPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad wanted just one tiny taste of the giant candy floss. Then another, and another... until he ate the whole thing!",
            clues: new[]
            {
                new ClueMeaning("Pink fluff in Dad's moustache", "Candy floss is pink and fluffy. It got stuck when he ate it."),
                new ClueMeaning("The stick in Dad's pocket", "It is an empty candy floss stick, with a bit of pink still on it."),
                new ClueMeaning("Dad's sticky mug", "It has pink fingerprints on it. His fingers were sticky from the candy floss."),
            },
            steps: new[]
            {
                "Look at everyone's faces. Dad has pink in his moustache.",
                "Dad says he only had coffee. But his mug has pink, sticky fingerprints!",
                "The empty stick in his pocket proves it.",
            }),

        [typeof(RunawayBalloonsPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "A little girl was crying. Kind Dadi cut a balloon off for her. But she cut the main string by mistake, and all the balloons floated away!",
            clues: new[]
            {
                new ClueMeaning("The scissors on the cart", "They are small sewing scissors with dark red handles. They cut the string."),
                new ClueMeaning("The balloon on Dadi's stick", "One of the balloons is tied to her walking stick."),
                new ClueMeaning("The child's drawing", "It shows a granny in a dark red shawl giving a girl a balloon. It says thank you!"),
            },
            steps: new[]
            {
                "Dadi talks about a little girl who was crying.",
                "A balloon is tied to Dadi's walking stick.",
                "The drawing shows a granny in a dark red shawl, like Dadi's.",
            }),

        [typeof(CarouselStoppedPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan's ball rolled under the control box. He grabbed the lever to pull himself up, and CLUNK! The carousel stopped.",
            clues: new[]
            {
                new ClueMeaning("The ball under the lever", "A red cricket ball rolled there. Rohan was playing with his ball."),
                new ClueMeaning("The green handprint", "A child with grass on their hand touched the STOP lever."),
                new ClueMeaning("Rohan's green hand", "His hand is green with grass, like the print on the lever."),
            },
            steps: new[]
            {
                "Whose ball is it? Rohan was throwing his ball.",
                "The handprint is small and green, so it was a child.",
                "Rohan says he was nowhere near. But his hand matches the print!",
            }),

        [typeof(PopcornPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom wanted popcorn for the whole family. She turned the machine up to MAX to make it faster. Popcorn went everywhere!",
            clues: new[]
            {
                new ClueMeaning("The bangle in the popcorn", "Someone wearing gold bangles was at the machine."),
                new ClueMeaning("The popcorn list", "Everyone in the family is on it except one person, who wrote \"me\". That is Mom!"),
                new ClueMeaning("Butter on Mom's scarf", "Popcorn butter splashed on her when the machine went crazy."),
            },
            steps: new[]
            {
                "Read the list. Who is missing? Mom. So she wrote it.",
                "The list says \"Turn it up = quicker!\". That is why.",
                "Mom says she was looking at prizes. But there is butter on her scarf!",
            }),

        [typeof(GiantTeddyPuzzle)] = new AnswerGuide(
            who: "Bubbles",
            whatHappened: "Bubbles the clown borrowed the giant teddy for his funny show. He even painted a clown nose on it. He will bring it back after the show.",
            clues: new[]
            {
                new ClueMeaning("The huge shoe prints", "They are big and floppy. Only a clown has feet that big!"),
                new ClueMeaning("The teddy outside the big top", "It has white face paint and a red clown nose."),
                new ClueMeaning("The show poster", "It now says \"starring... BIG TED!\". The teddy is in Bubbles' show."),
            },
            steps: new[]
            {
                "Clown shoes made the prints. Bubbles is the clown.",
                "The teddy is by the big top, where Bubbles does his show.",
                "Bubbles says \"What teddy?\". But his poster is all about it!",
            }),

        [typeof(RingTossPuzzle)] = new AnswerGuide(
            who: "Mr. Singh",
            whatHappened: "Kind Mr. Singh saw that nobody was winning. So he swapped in thin-necked bottles to make the ring toss easier.",
            clues: new[]
            {
                new ClueMeaning("The crate of bottles", "The wide-necked bottles were swapped for thin-necked ones. Rings drop over thin necks easily!"),
                new ClueMeaning("The red toolbox", "It says \"M. SINGH\". Mr. Singh made the change."),
                new ClueMeaning("The note", "\"Let MORE children win today! - S.\" S is for Singh. This is why."),
                new ClueMeaning("Rohan's prizes (the trick!)", "Rohan won fairly. He is a good cricket bowler."),
            },
            steps: new[]
            {
                "Someone swapped the bottles. The toolbox next to them is Mr. Singh's.",
                "The note is signed \"S\", for Singh.",
                "Rohan just throws well, so he did not cheat.",
            }),

        [typeof(StrongmanBellPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera built a science experiment. Water drips into a bucket. When it is heavy, it pulls a rope, the pad goes down, and DING!",
            clues: new[]
            {
                new ClueMeaning("The rope on the pad", "It goes over a little wheel. Something pulls the pad down."),
                new ClueMeaning("The bucket", "Water drips into it. When it is heavy, it pulls the rope and rings the bell."),
                new ClueMeaning("Meera's notebook", "It explains the whole experiment. \"MEERA'S SCIENCE\"!"),
                new ClueMeaning("Dad's score card (the trick!)", "Dad could not even ring the bell with the hammer."),
            },
            steps: new[]
            {
                "Follow the rope from the pad to the bucket.",
                "The notebook tells you how it works, and whose it is.",
                "Meera said \"Maybe it's science\". She knew!",
            }),

        [typeof(MirrorMazePuzzle)] = new AnswerGuide(
            who: "Auntie Rosa",
            whatHappened: "Auntie Rosa took a short cut through the maze with her popcorn tray. It knocked the signs down, and she hung them back the wrong way.",
            clues: new[]
            {
                new ClueMeaning("The popcorn trail", "Someone carried lots of popcorn through the maze. Rosa sells popcorn from a tray."),
                new ClueMeaning("The apron string", "A pink and white string from an apron is caught on a sign."),
                new ClueMeaning("The sticky sign", "It has caramel on it, from caramel popcorn."),
                new ClueMeaning("Dadi's glasses case (the trick!)", "Dadi got lost in the maze, but there is no popcorn or caramel on her case."),
            },
            steps: new[]
            {
                "Popcorn and caramel are on the floor and the signs.",
                "Who walks round the fair with popcorn? Auntie Rosa.",
                "The apron string is from her apron.",
            }),

        [typeof(TicketBoxPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "At 6:15 Dadi found the ticket box open. She locked it in the Lost & Found cupboard to keep it safe. Then she forgot all about it!",
            clues: new[]
            {
                new ClueMeaning("The tea break sign", "Mr. Singh was away from 6:10 to 6:30. The box went then."),
                new ClueMeaning("The Lost & Found book", "At 6:15, someone locked the box away. It is signed \"D\"."),
                new ClueMeaning("The handbag on the bench", "It has knitting and the Lost & Found key. Dadi knits!"),
                new ClueMeaning("The carousel sign", "The carousel was closed at 6:15. So Dadi was not riding it."),
                new ClueMeaning("The face-paint prints (the trick!)", "They are old and dry. Bubbles bought tickets earlier, at 6:00."),
            },
            steps: new[]
            {
                "Dadi says she was on the carousel at 6:15. But it was closed!",
                "Rosa saw a lady in a shawl by the booth at 6:15.",
                "The book is signed \"D\", and the key is in Dadi's bag. Ask her again!",
            }),

        [typeof(GoatsPuzzle)] = new AnswerGuide(
            who: "Rohan and Meera",
            whatHappened: "Rohan and Meera felt sorry for the bored goats. Meera opened the gate, and Rohan led them out with goat food, to see the lights for 10 minutes.",
            clues: new[]
            {
                new ClueMeaning("The open gate", "It was locked at 7:00, so someone opened it after 7:00."),
                new ClueMeaning("The pink hair tie", "It is caught on the latch. Meera lost hers when she opened the gate."),
                new ClueMeaning("The goat food in Rohan's hand", "Goats follow you when you hold out food. He led them out."),
                new ClueMeaning("The promise note", "\"R + M - Free the goats!\" Two people planned it: Rohan and Meera."),
                new ClueMeaning("The Ferris wheel sign", "It was closed from 7:00 to 7:20. So Rohan was not on it!"),
                new ClueMeaning("Dad's candy floss (the trick!)", "A goat ate it. Dad did not let the goats out."),
            },
            steps: new[]
            {
                "Rohan says he was on the Ferris wheel. But it was closed.",
                "The hair tie on the latch points to Meera.",
                "The note says \"R + M\". Ask Meera again after you find it!",
            }),
    };
}

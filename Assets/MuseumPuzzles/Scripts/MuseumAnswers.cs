using System;
using System.Collections.Generic;

// MuseumAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every museum mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class MuseumAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(ChocolatePrintsPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan ate a chocolate bar. Then he pressed his fingers on the glass to get a better look at the crown.",
            clues: new[]
            {
                new ClueMeaning("The brown fingerprints", "They smell of chocolate. Someone with chocolate fingers touched the glass."),
                new ClueMeaning("The chocolate wrapper", "Someone ate a chocolate bar in the jewel room."),
                new ClueMeaning("Rohan's chocolate fingers", "His fingers still have chocolate on them."),
            },
            steps: new[]
            {
                "The prints are chocolate.",
                "Look at everyone's hands. Only Rohan has chocolate fingers.",
                "Rohan says he did not touch any glass. His fingers say he did!",
            }),

        [typeof(MuddyShoesPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom bought a plant at the garden shop. Then she walked into the museum with muddy shoes, all the way to the cafe.",
            clues: new[]
            {
                new ClueMeaning("The muddy footprints", "They go from the front doors to the cafe."),
                new ClueMeaning("The plant in a muddy pot", "Someone just bought it at the garden shop. It is on the cafe table."),
                new ClueMeaning("Mom's muddy shoes", "She has mud on her shoes."),
            },
            steps: new[]
            {
                "Follow the footprints to the cafe.",
                "Mom is having tea at the cafe.",
                "Her shoes are muddy!",
            }),

        [typeof(CatBowPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera thought the old cat statue looked lonely. She tied a pretty pink bow on it.",
            clues: new[]
            {
                new ClueMeaning("The pink bow", "Someone tied a ribbon bow on the cat statue."),
                new ClueMeaning("The sketchbook", "It shows the cat statue with a pink bow. Meera is drawing the animals."),
                new ClueMeaning("The ribbon in Meera's hand", "It is the same pink as the bow."),
            },
            steps: new[]
            {
                "Meera says cats are her favourite animal.",
                "She is drawing all the animals. The drawing has the bow in it.",
                "The pink ribbon is in her hand!",
            }),

        [typeof(MissingToothPuzzle)] = new AnswerGuide(
            who: "Nina",
            whatHappened: "Nina borrowed Rexy's tooth to show a school class at 11:00. But she forgot to ask first.",
            clues: new[]
            {
                new ClueMeaning("The empty case", "Rexy's tooth was taken from it."),
                new ClueMeaning("The tooth on the desk", "It is next to a SCHOOL TOUR sign, on Nina's information desk."),
                new ClueMeaning("Nina's clipboard", "\"SCHOOL TOUR. 1. Show Rexy's tooth!\". This is why."),
            },
            steps: new[]
            {
                "Nina says a school class is coming at 11:00.",
                "The tooth is on her desk, next to the school tour sign.",
                "Her clipboard says to show the tooth!",
            }),

        [typeof(UpsideDownPaintingPuzzle)] = new AnswerGuide(
            who: "Mr. Das",
            whatHappened: "Mr. Das dusted the paintings at 8:00, before the museum opened. He forgot his glasses, and hung one back upside down.",
            clues: new[]
            {
                new ClueMeaning("The upside-down painting", "The snow is at the bottom and the grass is in the sky."),
                new ClueMeaning("The feather duster", "Someone was dusting the paintings and took this one down."),
                new ClueMeaning("The glasses and the list", "Mr. Das dusted at 8:00, and his glasses were on his desk. He could not see well!"),
            },
            steps: new[]
            {
                "The museum opened at 9:00. Mom came after that.",
                "Mr. Das starts work very early. His list says he dusted at 8:00.",
                "He left his glasses on his desk!",
            }),

        [typeof(MummyScarfPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "Dadi thought the mummy looked cold. She gave him the purple scarf she was knitting.",
            clues: new[]
            {
                new ClueMeaning("The purple scarf", "It is long and woolly. Someone knitted it."),
                new ClueMeaning("The knitting on the bench", "Purple wool, the same as the scarf."),
                new ClueMeaning("The wool thread", "It goes from the Egypt bench to where Dadi is sitting."),
                new ClueMeaning("Mom's scarf (the trick!)", "Hers is red and silky, not purple and woolly."),
            },
            steps: new[]
            {
                "The scarf is knitted. Who knits? Dadi.",
                "Follow the wool thread to Dadi's bench.",
                "Ask Dadi again after you find the knitting!",
            }),

        [typeof(KnightSandwichPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad needed both hands for his camera. He put his sandwich in the knight's hand, took photos, and forgot it.",
            clues: new[]
            {
                new ClueMeaning("The sandwich in the knight's hand", "It is cheese and tomato."),
                new ClueMeaning("The empty lunch box", "It says CHEESE AND TOMATO, and Dad's coffee mug is next to it."),
                new ClueMeaning("The crumbs", "They go from the knight to the meteorite. Dad was taking photos of the meteorite."),
                new ClueMeaning("Rohan's sandwich (the trick!)", "His is jam, not cheese and tomato."),
            },
            steps: new[]
            {
                "The lunch box says cheese and tomato, like the knight's sandwich.",
                "Follow the crumbs to the meteorite, where Dad was.",
                "Ask Dad again after you find the lunch box!",
            }),

        [typeof(GlitterTrailPuzzle)] = new AnswerGuide(
            who: "Dr. Iyer",
            whatHappened: "Dr. Iyer was polishing the crown with sparkly gold polish. The bottle tipped over, and she walked glitter back to her office.",
            clues: new[]
            {
                new ClueMeaning("The glitter trail", "It goes from the crown case to the STAFF ONLY door, Dr. Iyer's office."),
                new ClueMeaning("The polish bottle", "Gold sparkle polish for the treasures. Dr. Iyer looks after them."),
                new ClueMeaning("Dr. Iyer's gold hands", "She has gold glitter on her hands."),
                new ClueMeaning("Meera's shoes (the trick!)", "Her sparkles are silver, not gold."),
            },
            steps: new[]
            {
                "Follow the trail to the STAFF ONLY door.",
                "Dr. Iyer says she was in her office. That is where the trail goes!",
                "Her hands are gold. Ask her again after you find the bottle!",
            }),

        [typeof(DinoEggPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan wanted to hatch the egg and keep a baby dinosaur. He wrapped it in a blanket. But it is a stone egg, millions of years old!",
            clues: new[]
            {
                new ClueMeaning("The empty nest", "The dinosaur egg is gone."),
                new ClueMeaning("The logbook", "It was taken between 10:00 and 11:00."),
                new ClueMeaning("The cafe sign", "The cafe was closed from 10:00 to 11:00. So Rohan was not eating cake there!"),
                new ClueMeaning("The egg in a blanket", "The note says \"HATCH SOON, BABY DINO!\". Someone wanted a pet dinosaur."),
                new ClueMeaning("Meera's egg (the trick!)", "It is a chocolate egg from the gift shop."),
            },
            steps: new[]
            {
                "Rohan says he was at the cafe from 10:00 to 11:00.",
                "But the cafe was closed then!",
                "Ask Rohan again after you find the cafe sign.",
            }),

        [typeof(NightPizzaPuzzle)] = new AnswerGuide(
            who: "Mr. Das and Nina",
            whatHappened: "Mr. Das and Nina worked late last night. They were very hungry, so they had a pizza party behind Rexy at 7:00.",
            clues: new[]
            {
                new ClueMeaning("The pizza box", "Two juice cups. Two people ate the pizza."),
                new ClueMeaning("The receipt", "The pizza came at 7:00 in the evening, after the museum closed."),
                new ClueMeaning("Mr. Das's logbook", "Mr. Das and Nina were working late."),
                new ClueMeaning("The torch", "The guard's torch is by the pizza box. Mr. Das was there."),
                new ClueMeaning("Nina's clipboard", "It has pizza sauce on it. Nina was there too."),
                new ClueMeaning("Rohan's red fingers (the trick!)", "It is ketchup from his lunch."),
            },
            steps: new[]
            {
                "The pizza came at 7:00, after closing. Who was still in the museum?",
                "The logbook says Mr. Das and Nina worked late. Dr. Iyer went home at 5:00.",
                "The torch and the clipboard prove both were there. Ask Mr. Das again!",
            }),
    };
}

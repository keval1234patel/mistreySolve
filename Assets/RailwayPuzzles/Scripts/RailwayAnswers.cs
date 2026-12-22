using System;
using System.Collections.Generic;

// RailwayAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every railway mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class RailwayAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(VanishingWhistlePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Mr. Bose hung his whistle on its hook while he drank his tea. Rohan borrowed it to play station master, in a paper cap.",
            clues: new[]
            {
                new ClueMeaning("The empty hook", "A red thread from the whistle's cord is caught on it. The whistle was taken from here."),
                new ClueMeaning("The paper cap", "It is a station master's cap with a big R on it. R is for Rohan."),
                new ClueMeaning("The cord in Rohan's hand", "The red cord with the whistle is in his hand!"),
            },
            steps: new[]
            {
                "Meera says Rohan was playing station master again.",
                "The paper cap has an R on it.",
                "Rohan says \"What whistle?\". But it is in his hand!",
            }),

        [typeof(MissingChaiPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad took three glasses of tea to the waiting room, for himself, Mom and Dadi. He was so busy reading the cricket news that he forgot to pay.",
            clues: new[]
            {
                new ClueMeaning("The three wet rings", "The three glasses of tea stood here on the tray."),
                new ClueMeaning("The tea drips", "They go from the stall to the waiting room. Someone carried the tea there."),
                new ClueMeaning("The glasses in the waiting room", "They are next to a newspaper open at the cricket page. Dad loves the cricket news."),
            },
            steps: new[]
            {
                "Follow the drips to the waiting room.",
                "The glasses are next to a cricket newspaper. Who reads the cricket? Dad.",
                "Dad says he only drinks coffee... \"Mostly. Usually.\"",
            }),

        [typeof(WhoTootedPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "Dadi climbed into the engine cab to look inside. She grabbed the horn cord, because she thought it was a handrail. TOOOOT!",
            clues: new[]
            {
                new ClueMeaning("The glasses case in the cab", "It is purple and says DADI. She was in the cab."),
                new ClueMeaning("Wool on the horn cord", "Cream wool threads, like from a shawl. Dadi wears a shawl."),
                new ClueMeaning("The stick marks", "Small footprints with little round marks, like a walking stick. Dadi has a stick."),
            },
            steps: new[]
            {
                "Only someone in the cab could pull the horn cord.",
                "Dadi's glasses case is in the cab.",
                "The wool and the stick marks are Dadi's too.",
            }),

        [typeof(PuddlePuzzle)] = new AnswerGuide(
            who: "Mr. Fernandes",
            whatHappened: "Mr. Fernandes filled a bucket with water for his steam engine. He forgot to turn the tap off, and a big puddle spread over the platform.",
            clues: new[]
            {
                new ClueMeaning("The sooty handprint", "A black, sooty hand turned on the tap. Mr. Fernandes works with coal."),
                new ClueMeaning("The sooty boot prints", "They go from the puddle to the steam engine."),
                new ClueMeaning("The full bucket", "It says \"LITTLE STAR No. 7\". It is for the steam engine."),
            },
            steps: new[]
            {
                "Who has sooty hands? The engine driver, Mr. Fernandes.",
                "The boot prints go to his engine.",
                "His engine's bucket is full of water from the tap.",
            }),

        [typeof(PigeonPartyPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera was not hungry. She fed her sandwich to the hungry pigeons, right next to the bookstall.",
            clues: new[]
            {
                new ClueMeaning("The crumbs on the bookstall", "Bread crumbs and a crust. Someone fed bread to the pigeons here."),
                new ClueMeaning("The empty lunch bag", "It says MEERA in pink. It is full of crumbs."),
                new ClueMeaning("Meera's crumby hand", "Her hand is covered in bread crumbs."),
            },
            steps: new[]
            {
                "Mom says Meera's sandwich is missing.",
                "Lata's samosas are all still covered.",
                "Meera's bag and her hand are full of crumbs!",
            }),

        [typeof(GoatOnTrainPuzzle)] = new AnswerGuide(
            who: "Lata",
            whatHappened: "The goat is Rani, Lata's pet goat. She follows Lata to work every day. Rani chewed through her rope and hopped onto the train.",
            clues: new[]
            {
                new ClueMeaning("The goat called Rani", "She has a collar and a name tag. She is somebody's pet."),
                new ClueMeaning("The chewed rope", "It is tied to Lata's tea stall. The goat was tied there."),
                new ClueMeaning("The hoof prints", "They go from Lata's stall to the train."),
                new ClueMeaning("Rani's bowl", "It has her name on it, and it is next to Lata's stall."),
                new ClueMeaning("Dad's newspaper (the trick!)", "The goat bit it. Goats love paper. It does not mean Dad brought her."),
            },
            steps: new[]
            {
                "The goat's name is Rani. Her bowl is by Lata's stall.",
                "The rope tied to Lata's stall is chewed through.",
                "Follow the hoof prints from the stall to the train.",
            }),

        [typeof(SootyFootprintsPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan climbed onto the coal truck to see the engine. Then he ran into the waiting room in his coal-black trainers.",
            clues: new[]
            {
                new ClueMeaning("The sooty footprints", "They are small, from a child's trainers."),
                new ClueMeaning("The coal and the ball", "Rohan's red cricket ball is covered in soot."),
                new ClueMeaning("The print on the coal truck", "A small trainer climbed up there."),
                new ClueMeaning("Rohan's black trainers", "His white trainers are black with coal dust."),
                new ClueMeaning("Mr. Fernandes's hands (the trick!)", "His hands are sooty, but he wears big boots, not small trainers."),
            },
            steps: new[]
            {
                "The prints are small trainers, so it was a child.",
                "Mom says the prints are very small.",
                "Rohan says he was nowhere near the coal. But his trainers are black!",
            }),

        [typeof(RunawayTrolleyPuzzle)] = new AnswerGuide(
            who: "Mr. Bose",
            whatHappened: "At 9:00 Mr. Bose moved the trolley to sweep under it. He forgot to put the brake back on, and the trolley rolled away.",
            clues: new[]
            {
                new ClueMeaning("The brake lever", "It is up, and up means OFF. The brake was off."),
                new ClueMeaning("The swept patch", "Someone swept under the trolley, and left a broom."),
                new ClueMeaning("The wheel marks", "The trolley rolled from the swept patch down the platform."),
                new ClueMeaning("The jobs list", "The station master wrote: \"9:00 sweep under the luggage trolley\"."),
                new ClueMeaning("Rohan's ball (the trick!)", "It rolled onto the trolley after the crash. Rohan did not push it."),
            },
            steps: new[]
            {
                "Someone swept under the trolley, then forgot the brake.",
                "The jobs list says the station master did the sweeping.",
                "Mr. Bose says he was in his office. But it was on his list!",
            }),

        [typeof(ClockRanFastPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "The family is always late. So Mom climbed a ladder and moved the clock 20 minutes forward, to be ready for the 11:00 train.",
            clues: new[]
            {
                new ClueMeaning("Mr. Bose's log", "The clock was right at 9:00, and 20 minutes fast at 10:00. Someone moved it then."),
                new ClueMeaning("The pocket watch", "It says 10:20, but the clock says 10:40. The clock is 20 minutes fast."),
                new ClueMeaning("The ladder", "A teal thread is caught on it, like from a teal scarf. Mom wears teal."),
                new ClueMeaning("The list in teal ink", "\"We are ALWAYS late!\" and a plan to \"make the clock help us\". This is why."),
                new ClueMeaning("Rohan's toy watch (the trick!)", "It is wrong too, but it is an hour behind, not 20 minutes fast."),
            },
            steps: new[]
            {
                "Lata saw someone on a ladder under the clock at about 9:45.",
                "Mom was in the station from 9:30. That is in the right time.",
                "The teal thread and the teal list point to Mom. Ask her again!",
            }),

        [typeof(MissingSamosasPuzzle)] = new AnswerGuide(
            who: "Mr. Fernandes and Dad",
            whatHappened: "Mr. Fernandes showed Dad round the engine cab. They took Lata's samosas for a snack, and ate sixteen! Then they paid for every one.",
            clues: new[]
            {
                new ClueMeaning("Lata's notebook", "The samosas went between 9:45 and 10:00."),
                new ClueMeaning("The sooty fingerprints", "The person who took them had hands black with soot, like Mr. Fernandes."),
                new ClueMeaning("The crumb trail", "Samosa crumbs go from the stall to the engine cab."),
                new ClueMeaning("The plate in the cab", "Two empty tea glasses. Two people had a feast!"),
                new ClueMeaning("The newspaper in the cab", "It is open at the cricket page. Dad reads the cricket every morning."),
                new ClueMeaning("Rohan's red fingers (the trick!)", "They are red from ketchup. Samosa crumbs are golden."),
            },
            steps: new[]
            {
                "Follow the crumbs to the engine cab.",
                "Two glasses means two people.",
                "The sooty prints are Mr. Fernandes's. The cricket paper is Dad's. Dad was not in the waiting room!",
                "Ask Mr. Fernandes again after you find the plate.",
            }),
    };
}

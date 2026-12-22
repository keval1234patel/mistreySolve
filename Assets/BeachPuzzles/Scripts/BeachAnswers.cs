using System;
using System.Collections.Generic;

// BeachAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every beach mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class BeachAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(SandcastlePuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad was reading his newspaper while he walked, with his coffee in his other hand. He did not look where he was going, and walked right through the sandcastle.",
            clues: new[]
            {
                new ClueMeaning("Coffee drips on the castle", "Someone with a cup of coffee walked here."),
                new ClueMeaning("The newspaper page", "It has a coffee-cup ring on it. The person was reading and drinking coffee."),
                new ClueMeaning("The big shoe prints", "They are a grown-up's. They go to the picnic umbrella, where Dad sits."),
            },
            steps: new[]
            {
                "Who has coffee and a newspaper? Dad.",
                "The prints are big, so it was a grown-up, not Rohan.",
                "Follow the prints. They go to Dad's umbrella!",
            }),

        [typeof(SandwichPuzzle)] = new AnswerGuide(
            who: "Captain Pinto",
            whatHappened: "Captain Pinto's blue bait box looks just like Mom's sandwich box. He took the wrong box by mistake, and left his worms behind!",
            clues: new[]
            {
                new ClueMeaning("The box of worms", "It says \"BAIT - CAPT. PINTO\". It looks just like Mom's sandwich box."),
                new ClueMeaning("The boot prints", "Big rubber boots walked from the picnic to the pier. Captain Pinto fishes on the pier."),
                new ClueMeaning("The bait bucket", "Mom's sandwiches are in Captain Pinto's bucket. The fish are eating them!"),
            },
            steps: new[]
            {
                "The worm box has Captain Pinto's name on it.",
                "The boot prints lead to the pier, where he fishes.",
                "He says his new bait is the best ever. It is Mom's sandwiches!",
            }),

        [typeof(SunglassesPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera was playing pirates. She buried Dad's sunglasses as treasure, and drew a treasure map for him.",
            clues: new[]
            {
                new ClueMeaning("The X in the sand", "The sunglasses are buried there, like pirate treasure."),
                new ClueMeaning("The pink spade", "It says MEERA on the handle. She did the digging."),
                new ClueMeaning("Meera's treasure map", "It says \"Dad's sparkly treasure!\". This is the proof."),
            },
            steps: new[]
            {
                "Meera talks about treasure hunts. That is a hint!",
                "The spade by the X has Meera's name on it.",
                "She is holding the treasure map.",
            }),

        [typeof(WhistlePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan borrowed Kiran's whistle. He used it to be the umpire in his cricket game.",
            clues: new[]
            {
                new ClueMeaning("The whistle on the stumps", "Kiran's whistle is at the cricket game."),
                new ClueMeaning("The scorecard", "It says \"UMPIRE: ROHAN\". The umpire blows the whistle."),
                new ClueMeaning("The cord on Rohan's bat", "The whistle's blue cord is wound round his bat."),
            },
            steps: new[]
            {
                "Dadi heard a whistle by the cricket game.",
                "The scorecard says Rohan is the umpire.",
                "The whistle cord is on Rohan's bat!",
            }),

        [typeof(BeachHutPuzzle)] = new AnswerGuide(
            who: "Uncle Joe",
            whatHappened: "Uncle Joe painted a giant ice cream on the beach hut door. It was an advert, with an arrow to his ice cream van.",
            clues: new[]
            {
                new ClueMeaning("The painting on hut 3", "It says \"ICE CREAM - THIS WAY!\". Someone wants to sell ice cream."),
                new ClueMeaning("The paint drips", "They go from the hut towards the promenade, where the van is."),
                new ClueMeaning("Uncle Joe's apron", "It has pink and brown paint on it, and a paintbrush in the pocket."),
            },
            steps: new[]
            {
                "The painting is an advert for ice cream. Who sells ice cream? Uncle Joe.",
                "The drips go towards his van.",
                "He says he is not a painter. But his apron has paint on it!",
            }),

        [typeof(BottlePuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "Dadi wrote the pirate message for fun, on her flowery notepad. She used the cork from her jam jar. \"P.G.\" means Pirate Granny!",
            clues: new[]
            {
                new ClueMeaning("The message", "It is in curly purple letters, on paper with little pink flowers."),
                new ClueMeaning("Dadi's notepad", "It has the same flowers, and the top page is torn out. The message came from here."),
                new ClueMeaning("The jam jar", "Dadi's jam jar has no lid. The bottle's cork fits it."),
                new ClueMeaning("Captain Pinto's boat (the trick!)", "It is called SEAGULL, like the island. But he writes in big square letters, not curly ones."),
            },
            steps: new[]
            {
                "Match the paper. The flowers are the same as on Dadi's notepad.",
                "The cork comes from Dadi's jam jar.",
                "Captain Pinto's writing is different, so it was not him.",
            }),

        [typeof(SwimFlagsPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom moved the flags so Dadi could find the family. She did not know the flags show where it is safe to swim.",
            clues: new[]
            {
                new ClueMeaning("The two holes", "The flags stood here, by the water."),
                new ClueMeaning("The note", "It tells Dadi to look for the flags. It is signed \"M\", for Mom."),
                new ClueMeaning("The sun-cream handprints", "A grown-up with sun cream on their hands carried the flags. Mom was putting sun cream on everyone."),
                new ClueMeaning("Meera's spade (the trick!)", "Meera was digging here. She also starts with M, but the handprints are a grown-up's."),
            },
            steps: new[]
            {
                "Uncle Joe saw a grown-up carry the flags.",
                "The handprints are sun cream. Mom put sun cream on everybody.",
                "The note to Dadi is signed \"M\". It is Mom's note.",
            }),

        [typeof(FootprintsPuzzle)] = new AnswerGuide(
            who: "Kiran",
            whatHappened: "Every morning Kiran trains for her job. She swims out to the pier and climbs out up the ladder. That is why her footprints never came back.",
            clues: new[]
            {
                new ClueMeaning("The footprints into the sea", "They are big and bare, and start at the lifeguard tower."),
                new ClueMeaning("Wet prints on the pier", "Someone came out of the sea up the pier ladder. That is where they went!"),
                new ClueMeaning("The wet towel and goggles", "They hang on the lifeguard tower. Kiran was swimming."),
                new ClueMeaning("Captain Pinto's boot prints (the trick!)", "His prints go to the water and come back. And they are boots, not bare feet."),
            },
            steps: new[]
            {
                "No mermaid! The person came out of the sea at the pier.",
                "The prints start at the lifeguard tower. Kiran is the lifeguard.",
                "Kiran says she was training. Her towel and goggles are wet!",
            }),

        [typeof(GoldenSpadePuzzle)] = new AnswerGuide(
            who: "Captain Pinto",
            whatHappened: "Captain Pinto took the golden spade to polish it for the prize-giving. He said he was at sea, but his boat was stuck on the sand at low tide.",
            clues: new[]
            {
                new ClueMeaning("The judges' note", "The spade vanished between 2:00 and 2:30."),
                new ClueMeaning("The tide board", "Low tide was at 2:15. No boat could sail then."),
                new ClueMeaning("The boat's rope", "The boat is still tied up, and has not moved today. So Captain Pinto was not at sea."),
                new ClueMeaning("The polish and the cloth", "They are in his boat, and the cloth has gold sparkles. He polished the spade."),
                new ClueMeaning("Meera's glitter (the trick!)", "Her gold glitter is from her sandcastle, not from the spade."),
            },
            steps: new[]
            {
                "Captain Pinto says he was at sea from 2:00 till 3:00.",
                "But it was low tide, and his boat never moved. He was on the beach!",
                "The gold cloth in his boat proves it. Then ask him again!",
            }),

        [typeof(GiantHolePuzzle)] = new AnswerGuide(
            who: "Dad and Rohan",
            whatHappened: "Captain Pinto told a story about pirate gold. So Dad and Rohan dug a giant hole to find it. They only found an old flip-flop!",
            clues: new[]
            {
                new ClueMeaning("Kiran's log", "At 1:20 nobody was under the umbrella. So Dad was not napping there!"),
                new ClueMeaning("The two spades", "A big one and a small one with an R. A grown-up and Rohan dug together."),
                new ClueMeaning("The napkin map", "It says to dig for pirate gold. The coffee stain points to Dad."),
                new ClueMeaning("Dad's mug", "It is full of sand. He used it as a scoop."),
                new ClueMeaning("Rohan's bat", "It is covered in damp sand. He used it as a spade. And Rohan is dry, so he was not swimming!"),
                new ClueMeaning("Captain Pinto's boots (the trick!)", "They are clean and dry. He told the story, but he was fishing on the pier."),
            },
            steps: new[]
            {
                "Check the times. At 1:20 Dad was not under the umbrella.",
                "Two spades means two diggers: one big, one small with an R.",
                "Dad's mug and Rohan's bat are full of sand.",
                "Ask Dad again after you find the map!",
            }),
    };
}

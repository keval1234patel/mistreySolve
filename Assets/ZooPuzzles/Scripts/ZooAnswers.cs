using System;
using System.Collections.Generic;

// ZooAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every zoo mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class ZooAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(MissingBananasPuzzle)] = new AnswerGuide(
            who: "Leo",
            whatHappened: "Leo was very hungry after his zoo tours. He ate the monkeys' bananas on the bench by the fountain.",
            clues: new[]
            {
                new ClueMeaning("The empty bucket", "The monkeys' 10 bananas are gone."),
                new ClueMeaning("The peels on the bench", "A ZOO TOURS leaflet is next to them. Leo gives the zoo tours."),
                new ClueMeaning("The banana in Leo's hand", "He is still holding half a banana!"),
            },
            steps: new[]
            {
                "Who gives the zoo tours? Leo.",
                "Leo says he is tired after his tours. Tired and hungry!",
                "Look at everyone's hands. Leo has a banana.",
            }),

        [typeof(DuckBreadPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "Dadi did not see the sign. She fed her bread to the ducks while she sat knitting by the pond.",
            clues: new[]
            {
                new ClueMeaning("The crumbs by the pond", "Someone threw bread to the ducks."),
                new ClueMeaning("The empty bread bag", "It is next to some knitting. Dadi knits."),
                new ClueMeaning("Dadi's crumby fingers", "She has bread crumbs on her fingers."),
            },
            steps: new[]
            {
                "Who was knitting? Dadi.",
                "Dadi says she was knitting all morning. Her knitting is by the bread bag.",
                "Her fingers have bread crumbs on them!",
            }),

        [typeof(GiraffeMoustachePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan thought the giraffe would look funny with a moustache. He drew one on the sign with white chalk.",
            clues: new[]
            {
                new ClueMeaning("The chalk moustache", "Someone drew it with white chalk."),
                new ClueMeaning("The chalk cricket drawing", "A bat and a ball. Rohan loves cricket."),
                new ClueMeaning("Rohan's chalky fingers", "He has white chalk dust on his fingers."),
            },
            steps: new[]
            {
                "The same chalk drew a cricket bat. Who loves cricket? Rohan.",
                "Meera draws with a pencil, not chalk.",
                "Rohan says \"Not me!\". But his fingers are chalky!",
            }),

        [typeof(PenguinBallPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera borrowed the penguins' blue ball. She wanted to draw the penguins playing with it.",
            clues: new[]
            {
                new ClueMeaning("The toy box", "The rings are there, but the blue ball is gone."),
                new ClueMeaning("The water drips", "The wet ball was carried to the tiger photo board."),
                new ClueMeaning("Behind the photo board", "The ball is there, with Meera's penguin drawings."),
            },
            steps: new[]
            {
                "Follow the drips from the toy box.",
                "Meera says she has been drawing penguins all day.",
                "Her sketchbook is right next to the ball!",
            }),

        [typeof(GummyJarPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad took gummies from the gift shop and ate them while he read his newspaper. One even fell into his coffee!",
            clues: new[]
            {
                new ClueMeaning("The half-empty jar", "Lots of gummies are gone, and some fell on the counter."),
                new ClueMeaning("The newspaper", "It has gummy animals all over it. Dad reads the newspaper."),
                new ClueMeaning("The gummy in Dad's coffee", "A green gummy elephant is floating in it!"),
            },
            steps: new[]
            {
                "Who reads a newspaper by the fountain? Dad.",
                "Dad says his coffee tastes funny.",
                "That is because there is a gummy in it!",
            }),

        [typeof(PopcornPicnicPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom bought the big bag of popcorn for a surprise family picnic. She left the money on the counter.",
            clues: new[]
            {
                new ClueMeaning("The note and the coins", "The bag went between 10:00 and 10:15, and someone paid for it."),
                new ClueMeaning("The popcorn trail", "It goes from the kiosk to the picnic table."),
                new ClueMeaning("The picnic table", "A card says \"A surprise picnic for my children! - M\". M is for Mom."),
                new ClueMeaning("Rohan's popcorn fingers (the trick!)", "He had his own popcorn at 9:30, before the bag went."),
            },
            steps: new[]
            {
                "The bag went after 10:00. Rohan had his popcorn at 9:30.",
                "Follow the trail to the picnic table.",
                "The card is signed \"M\" for Mom. Ask her again!",
            }),

        [typeof(StatueCrownPuzzle)] = new AnswerGuide(
            who: "Mr. Gupta",
            whatHappened: "Mr. Gupta dressed up Roary the lion to show off the new crowns and T-shirts in his gift shop. It was an advert!",
            clues: new[]
            {
                new ClueMeaning("Roary's crown and T-shirt", "The T-shirt still has its price tag. It is new, from a shop."),
                new ClueMeaning("The gift shop counter", "The gold crowns and a T-shirt are missing from it."),
                new ClueMeaning("The little sign", "\"CROWNS AND T-SHIRTS AT THE GIFT SHOP!\". Someone wants to sell them."),
                new ClueMeaning("Rohan's crown (the trick!)", "His crown is red, but Roary's is gold."),
            },
            steps: new[]
            {
                "The things came from the gift shop. The shop is Mr. Gupta's.",
                "The sign tells people to buy them at his shop.",
                "Dadi saw someone carry a box to the statue. Ask Mr. Gupta again!",
            }),

        [typeof(PenguinBubblesPuzzle)] = new AnswerGuide(
            who: "Keeper Tara",
            whatHappened: "Keeper Tara made bubbles for the penguins, because penguins love chasing bubbles. It was Penguin Bubble Fun time!",
            clues: new[]
            {
                new ClueMeaning("The soapy puddle", "Lots of bubble mix was used by the penguin pool."),
                new ClueMeaning("The notice board", "\"11:00 PENGUIN BUBBLE FUN!\". The keeper planned it."),
                new ClueMeaning("The giant bubble wand", "It is on the keeper's table, with an empty bottle of bubble mix."),
                new ClueMeaning("Meera's wand (the trick!)", "It is dry and still has its price sticker. She has not used it."),
            },
            steps: new[]
            {
                "The notice board is on the keeper's hut.",
                "The big wand is on the keeper's table.",
                "Tara says \"How strange!\". Ask her again after you read her board!",
            }),

        [typeof(BigPuddlePuzzle)] = new AnswerGuide(
            who: "Leo",
            whatHappened: "Leo gave the elephants their bath at 8:00. Then he rushed off to get ready for his 10:00 tour, and forgot to turn off the tap.",
            clues: new[]
            {
                new ClueMeaning("The running tap", "Nobody turned it off after using the hose."),
                new ClueMeaning("The keeper's board", "Leo gave the elephants their bath at 8:00."),
                new ClueMeaning("The note by the tap", "\"Bath done at 8:30! Off to get ready for my tour. - L\". L is for Leo."),
                new ClueMeaning("Dad's wet shoes (the trick!)", "He walked too close to the fountain."),
                new ClueMeaning("The tour sign", "Leo's tour was at 10:00. He was in a hurry."),
            },
            steps: new[]
            {
                "The board says who used the hose: Leo, at 8:00.",
                "Meera says the elephants had a bath.",
                "The note is signed \"L\". Ask Leo again after you find it!",
            }),

        [typeof(EllieCakePuzzle)] = new AnswerGuide(
            who: "Rohan and Dad",
            whatHappened: "Rohan and Dad sneaked some of Ellie's party cake, between 1:00 and 2:00. They ate it on the bench by the fountain.",
            clues: new[]
            {
                new ClueMeaning("The half-eaten cake", "It was for the party at 3:00."),
                new ClueMeaning("The notice board", "It was eaten between 1:00 and 2:00."),
                new ClueMeaning("The two plates", "Two plates and two forks. Two people ate cake."),
                new ClueMeaning("The newspaper", "It has pink crumbs on it. Dad reads the newspaper."),
                new ClueMeaning("Rohan's pink fingers", "He has pink icing on them, like the cake."),
                new ClueMeaning("Meera's lolly (the trick!)", "Her pink is from a strawberry ice lolly, not cake."),
            },
            steps: new[]
            {
                "Two plates means two people.",
                "Dad says he was by the elephants. But his newspaper is by the plates!",
                "Rohan has icing on his fingers.",
                "Ask Dad again after you find the plates!",
            }),
    };
}

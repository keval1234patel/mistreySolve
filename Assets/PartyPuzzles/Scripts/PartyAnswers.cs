using System;
using System.Collections.Generic;

// PartyAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every party mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class PartyAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(PoppedBalloonsPuzzle)] = new AnswerGuide(
            who: "Aarav",
            whatHappened: "Aarav brought a toy dart blaster as a present. He tried it out on the balloons. Pop, pop, pop!",
            clues: new[]
            {
                new ClueMeaning("The darts on the wall", "Orange foam darts are stuck around the popped balloons. Darts popped them."),
                new ClueMeaning("Balloon bits by Aarav's feet", "The popped bits fell near him."),
                new ClueMeaning("The dart blaster", "It is in Aarav's gift bag, with the same orange darts."),
            },
            steps: new[]
            {
                "Darts popped the balloons. Who has a dart blaster? Aarav.",
                "Rohan heard pops, then someone laughing.",
                "Aarav says he was being very good. But the balloon bits are at his feet!",
            }),

        [typeof(PeekedPresentsPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera could not wait for her birthday presents. She tore a corner of one to peek inside.",
            clues: new[]
            {
                new ClueMeaning("The torn present", "There is pink glitter around the tear."),
                new ClueMeaning("Meera's glitter pen", "Her pen and her fingers have the same pink glitter."),
                new ClueMeaning("The diary", "Meera wrote that she peeked at one present. This is the proof!"),
            },
            steps: new[]
            {
                "Match the glitter. The pink glitter is Meera's.",
                "Meera says she would never peek... \"Well, not very much.\"",
                "Her diary tells you the truth.",
            }),

        [typeof(MusicStoppedPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad's phone battery was very low. He unplugged the speaker to charge his phone, and the music stopped.",
            clues: new[]
            {
                new ClueMeaning("The pulled-out plug", "Someone unplugged the speaker."),
                new ClueMeaning("The phone in the socket", "It says \"DAD - Charging - 5%\". Dad needed the socket."),
                new ClueMeaning("The car keys", "They have a \"No. 1 DAD\" keyring. Dad was at the socket."),
            },
            steps: new[]
            {
                "Meera heard a phone beeping before the music stopped. That is a low battery.",
                "Follow the cable. Dad's phone is in the socket now.",
                "Dad was taking photos, so his battery ran low.",
            }),

        [typeof(PartyHatsPuzzle)] = new AnswerGuide(
            who: "Dadi",
            whatHappened: "The elastic on the hats kept breaking. Dadi took all the hats to sew on new elastic. She left her glasses on the hat table.",
            clues: new[]
            {
                new ClueMeaning("The glasses on the hat table", "Someone put down their reading glasses there. Dadi has no glasses on!"),
                new ClueMeaning("Dadi's sewing box", "Some new elastic has been cut. Someone fixed the hats."),
                new ClueMeaning("The knitting bag", "All the hats are in it, with new elastic."),
            },
            steps: new[]
            {
                "Dadi cannot see without her glasses, and her glasses are on the hat table.",
                "Priya says some hats had broken elastic.",
                "The new elastic comes from Dadi's sewing box.",
            }),

        [typeof(PuppyPuzzle)] = new AnswerGuide(
            who: "Priya",
            whatHappened: "Mom shut the gate at 5:30. Priya came late, at 5:45, and forgot to close the gate. The puppy followed her in.",
            clues: new[]
            {
                new ClueMeaning("The open gate", "Muddy paw prints go from the gate to the house."),
                new ClueMeaning("The muddy present", "The puppy jumped on it. The tag says \"From Priya\"."),
                new ClueMeaning("Priya's card", "She came at 5:45, after Mom shut the gate."),
            },
            steps: new[]
            {
                "Mom shut the gate at 5:30, when everyone was there.",
                "Who came after 5:30? Priya came at 5:45.",
                "Priya is not sure she closed the gate. The puppy jumped on her present!",
            }),

        [typeof(MagicWandPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan borrowed the wand to practise a trick from his magic book. He made it vanish under the sofa!",
            clues: new[]
            {
                new ClueMeaning("Rohan's magic book", "The trick says: borrow a wand and hide it."),
                new ClueMeaning("Silver sparkle on Rohan's hand", "It is the same as the wand's sparkle."),
                new ClueMeaning("The wand under the sofa", "This is where it was hidden."),
                new ClueMeaning("Meera's gold glitter (the trick!)", "Her glitter is gold, from a card. The wand is silver."),
            },
            steps: new[]
            {
                "Meera says Rohan has been reading a magic book.",
                "Dadi saw someone crawling near the sofa. The wand is under it.",
                "Rohan's hand is silver, like the wand!",
            }),

        [typeof(MeltedIceCreamPuzzle)] = new AnswerGuide(
            who: "Mom",
            whatHappened: "Mom took the ice packs from the freezer to cool the drinks. She was so busy that she forgot to shut the freezer.",
            clues: new[]
            {
                new ClueMeaning("The cool box", "It is full of ice packs from the freezer. Someone opened it to get them."),
                new ClueMeaning("Mom's note", "\"Ice packs in freezer. - Mom\". It was Mom's plan."),
                new ClueMeaning("Mom's wet sleeves", "She carried something very cold, like ice packs."),
                new ClueMeaning("Aarav's moustache (the trick!)", "He ate one ice cream, which he was allowed. He did not take the ice packs."),
            },
            steps: new[]
            {
                "The ice packs went into the cool box for the drinks.",
                "The note on the freezer is from Mom.",
                "Her sleeves are wet from the cold ice packs.",
            }),

        [typeof(BubbleFloodPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad poured the whole bottle of bubble mix into the machine to make it extra fun. Then he filmed the bubbles on his phone!",
            clues: new[]
            {
                new ClueMeaning("The empty bottle", "It says to use one capful only. A coffee mug ring is next to it."),
                new ClueMeaning("Dad's soapy hand", "His hand and his coffee mug are covered in soap."),
                new ClueMeaning("The phone filming", "It says \"DAD'S VIDEO: BUBBLES!\". He wanted lots of bubbles."),
                new ClueMeaning("Rohan's foam (the trick!)", "It smells sweet. It is cream from the cake, not soap."),
            },
            steps: new[]
            {
                "Who has coffee? The mug ring is by the bottle.",
                "Dad's hand and mug are soapy.",
                "His phone is filming the bubbles!",
            }),

        [typeof(MissingPresentPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad took his own present! He hid it outside behind the big pot, and drew a treasure map so Meera could have a treasure hunt.",
            clues: new[]
            {
                new ClueMeaning("The party photos", "The present was there at 5:00 and gone at 5:30."),
                new ClueMeaning("Dad's camera", "He took no photos from 5:02 to 5:24. That is when the present went."),
                new ClueMeaning("The sticky table (the trick!)", "Rohan made the table sticky with icing. He only wanted cake."),
                new ClueMeaning("The gift tag outside", "\"To Meera, Love, Dad\". The present went out of the front door."),
                new ClueMeaning("The treasure map", "It is in Dad's writing, and leads to the present."),
            },
            steps: new[]
            {
                "Dad says he took photos all the time. His camera says no!",
                "The present vanished while Dad was not taking photos.",
                "The map is signed \"Dad\". Ask him again after you find it!",
            }),

        [typeof(CakeMysteryPuzzle)] = new AnswerGuide(
            who: "Rohan and Aarav",
            whatHappened: "Rohan and Aarav had a secret plan. When Mom went out at 5:35, they gave the thumbs-up signal and shared a slice of cake.",
            clues: new[]
            {
                new ClueMeaning("The party photos", "The cake was whole at 5:30. At 5:45 a slice was gone."),
                new ClueMeaning("The napkin", "A secret signal for when Mom goes out. It is signed \"R + A\": Rohan and Aarav."),
                new ClueMeaning("Rohan's pink fingers", "They are sticky with pink icing, like the cake."),
                new ClueMeaning("Aarav's pink fingers", "His fingers have the same pink icing."),
                new ClueMeaning("Dadi's toffees (the trick!)", "Dadi loves sweets, but she ate toffees, not cake."),
            },
            steps: new[]
            {
                "The slice went while Mom was out, from 5:35 to 5:45.",
                "The napkin says \"R + A\". Two people planned it.",
                "Both Rohan and Aarav have pink icing on their fingers.",
                "Ask Rohan again after you find the napkin!",
            }),
    };
}

using System;
using System.Collections.Generic;

// GardenAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every garden mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class GardenAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(TrampledTulipsPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan hit a big shot with his cricket ball. It landed in the tulips, and he ran in to get it. He squashed the flowers.",
            clues: new[]
            {
                new ClueMeaning("The small shoe prints", "They go into the squashed tulips. They are a child's size."),
                new ClueMeaning("The cricket ball in the flowers", "A ball flew into the flower bed. Rohan plays cricket."),
                new ClueMeaning("Rohan's muddy shoes", "They have wet soil from the flower bed on them."),
            },
            steps: new[]
            {
                "The prints are small, so a child made them.",
                "Meera heard someone shout \"Six!\", and then a rustle in the flowers.",
                "Rohan says he did not go near the flowers. But his shoes are muddy!",
            }),

        [typeof(RunningHosePuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad washed the car with the hose. When he finished, he forgot to turn the tap off. The lawn got flooded.",
            clues: new[]
            {
                new ClueMeaning("The hose in the puddle", "Water is still coming out. Nobody turned the tap off."),
                new ClueMeaning("The bucket and the sponge", "They are for washing a car. Someone washed a car with the hose."),
                new ClueMeaning("Dad's wet trousers", "They are wet and soapy. Dad was washing the car."),
            },
            steps: new[]
            {
                "The bucket and sponge tell you someone washed a car.",
                "Dad says the car is lovely and shiny now. He washed it!",
                "His trousers are wet and soapy too.",
            }),

        [typeof(StrawberryPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera picked all of Raju's strawberries. She took them to the swing in her basket and ate them.",
            clues: new[]
            {
                new ClueMeaning("The empty plants", "Every strawberry is gone. Someone picked them all."),
                new ClueMeaning("Meera's red fingers", "They are red and sticky with strawberry juice."),
                new ClueMeaning("The basket by the swing", "It is full of green strawberry tops. Someone ate them at the swing."),
            },
            steps: new[]
            {
                "Look at everyone's hands. Only Meera's fingers are red.",
                "Meera says she was on the swing. The basket of strawberry tops is there too!",
                "Rohan does not even like strawberries.",
            }),

        [typeof(OpenShedPuzzle)] = new AnswerGuide(
            who: "Raju",
            whatHappened: "Raju finished work last night and forgot to lock the shed. He left his key in the lock. The cat got in and made a mess.",
            clues: new[]
            {
                new ClueMeaning("The key in the lock", "It has a little spade on its key ring. It is the gardener's key."),
                new ClueMeaning("Raju's hat on the hook", "He left it by the shed door last night."),
                new ClueMeaning("The wheelbarrow", "It is Raju's, still full of weeds. He was working by the shed."),
            },
            steps: new[]
            {
                "Dad says only Raju has a shed key.",
                "The key is still in the lock, so the person with the key forgot it.",
                "Raju's hat and wheelbarrow are by the shed too.",
            }),

        [typeof(ChalkDrawingPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera loves cats. She drew a big pink chalk cat on the path that Dad had just washed.",
            clues: new[]
            {
                new ClueMeaning("The chalk cat", "It is signed with the letter \"M\". That is for Meera."),
                new ClueMeaning("Meera's pink hands", "They are covered in pink chalk, the same pink as the cat."),
                new ClueMeaning("The chalk in Meera's pocket", "She has a box of chalk with her."),
            },
            steps: new[]
            {
                "Look at the drawing. It is signed \"M\".",
                "Look at everyone's hands. Meera's are pink.",
                "Meera says she did not draw anything. But the chalk is in her pocket!",
            }),

        [typeof(MissingGnomePuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan was playing hide-and-seek. He picked up Mr. Whiskers from the flower bed and hid him behind the shed.",
            clues: new[]
            {
                new ClueMeaning("The flat mark in the soil", "The gnome was picked up, not knocked over."),
                new ClueMeaning("The gnome behind the shed", "The card says \"HIDE AND SEEK - FIND ME!\". It was a game."),
                new ClueMeaning("Rohan's soily hands", "The soil is from the flower bed. He picked up the gnome."),
                new ClueMeaning("Raju's wheelbarrow (the trick!)", "It is full of leaves. There is no room for a gnome."),
            },
            steps: new[]
            {
                "The card on the gnome says it is a hide-and-seek game.",
                "Meera says Rohan was playing hide-and-seek.",
                "Rohan's hands have soil from the flower bed on them!",
            }),

        [typeof(DugHolesPuzzle)] = new AnswerGuide(
            who: "Dad",
            whatHappened: "Dad dropped his car keys on the way to the car. He dug lots of little holes in the lawn to look for them.",
            clues: new[]
            {
                new ClueMeaning("The line of holes", "They go along the side path to the gate. That is the way to the car."),
                new ClueMeaning("The spade by the gate", "The handle says \"DAD\". It is Dad's spade."),
                new ClueMeaning("Dad's note", "He dropped his car keys on the way to the car. This is why he dug."),
                new ClueMeaning("The paw prints (the trick!)", "A cat's paws are too small to dig holes this big."),
            },
            steps: new[]
            {
                "The holes go the way to the car.",
                "Meera saw Dad walking on the side path, looking at the ground.",
                "Dad's spade and his note about his keys prove it.",
            }),

        [typeof(FishFoodPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera wanted happy, fat fish. She gave them the whole box of fish food. That is too much, and the water went cloudy.",
            clues: new[]
            {
                new ClueMeaning("The empty fish food box", "Someone used all the food at once."),
                new ClueMeaning("Flakes in Meera's pocket", "She has fish food on her."),
                new ClueMeaning("The drawing of a fat fish", "It says \"Happy fish! By Meera\". This is why she did it."),
                new ClueMeaning("Rohan's net (the trick!)", "It is dry with a cobweb on it. Nobody used it for weeks."),
            },
            steps: new[]
            {
                "Who has fish food on them? Meera has flakes in her pocket.",
                "Meera says she was not near the pond. But her drawing of a fat fish is by the pond.",
                "Dad only fed them one pinch yesterday.",
            }),

        [typeof(RainFootprintsPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "After the rain stopped at 4:00, Rohan's kite got stuck in a bush. His shoes were drying, so he put on the big spare boots to get it.",
            clues: new[]
            {
                new ClueMeaning("The zig-zag boot prints", "They look like a gardener's boots. But other boots have this pattern too."),
                new ClueMeaning("Raju's boots", "They are dry and clean. Raju went home at 3:00, before the rain stopped."),
                new ClueMeaning("The short steps", "The steps are close together. A child walked in boots that were too big."),
                new ClueMeaning("The spare boots", "The big boots by the back door are covered in wet mud. These made the prints."),
                new ClueMeaning("Rohan's kite", "It is stuck in the bush, right where the prints end. This is why he went there."),
            },
            steps: new[]
            {
                "The prints were made after 4:00. Raju went home at 3:00, and his boots are dry.",
                "The steps are short, so it was a child, not Dad.",
                "Follow the prints to the end. Rohan's kite is there!",
                "Ask Rohan again after you find the kite.",
            }),

        [typeof(PrizePumpkinPuzzle)] = new AnswerGuide(
            who: "Raju",
            whatHappened: "Raju read that frost was coming. Very early, he moved the pumpkin to the shed in his wheelbarrow and wrapped it in a blanket. He saved it!",
            clues: new[]
            {
                new ClueMeaning("The wheel track", "Something with a wheel went from the pumpkin patch to the shed."),
                new ClueMeaning("The wheelbarrow", "It is Raju's, with orange pumpkin bits inside. It carried the pumpkin."),
                new ClueMeaning("The newspaper", "It says frost is coming. Frost can spoil pumpkins. This is why it was moved."),
                new ClueMeaning("The pumpkin in the shed", "It is safe and warm in a blanket. Someone was keeping it safe."),
                new ClueMeaning("Rohan's pumpkin (the trick!)", "Rohan already carved his own pumpkin. He did not need Dad's."),
            },
            steps: new[]
            {
                "Meera heard squeaky wheels early in the morning. That was the wheelbarrow.",
                "The wheelbarrow is Raju's, and Raju says he was keeping the plants warm.",
                "Follow the track to the shed. Then ask Raju again!",
            }),
    };
}

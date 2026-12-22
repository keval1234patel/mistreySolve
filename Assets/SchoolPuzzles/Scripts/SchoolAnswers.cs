using System;
using System.Collections.Generic;

// SchoolAnswers: the words behind "Show answer" (at the bottom of the Hints panel) for every school mystery:
// what really happened, what each clue means, and how to work it out.
// The clues must be in the same order as the puzzle adds them (the Hints panel's order).
// If a puzzle's clues or story change, change its words here too.
public static class SchoolAnswers
{
    public static readonly Dictionary<Type, AnswerGuide> Guides = new Dictionary<Type, AnswerGuide>
    {
        [typeof(BlackboardPuzzle)] = new AnswerGuide(
            who: "Priya",
            whatHappened: "Priya came to school early to practise for the art competition. She drew the cat on the blackboard.",
            clues: new[]
            {
                new ClueMeaning("Chalk on Priya's fingers", "It is pink, the same colour as the cat. She has been using that chalk."),
                new ClueMeaning("The sketchbook on Priya's desk", "The same cat is in it, with the same name: Mrs. Meow. So it is Priya's cat."),
                new ClueMeaning("Priya's pencil box", "It is full of chalk. The pink piece is tiny, because she used so much of it."),
            },
            steps: new[]
            {
                "Look at everyone's hands. Only Priya has chalk on her fingers.",
                "Priya says she is always the first one in the classroom. So she had time to draw.",
                "The cat in her sketchbook proves it.",
            }),

        [typeof(LunchBoxPuzzle)] = new AnswerGuide(
            who: "Gopal",
            whatHappened: "Rohan forgot his lunch box on the bench. Gopal found it at 10:30 and kept it safe in his cabin. He was helping!",
            clues: new[]
            {
                new ClueMeaning("The lunch box in Gopal's cabin", "It is still closed, so nobody wanted to eat the food. Someone was keeping it safe."),
                new ClueMeaning("The Lost & Found box", "Gopal looks after things that people forget. That is part of his job."),
                new ClueMeaning("Gopal's book", "He wrote that he found a blue lunch box on the bench at 10:30. This is the proof."),
            },
            steps: new[]
            {
                "The lunch box is in the cabin, and the cabin is Gopal's.",
                "Gopal says he walks round the whole playground every morning. So he passed the bench.",
                "His book tells you when he found it, and why he took it.",
            }),

        [typeof(FlowerPotPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan kicked his football on the veranda and it broke the pot. He knelt down to tidy up. Then he hid the ball in the classroom.",
            clues: new[]
            {
                new ClueMeaning("The football by a desk", "It has soil from the pot on it, so this ball broke the pot. The big \"R\" is for Rohan."),
                new ClueMeaning("Soil on Rohan's knees", "The soil is fresh. He knelt down by the broken pot."),
                new ClueMeaning("The empty football bag", "It is in Rohan's school bag. His ball is not in it, because he hid it."),
            },
            steps: new[]
            {
                "The ball has soil on it, so a football broke the pot.",
                "The \"R\" and the empty bag tell you whose ball it is.",
                "Rohan says he was only reading. But his knees have soil on them!",
            }),

        [typeof(YellowFootprintsPuzzle)] = new AnswerGuide(
            who: "Mrs. Sharma",
            whatHappened: "Someone knocked over the yellow paint. Mrs. Sharma stepped in it and did not notice. Then she walked to the staff room for her tea.",
            clues: new[]
            {
                new ClueMeaning("The yellow footprints", "They are big, and they are from sandals. So a grown-up made them. They go into the staff room."),
                new ClueMeaning("Mrs. Sharma's sandals", "They have yellow paint on them. They match the footprints."),
                new ClueMeaning("The teacup", "It has a yellow fingerprint on it. Mrs. Sharma had paint on her fingers too."),
            },
            steps: new[]
            {
                "The prints are too big for a child. So it was not Priya or Aarav.",
                "Gopal wears boots, but the prints are from sandals. So it was not Gopal.",
                "Follow the prints. They take you to Mrs. Sharma, and her sandals are yellow!",
            }),

        [typeof(PaperPlanesPuzzle)] = new AnswerGuide(
            who: "Aarav",
            whatHappened: "Everyone went to assembly, but Aarav stayed behind. He folded his maths homework into paper planes.",
            clues: new[]
            {
                new ClueMeaning("The unfolded plane", "It is maths homework with Aarav's name on it. The planes are made from his pages."),
                new ClueMeaning("Aarav's maths notebook", "Lots of pages are torn out. That is where the paper came from."),
                new ClueMeaning("Aarav's school bag", "It is full of more paper planes!"),
            },
            steps: new[]
            {
                "Find out whose paper it is. The name on the plane is Aarav.",
                "Meera and Priya were at assembly, so they could not do it.",
                "Rohan can't fold a paper plane. And Aarav's bag is full of them!",
            }),

        [typeof(SqueakyCupboardPuzzle)] = new AnswerGuide(
            who: "Meera",
            whatHappened: "Meera found a little kitten in the rain. She hid it in the cupboard to keep it warm, and gave it her milk.",
            clues: new[]
            {
                new ClueMeaning("The saucer of milk", "Someone is looking after the kitten. So the person who hid it is kind."),
                new ClueMeaning("Orange hairs on Meera's clothes", "They are the kitten's hairs. Meera carried it."),
                new ClueMeaning("Meera's lunch box", "Her milk is all gone. She gave it to the kitten."),
                new ClueMeaning("Gopal's torch (the trick!)", "Gopal heard the squeak and came to look. He did not hide the kitten."),
            },
            steps: new[]
            {
                "Whose milk is it? Meera's milk is all gone.",
                "Who held the kitten? Only Meera has orange hairs on her clothes.",
                "Aarav is scared of cats. Gopal thought it was a mouse, so he did not know about the kitten.",
            }),

        [typeof(VanishingTrophyPuzzle)] = new AnswerGuide(
            who: "Mr. Kapoor",
            whatHappened: "Nobody stole the trophy! Mr. Kapoor took it out to polish it for Sports Day. He locked it in his desk, and then he forgot.",
            clues: new[]
            {
                new ClueMeaning("The clean square on the shelf", "The rest of the shelf is dusty. The trophy stood here until a short time ago."),
                new ClueMeaning("The polish and the cloth", "The cloth has gold smudges on it. Someone polished the trophy at Mr. Kapoor's desk."),
                new ClueMeaning("The to-do list", "Mr. Kapoor wrote \"Polish the cricket trophy\". It was his own job!"),
                new ClueMeaning("The nose print (the trick!)", "Aarav only looked at the trophy. The cabinet is locked, and he has no key."),
            },
            steps: new[]
            {
                "The cabinet is locked. Only Mr. Kapoor has the key.",
                "Gopal saw Aarav and Mrs. Sharma come out with empty hands. So they did not take it.",
                "The gold cloth and the to-do list both belong to Mr. Kapoor.",
            }),

        [typeof(MrBonesPuzzle)] = new AnswerGuide(
            who: "Rohan",
            whatHappened: "Rohan played a joke at break. He moved Mr. Bones to Mrs. Sharma's chair, put Gopal's cap on him and wrote a funny note.",
            clues: new[]
            {
                new ClueMeaning("Rohan's ID card in the lab", "It is next to the empty stand. Rohan dropped it when he took Mr. Bones."),
                new ClueMeaning("The note on the desk", "It is written in green ink. So look for someone with a green pen."),
                new ClueMeaning("Rohan's green pen and fingers", "The ink is the same colour as the note. Rohan wrote it."),
                new ClueMeaning("Gopal's cap (the trick!)", "Gopal hangs it by the lab door, so anyone could take it. It does not mean Gopal did it."),
            },
            steps: new[]
            {
                "Meera saw Rohan go into the lab at break.",
                "The green ink on his fingers matches the note.",
                "Gopal was at the gate all morning. Someone borrowed his cap.",
            }),

        [typeof(EarlyBellPuzzle)] = new AnswerGuide(
            who: "Aarav",
            whatHappened: "Aarav wanted his football match to start early. At 11:00 he stood on a chair and moved the veranda clock 20 minutes forward. Gopal looked at that clock, so he rang the bell too early.",
            clues: new[]
            {
                new ClueMeaning("The two clocks", "One says 1:25 and the other says 1:05. So the veranda clock is 20 minutes fast."),
                new ClueMeaning("The chair under the clock", "It has marks from football boots. Someone who plays football stood on it to reach the clock."),
                new ClueMeaning("Gopal's bell book", "He rang the bell when the veranda clock said 1:00. He did his job. The clock was wrong!"),
                new ClueMeaning("The test papers", "Mrs. Sharma's watch said 12:40 when the bell rang. That is 20 minutes early, the same as the clock."),
                new ClueMeaning("Aarav's note", "\"Be there EARLY!!\" This is why he did it. He wanted the match to start early."),
            },
            steps: new[]
            {
                "The bell was 20 minutes early, and the clock is 20 minutes fast. So the clock is the problem, not Gopal.",
                "Someone in football boots stood on the chair. Rohan and Aarav both played in the match.",
                "The note about the match is Aarav's.",
                "Ask Gopal again. He saw Aarav on a chair by the clock at 11:00!",
            }),

        [typeof(SecretPlanPuzzle)] = new AnswerGuide(
            who: "Priya and Aarav",
            whatHappened: "It was Mrs. Sharma's birthday, and the class wanted to surprise her. Priya took the register at 11:00. Aarav carried it to the gate. Mrs. Sharma was busy looking for it while the class got ready.",
            clues: new[]
            {
                new ClueMeaning("The balloons and the banner", "This is why it happened. It was a birthday surprise, and nobody wanted to steal."),
                new ClueMeaning("The register and its note", "The note is in purple ink. Priya has a purple pen."),
                new ClueMeaning("Gopal's book", "Aarav came to the cabin at 11:05, just after the register vanished. His ball was not lost at all!"),
                new ClueMeaning("Rohan's library book (the trick!)", "Rohan was at the desk at 10:40. The register vanished later, at 11:00. So it was not Rohan."),
                new ClueMeaning("The secret plan", "\"P - take the register\" is Priya. \"A - carry it to the gate\" is Aarav. This is the proof."),
            },
            steps: new[]
            {
                "Check the times. 10:40 is before 11:00, so it was not Rohan.",
                "Match the ink. The purple pen is Priya's.",
                "Who went to the gate? Aarav, at 11:05.",
                "Ask Aarav again. He tells you it was him and Priya!",
            }),
    };
}

"""
generate_puzzle_voices.py

Creates the suspects' voice lines for a puzzle and saves them straight into the Unity project,
in <CategoryFolder>/Resources/<PuzzleFolder>/ (the game loads them from there by name):
    kitchen puzzles -> Assets/StarterPuzzles/Resources/...
    garden puzzles  -> Assets/GardenPuzzles/Resources/...
    school puzzles  -> Assets/SchoolPuzzles/Resources/...
    party puzzles   -> Assets/PartyPuzzles/Resources/...
    carnival puzzles -> Assets/CarnivalPuzzles/Resources/...
    beach puzzles   -> Assets/BeachPuzzles/Resources/...
    railway puzzles -> Assets/RailwayPuzzles/Resources/...
    space puzzles   -> Assets/SpacePuzzles/Resources/...
    "Say hello" greetings on the story screen -> Assets/Common/Resources/Greetings/

It reuses the text-to-speech code and settings in generate_audio.py (in this same folder).
Windows only has two built-in voices (David and Zira), so every character gets their own sound
by changing the speed and the pitch (how high or deep the voice is):
    Rohan: David            Meera: Zira              Dad: David, slower
    Raju: David, deeper     Aarav: David, higher     Priya: Zira, higher
    Mrs. Sharma: Zira, a little deeper and calm      Mr. Kapoor: David, much deeper and slow
    Gopal: David, a little deeper and quick         Mom: Zira, a little deeper than Meera and quick
    Dadi: Zira, deeper and slow (a gentle grandma)  Mr. Mystico: David, slow and theatrical
    Mr. Singh: David, deep and cheerful             Bubbles: David, high and squeaky
    Auntie Rosa: Zira, warm, a little deep and quick
    Kiran: Zira, bright and quick (a sporty lifeguard)   Uncle Joe: David, jolly, a touch higher
    Captain Pinto: David, old, deep and slow
    Mr. Bose: David, a little deep and steady    Lata: Zira, warm and quick    Mr. Fernandes: David, jolly and hearty
    Commander Asha: Zira, calm and clear    Dr. Osei: David, deep and warm    Chef Marco: David, loud and quick

How to use:
    python generate_puzzle_voices.py MuddyFootprints     -> makes one puzzle's voices
    python generate_puzzle_voices.py                     -> makes the voices of every puzzle below

    python generate_puzzle_voices.py Greetings           -> makes everyone's "Say hello" greeting

To add a new puzzle: add an entry to PUZZLE_LINES (kitchen), GARDEN_PUZZLE_LINES (garden) or
SCHOOL_PUZZLE_LINES (school), PARTY_PUZZLE_LINES (party), CARNIVAL_PUZZLE_LINES (carnival), BEACH_PUZZLE_LINES (beach), RAILWAY_PUZZLE_LINES (railway), SPACE_PUZZLE_LINES (space), ZOO_PUZZLE_LINES (zoo) or MUSEUM_PUZZLE_LINES (museum) with the same lines
as in its C# script.
"""

# os builds file paths, sys reads the command line
import os
import sys

# wave reads and writes .wav files; array holds their 16-bit sound samples (used to change a voice's pitch)
import array
import wave

# The existing generator: we reuse its voice picking and speech speeds
import generate_audio


# ---------------------------------------------------------------------------
# Settings
# ---------------------------------------------------------------------------

# The Unity project folder: this script lives in <project>/Tools/AudioGenerators,
# so the project is two folders up. Using a relative path means the script works on any computer.
PROJECT_FOLDER = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))

# The Resources folder of the kitchen puzzles inside the Unity project
RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "StarterPuzzles", "Resources")

# Each puzzle folder and the line every suspect says in it (copy these from the puzzle's C# file)
PUZZLE_LINES = {
    "KitchenHidingHunt": {
        "meera": "I hid my notes with hiding words: UNDER, NEXT TO, ON TOP, INSIDE! The first one is on the rug.",
        "rohan": "On top of the fridge? Meera must have used a chair!",
        "dad": "Read every word - the little words tell you exactly where to look.",
    },
    "DeliveryHelper": {
        "dad": "Hello, helper! Could you bring me my newspaper? I left it on the sofa.",
        "meera": "I need my library book! I think I left it on the kitchen counter.",
        "rohan": "Have you seen my cricket ball? It rolled under the dining table!",
    },
    "HideSeek": {
        "rohan": "Aww, you found me! I thought this box was the perfect hiding place!",
        "meera": "Hee hee! My feet gave me away, didn't they?",
        "dad": "Found me! I guess I'm a bit too big to hide behind a bookshelf!",
    },
    "WhatChanged": {
        "dad": "I know exactly where everything is in this kitchen... I think!",
        "meera": "Look at everything really carefully before you close your eyes!",
        "rohan": "I'm going to remember EVERYTHING. Well... most things.",
    },
    "SoundDetective": {
        "rohan": "Do you hear that? Something keeps making noises!",
        "meera": "Follow your ears! The sound gets louder when you get closer.",
        "dad": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "CrackTheCode": {
        "dad": "My secret biscuit tin has a number lock. The clues are on the note next to it!",
        "rohan": "I tried lots of numbers... it's still locked!",
        "meera": "Read Dad's note, and count really carefully!",
    },
    "SnackHunt": {
        "dad": "I hid a snack treasure in the kitchen! The first clue is on the dining table.",
        "meera": "The note you're looking for glows a little. Look carefully!",
        "rohan": "I hope the treasure is chocolate!",
    },
    "RiddleTrail": {
        "rohan": "I made a riddle trail for you! The first riddle is on the chair at the table. No peeking!",
        "meera": "Rohan's riddles are tricky. Think about what each thing DOES!",
        "dad": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "PutItBack": {
        "dad": "Oh no, my tool board! Every tool has its own shape painted on the board. Can you put them all back for me?",
        "rohan": "Sorry, Dad! It was a really good shot, though...",
        "meera": "I saw the whisk roll over to the fridge! And something long landed on a chair.",
    },
    "Shopping": {
        "dad": "Sorry! My phone rang and I left the shopping on the floor. Can you put it all away? Quick, before the ice cream melts!",
        "meera": "Bananas don't go in the fridge. They go all brown! Dad always says that.",
        "rohan": "I'll help! I could eat the ice cream, so it doesn't melt?",
    },
    "Practice": {
        "rohan": "Cookie? What cookie? I've been playing cricket outside!",
        "meera": "I was reading my book. I didn't eat anything!",
        "dad": "I was making coffee. The cookie was on the plate a minute ago!",
    },
    "BrokenVase": {
        "rohan": "I wasn't playing cricket inside! I was in the garden the whole time.",
        "meera": "I was on the sofa reading my book. I heard a big crash and then something bouncing!",
        "dad": "I was making coffee. When I turned around, the vase was already on the floor.",
    },
    "MuddyFootprints": {
        "rohan": "I was playing cricket outside, but I wiped my shoes on the mat. Look, they're clean!",
        "meera": "It wasn't me! I've been reading on the sofa all morning.",
        "dad": "I haven't been outside all day. I was right here, making my coffee.",
    },
    "CookieJar": {
        "rohan": "I can't even reach the top shelf! And I was outside practising my batting.",
        "meera": "Cookies? I don't even know where Mom hides them!",
        "dad": "I'm just having my biscuits with my coffee, like every afternoon.",
    },
    "SpilledMilk": {
        "rohan": "I didn't go near the fridge! I've been waiting here to go out and play.",
        "meera": "I wanted milk for my cereal, but somebody finished it all!",
        "dad": "I only drink black coffee. I never use milk!",
    },
    # Hard puzzles: "_again" lines are said after the player finds a key clue ("ask again")
    "BurntToast": {
        "rohan": "I was outside playing cricket. I smelled the smoke through the window!",
        "meera": "First I heard the toaster click down. Then newspaper pages rustling. And then the smoke alarm went off!",
        "dad": "I wasn't making toast! I was reading in the living room the whole time.",
        "dad_again": "Well... maybe I read the cricket scores in the kitchen for a minute. Or ten.",
    },
    "OpenFridge": {
        "rohan": "I only got home 5 minutes ago! It wasn't me.",
        "meera": "I was at my friend's house until 3:20.",
        "dad": "I came home from work at 3:15. The fridge was already open!",
        "rohan_again": "Okay, okay... I came home on the 2:45 bus. I only wanted ONE ice cream, honest!",
    },
    "Lemonade": {
        "rohan": "Meera drank it all, I saw her!",
        "meera": "Rohan drank it all, I saw him!",
        "dad": "Don't look at me - I just got home from the shops.",
        "meera_again": "Okay... I had one glass. Maybe three. It's really hot today!",
    },
    "BirthdayPresent": {
        "rohan": "I'm rubbish at wrapping! Ask anyone.",
        "meera": "Scissors? What scissors? I've just been... reading.",
        "dad": "I never use scissors. I can't even wrap a sandwich!",
        "meera_again": "Shhh! It's Dad's birthday present - don't tell him! I'll give Mom's scissors back, I promise.",
    },
    "KitchenMixUp": {
        "rohan": "A prank? Me? I've been far too busy practising cricket.",
        "meera": "I don't know anything about a prank. Hee hee!",
        "dad": "Bleurgh! Who put salt in the sugar jar? My coffee is ruined!",
        "rohan_again": "Okay, I poured the salt... but it was Meera's idea!",
        "meera_again": "Fine, I wrote the note! But Rohan did all the pouring!",
    },
}

# The Resources folder of the garden puzzles inside the Unity project
GARDEN_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "GardenPuzzles", "Resources")

# Each garden puzzle folder and the line every suspect says in it (copy these from the puzzle's C# file)
GARDEN_PUZZLE_LINES = {
    "HidingWordsHunt": {
        "meera": "I hid my notes with hiding words: UNDER, BEHIND, ON TOP, INSIDE! The first one is on the bird bath.",
        "raju": "Behind means the far side. You have to walk round and look!",
        "rohan": "Under the bench? I never look there!",
        "dad": "Read every word - the little words tell you exactly where to look.",
    },
    "GardenHelper": {
        "raju": "Could you bring me my watering can, please? I left it next to the bird bath.",
        "dad": "It's so sunny! Could you find my sun hat? I think I left it on the swing.",
        "meera": "Have you seen my skipping rope? I left it on the bench by the pond.",
        "rohan": "My football rolled away! I think it's under the patio table.",
    },
    "GardenHideSeek": {
        "raju": "I counted to 20, but I can't find anyone! Can you help me find Rohan, Meera and Dad?",
        "rohan": "Phew, you found me! That compost bin is a bit smelly!",
        "meera": "Oh no, my hair bow gave me away! Good spotting!",
        "dad": "You found me! I suppose I'm a bit wider than this tree trunk!",
    },
    "GardenWhatChanged": {
        "raju": "I know every corner of this garden. Let's see if you can remember it too!",
        "meera": "Look at everything really carefully before you close your eyes!",
        "rohan": "Don't forget to look behind you too!",
        "dad": "Some changes are big and some are small. Take your time!",
    },
    "GardenSounds": {
        "rohan": "Do you hear that? Something keeps making noises!",
        "meera": "Follow your ears! The sound gets louder when you get closer.",
        "dad": "If you can't hear it, watch the hot and cold words at the top!",
        "raju": "A garden is full of sounds, if you listen carefully.",
    },
    "GardenCode": {
        "raju": "I locked my special seed box! The clues are on the note next to it, on the bench.",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere in the garden!",
        "dad": "Read Raju's note first. It tells you where to look.",
    },
    "SeedTinHunt": {
        "raju": "I hid my secret seed tin for you to find! My first clue is on the patio table.",
        "meera": "Treasure hunts are the best! The clue notes are rolled up like little scrolls.",
        "rohan": "I bet the treasure is somewhere muddy!",
        "dad": "Read each clue carefully - it tells you where to go next.",
    },
    "RiddleHunt": {
        "dad": "I hid a surprise somewhere in the garden! The first riddle is on the back doorstep. Good luck, detective!",
        "raju": "Riddles, eh? Think about what each thing DOES in the garden.",
        "meera": "If you get stuck, read the riddle again - every word is a hint!",
        "rohan": "I've been looking for ages! Can we look together?",
    },
    "Planting": {
        "dad": "I only wanted to help! Who put that hose there?",
        "raju": "Every marker shows which flower lives there. Match the colours!",
        "meera": "The sunflower is the tallest one. Daisies are tiny!",
        "rohan": "I'll water them when they're planted!",
    },
    "Recycling": {
        "dad": "What a windy day! Paper, plastic, glass, compost... every bin has a picture on it. Can you sort it all out?",
        "rohan": "I took the rubbish out! I just... forgot to tie the bag. Then the wind went WHOOSH!",
        "meera": "Some things are made of two parts. Look closely before you put them in a bin!",
        "raju": "Grass cuttings and food scraps make lovely compost for my flowers!",
    },
    "TrampledTulips": {
        "rohan": "I was just practising my batting on the lawn. I didn't go near the flowers!",
        "meera": "I was on the swing. I heard someone shout 'Six!' and then a rustle in the flowers.",
        "dad": "I was reading on the patio all morning.",
        "raju": "Those tulips were perfect yesterday! I only came in to water the vegetables.",
    },
    "RunningHose": {
        "dad": "I've been busy all morning. The car looks lovely and shiny now, doesn't it?",
        "rohan": "I didn't touch the tap! I was playing cricket.",
        "meera": "I don't even know how to turn the big tap on.",
        "raju": "I always turn the tap off. That's the first rule of gardening!",
    },
    "Strawberries": {
        "meera": "Strawberries? I've just been playing on the swing all day!",
        "rohan": "I don't even like strawberries. Yuck!",
        "dad": "I was going to have them with ice cream tonight. Oh no!",
        "raju": "I looked after those strawberries for weeks! Who picked them?",
    },
    "OpenShed": {
        "raju": "I always lock the shed when I go home. Always! ...I think.",
        "rohan": "I never go in the shed. It's full of spiders!",
        "meera": "The cat was so funny this morning. It had soil all over its nose!",
        "dad": "I don't even have a shed key. Only Raju has one.",
    },
    "ChalkDrawing": {
        "meera": "I love cats! But... I didn't draw anything. Not even a little bit.",
        "rohan": "I can't draw cats. I can only draw cricket bats!",
        "dad": "I spent all morning washing that path!",
        "raju": "It's a lovely drawing of a cat, but I only draw with seeds and soil.",
    },
    "MissingGnome": {
        "rohan": "Gnome? What gnome? I was just... counting. To one hundred.",
        "meera": "Rohan said he was playing hide-and-seek. But I wasn't playing with him!",
        "dad": "I'll help you look! Mom will be so sad if Mr. Whiskers is lost.",
        "raju": "I was raking leaves all morning. Look, my wheelbarrow is full!",
    },
    "DugHoles": {
        "dad": "Holes? Hmm... I've been busy looking for something. Have you seen my car keys?",
        "rohan": "Maybe it was the neighbour's cat? I saw it in the garden this morning!",
        "meera": "I saw Dad walking up and down the side path, looking at the ground.",
        "raju": "My beautiful lawn! Who has been digging holes in it?",
    },
    "FishFood": {
        "meera": "Fish? I wasn't anywhere near the pond. I was just drawing on the bench.",
        "rohan": "I haven't played with my fishing net for ages.",
        "dad": "I fed the fish yesterday. Just one pinch, like Raju told me.",
        "raju": "One small pinch of food a day - that's the rule! Who gave them so much?",
    },
    "RainFootprints": {
        "rohan": "Boot prints? They're way too big for me! It must be Raju.",
        "meera": "I was inside doing my homework while it was raining.",
        "dad": "Raju went home at 3:00, before the rain started. I waved goodbye to him.",
        "raju": "I went home at 3:00, before the rain. I only came back just now to collect my gloves.",
        "rohan_again": "Okay, it was me! My kite got stuck, and my shoes were drying, so I wore the big boots. They were SO big!",
    },
    "PrizePumpkin": {
        "raju": "Pumpkin? I've been busy all morning, keeping the plants warm.",
        "rohan": "Don't look at me! I already have my own pumpkin. I carved a scary face on it!",
        "meera": "I heard squeaky wheels very early this morning. Squeak, squeak, squeak!",
        "dad": "My prize pumpkin! I've been growing it all summer!",
        "raju_again": "Yes, it was me! The newspaper said frost tonight, so I wrapped it up warm. I wanted it to be perfect for the show!",
    },

}

# The Resources folder of the school puzzles inside the Unity project
SCHOOL_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "SchoolPuzzles", "Resources")

# Each school puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
SCHOOL_PUZZLE_LINES = {
    "SchoolHelper": {
        "sharma": "Could you bring me my box of chalk, please? I left it on the veranda bench.",
        "rohan": "My football is stuck in the goal at the end of the pitch! Can you get it for me?",
        "meera": "I can't find my water bottle! I think I left it by the water cooler.",
        "aarav": "I left my library book at the bottom of the slide. Could you bring it to me?",
    },
    "SchoolHideSeek": {
        "sharma": "It's playtime, and Rohan, Meera and Aarav are hiding. Can you help me find them?",
        "rohan": "Aww! I forgot that nets have holes in them!",
        "meera": "That pillar was thinner than I thought! You found me!",
        "aarav": "You found me! I thought nobody would look behind the bench!",
    },
    "SchoolWhatChanged": {
        "sharma": "A good detective remembers everything. Let's see how good your memory is!",
        "rohan": "Don't forget to look up high too!",
        "meera": "Look at everything really carefully before you close your eyes!",
        "aarav": "I'm going to remember EVERYTHING. Well... most things.",
    },
    "SchoolSounds": {
        "kapoor": "Have you seen my phone? I can hear it ringing, but I can't find it!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "meera": "Follow your ears! The sound gets louder when you get closer.",
        "priya": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "SchoolCode": {
        "sharma": "My prize box has a number lock. The clues are on my note, on the veranda bench!",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere round the school!",
        "aarav": "Read the note first. It tells you where to look.",
    },
    "PlaygroundHunt": {
        "sharma": "Happy Fun Friday! I hid a treasure for the class. The first clue is on the veranda bench.",
        "rohan": "I hope the treasure is a football!",
        "meera": "The note you're looking for glows a little. Look carefully!",
        "aarav": "Race you to the slide!",
    },
    "SchoolHidingHunt": {
        "gopal": "I hid my notes with hiding words! The first one is on the bench outside Class 5B.",
        "priya": "Read every word carefully. INSIDE is not the same as NEXT TO!",
        "rohan": "Inside the football goal? That's my favourite place!",
        "meera": "Behind the slide means the ladder side, I think!",
    },
    "SchoolRiddleHunt": {
        "kapoor": "A good detective thinks before running! My first riddle is on the veranda bench.",
        "sharma": "Think about what each thing DOES at school, and you'll find it.",
        "aarav": "I love riddles! Well... the easy ones.",
        "priya": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "LostProperty": {
        "gopal": "Sorry, children! I opened the Lost Property box to clean it, and the wind blew everything away!",
        "rohan": "My cubby has a BLUE sticker. I lost my water bottle AND my cricket cap!",
        "meera": "Mine is the PINK cubby. I can't find my pencil case or my hair bow!",
        "aarav": "Yellow is my colour! Have you seen my football and my water bottle?",
    },
    "LunchMixUp": {
        "aarav": "I'm allergic to peanuts, so Mom never packs them!",
        "priya": "I don't eat meat. I'm vegetarian!",
        "meera": "I asked for my favourite fruit today: mango!",
        "rohan": "I need lots of energy for cricket. Mom packs me a big sandwich... with chicken!",
    },
    "Blackboard": {
        "priya": "As class monitor, I'm always the first one in the classroom. But I didn't draw anything!",
        "rohan": "I came in after the bell. The cat was already on the board!",
        "meera": "Priya loves drawing cats. But she's the monitor. She would never do that... would she?",
        "aarav": "I was playing football before school. Ask anyone!",
    },
    "LunchBox": {
        "aarav": "I didn't take it! But... if there are laddoos inside, I could help look for them.",
        "meera": "Rohan left it on the bench under the big tree at break time. I saw it there.",
        "priya": "I was in the classroom all break, putting up the new art chart.",
        "gopal": "I walk round the whole playground every morning. Nothing gets lost on my watch!",
    },
    "FlowerPot": {
        "rohan": "Football? I've just been sitting here reading my book. Very quietly!",
        "aarav": "We're not allowed to play football on the veranda. I was out on the playground!",
        "priya": "I heard a big crash, and then someone running into our classroom!",
        "sharma": "No football near the classrooms. That is the school rule!",
    },
    "YellowFootprints": {
        "sharma": "Yellow footprints? How strange! I've just been sitting here with my tea, marking homework.",
        "priya": "The art paint tins were by our classroom door this morning. Somebody knocked them over!",
        "aarav": "I was playing football in the playground. My shoes are dusty, not yellow!",
        "gopal": "I swept this whole veranda this morning. Now look at it!",
    },
    "PaperPlanes": {
        "aarav": "Paper planes? Wow! Who made those? They fly really well!",
        "rohan": "I can't even fold a paper plane. Mine always crash straight down!",
        "meera": "I was at assembly, singing in the front row.",
        "priya": "As class monitor, I was at assembly too. I always stand at the front.",
    },
    "SqueakyCupboard": {
        "meera": "A kitten? In the cupboard? Wow... how very surprising!",
        "aarav": "I'm scared of cats! I would never put one in a cupboard.",
        "gopal": "I heard squeaking and came running with my torch. I thought it was a mouse!",
        "sharma": "When I opened the cupboard, there it was, drinking milk!",
    },
    "VanishingTrophy": {
        "kapoor": "Someone has taken our cricket trophy! I have been busy in meetings all morning.",
        "aarav": "I only looked at it! It's SO shiny. One day I'm going to win it.",
        "gopal": "I was sweeping the veranda. I saw Aarav and Mrs. Sharma go in, and they both came out with empty hands.",
        "sharma": "I only came in to give Mr. Kapoor the attendance register.",
    },
    "MrBones": {
        "rohan": "Mr. Bones walked here all by himself! Spooky, isn't it?",
        "meera": "Rohan went into the lab at break. He said he was looking for a ruler.",
        "gopal": "That's my cap! I hung it on the hook by the lab door. I was at the gate all morning - I didn't even see it go!",
        "sharma": "I nearly fell over when I saw him sitting in my chair!",
    },
    "EarlyBell": {
        "gopal": "I rang the lunch bell at 1:00 sharp, like every day. I always look at the veranda clock!",
        "aarav": "I was in class all morning! Then at lunch we had a big football match, of course.",
        "rohan": "The match was brilliant! But I didn't touch any clock. I'm too short to reach it anyway.",
        "sharma": "The bell rang at 12:40 by my watch. My maths test still had 20 minutes to go!",
        "gopal_again": "Wait... now I remember! At 11:00 I saw Aarav standing on a chair by the clock. He said he was cleaning it!",
    },
    "SecretPlan": {
        "priya": "As class monitor, I was helping in the library at 11:00. I'm always very busy!",
        "aarav": "I was looking for my football near the gate. That's all! Why is everyone looking at me?",
        "rohan": "I took my library book back to Mrs. Sharma's desk before break. Then I played outside.",
        "gopal": "Somebody put a big red book in my Lost and Found box. I didn't see who - I was busy at the gate!",
        "aarav_again": "Okay, okay... it was me AND Priya! It's Mrs. Sharma's birthday today. Shhh, don't tell her!",
    },
}

# The Resources folder of the birthday-party puzzles inside the Unity project
PARTY_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "PartyPuzzles", "Resources")

# Each party puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
PARTY_PUZZLE_LINES = {
    "PartyHelper": {
        "dadi": "Beta, have you seen my glasses? I think I left them on the armchair.",
        "mom": "I need my camera for the party photos! I left it on the sofa.",
        "meera": "My birthday badge fell off! I think it rolled under the party table.",
        "rohan": "Where's my party blower? I left it on the bench outside the front door.",
    },
    "PartyHideSeek": {
        "meera": "Hide and seek is my favourite party game! But I can't find Rohan, Aarav and Priya. Can you help me?",
        "rohan": "You found me! It's cosy under the party table!",
        "aarav": "Oh no, my hair was sticking up, wasn't it? You found me!",
        "priya": "I thought the balloons would hide me. I forgot about my legs!",
    },
    "PartyWhatChanged": {
        "mom": "I decorated these rooms myself. Let's see if you can remember them!",
        "dadi": "Look slowly at everything, beta. A good memory is like a good recipe!",
        "rohan": "I'm going to remember EVERYTHING. Well... most things.",
        "aarav": "Don't forget to look in the dining room too!",
    },
    "PartySounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "mystico": "Listen closely, young detective. Even a magician cannot hide a sound!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "meera": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "PartyCode": {
        "dadi": "I locked a surprise for Meera in my box, beta. My note with the clues is on the little gift table!",
        "meera": "A surprise for me? Please open it quickly!",
        "rohan": "I tried 1-2-3... it's still locked!",
        "aarav": "Count really carefully - every number is somewhere at the party!",
    },
    "PartyGameHunt": {
        "mom": "Party game time! I hid a treasure. The first clue is on the coffee table.",
        "meera": "A treasure hunt at MY party! The clue you need glows a little.",
        "rohan": "I bet it's near the cake. Everything good is near the cake!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "PartyHidingHunt": {
        "aarav": "I hid Meera's surprise with hiding words! The first note is on the TV unit.",
        "priya": "Read carefully! UNDER the table is not the same as ON the table.",
        "meera": "A surprise for me? Hurry, hurry!",
        "dad": "Behind the sofa? Look over the top of it!",
    },
    "PartyRiddleHunt": {
        "mystico": "Abracadabra! My first riddle waits on the armchair. Think, young detective, think!",
        "dadi": "Think about what each thing DOES at a party, beta.",
        "rohan": "Riddles at a party? My brain is too full of cake!",
        "priya": "Your notebook keeps every riddle you've found. Press N!",
    },
    "LetterBalloons": {
        "mom": "My letter balloons! They're supposed to spell MEERA on the wall, above the TV.",
        "rohan": "I tried to carry all five at once... and WHOOSH, they floated away!",
        "meera": "M, E, E, R, A! That's me! Two E's, right next to each other!",
        "dadi": "I saw a big shiny letter float out of the door, onto the porch!",
    },
    "PunchRecipe": {
        "dadi": "My secret? Always the ice first, and the mint last! My recipe card is next to the jug.",
        "rohan": "Can I add chocolate? No? Okay...",
        "meera": "It's my birthday punch - it has to be perfect!",
        "aarav": "Is it ready yet? I'm SO thirsty!",
    },
    "PoppedBalloons": {
        "aarav": "Balloons? I was just sitting on the sofa, being very, very good.",
        "rohan": "I heard pop, pop, pop! And then somebody laughing.",
        "meera": "My lovely balloons! I wanted to take them all to school tomorrow.",
        "priya": "I was helping Mom put the plates on the table.",
    },
    "PeekedPresents": {
        "meera": "Peek at my presents? Me? I would never! ...Well, not very much.",
        "rohan": "I only care about the cake, not the presents.",
        "mom": "I wrapped every present myself last night. They were perfect!",
        "dadi": "When I was little, we never peeked. We were very patient children!",
    },
    "MusicStopped": {
        "dad": "The music stopped? Strange. I've just been taking photos of everyone!",
        "rohan": "I was winning musical chairs! Then the music just... stopped.",
        "aarav": "I didn't touch the speaker. I was dancing!",
        "meera": "Somebody's phone was beeping really loudly before the music stopped.",
    },
    "PartyHats": {
        "dadi": "Party hats? Hmm, I can't see a thing without my glasses, dear.",
        "meera": "The hats were on the little table by the door. Now they're all gone!",
        "priya": "Some of the hats had broken elastic. They kept falling off!",
        "mystico": "Ha! I can make hats disappear... but not today, I promise!",
    },
    "Puppy": {
        "priya": "I came in through the front gate, like everyone else. I'm sure I closed it... I think.",
        "aarav": "A puppy! Can we keep it? Please, please, please?",
        "rohan": "It's Mr. Verma's puppy from next door. It loves cake!",
        "mom": "Everyone was here by 5:30, so I shut the gate. I'm sure of it!",
    },
    "MagicWand": {
        "mystico": "My magic wand has vanished! And not by magic - I would know!",
        "rohan": "Magic? I don't know any tricks. Pick a card... I mean, I didn't do it!",
        "meera": "Rohan has been reading a magic book all week.",
        "dadi": "I saw somebody crawling near the sofa. Or was it the puppy?",
    },
    "MeltedIceCream": {
        "mom": "I've been so busy! Drinks, plates, balloons... I haven't stopped all day!",
        "aarav": "I only had ONE ice cream. Meera's mom said I could!",
        "dad": "The ice cream was for after the cake. Now it's ice cream soup!",
        "dadi": "In my day, we kept ice cream in a box of ice. It never melted!",
    },
    "BubbleFlood": {
        "dad": "Bubbles everywhere? Wonderful! I mean... how strange! I've just been enjoying my coffee.",
        "rohan": "Don't look at me! I've been nowhere near that machine. Or the cake. Nowhere!",
        "meera": "It's raining bubbles on my birthday! Best party ever! But who did it?",
        "dadi": "Somebody poured far too much soap into that little machine. I can smell it from here!",
    },
    "MissingPresent": {
        "dad": "I've been taking photos all the time! Every single minute!",
        "rohan": "I didn't touch any present! Okay, I touched the table. It was already sticky!",
        "meera": "Dad promised me a really special present. Now it's gone!",
        "mom": "At 5:00, all the presents were on the table. I counted them!",
        "dad_again": "Ha! You caught me! I hid it for a treasure hunt. Follow the map, Meera!",
    },
    "CakeMystery": {
        "rohan": "Cake before the candles? That's against the rules!",
        "aarav": "I was helping Mr. Mystico with his magic tricks the whole time.",
        "dadi": "Sweets? Me? Well... maybe one or two toffees. But never cake before the candles!",
        "mom": "I went out to fetch the matches at 5:35. When I came back at 5:45, a slice was gone!",
        "rohan_again": "Okay... we had ONE tiny slice. But Aarav did the thumbs-up first!",
    },
}

# The Resources folder of the carnival puzzles inside the Unity project
CARNIVAL_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "CarnivalPuzzles", "Resources")

# Each carnival puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
CARNIVAL_PUZZLE_LINES = {
    "CarnivalHelper": {
        "dadi": "Beta, I'm feeling cold. I left my shawl on the bench near the carousel. Could you fetch it?",
        "mom": "I've lost my purse! Maybe someone took it to the Lost and Found counter.",
        "meera": "I won a teddy at the ring toss, but I forgot to take it! It's on their counter.",
        "rohan": "My cricket ball rolled away! I think it's next to the bin near the Ferris wheel.",
    },
    "CarnivalHideSeek": {
        "bubbles": "Honk honk! I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me?",
        "rohan": "Aww, you found me! That bin wasn't big enough to hide me!",
        "meera": "My pink hair tie gave me away, didn't it?",
        "dad": "Found me! I suppose a lamp post is a bit too thin to hide behind!",
    },
    "CarnivalWhatChanged": {
        "singh": "I know every corner of my fair. Let's see if you can remember it too!",
        "rosa": "Look at everything really carefully before you close your eyes, sweetie!",
        "rohan": "Don't forget to look up high too!",
        "meera": "I'm going to remember EVERYTHING. Well... most things.",
    },
    "CarnivalSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "bubbles": "Honk honk! Even a clown can't hide a sound from a good detective!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "meera": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "CarnivalCode": {
        "singh": "My prize chest has a number lock! The clues are on my note, on the bench next to it.",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere at the fair!",
        "dad": "Mr. Singh stopped the carousel, so you can count the horses.",
    },
    "CarnivalFunHunt": {
        "bubbles": "Honk honk! I hid a treasure! The first clue is on the Lost and Found counter.",
        "rohan": "A treasure hunt at the fair? This is the best night ever!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "CarnivalHidingHunt": {
        "singh": "I hid my notes with hiding words! The first one is on the ring toss counter.",
        "bubbles": "Under my balloon cart? Honk! Nobody looks there!",
        "rohan": "Behind means the other side. You have to walk round!",
        "meera": "Read every word. The little words tell you exactly where to look!",
    },
    "CarnivalRiddleHunt": {
        "rosa": "Riddle time, sweetie! My first riddle is on my counter, next to the candy floss.",
        "singh": "Think about what each ride DOES, and you'll find it.",
        "dad": "If you get stuck, your notebook keeps every riddle you've found.",
        "dadi": "Ooh, riddles! Read every word, beta - they're all hints.",
    },
    "RideTickets": {
        "singh": "Oh dear, I dropped my whole ticket bag! Every ride needs the right number of tickets before it can open.",
        "bubbles": "Honk honk! Count carefully - one, two, three!",
        "rohan": "I want to go on the Ferris wheel! It needs FIVE tickets!",
        "dadi": "Look at the big number on each ticket box, beta.",
    },
    "CarouselLights": {
        "bubbles": "Red, yellow, blue... red, yellow, blue! Can you see the pattern?",
        "rohan": "Can we ride the carousel when it's fixed?",
        "dadi": "Ooh, look carefully at the colours on both sides of each gap, beta.",
        "singh": "The fireworks shook the bulbs right out of the carousel's light board! The carousel won't start without them.",
    },
    "CandyFloss": {
        "dad": "Candy floss? No, no. I've only had my coffee. Mmm, lovely coffee.",
        "rosa": "My giant candy floss! I only turned round for one minute to fill the sugar jar!",
        "meera": "I wanted to win that giant candy floss in the Biggest Smile contest!",
        "bubbles": "Honk honk! I was busy making a balloon dog. Look, isn't he cute?",
    },
    "RunawayBalloons": {
        "dadi": "Such a sweet little girl was crying here. Poor thing. Now she is smiling again.",
        "bubbles": "My balloons! Somebody untied the knot, and up, up, up they went!",
        "rohan": "Look up! They're floating right over the Ferris wheel!",
        "mom": "I've been at Auntie Rosa's stall, buying popcorn for everyone.",
    },
    "CarouselStopped": {
        "rohan": "I was just throwing my ball up and catching it. Nowhere near that carousel. Honest!",
        "singh": "Arre! My carousel has stopped! The horses are stuck in the middle of a gallop!",
        "meera": "I was riding a pink horse when it suddenly stopped. I nearly fell off!",
        "dad": "I've been waiting for the mirror maze. With my coffee, of course.",
    },
    "Popcorn": {
        "mom": "Popcorn? I've been looking at the prizes. Aren't these teddies lovely?",
        "rosa": "My poor machine! I went to fetch more corn, and when I came back, popcorn everywhere!",
        "rohan": "I'm trying to ring the bell. I got GOOD! Well, nearly.",
        "dadi": "I was helping Bubbles with his balloons. Such pretty colours.",
    },
    "GiantTeddy": {
        "bubbles": "Teddy? What teddy? I'm just getting ready for my funny show. Honk honk!",
        "singh": "The giant teddy was right there on the top shelf! Who would take the top prize?",
        "meera": "I was going to win that teddy at the ring toss. I've been practising all week!",
        "mom": "I saw something big and brown going past. It was moving very fast!",
    },
    "RingToss": {
        "singh": "Ring toss too easy? Hmm. Maybe the children are just very, very good this year!",
        "rohan": "I won five prizes! I'm a cricket bowler. I never miss!",
        "rosa": "Everyone is walking past with prizes, and nobody is buying my candy floss!",
        "dad": "I won a prize on my very first throw! I've never won anything before!",
    },
    "StrongmanBell": {
        "meera": "A bell that rings by itself? How strange! Maybe it's science. I mean, magic!",
        "dad": "I tried to ring it with the hammer. It said try again. I'm saving my strength.",
        "singh": "Ding, ding, ding! Nobody is even holding the hammer! My bell has gone crazy!",
        "bubbles": "Maybe a ghost is ringing it! Woooo! Ha ha, just joking!",
    },
    "MirrorMaze": {
        "rosa": "I've been walking all round the fair tonight, selling popcorn from my big tray.",
        "dadi": "I was lost in there for ages! All those mirrors. I saw a hundred Dadis!",
        "rohan": "I went into the maze and came out of the same door I went in. Twice!",
        "mom": "The arrows were fine this afternoon. Somebody must have moved them.",
    },
    "TicketBox": {
        "dadi": "Me? At 6:15 I was riding the lovely carousel. Round and round!",
        "singh": "I went for my tea at 6:10. When I came back at 6:30, the ticket box was gone!",
        "bubbles": "I bought my tickets at 6:00, before the break. Then I practised my juggling.",
        "rosa": "At 6:15, I saw a lady in a shawl near the ticket booth. Her bag looked heavy!",
        "dadi_again": "Oh my goodness! Now I remember! The box was open, so I locked it in the lost and found cupboard to keep it safe. Then I forgot all about it!",
    },
    "Goats": {
        "rohan": "Goats? I've been on the Ferris wheel since 7:00. The view is amazing!",
        "meera": "The poor goats looked so bored in their pen. I mean... I don't know anything about goats.",
        "singh": "I locked the gate myself at 7:00! By 7:10, Pepper was eating candy floss!",
        "dad": "A goat ate my candy floss! Right out of my hand! I'm all sticky now.",
        "meera_again": "Okay, it was us! I opened the gate, and Rohan led them out with goat food. Just for 10 minutes, to see the lights!",
    },
}

# The Resources folder of the beach puzzles inside the Unity project
BEACH_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "BeachPuzzles", "Resources")
RAILWAY_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "RailwayPuzzles", "Resources")
SPACE_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "SpacePuzzles", "Resources")
ZOO_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "ZooPuzzles", "Resources")
MUSEUM_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "MuseumPuzzles", "Resources")

# Each beach puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
BEACH_PUZZLE_LINES = {
    "BeachHelper": {
        "dadi": "Beta, could you fetch my story book? I left it on a bench on the promenade.",
        "dad": "It's so bright! I left my sunglasses on the orange towel, under the other umbrella.",
        "meera": "I need my spade for my sandcastle! I left it by the rock pools.",
        "rohan": "I kicked my football too hard! It rolled all the way to Captain Pinto's boat.",
    },
    "BeachHideSeek": {
        "mom": "I'm the seeker, but I can't find Rohan, Meera and Dad anywhere! Can you help me?",
        "rohan": "Aww, you found me! My bat was sticking up, wasn't it?",
        "meera": "Hee hee! My feet gave me away, didn't they?",
        "dad": "Found me! I suppose a palm tree is a bit too thin to hide behind!",
    },
    "BeachWhatChanged": {
        "kiran": "A lifeguard has to notice everything. Let's see if you can too!",
        "joe": "Look at everything really carefully before you close your eyes!",
        "rohan": "I'm going to remember EVERYTHING. Well... most things.",
        "meera": "Don't forget to look at the picnic too!",
    },
    "BeachSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "joe": "Listen carefully! The sound gets louder when you get closer.",
        "rohan": "Do you hear that? Something keeps making noises!",
        "pinto": "Arr! If the waves are too loud, watch the hot and cold words at the top!",
    },
    "BeachCode": {
        "pinto": "Arr! My treasure chest has a number lock. The clues are on my note, on the judges' table!",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere on the beach!",
        "kiran": "Read the Captain's note first. It tells you where to look.",
    },
    "SeasideHunt": {
        "pinto": "Ahoy! I buried a treasure for you. The first clue is on the picnic towel.",
        "rohan": "Real pirate treasure? Let's go!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "BeachHidingHunt": {
        "kiran": "I hid my notes with hiding words! The first one is on the judges' table.",
        "meera": "The end of the pier? That's a long walk - race you!",
        "dad": "Read every word. The little words tell you exactly where to look!",
        "joe": "Behind my van? Hmm, I wonder what's back there...",
    },
    "BeachRiddleHunt": {
        "joe": "Riddle time! My first riddle is on the promenade, right by your feet.",
        "rohan": "I'm good at riddles. Well... some riddles.",
        "kiran": "Think about what each thing DOES on the beach, and you'll find it.",
        "mom": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "BucketTower": {
        "meera": "My bucket tower for the contest! The biggest bucket goes at the bottom, then smaller and smaller.",
        "rohan": "A big wave came and WHOOSH - the buckets rolled everywhere!",
        "kiran": "I saw a bucket float over to the pier!",
        "dadi": "Start with the biggest one, beta. Then the next biggest.",
    },
    "BeachDig": {
        "kiran": "Every flag has its own square on the digging grid. Find the row letter first, then the column number!",
        "meera": "It's like a map! Letters go up the side, numbers go along the front.",
        "dad": "I'm in the red team! I hope our flag ends up in the right square.",
        "joe": "The winning team gets free ice cream - so plant those flags right!",
    },
    "Sandcastle": {
        "dad": "I've been reading my newspaper under the umbrella. Very quietly. Nothing happened.",
        "meera": "My sandcastle! It had four towers and a moat. Now it's just a pile of sand!",
        "kiran": "I was watching the swimmers. Then I heard a big squish behind me!",
        "rohan": "Not me! I've been playing cricket at the other end of the beach all afternoon.",
    },
    "Sandwich": {
        "pinto": "Fishing is slow today. Mind you, the fish love my new bait. Best bait I've ever had!",
        "mom": "My sandwiches are gone! And look what was left in their place. Worms! Ugh!",
        "dadi": "It must be those cheeky seagulls. One took my biscuit yesterday!",
        "joe": "Seagulls don't leave worms behind! Ha ha! Ice cream, anyone?",
    },
    "Sunglasses": {
        "meera": "Have you ever been on a treasure hunt? It's the best game ever! Just saying.",
        "dad": "My brand new sunglasses! I only put them on my towel for one minute!",
        "rohan": "I've been batting all afternoon. Thirty-two runs, and not out!",
        "kiran": "I saw something sparkly being carried towards the water. I couldn't see who.",
    },
    "Whistle": {
        "rohan": "Owzat! I'm the best umpire on the beach. And the best batsman. And the best bowler.",
        "kiran": "My whistle! I need it to call the swimmers back. A lifeguard can't work without her whistle!",
        "joe": "I've got a bell on my van, if you need one. Ding-a-ling!",
        "dadi": "I heard somebody blowing a whistle over by the cricket game. Very loud!",
    },
    "BeachHut": {
        "joe": "Painting? Me? I'm an ice-cream man, not a painter! Who wants a strawberry cone?",
        "mom": "Our lovely blue beach hut! Somebody has painted a giant ice cream on the door!",
        "pinto": "In my day, I painted a whale on my boat. A real whale! It swam away. True story.",
        "meera": "I think it looks rather nice, actually.",
    },
    "Bottle": {
        "dadi": "A message in a bottle? How exciting! When I was a girl, we loved pirate stories.",
        "pinto": "Seagull Island? I've sailed past it a hundred times. Never saw any treasure. Probably.",
        "rohan": "I found it bobbing in the waves! I'm going to dig up the whole island!",
        "mom": "Hmm. That flowery paper looks very familiar.",
    },
    "SwimFlags": {
        "mom": "Sun cream, everyone! I've put sun cream on everybody this afternoon. Even on Dad's nose!",
        "meera": "I was digging a moat by the umbrella. Those flags were already there!",
        "kiran": "Those flags show where it's safe to swim! Without them, people might swim near the rocks!",
        "joe": "I saw somebody carrying two flags past my van. A grown-up, I think. They were in a hurry.",
    },
    "Footprints": {
        "kiran": "This morning? I was busy with my training. Lifeguards have to be very fit, you know!",
        "pinto": "Footprints into the sea? A mermaid, I tell you! I saw one in nineteen seventy-five. She waved at me!",
        "rohan": "It's a mermaid! Or a sea monster! The footprints go in and never come out!",
        "dad": "I was asleep under the umbrella. I didn't see any mermaids. Or monsters.",
    },
    "GoldenSpade": {
        "pinto": "Me? I was out at sea in my boat from 2:00 till 3:00. Catching a whale. Nearly.",
        "kiran": "I check the table every half hour. At 2:00 it was there, and at 2:30 it was gone!",
        "meera": "I decorated my sandcastle with gold glitter. Isn't it sparkly?",
        "joe": "I was much too busy to notice. Everybody wants ice cream on a hot day like this!",
        "pinto_again": "Har har! You found me out! I took it to polish it, so it would shine like real pirate treasure. It's wrapped up safe in my jumper!",
    },
    "GiantHole": {
        "dad": "I was having a nap under the umbrella from 1:00 till 2:00. Very relaxing.",
        "rohan": "I was swimming in the sea from 1:00. Look how wet I... oh. I'm dry.",
        "pinto": "Pirate gold? Yes, I might have told a little story about pirate gold. But I was fishing here on the pier!",
        "kiran": "A hole that big is dangerous! Somebody could fall in and twist an ankle. I'm filling it in!",
        "dad_again": "All right, all right! Captain Pinto told us about pirate gold, so Rohan and I had a little dig. Just a little one!",
    },
}

# The "Say hello" greeting of every character, shown on the story screen before a puzzle starts
# (copy these from Common/Scripts/Core/CharacterInfo.cs). They go in Common/Resources/Greetings.
COMMON_RESOURCES_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "Common", "Resources")
RAILWAY_PUZZLE_LINES = {
    "ClockRanFast": {
        "mom": "I've been here in the waiting room since 9:30, counting our bags. Isn't it lovely to be early for once?",
        "bose": "At 9:00 my clock was perfect. At 10:00 it was 20 minutes fast! Somebody has been fiddling with it.",
        "rohan": "My watch says 9:20. Is that wrong? I never know how to set it.",
        "lata": "Everyone came running for the train so early, I sold all my chai! At about 9:45 I saw somebody on a ladder under the clock, but the steam was in my eyes.",
        "mom_again": "Oh dear, you found my list! Yes, I moved the clock forward. Our family is ALWAYS late, and I didn't want us to miss the train!",
    },
    "GoatOnTrain": {
        "lata": "A goat? On the train? How very strange! I've been here at my stall all morning.",
        "dad": "That goat took a bite of my newspaper! Right out of the cricket scores!",
        "bose": "No goats on the Sunnyvale Express! Not even with a ticket!",
        "meera": "She's so sweet! And she has a little bell on her collar.",
    },
    "LuggageTrolley": {
        "bose": "Every bag has a coloured tag. Put each one on the square of the same colour, and my trolley is ready!",
        "dad": "I put my suitcase down somewhere to read the cricket news. Now where was it?",
        "mom": "Four bags, four colours! Look at the little tag on each bag.",
        "dadi": "My bag is the green one, beta. Green bag, green tag, green square!",
    },
    "MissingChai": {
        "dad": "Chai? Me? You know I only drink coffee. Mostly. Usually.",
        "lata": "I poured three glasses, turned round to get the samosas, and whoosh - they were gone!",
        "dadi": "I would love a glass of Lata's chai. Nobody has brought me one yet!",
        "fernandes": "I've been busy oiling Little Star all morning. Look at my hands!",
    },
    "MissingSamosas": {
        "fernandes": "Samosas? I was oiling Little Star's front wheels from 9:30 till 10:00. Hard work, very hard work!",
        "dad": "I was reading the newspaper in the waiting room, from 9:30 till 10:15. Very quiet. Very boring.",
        "lata": "Twenty samosas at 9:30! I went for milk at 9:45, and at 10:00 there were only four left!",
        "rohan": "I had a ketchup sandwich for breakfast. With LOTS of ketchup!",
        "fernandes_again": "Oh dear, you've caught us! I showed your Dad round Little Star, and we had a samosa. Then another. And another...",
    },
    "ParcelSort": {
        "bose": "Read the town on each parcel, then find the hamper with that town on its sign. Every parcel must reach the right town!",
        "meera": "Coral Cove sounds like the seaside. But check the signs to be sure!",
        "dadi": "Read slowly, beta. The town's name is on the label on top of each parcel.",
        "lata": "I saw a parcel by the steam engine, and another one in the waiting room!",
    },
    "PigeonParty": {
        "meera": "Look at all the pigeons! Aren't they sweet? They look SO hungry.",
        "lata": "Pigeons love my samosas, but I keep them covered. Every single one is still in my basket!",
        "rohan": "The pigeons are standing on the comics! I wanted to read those!",
        "mom": "Has anyone seen Meera's sandwich? She said she wasn't hungry.",
    },
    "Puddle": {
        "fernandes": "A puddle? I've been right here by my engine. Little Star needs lots of looking after!",
        "mom": "I filled my water bottle at that tap this morning. I'm sure I turned it off!",
        "lata": "I nearly slipped with a whole tray of chai! Who left that tap running?",
        "bose": "Water all over my platform! Somebody could slip and hurt themselves.",
    },
    "StationHelper": {
        "bose": "Could you bring me my ticket punch, please? I left it on the shelf under the ticket window.",
        "lata": "I've run out of tea leaves! I left my tin of tea on a bench in the waiting room.",
        "mom": "I left my water bottle by the drinking-water tap. Could you fetch it for me?",
        "rohan": "My cricket ball rolled away! I think it's next to the luggage trolley.",
    },
    "StationHideSeek": {
        "bose": "The train is late, so we're playing hide and seek! But I can't find Rohan, Meera and Dad. Can you help me?",
        "rohan": "Aww, you found me! My bat was sticking up over the suitcases, wasn't it?",
        "meera": "Lata let me hide behind her counter! But you spotted the top of my head.",
        "dad": "Found me! I suppose an iron pillar is a bit too thin to hide behind!",
    },
    "StationWhatChanged": {
        "bose": "A good station master notices everything. Let's see if you can too!",
        "lata": "Look at everything really carefully before you close your eyes!",
        "fernandes": "Don't forget to look at my engine, Little Star!",
        "meera": "I'm going to remember EVERYTHING. Well... most things.",
    },
    "StationSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "bose": "Follow your ears! The sound gets louder when you get closer.",
        "fernandes": "If Little Star's puffing is too loud, watch the hot and cold words at the top!",
    },
    "StationCode": {
        "bose": "I've forgotten the code for my lost property box! Luckily I wrote some clues on a note, on the bench.",
        "dadi": "I lost my reading glasses at this station last year. Perhaps they're in that box!",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere at the station!",
    },
    "StationHunt": {
        "bose": "The train is a little late, so I made a treasure hunt! The first clue is on the bench near the clock.",
        "rohan": "A treasure hunt at a railway station? Brilliant!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "StationHidingHunt": {
        "lata": "I hid my notes with hiding words! The first one is under the ticket window.",
        "fernandes": "In front of my engine? Mind you don't step on my oil can!",
        "meera": "UNDER and ON are different! Read every word carefully.",
        "dad": "The little words tell you exactly where to look!",
    },
    "StationRiddleHunt": {
        "fernandes": "Riddle time! My first riddle is on a bench in the waiting room. Think hard!",
        "bose": "Think about what each thing DOES at a station, and you'll find it.",
        "rohan": "I love riddles! Well... the easy ones.",
        "mom": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "RunawayTrolley": {
        "bose": "A runaway trolley on MY platform? Shocking! I've been busy in my office all morning, doing important paperwork.",
        "rohan": "My cricket ball! It rolled away, and now it's on the trolley. I didn't push it, honest!",
        "meera": "I was reading comics when it came rolling down the platform. CRASH! Comics everywhere!",
        "dad": "I heard it rumble right past me. It must have rolled all the way from the far end!",
    },
    "SootyFootprints": {
        "rohan": "Footprints? Not mine! I've been right here by the trolley. Nowhere near any coal.",
        "lata": "I mopped this floor until it shone! Now look at it - black footprints everywhere!",
        "fernandes": "Coal? I shovel coal all day long. Look at my hands - black as night!",
        "mom": "Those footprints are very small. And they go everywhere!",
    },
    "VanishingWhistle": {
        "bose": "My whistle! I hung it on its hook while I drank my chai, and now it's gone. The train can't leave without it!",
        "rohan": "Whistle? What whistle? I've just been playing trains. All by myself.",
        "meera": "I've been reading comics at the bookstall. Rohan was playing station master again, though.",
        "lata": "Mr. Bose always hangs his whistle on that hook when he has his chai. Every single day!",
    },
    "WhoTooted": {
        "dadi": "Did you hear that TOOT? I nearly jumped out of my sandals! Such a big engine.",
        "fernandes": "I was oiling the front wheels when Little Star tooted. Only someone in the cab could do that!",
        "rohan": "I wish it was me! I've always wanted to toot a real train horn.",
        "bose": "That horn is only for emergencies! All my pigeons flew away.",
    },
}

SPACE_PUZZLE_LINES = {
    "DiscoStation": {
        "dadi": "Ooh, such pretty colours! I only wanted a nice cup of tea, you know.",
        "asha": "Party lights?! Those are only for birthdays. Somebody has been pressing buttons on my control desk!",
        "rohan": "Disco space station! Can we keep it like this? Please?",
        "osei": "I was in my lab, studying a rock. Pink light is very bad for looking at rocks!",
    },
    "EarlyAlarm": {
        "osei": "Yawn! I went to bed early last night. By 10:00, fast asleep! Did you see the sunrise, though? Wonderful!",
        "rohan": "I set an alarm for 5:00 too. But that's for space cricket!",
        "asha": "Only someone at the control desk can change the alarm. I was asleep by 10:30!",
        "marco": "5:00! Even my bread wasn't awake at 5:00!",
        "osei_again": "Ah... you found my notebook! Yes, I changed the alarm. The sunrise over the Earth was too beautiful to miss!",
    },
    "HelmetShelf": {
        "asha": "Every helmet has a coloured ring. Put each one on the spot of the same colour, please!",
        "rohan": "I wore ALL the helmets for my photos. One after the other!",
        "meera": "I think I saw a red helmet in the space garden!",
        "dadi": "Look at the colour round the bottom of each helmet, beta.",
    },
    "IceCreamMystery": {
        "asha": "I went to bed at 10:00, as always. A commander needs her sleep!",
        "dadi": "I slept like a baby, beta. Space beds are very comfy. Yawn!",
        "marco": "All nine ice creams were there at 11:00 last night. Now - nothing! Not even one!",
        "rohan": "I had chocolate pudding for breakfast. Not ice cream! I wish it was ice cream.",
        "asha_again": "Oh dear. You've found us out! Dadi and I couldn't sleep, so we watched the Earth and ate ice cream. It was a lovely midnight feast!",
    },
    "MissingHelmet": {
        "dad": "A helmet? I've just been enjoying the view. And my coffee. Lovely view.",
        "asha": "My helmet! My space walk is at 11:00 and I can't go outside without it!",
        "meera": "I've been watering the space tomatoes. They're growing so fast!",
        "marco": "I have been making breakfast. Who would take a helmet? It doesn't even fit in the oven!",
    },
    "MissingMoonRock": {
        "meera": "I've been studying in my pod all morning. Science is SO interesting!",
        "osei": "My moon rock! It was in its case this morning. It's billions of years old!",
        "rohan": "Moon rocks are boring. I've been looking for snacks in the galley.",
        "dadi": "A rock from the Moon? In my day, we just looked at the Moon from the roof!",
    },
    "PlanetLineUp": {
        "osei": "My Solar System! Read each planet's name, then look at the poster to find its number.",
        "meera": "I know this! My Very Excellent Mother Just Served Us Noodles. That's the order of the planets!",
        "asha": "Earth is number 3. That's where we all come from!",
        "rohan": "Saturn is the one with rings. I saw it roll into the sleeping pods!",
    },
    "RobotFootball": {
        "rohan": "Bolt is playing football? Wow! I mean... how strange. Very strange.",
        "osei": "Bolt should be charging! Someone has changed his settings. I was busy mending the telescope.",
        "meera": "I've been watering the tomatoes. Bolt kicked a ball right past me!",
        "marco": "Bolt is supposed to help me carry plates, not play football!",
    },
    "SpaceHelper": {
        "asha": "Could you bring me my mission tablet, please? I left it on the floor by the telescope.",
        "osei": "I need my safety goggles! I left them on a shelf in the space garden.",
        "marco": "My recipe book! I left it on the mission table. I can't cook lunch without it!",
        "dadi": "Beta, could you fetch my knitting? I left it in sleeping pod number 3.",
    },
    "SpaceHideSeek": {
        "asha": "I'm the seeker, but I can't find Rohan, Meera and Dad anywhere! Can you help me?",
        "rohan": "Aww, you found me! My bat was sticking up over the chair, wasn't it?",
        "meera": "I thought Bolt would hide me! I suppose he's a bit small.",
        "dad": "Found me! I thought I'd blend in with the tomatoes. Big red face, you see!",
    },
    "SpaceWhatChanged": {
        "asha": "An astronaut notices everything. Let's see if you can too!",
        "osei": "Observe carefully, like a scientist! Every little detail matters.",
        "marco": "Look at everything before you close your eyes - even my kitchen!",
        "meera": "I'm going to remember EVERYTHING. Well... most things.",
    },
    "SpaceSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "osei": "Sound gets louder as you get closer. That's science!",
        "marco": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "SpaceCode": {
        "asha": "My mission box has a number lock! The clues are on my note, on the bench by the big window.",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully - every number is somewhere on the station!",
        "dad": "Read the commander's note first. It tells you where to look.",
    },
    "SpacePizza": {
        "rohan": "Pizza? What pizza? I've been playing space cricket. It makes you very hungry, though.",
        "marco": "Mamma mia! My special space pizza for the party - gone! Only the crumbs are left!",
        "dad": "I only had my coffee this morning. Space coffee is very good, by the way.",
        "asha": "Food is precious on a space station. Somebody should not have eaten that pizza!",
    },
    "SpaceHunt": {
        "asha": "Welcome aboard! I hid a treasure for you. The first clue is on the bench by the big window.",
        "rohan": "A treasure hunt in SPACE? This is the best day ever!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "SpaceHidingHunt": {
        "marco": "I hid my notes with hiding words! The first one is on the dining table. Buona fortuna - good luck!",
        "asha": "UNDER and ON are different! Read every word carefully.",
        "meera": "Behind the tomato plants? Mind you don't squash them!",
        "dad": "The little words tell you exactly where to look!",
    },
    "SpaceRiddleHunt": {
        "osei": "Riddle time! My first riddle is on the bench by the big window. Think like a scientist!",
        "asha": "Think about what each thing DOES on the station, and you'll find it.",
        "rohan": "I love riddles! Well... the easy ones.",
        "mom": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "StarMap": {
        "meera": "Stars are SO beautiful. I've been drawing all morning. Do you like glitter?",
        "osei": "A star map? I would love to look at it. I need it for my telescope work!",
        "asha": "My star map was in its tube this morning. Tonight we were going to find the Great Bear!",
        "rohan": "Maps are boring. Unless they're treasure maps!",
    },
    "StickyDesk": {
        "mom": "I've been unpacking in the sleeping pods all morning. Space holidays need a LOT of planning!",
        "rohan": "My hands are sticky? Oh, that's just breakfast. Honey on toast!",
        "asha": "Every button on my control desk is sticky! No drinks near the controls - that's the rule!",
        "dad": "Purple juice? I only drink coffee. Black coffee, even in space.",
    },
    "TomatoMystery": {
        "marco": "Tomatoes? Me? I have been cooking a very special lunch. You will love it!",
        "osei": "My space tomatoes! I was going to measure them today. They were the first ever grown up here!",
        "mom": "I've been unpacking in the sleeping pods. I didn't see anyone in the garden.",
        "rohan": "Tomatoes? Yuck! I'd never pick a tomato!",
    },
}

# Each zoo puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
ZOO_PUZZLE_LINES = {
    "MissingBananas": {
        "tara": "My banana bucket is empty! The monkeys will be so hungry. Who took the bananas?",
        "leo": "Bananas? I've been busy giving zoo tours all morning. Phew, I'm tired!",
        "rohan": "The monkeys keep looking at me. I don't have any bananas, I promise!",
        "dadi": "I've been watching the ducks, beta. They are so sweet!",
    },
    "FeedingTime": {
        "tara": "Feeding time! Take each bucket to the right animal. The sign by each animal tells you what it eats.",
        "rohan": "I know! Monkeys eat bananas. Everybody knows that!",
        "meera": "Did you know giraffes eat leaves from the tops of trees?",
        "dad": "Penguins love fish. I prefer coffee, myself!",
    },
    "DuckBread": {
        "dadi": "I've been knitting by the fountain all morning, beta. Very quiet and peaceful.",
        "meera": "Poor ducks! Bread is bad for them. Keeper Tara says they should eat duck food.",
        "gupta": "I've been in my gift shop all morning. Lots of visitors today!",
        "dad": "The ducks don't look very happy. I'd share my coffee, but ducks don't drink coffee.",
    },
    "ZooHunt": {
        "leo": "Welcome to the zoo! I hid a treasure for you. The first clue is on the bench by the fountain.",
        "rohan": "A treasure hunt at the zoo? Yes! Let's go!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "ZooHelper": {
        "tara": "Oh no, I can't find my keys! I think I left them on the picnic table, near the snack kiosk.",
        "gupta": "Could you bring me my box of postcards, please? I left it by the lion statue.",
        "leo": "Have you seen my megaphone? I left it on the bench by the duck pond.",
        "mom": "My camera! I put it down by the parrots. I want to take photos of the penguins!",
    },
    "GiraffeMoustache": {
        "rohan": "Chalk? Not me! I've been watching the penguins. They're SO funny!",
        "meera": "A giraffe with a moustache? That's silly! I've been drawing the elephants in my notebook, with a pencil.",
        "leo": "I found the sign like this! Somebody thinks they're very funny.",
        "mom": "Somebody needs to clean that sign, and it isn't going to be me!",
    },
    "ZooHideSeek": {
        "leo": "I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me look?",
        "rohan": "Aww, you found me! The lion statue is great for hiding. Roar!",
        "meera": "Hee hee! I'm a tiger! Did my face give me away?",
        "dad": "Found me! I suppose my feet were sticking out under the map.",
    },
    "PenguinBall": {
        "meera": "Penguins are my favourite animal! I've been drawing pictures of them all day.",
        "rohan": "I've been at the snack kiosk. I had popcorn AND ice cream!",
        "tara": "The penguins love their blue ball. They'll be so sad without it!",
        "dadi": "A ball? I haven't seen any ball, beta. Only ducks!",
    },
    "ZooWhatChanged": {
        "leo": "A good zoo guide notices everything. Let's see if you can too!",
        "gupta": "Look at my shop, my clock and my big giraffe. Remember everything!",
        "meera": "I'm going to remember EVERYTHING. Well... most things.",
        "dad": "Look carefully before you close your eyes. Even the balloons!",
    },
    "GummyJar": {
        "dad": "I've been reading my newspaper by the fountain. Very relaxing! Mmm, this coffee tastes funny.",
        "gupta": "My gummy animals! Half of them are gone, and nobody paid for them!",
        "meera": "I love gummy animals, but I haven't had any. Too many sweets are bad for your teeth!",
        "leo": "I've been at the snack kiosk, helping with the ice creams.",
    },
    "ZooSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "tara": "Animals have super ears. Use yours too! Sounds get louder when you get closer.",
        "leo": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "ZooPopcorn": {
        "mom": "Popcorn? I've been very busy all morning. Lots of mom things to do!",
        "rohan": "I had some popcorn at 9:30. It was yummy! But I didn't take the big bag.",
        "meera": "I've been watching the penguins go down their slide. Wheee!",
        "leo": "I helped at the snack kiosk this morning. The big popcorn bag was there at 10:00!",
        "mom_again": "Oh! You found my surprise! I paid for the popcorn, I promise. Who wants a picnic?",
    },
    "ZooCode": {
        "tara": "My food box has a number lock! The clues are on my note, on the feeding table.",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully. Every animal counts!",
        "dad": "Read Keeper Tara's note first. It tells you where to look.",
    },
    "StatueCrown": {
        "gupta": "Roary looks very smart in a crown, doesn't he? Ha ha! Ahem. I've been in my shop all morning.",
        "rohan": "I got a paper crown from the kiosk. Mine is red. Red is the best colour!",
        "tara": "Roary is a statue, not a coat hanger! Who dressed him up?",
        "dadi": "I saw someone near the statue early this morning, carrying a box. I didn't see who.",
        "gupta_again": "Oh dear, you found my little sign! Yes, it was me. Roary is the best advert in the whole zoo!",
    },
    "ZooHidingHunt": {
        "gupta": "I hid my notes with hiding words! The first one is on my counter. Good luck!",
        "leo": "UNDER and NEXT TO are different! Read every word carefully.",
        "meera": "Behind the photo board? I love that tiger!",
        "dad": "The little words tell you exactly where to look!",
    },
    "PenguinBubbles": {
        "tara": "Bubbles? How strange! I've been busy feeding the animals all morning.",
        "meera": "I just bought this bubble wand from the gift shop! I haven't tried it yet.",
        "rohan": "Bubbles! I tried to pop them all. There were HUNDREDS!",
        "gupta": "I sold a little bubble wand to Meera, just now. Only one!",
        "tara_again": "Oh, you read my notice board! Yes, it was me. Penguins love chasing bubbles. It's good fun for them!",
    },
    "ToyLineUp": {
        "gupta": "My toy animals! Put the TALLEST on spot 1 and the SHORTEST on spot 4, please.",
        "rohan": "The giraffe is the tallest. Easy peasy!",
        "meera": "Look at the real animals. Which is taller, an elephant or a lion?",
        "dadi": "The little penguin is the shortest, I think. So sweet!",
    },
    "BigPuddle": {
        "leo": "My tour starts at 10:00! I've been so busy getting ready. Is something wrong?",
        "tara": "I fed the penguins at 9:00. When I came back, the path was a river!",
        "dad": "My shoes are soaked! I walked too close to the fountain. Splash!",
        "meera": "The elephants look very clean today. Someone gave them a bath!",
        "leo_again": "Oh no, my note! You're right. I was in such a hurry for my tour, I forgot to turn off the tap. Sorry!",
    },
    "ZooRiddleHunt": {
        "tara": "Riddle time! My first riddle is on the bench by the fountain. Think about each animal!",
        "leo": "Think about what makes each animal special, and you'll find it.",
        "rohan": "I love riddles! Well... the easy ones.",
        "mom": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "EllieCake": {
        "rohan": "Cake? What cake? I've been at Monkey Island all afternoon.",
        "dad": "I was reading my newspaper by the elephants, from 1:00 to 2:00. Yes. Definitely by the elephants.",
        "meera": "I bought a strawberry ice lolly at the kiosk. It's pink and yummy!",
        "tara": "Half of Ellie's party cake is gone! It was ready at 1:00, and by 2:00 half of it was gone!",
        "dad_again": "Oh dear. You found our plates! Rohan and I just wanted a tiny taste. Then another tiny taste. Sorry, Tara!",
    },
}


# Each museum puzzle folder and the line every person says in it (copy these from the puzzle's C# file)
MUSEUM_PUZZLE_LINES = {
    "ChocolatePrints": {
        "iyer": "Look at my crown case! Brown, sticky fingerprints all over the glass. Who did this?",
        "rohan": "I was looking at the knight. He's so shiny! I didn't touch any glass.",
        "meera": "I love the cat statue. Its eyes are green, like a real cat!",
        "das": "I've been at my desk by the doors all morning. I keep an eye on everything!",
    },
    "BackToRooms": {
        "nina": "Can you help me? These treasures are on my trolley, but they belong in different rooms. Read the signs!",
        "iyer": "Every treasure has its own home in the museum. The signs on the stands will help you.",
        "rohan": "The cat statue goes in Egypt, I think. Cats were very special there!",
        "dadi": "Take your time, beta. One treasure at a time.",
    },
    "MuddyShoes": {
        "das": "Look at my clean floor! Muddy footprints, all the way from the doors. Who did it?",
        "mom": "I'm having a nice cup of tea at the cafe. This museum is lovely!",
        "dad": "I've been sitting on this bench, looking at Rexy. What a big dinosaur!",
        "nina": "Muddy? Not me! I've been showing visitors around Rexy all morning.",
    },
    "MuseumHunt": {
        "nina": "Welcome to the museum! I hid a treasure for you. The first clue is on a bench in front of Rexy.",
        "rohan": "A treasure hunt in a museum? Yes! Let's go!",
        "meera": "The note you need glows a little. Look carefully!",
        "dadi": "Read each clue slowly, beta. It tells you where to go next.",
    },
    "MuseumHelper": {
        "das": "I can't find my torch! I think I left it on the bench in the Egypt corner.",
        "iyer": "I've lost my magnifying glass. I put it down on a table in the cafe.",
        "nina": "Where's my tour flag? I left it on the bench in the art gallery.",
        "dadi": "Oh, my glasses! I took them off to look at the meteorite, the rock from space.",
    },
    "CatBow": {
        "iyer": "Our cat statue is 3,000 years old, and someone put a pink bow on it! Who did this?",
        "meera": "Cats are my favourite animal. I'm drawing all the animals in the museum today!",
        "rohan": "A bow? On a cat statue? That's silly. I've been looking at Rexy's tail.",
        "dadi": "I've been having a cup of tea at the cafe, beta. My knees needed a rest!",
    },
    "MuseumHideSeek": {
        "nina": "I'm the seeker, but I can't find Rohan, Meera and Dad! Can you help me look?",
        "rohan": "Aww, you found me! The cafe counter is a great hiding place.",
        "meera": "Hee hee! Did my shoes give me away?",
        "dad": "You found me! I was being a statue. I'm very good at standing still!",
    },
    "MissingTooth": {
        "das": "Rexy's tooth is gone! The glass case is empty. Who took it?",
        "nina": "Good morning! A school class is coming at 11:00. I'm getting everything ready!",
        "dad": "A dinosaur tooth? I've only been looking at the muffins. Mmm, muffins.",
        "rohan": "Maybe Rexy wants his tooth back! Ha ha!",
    },
    "MuseumWhatChanged": {
        "nina": "A good detective notices everything. Let's see if you can!",
        "das": "Look at my desk, my clock and my flowers. Remember everything!",
        "meera": "I'm going to remember EVERYTHING. Even Rexy's teeth!",
        "dad": "Look carefully before you close your eyes. Even the toy dinosaur!",
    },
    "UpsideDownPainting": {
        "iyer": "The Big Mountain painting is upside down! The mountain is hanging from the sky. Who did this?",
        "das": "Good morning! I start work very early, before everybody else.",
        "nina": "Upside down? Oh dear! I've been at the information desk all morning.",
        "mom": "We just got here! The museum opened at 9:00.",
    },
    "MuseumSounds": {
        "mom": "Have you seen my phone? I can hear it ringing somewhere!",
        "rohan": "Do you hear that? Something keeps making noises!",
        "iyer": "A museum should be quiet! Please find those noises for me.",
        "nina": "If you can't hear it, watch the hot and cold words at the top!",
    },
    "MummyScarf": {
        "iyer": "Look at the mummy case! Somebody wrapped a woolly scarf around it. Who did this?",
        "dadi": "A scarf? Hmm. I've been sitting here, resting my legs. This museum is very big, beta!",
        "mom": "I have a scarf too, but mine is red and silky. Isn't it pretty?",
        "nina": "The mummy case is thousands of years old. We must never touch it!",
        "dadi_again": "Oh, you found my knitting! Yes, it was me. The poor mummy looked so cold in that old case!",
    },
    "MuseumCode": {
        "iyer": "My treasure box has a number lock! The clues are on my note, on the information desk.",
        "rohan": "I tried 1-2-3... it's still locked!",
        "meera": "Count really carefully. Every one counts!",
        "dad": "Read Dr. Iyer's note first. It tells you what to count.",
    },
    "KnightSandwich": {
        "das": "A sandwich in the knight's hand! Knights don't eat lunch. Who did this?",
        "dad": "I've been taking photos of the meteorite. It's a rock from space, you know!",
        "rohan": "I'm eating my jam sandwich. Yum! Do you want a bite?",
        "meera": "The knight looks hungry now. Ha ha!",
        "dad_again": "Ah, you found my lunch box! Yes, that was my sandwich. I needed both hands for my camera. Sorry!",
    },
    "MuseumHidingHunt": {
        "das": "I hid my notes with hiding words! The first one is on my desk. Good luck!",
        "nina": "UNDER and NEXT TO are different! Read every word carefully.",
        "meera": "Behind the poster? I love the dinosaur facts!",
        "dad": "The little words tell you exactly where to look!",
    },
    "GlitterTrail": {
        "das": "Gold glitter everywhere in the jewel room! I'll be sweeping all day. Who spilled it?",
        "iyer": "Glitter? Goodness me. I've been busy in my office all morning, behind the STAFF ONLY door.",
        "meera": "Look at my new shoes! They sparkle when I walk. Sparkle, sparkle!",
        "rohan": "Glitter? I've been eating muffins at the cafe. There's no glitter in muffins!",
        "iyer_again": "Oh dear, you found my polish bottle! Yes, it tipped over while I was polishing the crown. I'm so sorry!",
    },
    "ShapeMatch": {
        "iyer": "Welcome to my new display table! Match each treasure to the outline with the same shape.",
        "meera": "A circle is round, like a coin. A triangle has three corners!",
        "dad": "A square has four sides, all the same. A star has five points!",
        "nina": "I saw something shiny on the cafe counter. And something on the Egypt bench!",
    },
    "DinoEgg": {
        "das": "I check the egg every hour. At 10:00 it was in its nest. At 11:00 it was gone!",
        "rohan": "I was at the cafe from 10:00 to 11:00, eating cake. Yes. Lots and lots of cake.",
        "meera": "I bought a chocolate egg at the gift shop. Do you want to see it?",
        "mom": "I've been looking at the crowns all morning. They're so shiny!",
        "rohan_again": "Oh no, the cafe was closed! OK, it was me. I wanted to hatch a baby dinosaur!",
    },
    "MuseumRiddleHunt": {
        "iyer": "Riddle time! My first riddle is on a bench in front of Rexy. Think about each treasure!",
        "nina": "Think about what makes each treasure special, and you'll find it.",
        "rohan": "I love riddles! Well... the easy ones.",
        "mom": "If you get stuck, your notebook keeps every riddle you've found.",
    },
    "NightPizza": {
        "iyer": "An empty pizza box behind Rexy! No food in the museum, that's the rule. I went home at 5:00 yesterday.",
        "das": "Last night? I locked the doors at 5:00, then I... checked the paintings. Yes. Very busy.",
        "nina": "Pizza? I love pizza, but I didn't have any last night. Nope!",
        "rohan": "I had a hot dog with lots of ketchup for lunch. Yum!",
        "das_again": "You found my logbook. Oh dear. Yes, Nina and I worked late, and we were SO hungry. Sorry!",
    },
}


GREETING_LINES = {
    "Greetings": {
        "rohan": "Hi! I'm Rohan. Want to play cricket after this?",
        "meera": "Hello! I'm Meera. I love cats, books and science!",
        "dad": "Hello there! I'm Dad. Has anyone seen my coffee?",
        "raju": "Namaste! I'm Raju. I look after the garden.",
        "aarav": "Hey! I'm Aarav. Football is the best game ever!",
        "priya": "Hi, I'm Priya, the class monitor. And I love to draw!",
        "sharma": "Good morning, children. I am Mrs. Sharma, your class teacher.",
        "kapoor": "Hello. I am Mr. Kapoor, the principal of this school.",
        "gopal": "Namaste! I'm Gopal, the watchman. Nothing gets past my gate!",
        "mom": "Hello, everyone! Welcome to Meera's birthday party!",
        "dadi": "Hello, my dears! Come and give your Dadi a big hug.",
        "mystico": "Ta-daaa! I am the Great Mystico, master of magic!",
        # At the birthday party some people say hello differently (the "party" list in CharacterInfo.cs).
        # The part before "_" still says whose voice it is.
        "meera_party": "Hello! I'm Meera, and today is my birthday!",
        "dad_party": "Hello there! I'm Dad. Smile, everyone - say cheese!",
        "aarav_party": "Hey! I'm Aarav. Happy birthday, Meera! Let's play musical chairs!",
        "priya_party": "Hi, I'm Priya! I made Meera a birthday card with glitter on it!",
        # The carnival people, and Mom's carnival hello (the "carnival" list in CharacterInfo.cs)
        "singh": "Welcome, welcome! I am Mr. Singh. Enjoy the rides!",
        "bubbles": "Honk honk! I'm Bubbles the Clown! Want a balloon dog?",
        "rosa": "Hello, darling! I'm Auntie Rosa. Candy floss or popcorn?",
        "mom_carnival": "Stay together, everyone! Hello, I'm Mom. Who wants popcorn?",
        # The beach people, and Mom's and Meera's beach hellos (the "beach" list in CharacterInfo.cs)
        "kiran": "Hi! I'm Kiran, the lifeguard. Always swim between the flags!",
        "joe": "Hello, hello! I'm Uncle Joe. Who wants a strawberry cone?",
        "pinto": "Ahoy there! I'm Captain Pinto. Did I ever tell you about the giant whale?",
        "mom_beach": "Sun cream, everyone! Hello, I'm Mom. Who wants a sandwich?",
        "meera_beach": "Hello! I'm Meera. Want to see my sandcastle?",
        # The railway people, and Mom's railway hello (the "railway station" list in CharacterInfo.cs)
        "bose": "Good morning! I am Mr. Bose, the station master. Trains leave on time at MY station!",
        "lata": "Namaste! I'm Lata. One hot chai coming up!",
        "fernandes": "Hello there! I'm Mr. Fernandes. I drive Little Star, the finest steam engine in the land!",
        "mom_railway": "Hello, I'm Mom! Has everyone got their tickets?",
        # The space crew, and Mom's space hello (the "space station" list in CharacterInfo.cs)
        "asha": "Welcome aboard Star Base Seven! I'm Commander Asha.",
        "osei": "Hello! I'm Dr. Osei, the scientist. Did you know a day on Venus is longer than its year?",
        "marco": "Ciao! I'm Chef Marco. Who's hungry for space pizza?",
        "mom_space": "Hello, I'm Mom! Look, everyone - you can see our house from here! Well, nearly.",
        # The zoo people, and Mom's zoo hello (the "zoo" list in CharacterInfo.cs)
        "tara": "Hello! I'm Keeper Tara. Have you said hello to the penguins yet?",
        "gupta": "Namaste! I'm Mr. Gupta. Would you like a cuddly penguin?",
        "leo": "Hi! I'm Leo, your zoo guide. Did you know a giraffe's tongue is purple?",
        "mom_zoo": "Hello, I'm Mom! Who wants to see the elephants first?",
        # The museum people, and Mom's museum hello (the "museum" list in CharacterInfo.cs)
        "das": "Hello! I'm Mr. Das, the museum guard. Please don't touch the dinosaur!",
        "iyer": "Hello! I'm Dr. Iyer. I look after every treasure in this museum.",
        "nina": "Hi! I'm Nina, your museum guide. Did you know Rexy had 60 teeth?",
        "mom_museum": "Hello, I'm Mom! Let's go and see the mummy first!",
    },
}

# Where each puzzle's voices go: every kitchen puzzle in StarterPuzzles, every garden puzzle in GardenPuzzles,
# every school puzzle in SchoolPuzzles, and the greetings in Common
PUZZLE_FOLDERS = {name: RESOURCES_FOLDER for name in PUZZLE_LINES}
PUZZLE_FOLDERS.update({name: GARDEN_RESOURCES_FOLDER for name in GARDEN_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: SCHOOL_RESOURCES_FOLDER for name in SCHOOL_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: PARTY_RESOURCES_FOLDER for name in PARTY_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: CARNIVAL_RESOURCES_FOLDER for name in CARNIVAL_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: BEACH_RESOURCES_FOLDER for name in BEACH_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: RAILWAY_RESOURCES_FOLDER for name in RAILWAY_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: SPACE_RESOURCES_FOLDER for name in SPACE_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: ZOO_RESOURCES_FOLDER for name in ZOO_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: MUSEUM_RESOURCES_FOLDER for name in MUSEUM_PUZZLE_LINES})
PUZZLE_FOLDERS.update({name: COMMON_RESOURCES_FOLDER for name in GREETING_LINES})

# All the lines of every puzzle together, so a puzzle can be found by its name
ALL_PUZZLE_LINES = {**PUZZLE_LINES, **GARDEN_PUZZLE_LINES, **SCHOOL_PUZZLE_LINES, **PARTY_PUZZLE_LINES, **CARNIVAL_PUZZLE_LINES, **BEACH_PUZZLE_LINES, **RAILWAY_PUZZLE_LINES, **SPACE_PUZZLE_LINES, **ZOO_PUZZLE_LINES, **MUSEUM_PUZZLE_LINES, **GREETING_LINES}

# Changing the pitch also changes the speed (like playing a record faster or slower), so each
# character's speech speed below is picked so that, after the pitch change, they talk at a natural speed.
# Pitch: 1.0 = no change, smaller = deeper and slower, bigger = higher and quicker.

# Raju speaks a little faster, then his recording is slowed down and lowered,
# so he sounds deeper and calmer than Dad and Rohan (who use the same computer voice)
RAJU_SPEECH_RATE = 165
RAJU_PITCH_FACTOR = 0.86

# School: Aarav and Priya are children, so their voices are made higher; the grown-ups deeper
AARAV_SPEECH_RATE, AARAV_PITCH_FACTOR = 150, 1.2     # a lively boy, higher than Rohan
PRIYA_SPEECH_RATE, PRIYA_PITCH_FACTOR = 150, 1.14    # a girl, higher than Meera
SHARMA_SPEECH_RATE, SHARMA_PITCH_FACTOR = 180, 0.9   # the teacher: a little deeper, calm and clear
KAPOOR_SPEECH_RATE, KAPOOR_PITCH_FACTOR = 170, 0.8   # the principal: deep and slow
GOPAL_SPEECH_RATE, GOPAL_PITCH_FACTOR = 195, 0.93    # the watchman: a little deeper, quick and cheerful

# Birthday party: Mom, Dadi (grandma) and Mr. Mystico the magician
MOM_SPEECH_RATE, MOM_PITCH_FACTOR = 182, 0.95        # a little deeper than Meera, and quick (she is always busy)
DADI_SPEECH_RATE, DADI_PITCH_FACTOR = 150, 0.84      # a gentle grandma: deeper and slow
MYSTICO_SPEECH_RATE, MYSTICO_PITCH_FACTOR = 140, 1.04  # the magician: slow and theatrical, a touch higher than Dad

# Carnival: Mr. Singh (the owner), Bubbles the Clown and Auntie Rosa (candy floss and popcorn)
SINGH_SPEECH_RATE, SINGH_PITCH_FACTOR = 168, 0.86    # big and cheerful: deep, at an easy pace
BUBBLES_SPEECH_RATE, BUBBLES_PITCH_FACTOR = 165, 1.3 # a squeaky, bouncy clown voice
ROSA_SPEECH_RATE, ROSA_PITCH_FACTOR = 185, 0.9       # warm and chatty: a little deep, and quick

# Beach: Kiran (the lifeguard), Uncle Joe (the ice-cream man) and Captain Pinto (the old fisherman)
KIRAN_SPEECH_RATE, KIRAN_PITCH_FACTOR = 192, 1.06    # bright, sporty and quick
JOE_SPEECH_RATE, JOE_PITCH_FACTOR = 170, 1.1         # jolly and bouncy, a touch higher than Dad
PINTO_SPEECH_RATE, PINTO_PITCH_FACTOR = 138, 0.82    # an old sea captain: deep and slow

# Railway: Mr. Bose (the station master), Lata (the chai seller) and Mr. Fernandes (the engine driver)
BOSE_SPEECH_RATE, BOSE_PITCH_FACTOR = 160, 0.88      # proper and precise: a little deep, at a steady pace
LATA_SPEECH_RATE, LATA_PITCH_FACTOR = 190, 1.02      # warm, chatty and quick
FERNANDES_SPEECH_RATE, FERNANDES_PITCH_FACTOR = 172, 0.95  # jolly and hearty

# Space: Commander Asha (the commander), Dr. Osei (the scientist) and Chef Marco (the space cook)
ASHA_SPEECH_RATE, ASHA_PITCH_FACTOR = 172, 0.94      # calm, clear and in charge
OSEI_SPEECH_RATE, OSEI_PITCH_FACTOR = 165, 0.84      # deep, warm and thoughtful
MARCO_SPEECH_RATE, MARCO_PITCH_FACTOR = 185, 1.0     # loud, cheerful and quick

# Which voice and speed each suspect uses
SUSPECT_VOICES = {
    "rohan": {"gender": "male", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "meera": {"gender": "female", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "dad": {"gender": "male", "rate": generate_audio.DAD_SPEECH_RATE},
    "raju": {"gender": "male", "rate": RAJU_SPEECH_RATE, "pitch": RAJU_PITCH_FACTOR},
    "aarav": {"gender": "male", "rate": AARAV_SPEECH_RATE, "pitch": AARAV_PITCH_FACTOR},
    "priya": {"gender": "female", "rate": PRIYA_SPEECH_RATE, "pitch": PRIYA_PITCH_FACTOR},
    "sharma": {"gender": "female", "rate": SHARMA_SPEECH_RATE, "pitch": SHARMA_PITCH_FACTOR},
    "kapoor": {"gender": "male", "rate": KAPOOR_SPEECH_RATE, "pitch": KAPOOR_PITCH_FACTOR},
    "gopal": {"gender": "male", "rate": GOPAL_SPEECH_RATE, "pitch": GOPAL_PITCH_FACTOR},
    "mom": {"gender": "female", "rate": MOM_SPEECH_RATE, "pitch": MOM_PITCH_FACTOR},
    "dadi": {"gender": "female", "rate": DADI_SPEECH_RATE, "pitch": DADI_PITCH_FACTOR},
    "mystico": {"gender": "male", "rate": MYSTICO_SPEECH_RATE, "pitch": MYSTICO_PITCH_FACTOR},
    "singh": {"gender": "male", "rate": SINGH_SPEECH_RATE, "pitch": SINGH_PITCH_FACTOR},
    "bubbles": {"gender": "male", "rate": BUBBLES_SPEECH_RATE, "pitch": BUBBLES_PITCH_FACTOR},
    "rosa": {"gender": "female", "rate": ROSA_SPEECH_RATE, "pitch": ROSA_PITCH_FACTOR},
    "kiran": {"gender": "female", "rate": KIRAN_SPEECH_RATE, "pitch": KIRAN_PITCH_FACTOR},
    "joe": {"gender": "male", "rate": JOE_SPEECH_RATE, "pitch": JOE_PITCH_FACTOR},
    "pinto": {"gender": "male", "rate": PINTO_SPEECH_RATE, "pitch": PINTO_PITCH_FACTOR},
    "bose": {"gender": "male", "rate": BOSE_SPEECH_RATE, "pitch": BOSE_PITCH_FACTOR},
    "lata": {"gender": "female", "rate": LATA_SPEECH_RATE, "pitch": LATA_PITCH_FACTOR},
    "fernandes": {"gender": "male", "rate": FERNANDES_SPEECH_RATE, "pitch": FERNANDES_PITCH_FACTOR},
    "asha": {"gender": "female", "rate": ASHA_SPEECH_RATE, "pitch": ASHA_PITCH_FACTOR},
    "osei": {"gender": "male", "rate": OSEI_SPEECH_RATE, "pitch": OSEI_PITCH_FACTOR},
    "marco": {"gender": "male", "rate": MARCO_SPEECH_RATE, "pitch": MARCO_PITCH_FACTOR},
}


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Change the pitch of a recorded voice by stretching or squeezing it, like playing a record slower or
# faster: factor 0.86 = 14% deeper (and slower), factor 1.2 = 20% higher (and quicker).
def change_pitch(wav_path, factor):
    with wave.open(wav_path, "rb") as source:
        settings = source.getparams()
        samples = array.array("h", source.readframes(settings.nframes))  # "h" = 16-bit samples

    channels = settings.nchannels
    frames = len(samples) // channels
    new_frames = int(frames / factor)
    stretched = array.array("h", [0] * (new_frames * channels))

    # For each new sample, take the matching spot in the old recording (blending the two nearest samples)
    for new_index in range(new_frames):
        old_position = new_index * factor
        before = int(old_position)
        after = min(before + 1, frames - 1)
        blend = old_position - before
        for channel in range(channels):
            a = samples[before * channels + channel]
            b = samples[after * channels + channel]
            stretched[new_index * channels + channel] = int(a + (b - a) * blend)

    with wave.open(wav_path, "wb") as target:
        target.setparams(settings)
        target.writeframes(stretched.tobytes())


# Make every voice file of one puzzle. A file name like "dad_again" uses Dad's voice:
# the part before "_" says whose voice it is.
def make_puzzle_voices(puzzle_folder):
    output_folder = os.path.join(PUZZLE_FOLDERS[puzzle_folder], puzzle_folder)
    os.makedirs(output_folder, exist_ok=True)       # no error if the folder already exists
    generate_audio.OUTPUT_FOLDER = output_folder     # send generate_audio's files here

    for file_name, text in ALL_PUZZLE_LINES[puzzle_folder].items():
        suspect = file_name.split("_")[0]  # "dad_again" -> "dad"
        voice = SUSPECT_VOICES[suspect]
        line_info = {"file_name": file_name + ".wav", "text": text, "gender": voice["gender"], "rate": voice["rate"]}
        try:
            path = generate_audio.generate_dialogue_file(line_info)
            if "pitch" in voice:
                change_pitch(path, voice["pitch"])  # a deeper or higher voice
            print("Created", path)
        except Exception as error:
            # TTS can fail if no voices are installed or the audio driver has a problem
            print("Error creating", line_info["file_name"], ":", error)


# Make the puzzle named on the command line, or every puzzle if none is named
def main():
    wanted = sys.argv[1:] or list(ALL_PUZZLE_LINES)
    for puzzle_folder in wanted:
        if puzzle_folder not in ALL_PUZZLE_LINES:
            print("Unknown puzzle:", puzzle_folder, "- choose from", ", ".join(ALL_PUZZLE_LINES))
            continue
        make_puzzle_voices(puzzle_folder)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

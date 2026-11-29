"""
generate_puzzle_voices.py

Creates the suspects' voice lines for a puzzle and saves them straight into the Unity project,
in <CategoryFolder>/Resources/<PuzzleFolder>/ (the game loads them from there by name):
    kitchen puzzles -> Assets/StarterPuzzles/Resources/...
    garden puzzles  -> Assets/GardenPuzzles/Resources/...

It reuses the text-to-speech code and settings in generate_audio.py (in this same folder),
so every puzzle uses the same voices: David for Rohan and Dad (Dad slower), Zira for Meera,
and David made a little deeper and slower for Raju the gardener.

How to use:
    python generate_puzzle_voices.py MuddyFootprints     -> makes one puzzle's voices
    python generate_puzzle_voices.py                     -> makes the voices of every puzzle below

To add a new puzzle: add an entry to PUZZLE_LINES (kitchen) or GARDEN_PUZZLE_LINES (garden)
with the same lines as in its C# script.
"""

# os builds file paths, sys reads the command line
import os
import sys

# wave reads and writes .wav files; array holds their 16-bit sound samples (used to make Raju's voice deeper)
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
        "rohan": "I only got home five minutes ago! It wasn't me.",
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

# Where each puzzle's voices go: every kitchen puzzle in StarterPuzzles, every garden puzzle in GardenPuzzles
PUZZLE_FOLDERS = {name: RESOURCES_FOLDER for name in PUZZLE_LINES}
PUZZLE_FOLDERS.update({name: GARDEN_RESOURCES_FOLDER for name in GARDEN_PUZZLE_LINES})

# All the lines of every puzzle together, so a puzzle can be found by its name
ALL_PUZZLE_LINES = {**PUZZLE_LINES, **GARDEN_PUZZLE_LINES}

# Raju speaks a little faster, then his recording is slowed down and lowered by this much,
# so he sounds deeper and calmer than Dad and Rohan (who use the same computer voice)
RAJU_SPEECH_RATE = 165
RAJU_PITCH_FACTOR = 0.86  # 1.0 = no change, smaller = deeper and slower

# Which voice and speed each suspect uses
SUSPECT_VOICES = {
    "rohan": {"gender": "male", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "meera": {"gender": "female", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "dad": {"gender": "male", "rate": generate_audio.DAD_SPEECH_RATE},
    "raju": {"gender": "male", "rate": RAJU_SPEECH_RATE, "pitch": RAJU_PITCH_FACTOR},
}


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Make a recorded voice deeper by stretching it: every sample is played a little slower,
# which lowers the pitch (like playing a record too slowly). factor 0.86 = 14% deeper.
def lower_pitch(wav_path, factor):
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
                lower_pitch(path, voice["pitch"])  # Raju: a deeper voice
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

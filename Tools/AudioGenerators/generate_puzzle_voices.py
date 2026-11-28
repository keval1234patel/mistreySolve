"""
generate_puzzle_voices.py

Creates the suspects' voice lines for a puzzle and saves them straight into the Unity project,
in StarterPuzzles/Resources/<PuzzleFolder>/ (the game loads them from there by name).

It reuses the text-to-speech code and settings in generate_audio.py (in this same folder),
so every puzzle uses the same voices: David for Rohan and Dad (Dad slower), Zira for Meera.

How to use:
    python generate_puzzle_voices.py MuddyFootprints     -> makes one puzzle's voices
    python generate_puzzle_voices.py                     -> makes the voices of every puzzle below

To add a new puzzle: add an entry to PUZZLE_LINES with the same lines as in its C# script.
"""

# os builds file paths, sys reads the command line
import os
import sys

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

# Which voice and speed each suspect uses
SUSPECT_VOICES = {
    "rohan": {"gender": "male", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "meera": {"gender": "female", "rate": generate_audio.NORMAL_SPEECH_RATE},
    "dad": {"gender": "male", "rate": generate_audio.DAD_SPEECH_RATE},
}


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Make every voice file of one puzzle. A file name like "dad_again" uses Dad's voice:
# the part before "_" says whose voice it is.
def make_puzzle_voices(puzzle_folder):
    output_folder = os.path.join(RESOURCES_FOLDER, puzzle_folder)
    os.makedirs(output_folder, exist_ok=True)       # no error if the folder already exists
    generate_audio.OUTPUT_FOLDER = output_folder     # send generate_audio's files here

    for file_name, text in PUZZLE_LINES[puzzle_folder].items():
        suspect = file_name.split("_")[0]  # "dad_again" -> "dad"
        line_info = {"file_name": file_name + ".wav", "text": text, **SUSPECT_VOICES[suspect]}
        try:
            print("Created", generate_audio.generate_dialogue_file(line_info))
        except Exception as error:
            # TTS can fail if no voices are installed or the audio driver has a problem
            print("Error creating", line_info["file_name"], ":", error)


# Make the puzzle named on the command line, or every puzzle if none is named
def main():
    wanted = sys.argv[1:] or list(PUZZLE_LINES)
    for puzzle_folder in wanted:
        if puzzle_folder not in PUZZLE_LINES:
            print("Unknown puzzle:", puzzle_folder, "- choose from", ", ".join(PUZZLE_LINES))
            continue
        make_puzzle_voices(puzzle_folder)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

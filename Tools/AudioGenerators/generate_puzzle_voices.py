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

# Make the three voice files of one puzzle
def make_puzzle_voices(puzzle_folder):
    output_folder = os.path.join(RESOURCES_FOLDER, puzzle_folder)
    os.makedirs(output_folder, exist_ok=True)       # no error if the folder already exists
    generate_audio.OUTPUT_FOLDER = output_folder     # send generate_audio's files here

    for suspect, text in PUZZLE_LINES[puzzle_folder].items():
        line_info = {"file_name": suspect + ".wav", "text": text, **SUSPECT_VOICES[suspect]}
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

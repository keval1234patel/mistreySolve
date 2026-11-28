"""
generate_audio.py

Creates the voice lines and sound effects for the game:
  - rohan.wav, meera.wav, dad.wav  -> spoken with pyttsx3 (text-to-speech), for puzzle 1 "The Missing Cake"
  - clue_found.wav                 -> a short "ding" tone built with wave + math (no TTS)

The voices are saved into Assets/StarterPuzzles/Resources/MissingCake/ and the ding into
Assets/Common/Audio/ of the Unity project (the folders the game loads them from).
"""

# os lets us build file paths and create folders
import os

# math gives us sin() and pi to build the ding sound wave
import math

# struct packs numbers into raw bytes that the .wav format understands
import struct

# wave reads and writes .wav audio files
import wave

# pyttsx3 is an offline text-to-speech engine (uses Windows SAPI5 voices on Windows)
import pyttsx3


# ---------------------------------------------------------------------------
# Settings (named constants instead of "magic numbers")
# ---------------------------------------------------------------------------

# The Unity project folder: this script lives in <project>/Tools/AudioGenerators,
# so the project is two folders up. Using a relative path means the script works on any computer.
PROJECT_FOLDER = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))

# Where puzzle 1's voice lines go (generate_puzzle_voices.py changes this for other puzzles)
OUTPUT_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "StarterPuzzles", "Resources", "MissingCake")

# Where the "clue found" ding goes (shared by every puzzle)
DING_OUTPUT_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "Common", "Audio")

# Normal speaking speed (words per minute) for Rohan and Meera
NORMAL_SPEECH_RATE = 175

# Slower speaking speed for Dad, so he sounds calmer / older
DAD_SPEECH_RATE = 135

# Each character: output file name, line of dialogue, wanted voice gender, speed
DIALOGUE_LINES = [
    {
        "file_name": "rohan.wav",
        "text": "I was outside playing cricket. Look, my shirt is still clean!",
        "gender": "male",
        "rate": NORMAL_SPEECH_RATE,
    },
    {
        "file_name": "meera.wav",
        "text": "It wasn't me! I was reading my book the whole time.",
        "gender": "female",
        "rate": NORMAL_SPEECH_RATE,
    },
    {
        "file_name": "dad.wav",
        "text": "I only made coffee. I don't even like chocolate.",
        "gender": "male",
        "rate": DAD_SPEECH_RATE,
    },
]

# Names of common Windows/macOS voices, used to guess gender when the
# voice object does not report a gender itself
KNOWN_FEMALE_VOICE_NAMES = ["zira", "hazel", "susan", "heera", "samantha", "victoria", "female"]
KNOWN_MALE_VOICE_NAMES = ["david", "mark", "george", "ravi", "alex", "daniel", "male"]

# --- Ding sound settings ---

# Name of the ding sound file
DING_FILE_NAME = "clue_found.wav"

# Length of the ding in seconds
DING_DURATION_SECONDS = 0.3

# Samples per second (44.1 kHz = CD quality, works well in Unity)
SAMPLE_RATE = 44100

# Main pitch of the ding in Hz (A6, a bright bell-like note)
DING_FREQUENCY_HZ = 1760.0

# A quieter overtone one octave higher makes it sound more like a bell
DING_OVERTONE_FREQUENCY_HZ = 3520.0

# How loud the overtone is compared to the main tone (0..1)
DING_OVERTONE_VOLUME = 0.3

# How fast the ding fades out (bigger = shorter ring)
DING_DECAY_SPEED = 12.0

# Overall loudness (0..1). Kept below 1 so the sound never clips/distorts
DING_MASTER_VOLUME = 0.8

# Largest value a 16-bit audio sample can hold
MAX_16BIT_SAMPLE = 32767

# 16-bit audio = 2 bytes per sample
BYTES_PER_SAMPLE = 2

# Mono audio = 1 channel
MONO_CHANNELS = 1


# ---------------------------------------------------------------------------
# Helper functions
# ---------------------------------------------------------------------------

# Make sure the output folders exist; create them (and parents) if they are missing
def create_output_folder():
    os.makedirs(OUTPUT_FOLDER, exist_ok=True)       # exist_ok=True: no error if it already exists
    os.makedirs(DING_OUTPUT_FOLDER, exist_ok=True)


# Decide whether a pyttsx3 voice is "male" or "female".
# Returns "male", "female", or None if we cannot tell.
def detect_voice_gender(voice):
    # Some engines report gender directly (e.g. "Female" / "VoiceGenderFemale")
    reported_gender = (voice.gender or "").lower() if hasattr(voice, "gender") else ""
    if "female" in reported_gender:
        return "female"
    if "male" in reported_gender:
        return "male"

    # Otherwise guess from the voice's name / id (e.g. "Microsoft Zira Desktop")
    voice_label = f"{voice.name} {voice.id}".lower()
    if any(name in voice_label for name in KNOWN_FEMALE_VOICE_NAMES):
        return "female"
    if any(name in voice_label for name in KNOWN_MALE_VOICE_NAMES):
        return "male"

    # We could not work out the gender
    return None


# Find the id of an installed voice that matches the wanted gender.
# Falls back to the first installed voice if no match is found.
def find_voice_id(engine, wanted_gender):
    # Ask the TTS engine for every voice installed on this computer
    installed_voices = engine.getProperty("voices")

    # Return the first voice whose gender matches what we want
    for voice in installed_voices:
        if detect_voice_gender(voice) == wanted_gender:
            return voice.id

    # No match: warn the user and use the default (first) voice instead
    print(f"  Warning: no {wanted_gender} voice found, using default voice.")
    return installed_voices[0].id if installed_voices else None


# Speak one line of dialogue into a .wav file using the given voice and speed.
# Returns the full path of the created file.
def generate_dialogue_file(line_info):
    # Full path where this character's .wav will be saved
    output_path = os.path.join(OUTPUT_FOLDER, line_info["file_name"])

    # A fresh engine per line avoids a known pyttsx3 bug where the
    # second runAndWait() call hangs or produces empty files on Windows
    engine = pyttsx3.init()

    # Pick a voice that matches the character's gender
    voice_id = find_voice_id(engine, line_info["gender"])
    if voice_id:
        engine.setProperty("voice", voice_id)

    # Set the speaking speed (words per minute)
    engine.setProperty("rate", line_info["rate"])

    # Queue the text to be saved to file, then actually run the engine
    engine.save_to_file(line_info["text"], output_path)
    engine.runAndWait()

    # Shut the engine down cleanly before the next character
    engine.stop()

    return output_path


# Build the list of 16-bit sample values for a short bell-like "ding"
def build_ding_samples():
    # Total number of samples needed for the requested duration
    total_samples = int(SAMPLE_RATE * DING_DURATION_SECONDS)

    # Will hold every sample value (whole numbers from -32767 to 32767)
    samples = []

    for sample_index in range(total_samples):
        # Time in seconds of this sample
        time_seconds = sample_index / SAMPLE_RATE

        # Main sine-wave tone
        main_tone = math.sin(2 * math.pi * DING_FREQUENCY_HZ * time_seconds)

        # Quieter higher overtone for a bell-like character
        overtone = DING_OVERTONE_VOLUME * math.sin(2 * math.pi * DING_OVERTONE_FREQUENCY_HZ * time_seconds)

        # Exponential fade-out so the ding rings and dies away naturally
        fade = math.exp(-DING_DECAY_SPEED * time_seconds)

        # Combine tones, normalise (main + overtone can reach 1.3), apply fade and volume
        mixed_value = (main_tone + overtone) / (1 + DING_OVERTONE_VOLUME) * fade * DING_MASTER_VOLUME

        # Convert from -1..1 range to 16-bit integer range
        samples.append(int(mixed_value * MAX_16BIT_SAMPLE))

    return samples


# Write the ding samples into a mono 16-bit .wav file. Returns the file path.
def generate_ding_file():
    # Full path for the ding sound
    output_path = os.path.join(DING_OUTPUT_FOLDER, DING_FILE_NAME)

    # Create the raw sample values
    samples = build_ding_samples()

    # "<h" = little-endian signed 16-bit integer, which is what .wav expects
    raw_audio_bytes = b"".join(struct.pack("<h", value) for value in samples)

    # Open a new .wav file and describe its format before writing the audio
    with wave.open(output_path, "wb") as wav_file:
        wav_file.setnchannels(MONO_CHANNELS)      # mono
        wav_file.setsampwidth(BYTES_PER_SAMPLE)   # 16-bit
        wav_file.setframerate(SAMPLE_RATE)        # 44.1 kHz
        wav_file.writeframes(raw_audio_bytes)     # the actual sound data

    return output_path


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Run every step and print a summary of the files that were created
def main():
    # Make sure the output folders exist before saving anything
    create_output_folder()

    # Keeps track of every file we successfully create
    created_files = []

    # 1) Create one voice file per character
    for line_info in DIALOGUE_LINES:
        print(f"Generating {line_info['file_name']} ...")
        try:
            created_files.append(generate_dialogue_file(line_info))
        except Exception as error:
            # TTS can fail if no voices are installed or the audio driver errors out
            print(f"  Error creating {line_info['file_name']}: {error}")

    # 2) Create the "ding" sound effect (pure Python, no TTS)
    print(f"Generating {DING_FILE_NAME} ...")
    try:
        created_files.append(generate_ding_file())
    except OSError as error:
        # Writing can fail if the folder is read-only or the file is open in another program
        print(f"  Error creating {DING_FILE_NAME}: {error}")

    # 3) Print the final list of created files
    print("\nCreated files:")
    for file_path in created_files:
        print(f"  - {file_path}")


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

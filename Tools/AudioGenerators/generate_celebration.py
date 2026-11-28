"""
generate_celebration.py

Creates puzzle_solved.wav: a 2-second celebration sound played when the player solves a puzzle.
It mixes three parts, all built with maths (no recordings needed):
  1. A happy rising fanfare (C - E - G - high C, then the full chord rings out)
  2. Two firework "whistles" that shoot up and then go BANG
  3. Lots of firecracker pops and crackles

The file is saved straight into the Unity project's shared audio folder (Assets/Common/Audio).
"""

# os builds file paths and creates folders
import os

# wave writes .wav audio files
import wave

# numpy works on the whole sound at once (much faster than a Python loop over every sample)
import numpy as np


# ---------------------------------------------------------------------------
# Settings (named constants instead of "magic numbers")
# ---------------------------------------------------------------------------

# The Unity project folder: this script lives in <project>/Tools/AudioGenerators,
# so the project is two folders up. Using a relative path means the script works on any computer.
PROJECT_FOLDER = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))

# Where the finished sound goes (shared by every puzzle)
OUTPUT_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "Common", "Audio")
OUTPUT_FILE_NAME = "puzzle_solved.wav"

# Samples per second (44.1 kHz = CD quality, works well in Unity)
SAMPLE_RATE = 44100

# Total length of the sound in seconds
DURATION_SECONDS = 2.0

# Same "random" crackers every time the script runs, so the sound does not change
RANDOM_SEED = 7

# --- Fanfare ---
# Notes of the rising tune in Hz: C5, E5, G5, C6
FANFARE_NOTES_HZ = [523.25, 659.25, 783.99, 1046.50]
# Time between one note and the next (seconds)
FANFARE_NOTE_GAP = 0.11
# How long each short note of the tune lasts (seconds)
FANFARE_NOTE_LENGTH = 0.18
# When the final chord starts (right after the last note of the tune)
FANFARE_CHORD_START = FANFARE_NOTE_GAP * len(FANFARE_NOTES_HZ)
# How fast the final chord fades away (bigger = shorter)
FANFARE_CHORD_DECAY = 1.6
# Loudness of the fanfare compared to the other parts (0..1)
FANFARE_VOLUME = 0.45

# --- Firework whistles ---
# Each whistle: start time, how long it rises (seconds), start pitch and end pitch (Hz)
WHISTLES = [
    (0.05, 0.35, 900.0, 2600.0),
    (0.55, 0.30, 1100.0, 3000.0),
]
WHISTLE_VOLUME = 0.12

# --- Bangs and crackers ---
# A big bang at the top of each whistle
BANG_VOLUME = 0.9
BANG_LENGTH = 0.25           # seconds the bang's noise lasts
BANG_DECAY = 25.0            # how fast a bang dies away
# Small firecracker pops scattered over the sound
CRACKER_COUNT = 22
CRACKER_FIRST_TIME = 0.35    # no pops before this time (seconds)
CRACKER_LAST_TIME = 1.75     # no pops after this time (seconds)
CRACKER_LENGTH = 0.04        # seconds each pop lasts
CRACKER_DECAY = 120.0        # pops are very short and sharp
CRACKER_MIN_VOLUME = 0.25
CRACKER_MAX_VOLUME = 0.6
# Fizzy crackle (tiny random clicks) after each bang, like sparkles falling
CRACKLE_LENGTH = 0.45        # seconds of crackle after a bang
CRACKLE_CLICKS_PER_SECOND = 260
CRACKLE_VOLUME = 0.35

# --- Final mix ---
FADE_OUT_SECONDS = 0.15      # smooth fade at the very end so it does not click
PEAK_VOLUME = 0.9            # loudest point after mixing (kept below 1 so it never distorts)
MAX_16BIT_SAMPLE = 32767     # largest value a 16-bit audio sample can hold
BYTES_PER_SAMPLE = 2         # 16-bit audio = 2 bytes per sample
MONO_CHANNELS = 1            # one channel (Unity plays it in the middle)


# ---------------------------------------------------------------------------
# Helper functions
# ---------------------------------------------------------------------------

# Time in seconds of every sample in the sound: [0, 1/44100, 2/44100, ...]
def make_time_axis():
    return np.arange(int(SAMPLE_RATE * DURATION_SECONDS)) / SAMPLE_RATE


# Turn a time in seconds into a sample position, clamped so it stays inside the sound
def to_sample(seconds, total_samples):
    return max(0, min(total_samples, int(seconds * SAMPLE_RATE)))


# A bright, brass-like tone: the main note plus a few quieter harmonics (higher copies of it)
def brassy_tone(frequency, time):
    return (np.sin(2 * np.pi * frequency * time)
            + 0.5 * np.sin(2 * np.pi * frequency * 2 * time)
            + 0.25 * np.sin(2 * np.pi * frequency * 3 * time)
            + 0.12 * np.sin(2 * np.pi * frequency * 4 * time)) / 1.87  # divide so it stays within -1..1


# Part 1: the rising fanfare tune and its final ringing chord
def build_fanfare(time):
    sound = np.zeros_like(time)
    total = len(time)

    # The short notes of the tune, one after another
    for index, frequency in enumerate(FANFARE_NOTES_HZ):
        start = to_sample(index * FANFARE_NOTE_GAP, total)
        end = to_sample(index * FANFARE_NOTE_GAP + FANFARE_NOTE_LENGTH, total)
        local_time = time[start:end] - time[start]
        # Quick attack, then a gentle fade, so each note sounds "plucked" and clear
        envelope = np.minimum(1.0, local_time / 0.01) * np.exp(-6.0 * local_time)
        sound[start:end] += brassy_tone(frequency, local_time) * envelope

    # The final chord: all four notes together, slowly fading out
    start = to_sample(FANFARE_CHORD_START, total)
    local_time = time[start:] - time[start]
    envelope = np.minimum(1.0, local_time / 0.02) * np.exp(-FANFARE_CHORD_DECAY * local_time)
    chord = sum(brassy_tone(frequency, local_time) for frequency in FANFARE_NOTES_HZ) / len(FANFARE_NOTES_HZ)
    sound[start:] += chord * envelope

    return sound * FANFARE_VOLUME


# Part 2: firework whistles that rise in pitch. Returns the sound and the time each one ends (where it bangs).
def build_whistles(time):
    sound = np.zeros_like(time)
    total = len(time)
    bang_times = []

    for start_time, rise_time, start_hz, end_hz in WHISTLES:
        start = to_sample(start_time, total)
        end = to_sample(start_time + rise_time, total)
        local_time = time[start:end] - time[start]
        # Pitch slides smoothly from start_hz to end_hz; the phase is the running total of the pitch
        frequency = start_hz + (end_hz - start_hz) * (local_time / rise_time)
        phase = 2 * np.pi * np.cumsum(frequency) / SAMPLE_RATE
        # Gets a little louder as it rises
        envelope = 0.3 + 0.7 * (local_time / rise_time)
        sound[start:end] += np.sin(phase) * envelope
        bang_times.append(start_time + rise_time)

    return sound * WHISTLE_VOLUME, bang_times


# One burst of noise that dies away quickly (the "crack" of a firework or cracker)
def add_noise_burst(sound, rng, at_time, length, decay, volume):
    total = len(sound)
    start = to_sample(at_time, total)
    end = to_sample(at_time + length, total)
    local_time = np.arange(end - start) / SAMPLE_RATE
    noise = rng.uniform(-1.0, 1.0, end - start)
    sound[start:end] += noise * np.exp(-decay * local_time) * volume


# Fizzy crackle: lots of tiny single-sample clicks that get fewer and quieter over time
def add_crackle(sound, rng, at_time):
    total = len(sound)
    click_count = int(CRACKLE_CLICKS_PER_SECOND * CRACKLE_LENGTH)
    for _ in range(click_count):
        # Clicks are bunched near the bang and thin out later
        delay = CRACKLE_LENGTH * rng.random() ** 2
        position = to_sample(at_time + delay, total)
        if position < total:
            fade = 1.0 - delay / CRACKLE_LENGTH
            sound[position] += rng.choice([-1.0, 1.0]) * CRACKLE_VOLUME * fade


# Part 3: the big bangs (at the top of each whistle), random cracker pops, and crackles
def build_crackers(time, bang_times, rng):
    sound = np.zeros_like(time)

    # A big bang and a shower of crackle at the top of each whistle
    for bang_time in bang_times:
        add_noise_burst(sound, rng, bang_time, BANG_LENGTH, BANG_DECAY, BANG_VOLUME)
        add_crackle(sound, rng, bang_time)

    # Small firecracker pops at random times, each with its own loudness
    for _ in range(CRACKER_COUNT):
        pop_time = rng.uniform(CRACKER_FIRST_TIME, CRACKER_LAST_TIME)
        volume = rng.uniform(CRACKER_MIN_VOLUME, CRACKER_MAX_VOLUME)
        add_noise_burst(sound, rng, pop_time, CRACKER_LENGTH, CRACKER_DECAY, volume)

    return sound


# Mix all parts, make the loudest point PEAK_VOLUME, and fade the very end
def mix_and_finish(parts, time):
    mixed = sum(parts)
    mixed = mixed / np.max(np.abs(mixed)) * PEAK_VOLUME

    # Linear fade-out over the last FADE_OUT_SECONDS
    fade_start = DURATION_SECONDS - FADE_OUT_SECONDS
    fade = np.clip((DURATION_SECONDS - time) / FADE_OUT_SECONDS, 0.0, 1.0)
    mixed = np.where(time > fade_start, mixed * fade, mixed)
    return mixed


# Save the sound as a mono 16-bit .wav file. Returns the file path.
def save_wav(sound):
    os.makedirs(OUTPUT_FOLDER, exist_ok=True)  # no error if the folder already exists
    output_path = os.path.join(OUTPUT_FOLDER, OUTPUT_FILE_NAME)
    samples = (sound * MAX_16BIT_SAMPLE).astype("<i2")  # "<i2" = little-endian 16-bit, what .wav expects
    with wave.open(output_path, "wb") as wav_file:
        wav_file.setnchannels(MONO_CHANNELS)
        wav_file.setsampwidth(BYTES_PER_SAMPLE)
        wav_file.setframerate(SAMPLE_RATE)
        wav_file.writeframes(samples.tobytes())
    return output_path


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Build every part, mix them and save the file
def main():
    rng = np.random.default_rng(RANDOM_SEED)  # random numbers for the noise and cracker times
    time = make_time_axis()

    fanfare = build_fanfare(time)
    whistles, bang_times = build_whistles(time)
    crackers = build_crackers(time, bang_times, rng)

    sound = mix_and_finish([fanfare, whistles, crackers], time)
    try:
        print("Created", save_wav(sound))
    except OSError as error:
        # Saving can fail if the folder is read-only or the file is open in another program
        print("Error saving the sound:", error)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

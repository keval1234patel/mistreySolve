"""
generate_celebration.py

Creates puzzle_solved.wav: the celebration sound played when the player solves a puzzle.
Everything is built with maths (no recordings needed), in STEREO so the fireworks come from
the left and the right:
  1. A happy rising fanfare (C - E - G - high C, then a full chord), soft brass with a little vibrato
  2. Firework rockets: a rising whistle and "whoosh", then a deep BOOM with a sharp crack
  3. A shower of tiny sparkle crackles falling after each bang
  4. A string of firecracker pops (like a "ladi") going off quickly one after another
  5. A short open-air echo on the fireworks, so they sound outdoors and not like static

Only numpy is needed. The file is saved straight into the Unity project's shared audio folder
(Assets/Common/Audio). Run:  python generate_celebration.py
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
DURATION_SECONDS = 2.6

# Same "random" crackers every time the script runs, so the sound does not change
RANDOM_SEED = 7

# --- Fanfare ---
# Notes of the rising tune in Hz: C5, E5, G5, C6
FANFARE_NOTES_HZ = [523.25, 659.25, 783.99, 1046.50]
# The final chord: the tune's notes plus a low C4 underneath for a fuller sound
CHORD_NOTES_HZ = [261.63] + FANFARE_NOTES_HZ
FANFARE_NOTE_GAP = 0.11        # time between one note and the next (seconds)
FANFARE_NOTE_LENGTH = 0.2      # how long each short note of the tune lasts (seconds)
FANFARE_CHORD_START = FANFARE_NOTE_GAP * len(FANFARE_NOTES_HZ)  # right after the last note
FANFARE_CHORD_DECAY = 1.3      # how fast the final chord fades away (bigger = shorter)
FANFARE_ATTACK = 0.018         # seconds for a note to swell in (soft, like a real horn)
BRASS_HARMONICS = 8            # how many overtones make the brass sound
VIBRATO_HZ = 5.5               # speed of the gentle wobble on the chord
VIBRATO_DEPTH = 0.004          # size of the wobble (0.4% of the pitch)
DETUNE = 0.0025                # left and right are tuned a tiny bit apart, so the chord sounds wide
FANFARE_VOLUME = 0.5

# --- Firework rockets ---
# Each rocket: launch time, rise time (seconds), whistle start and end pitch (Hz), pan (-1 left .. +1 right)
ROCKETS = [
    (0.02, 0.38, 900.0, 2400.0, -0.6),
    (0.40, 0.32, 1100.0, 2900.0, 0.6),
    (0.78, 0.30, 1000.0, 2700.0, 0.0),
]
WHISTLE_VOLUME = 0.07          # the whistle is quiet: it is the bang that matters
WHOOSH_VOLUME = 0.10           # the airy "fsssh" of the rocket going up

# --- Bangs ---
BOOM_START_HZ = 110.0          # the deep thump starts here and drops...
BOOM_END_HZ = 42.0             # ...to here
BOOM_DECAY = 9.0               # how fast the thump dies away
BOOM_LENGTH = 0.6              # seconds
BOOM_VOLUME = 0.8
CRACK_DECAY = 22.0             # the sharp "crack" on top of the boom
CRACK_LENGTH = 0.35
CRACK_VOLUME = 0.55
CRACK_CUTOFF_HZ = 4500.0       # take the harsh hiss off the crack (above this it is softened)

# --- Sparkle crackle after each bang ---
SPARKLES_PER_BANG = 90         # how many tiny crackles fall after each bang
SPARKLE_SPREAD = 0.9           # seconds over which they fall
SPARKLE_LENGTH = 0.006         # each crackle lasts a few milliseconds
SPARKLE_VOLUME = 0.22
SPARKLE_LOW_HZ = 2000.0        # crackles are bright, but not hissy
SPARKLE_HIGH_HZ = 9000.0

# --- Firecracker string (ladi) ---
LADI_START = 0.55              # when the string of crackers starts (seconds)
LADI_END = 1.85                # when it stops
LADI_MIN_GAP = 0.035           # shortest time between two pops
LADI_MAX_GAP = 0.11            # longest time between two pops
POP_LENGTH = 0.05              # each pop lasts this long (seconds)
POP_DECAY = 70.0               # pops are short and snappy
POP_LOW_HZ = 700.0             # the "pop" colour: between these pitches
POP_HIGH_HZ = 3500.0
POP_THUMP_HZ = 160.0           # a tiny low thump under each pop gives it body
POP_MIN_VOLUME = 0.25
POP_MAX_VOLUME = 0.55

# --- Open-air echo (reverb) on the fireworks ---
REVERB_SECONDS = 0.9           # how long the echo rings
REVERB_DECAY = 6.0             # how fast it fades
REVERB_CUTOFF_HZ = 5000.0      # the echo is a bit darker than the bang, like in real life
REVERB_MIX = 0.35              # how much echo is added
FANFARE_REVERB_MIX = 0.12      # a little echo on the fanfare too, so it sits in the same place

# --- Final mix ---
FIREWORKS_LEVEL = 0.75         # fireworks compared to the fanfare (so the tune is always heard)
FADE_OUT_SECONDS = 0.25        # smooth fade at the very end so it does not click
PEAK_VOLUME = 0.89             # loudest point after mixing (about -1 dB, so it never distorts)
MAX_16BIT_SAMPLE = 32767       # largest value a 16-bit audio sample can hold
BYTES_PER_SAMPLE = 2           # 16-bit audio = 2 bytes per sample
STEREO_CHANNELS = 2            # left and right


# ---------------------------------------------------------------------------
# Helper functions
# ---------------------------------------------------------------------------

# Time in seconds of every sample in the sound: [0, 1/44100, 2/44100, ...]
def make_time_axis():
    return np.arange(int(SAMPLE_RATE * DURATION_SECONDS)) / SAMPLE_RATE


# Turn a time in seconds into a sample position, clamped so it stays inside the sound
def to_sample(seconds, total_samples):
    return max(0, min(total_samples, int(seconds * SAMPLE_RATE)))


# Keep only the pitches between low_hz and high_hz (a "band-pass" filter), using the FFT.
# low_hz = 0 keeps everything below high_hz (a "low-pass" filter).
def band_pass(signal, low_hz, high_hz):
    spectrum = np.fft.rfft(signal)
    frequencies = np.fft.rfftfreq(len(signal), 1.0 / SAMPLE_RATE)
    # A soft edge (instead of a hard cut) so the filter does not ring
    keep = np.clip((frequencies - low_hz * 0.7) / (low_hz * 0.3 + 1e-9), 0.0, 1.0) if low_hz > 0 else np.ones_like(frequencies)
    keep *= np.clip((high_hz * 1.3 - frequencies) / (high_hz * 0.3), 0.0, 1.0)
    return np.fft.irfft(spectrum * keep, n=len(signal))


# Put a mono sound at a place between left (-1) and right (+1), keeping the loudness even
def pan(mono, position):
    angle = (position + 1.0) * np.pi / 4.0      # -1..+1  ->  0..90 degrees
    return np.stack([mono * np.cos(angle), mono * np.sin(angle)])


# Add a short sound (stereo, shape [2, n]) into the big stereo sound at a time in seconds
def add_at(target, piece, at_time):
    start = to_sample(at_time, target.shape[1])
    end = min(target.shape[1], start + piece.shape[1])
    if end > start:
        target[:, start:end] += piece[:, :end - start]


# A warm brass note: overtones that get quieter as they go up (like a trumpet or horn).
# 'frequency' can be a single number or an array (for vibrato).
def brass_tone(frequency, time):
    phase = 2 * np.pi * np.cumsum(np.broadcast_to(frequency, time.shape)) / SAMPLE_RATE
    tone = np.zeros_like(time)
    for harmonic in range(1, BRASS_HARMONICS + 1):
        tone += np.sin(harmonic * phase) / (harmonic ** 1.3)
    return tone / 2.0  # keep it roughly within -1..1


# ---------------------------------------------------------------------------
# The parts of the sound
# ---------------------------------------------------------------------------

# Part 1: the rising fanfare tune and its final ringing chord (stereo)
def build_fanfare(time):
    total = len(time)
    sound = np.zeros((2, total))

    # The short notes of the tune, one after another, in the middle
    for index, frequency in enumerate(FANFARE_NOTES_HZ):
        start = to_sample(index * FANFARE_NOTE_GAP, total)
        end = to_sample(index * FANFARE_NOTE_GAP + FANFARE_NOTE_LENGTH, total)
        local_time = time[start:end] - time[start]
        # Soft swell in, then a gentle fade, so each note sounds blown rather than beeped
        envelope = np.minimum(1.0, local_time / FANFARE_ATTACK) * np.exp(-5.0 * local_time)
        note = brass_tone(frequency, local_time) * envelope
        sound[:, start:end] += note

    # The final chord: all notes together with a gentle vibrato, slowly fading out.
    # Left and right are tuned a hair apart, which makes the chord sound wide and rich.
    start = to_sample(FANFARE_CHORD_START, total)
    local_time = time[start:] - time[start]
    envelope = np.minimum(1.0, local_time / (FANFARE_ATTACK * 2)) * np.exp(-FANFARE_CHORD_DECAY * local_time)
    wobble = 1.0 + VIBRATO_DEPTH * np.sin(2 * np.pi * VIBRATO_HZ * local_time) * np.minimum(1.0, local_time / 0.3)
    for side, detune in ((0, 1.0 - DETUNE), (1, 1.0 + DETUNE)):
        chord = sum(brass_tone(f * detune * wobble, local_time) for f in CHORD_NOTES_HZ) / len(CHORD_NOTES_HZ)
        sound[side, start:] += chord * envelope * 1.4

    return sound * FANFARE_VOLUME


# Part 2: one rocket going up: a rising whistle plus an airy whoosh. Returns stereo [2, n].
def build_rocket(rng, rise_time, start_hz, end_hz, position):
    samples = int(rise_time * SAMPLE_RATE)
    local_time = np.arange(samples) / SAMPLE_RATE
    progress = local_time / rise_time
    # Whistle: the pitch slides up; the phase is the running total of the pitch
    frequency = start_hz + (end_hz - start_hz) * progress
    whistle = np.sin(2 * np.pi * np.cumsum(frequency) / SAMPLE_RATE) * (0.3 + 0.7 * progress) * WHISTLE_VOLUME
    # Whoosh: soft noise that gets brighter and louder as the rocket climbs
    whoosh = band_pass(rng.uniform(-1, 1, samples), 1500.0, 7000.0) * progress ** 1.5 * WHOOSH_VOLUME
    fade_in = np.minimum(1.0, local_time / 0.03)
    return pan((whistle + whoosh) * fade_in, position)


# Part 3: one firework bang: a deep falling BOOM, a sharp crack, and a shower of sparkles. Stereo [2, n].
def build_bang(rng, position):
    samples = int(max(BOOM_LENGTH, SPARKLE_SPREAD + 0.05) * SAMPLE_RATE)
    local_time = np.arange(samples) / SAMPLE_RATE

    # Boom: a low tone whose pitch falls quickly, like the thump you feel in your chest
    boom_frequency = BOOM_END_HZ + (BOOM_START_HZ - BOOM_END_HZ) * np.exp(-12.0 * local_time)
    boom = np.sin(2 * np.pi * np.cumsum(boom_frequency) / SAMPLE_RATE)
    boom *= np.minimum(1.0, local_time / 0.003) * np.exp(-BOOM_DECAY * local_time) * BOOM_VOLUME

    # Crack: noise with the harsh top taken off, very fast attack, quick decay
    crack = band_pass(rng.uniform(-1, 1, samples), 0.0, CRACK_CUTOFF_HZ)
    crack *= np.minimum(1.0, local_time / 0.001) * np.exp(-CRACK_DECAY * local_time) * CRACK_VOLUME

    stereo = pan(boom + crack, position)

    # Sparkles: many tiny bright crackles, bunched just after the bang and thinning out,
    # each at its own spot around the bang so the shower spreads out
    sparkle_samples = int(SPARKLE_LENGTH * SAMPLE_RATE)
    sparkle_time = np.arange(sparkle_samples) / SAMPLE_RATE
    for _ in range(SPARKLES_PER_BANG):
        delay = 0.04 + SPARKLE_SPREAD * rng.random() ** 1.8
        loudness = SPARKLE_VOLUME * (1.0 - delay / (SPARKLE_SPREAD + 0.05)) * rng.uniform(0.4, 1.0)
        crackle = band_pass(rng.uniform(-1, 1, sparkle_samples), SPARKLE_LOW_HZ, SPARKLE_HIGH_HZ)
        crackle *= np.exp(-900.0 * sparkle_time) * loudness
        spot = np.clip(position + rng.uniform(-0.6, 0.6), -1.0, 1.0)
        add_at(stereo, pan(crackle, spot), delay)

    return stereo


# Part 4: a string of firecracker pops going off quickly, all across the stereo field
def build_ladi(rng, total):
    sound = np.zeros((2, total))
    pop_samples = int(POP_LENGTH * SAMPLE_RATE)
    pop_time = np.arange(pop_samples) / SAMPLE_RATE

    at_time = LADI_START
    while at_time < LADI_END:
        # Each pop: a snappy burst of noise in the "pop" pitch range, plus a tiny low thump for body
        snap = band_pass(rng.uniform(-1, 1, pop_samples), POP_LOW_HZ, POP_HIGH_HZ)
        thump = np.sin(2 * np.pi * POP_THUMP_HZ * rng.uniform(0.8, 1.25) * pop_time) * 0.6
        pop = (snap + thump) * np.minimum(1.0, pop_time / 0.0008) * np.exp(-POP_DECAY * pop_time)
        # The string gets a little quieter towards its end, like the last crackers fizzling out
        fizzle = 1.0 - 0.5 * (at_time - LADI_START) / (LADI_END - LADI_START)
        pop *= rng.uniform(POP_MIN_VOLUME, POP_MAX_VOLUME) * fizzle
        add_at(sound, pan(pop, rng.uniform(-0.8, 0.8)), at_time)
        at_time += rng.uniform(LADI_MIN_GAP, LADI_MAX_GAP)

    return sound


# The open-air echo: a fading cloud of soft noise. Mixing a sound through it (convolution)
# gives that "outdoors" ring after each bang. Left and right get different echoes, for width.
def build_reverb(rng):
    samples = int(REVERB_SECONDS * SAMPLE_RATE)
    local_time = np.arange(samples) / SAMPLE_RATE
    echo = np.zeros((2, samples))
    for side in range(2):
        cloud = band_pass(rng.uniform(-1, 1, samples), 0.0, REVERB_CUTOFF_HZ)
        echo[side] = cloud * np.exp(-REVERB_DECAY * local_time) * np.minimum(1.0, local_time / 0.01)
        echo[side] /= np.sqrt(np.sum(echo[side] ** 2))  # same loudness as the dry sound
    return echo


# Run a stereo sound through the echo (fast convolution with the FFT)
def apply_reverb(sound, echo, mix):
    total = sound.shape[1]
    size = total + echo.shape[1]
    wet = np.zeros_like(sound)
    for side in range(2):
        wet[side] = np.fft.irfft(np.fft.rfft(sound[side], size) * np.fft.rfft(echo[side], size), size)[:total]
    return sound + wet * mix


# Mix the fanfare and the fireworks, level it out, and fade the very end
def mix_and_finish(fanfare, fireworks, time):
    mixed = fanfare + fireworks * FIREWORKS_LEVEL

    # Gentle limiter: loud peaks (the booms) are rounded off instead of pushing everything else down,
    # so the fanfare stays clearly audible
    mixed = np.tanh(mixed * 1.4) / np.tanh(1.4)
    mixed = mixed / np.max(np.abs(mixed)) * PEAK_VOLUME

    # Smooth fade-out over the last FADE_OUT_SECONDS
    fade = np.clip((DURATION_SECONDS - time) / FADE_OUT_SECONDS, 0.0, 1.0)
    return mixed * fade


# Save the sound as a stereo 16-bit .wav file. Returns the file path.
def save_wav(sound):
    os.makedirs(OUTPUT_FOLDER, exist_ok=True)  # no error if the folder already exists
    output_path = os.path.join(OUTPUT_FOLDER, OUTPUT_FILE_NAME)
    # .wav stores stereo as left, right, left, right... ("<i2" = little-endian 16-bit)
    samples = (sound.T * MAX_16BIT_SAMPLE).astype("<i2")
    with wave.open(output_path, "wb") as wav_file:
        wav_file.setnchannels(STEREO_CHANNELS)
        wav_file.setsampwidth(BYTES_PER_SAMPLE)
        wav_file.setframerate(SAMPLE_RATE)
        wav_file.writeframes(samples.tobytes())
    return output_path


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

# Build every part, mix them and save the file
def main():
    rng = np.random.default_rng(RANDOM_SEED)  # random numbers for the noise, timings and positions
    time = make_time_axis()
    total = len(time)

    fanfare = build_fanfare(time)

    # Fireworks: each rocket rises, then bangs with sparkles; the cracker string pops in between
    fireworks = np.zeros((2, total))
    for launch, rise_time, start_hz, end_hz, position in ROCKETS:
        add_at(fireworks, build_rocket(rng, rise_time, start_hz, end_hz, position), launch)
        add_at(fireworks, build_bang(rng, position), launch + rise_time)
    fireworks += build_ladi(rng, total)

    # The echo makes the fireworks sound outdoors; a touch of it on the fanfare puts it in the same place
    echo = build_reverb(rng)
    fireworks = apply_reverb(fireworks, echo, REVERB_MIX)
    fanfare = apply_reverb(fanfare, echo, FANFARE_REVERB_MIX)

    sound = mix_and_finish(fanfare, fireworks, time)
    try:
        print("Created", save_wav(sound))
    except OSError as error:
        # Saving can fail if the folder is read-only or the file is open in another program
        print("Error saving the sound:", error)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

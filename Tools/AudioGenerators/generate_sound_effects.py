"""
generate_sound_effects.py

Makes the short, looping sound effects for the "Sound Detective" games and saves them in the Unity project,
in Assets/Common/Resources/Sounds/Effects/ (the game loads them by name, e.g. "Sounds/Effects/tick").
Every sound is made from simple waves (no recordings), so it can be changed here and made again:
    ring   - an old-style phone: "brring-brring", then a pause
    drip   - a tap dripping: "plip... plip..."
    tick   - an alarm clock: "tick, tock, tick, tock"
    squeak - a squeaky toy duck: "squee-squee", then a pause
    croak  - a frog: "rib-bit", then a pause

How to use:
    python generate_sound_effects.py          -> makes all of them
    python generate_sound_effects.py tick     -> makes just one
"""

# os builds file paths, sys reads the command line, wave writes .wav files
import os
import sys
import wave

# numpy makes the sound waves
import numpy as np

# ---------------------------------------------------------------------------
# Settings
# ---------------------------------------------------------------------------

SAMPLE_RATE = 22050          # samples per second (the same as the voices)
VOLUME = 0.8                 # how loud, from 0 to 1 (leaves room so nothing crackles)

# The Unity project is two folders up from this script
PROJECT_FOLDER = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
OUTPUT_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "Common", "Resources", "Sounds", "Effects")


# ---------------------------------------------------------------------------
# Small helpers
# ---------------------------------------------------------------------------

# An empty (silent) sound this many seconds long
def silence(seconds):
    return np.zeros(int(seconds * SAMPLE_RATE))


# The time of every sample in a sound this many seconds long
def times(seconds):
    return np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE


# Add "part" into "sound", starting at "start" seconds
def add(sound, part, start):
    first = int(start * SAMPLE_RATE)
    last = min(len(sound), first + len(part))
    sound[first:last] += part[:last - first]


# Save a sound as a 16-bit mono .wav file
def save(name, sound):
    os.makedirs(OUTPUT_FOLDER, exist_ok=True)
    peak = np.max(np.abs(sound)) or 1.0
    samples = (sound / peak * VOLUME * 32767).astype(np.int16)
    path = os.path.join(OUTPUT_FOLDER, name + ".wav")
    with wave.open(path, "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(SAMPLE_RATE)
        f.writeframes(samples.tobytes())
    print("Created", path)


# ---------------------------------------------------------------------------
# The sounds
# ---------------------------------------------------------------------------

# An old-style phone: two quick bursts of a fast "brrr" bell, then a pause (3 seconds, loops)
def make_ring():
    sound = silence(3.0)
    for burst in (0.0, 0.5):
        t = times(0.4)
        bell = np.sin(2 * np.pi * 900 * t) + 0.6 * np.sin(2 * np.pi * 1350 * t)
        flutter = 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 22 * t))   # the bell's hammer going brrrr
        fade = np.minimum(1.0, (0.4 - t) * 20)                     # no click at the end
        add(sound, bell * flutter * fade, burst)
    return sound


# A tap dripping: a "plip" (a quick note that slides down) every 0.8 seconds (2.4 seconds, loops)
def make_drip():
    sound = silence(2.4)
    for i, start in enumerate((0.1, 0.9, 1.7)):
        t = times(0.12)
        pitch = 1400 - 5000 * t + i * 60                             # a falling "plip"
        phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
        plip = np.sin(phase) * np.exp(-t * 35)
        add(sound, plip, start)
    return sound


# An alarm clock ticking: "tick" (higher) and "tock" (lower), twice a second (2 seconds, loops)
def make_tick():
    sound = silence(2.0)
    for i in range(4):
        t = times(0.03)
        pitch = 3200 if i % 2 == 0 else 2400
        click = np.sin(2 * np.pi * pitch * t) * np.exp(-t * 220)
        click += 0.4 * np.random.default_rng(i).uniform(-1, 1, len(t)) * np.exp(-t * 400)   # a little wooden knock
        add(sound, click, i * 0.5)
    return sound


# A squeaky toy duck: two "squee" sounds that slide up, then a pause (2.5 seconds, loops)
def make_squeak():
    sound = silence(2.5)
    for start in (0.0, 0.3):
        t = times(0.22)
        pitch = 1100 + 1400 * (t / 0.22)                             # sliding up
        phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
        squee = np.sin(phase) + 0.3 * np.sin(2 * phase)              # a bit reedy, like rubber
        envelope = np.sin(np.pi * t / 0.22)                           # soft start and end
        add(sound, squee * envelope, start)
    return sound


# A frog: "rib-bit" - two low, buzzy croaks close together, then a pause (2.5 seconds, loops)
def make_croak():
    sound = silence(2.5)
    for start, length, base in ((0.0, 0.14, 170), (0.2, 0.22, 150)):
        t = times(length)
        pitch = base + 40 * (t / length)                              # rising a little, like "rib-BIT"
        phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
        buzz = np.sign(np.sin(phase)) * 0.6 + np.sin(3 * phase) * 0.4   # a rough, buzzy tone
        rattle = 0.5 + 0.5 * np.sign(np.sin(2 * np.pi * 45 * t))       # the throat rattling
        envelope = np.sin(np.pi * t / length)                         # soft start and end
        add(sound, buzz * rattle * envelope, start)
    return sound


SOUNDS = {"ring": make_ring, "drip": make_drip, "tick": make_tick, "squeak": make_squeak, "croak": make_croak}


# Make the sounds named on the command line, or all of them
def main():
    wanted = sys.argv[1:] or list(SOUNDS)
    for name in wanted:
        if name not in SOUNDS:
            print("Unknown sound:", name, "- choose from", ", ".join(SOUNDS))
            continue
        save(name, SOUNDS[name]())


# Only run main() when this file is run directly
if __name__ == "__main__":
    main()

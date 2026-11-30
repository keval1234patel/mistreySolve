"""
generate_ambience.py

Makes the background sounds and the music for the game, and saves them in
Assets/Common/Resources/Sounds/ (AmbientSound.cs loads them from there):

    ambience_kitchen.wav  - a ticking clock, the fridge humming, now and then a bird outside
    ambience_garden.wav   - a soft breeze and birdsong
    ambience_school.wav   - children playing far away in the playground, and a few birds
    ambience_party.wav    - happy party chatter and laughter in the next room, and clinking cups
    music_menu.wav        - the menu tune: curious and friendly
    music_kitchen.wav     - a bouncy, cosy kitchen mystery tune
    music_garden.wav      - a light, sunny garden tune
    music_school.wav      - a bright, cheerful school tune (marimba)
    music_party.wav       - a bouncy, happy birthday-party tune

Everything is made by this script (no downloads), so it is free to use. All the loops join up
perfectly: anything that rings on past the end is added back at the start.

How to use:
    python generate_ambience.py          -> makes everything
    python generate_ambience.py music    -> only the music
    python generate_ambience.py ambience -> only the background sounds
    python generate_ambience.py party    -> only the birthday party's background sound and tune

You need: numpy and pyttsx3 (pip install numpy pyttsx3). The school sound uses the Windows voices.
"""

# os builds file paths, sys reads the command line, tempfile holds the voice clips for the school sound
import os
import sys
import tempfile
import wave

# numpy does all the sound maths quickly
import numpy as np

# The existing voice generator: the school playground uses its text-to-speech for the children's voices
import generate_audio


# ---------------------------------------------------------------------------
# Settings
# ---------------------------------------------------------------------------

PROJECT_FOLDER = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
OUTPUT_FOLDER = os.path.join(PROJECT_FOLDER, "Assets", "Common", "Resources", "Sounds")

SAMPLE_RATE = 22050          # samples per second (enough for soft background sounds, and small files)
AMBIENCE_SECONDS = 40        # how long one background loop is
LOUDEST = 0.6                # every file is made this loud at its loudest point (1.0 = the maximum)

# Fixed random numbers, so running the script again makes exactly the same sounds
random = np.random.default_rng(2026)


# ---------------------------------------------------------------------------
# Small sound tools
# ---------------------------------------------------------------------------

def silence(seconds):
    """An empty sound of this length."""
    return np.zeros(int(seconds * SAMPLE_RATE))


def add_looped(buffer, sound, start_sample):
    """Add a sound into a loop. Whatever runs past the end comes back in at the start (so the loop is seamless)."""
    n = len(buffer)
    for i in range(0, len(sound), n):
        piece = sound[i:i + n]
        begin = (start_sample + i) % n
        first = min(len(piece), n - begin)
        buffer[begin:begin + first] += piece[:first]
        if first < len(piece):
            buffer[:len(piece) - first] += piece[first:]


def low_pass(sound, strength):
    """Soften a sound by removing its sharp, high parts (strength 0..1: bigger = more muffled, like far away)."""
    out = np.empty_like(sound)
    level = 0.0
    keep = 1.0 - strength
    for i, s in enumerate(sound):
        level += keep * (s - level)
        out[i] = level
    return out


def smooth_noise(seconds, softness):
    """Rushing noise (like wind or a fridge), made softer by 'softness' (0..1)."""
    noise = random.standard_normal(int(seconds * SAMPLE_RATE))
    return low_pass(noise, softness)


def envelope(length, attack, decay):
    """A volume shape: quickly up (attack, in seconds) then slowly down (decay = how fast it fades)."""
    t = np.arange(length) / SAMPLE_RATE
    up = np.clip(t / max(attack, 1e-4), 0, 1)
    return up * np.exp(-t * decay)


def save(name, sound, loudness=LOUDEST):
    """Make the sound 'loudness' loud at its peak and save it as a 16-bit mono .wav file."""
    os.makedirs(OUTPUT_FOLDER, exist_ok=True)
    peak = np.max(np.abs(sound)) or 1.0
    samples = (sound / peak * loudness * 32767).astype(np.int16)
    path = os.path.join(OUTPUT_FOLDER, name)
    with wave.open(path, "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(SAMPLE_RATE)
        f.writeframes(samples.tobytes())
    print("Created", path)


def load_wav(path):
    """Read a mono 16-bit .wav file into numbers between -1 and 1 (changed to our sample rate if needed)."""
    with wave.open(path, "rb") as f:
        rate = f.getframerate()
        data = np.frombuffer(f.readframes(f.getnframes()), dtype=np.int16).astype(np.float64) / 32768.0
        if f.getnchannels() == 2:
            data = data[::2]
    if rate != SAMPLE_RATE:
        data = np.interp(np.arange(0, len(data), rate / SAMPLE_RATE), np.arange(len(data)), data)
    return data


def pitch_up(sound, factor):
    """Play a sound faster, so it sounds higher (a grown-up voice x 1.35 sounds like a child)."""
    positions = np.arange(0, len(sound) - 1, factor)
    return np.interp(positions, np.arange(len(sound)), sound)


# ---------------------------------------------------------------------------
# Birds, wind, the clock, the fridge
# ---------------------------------------------------------------------------

def bird_chirp(base):
    """One little bird call: a few quick whistles sliding up and down."""
    notes = []
    for _ in range(random.integers(2, 5)):
        length = random.uniform(0.05, 0.12)
        t = np.arange(int(length * SAMPLE_RATE)) / SAMPLE_RATE
        start, end = base * random.uniform(0.9, 1.3), base * random.uniform(0.8, 1.5)
        freq = np.linspace(start, end, len(t))
        tone = np.sin(2 * np.pi * np.cumsum(freq) / SAMPLE_RATE) * np.sin(np.pi * t / length) ** 2
        notes.append(tone)
        notes.append(silence(random.uniform(0.02, 0.07)))
    return np.concatenate(notes)


def add_birds(buffer, calls, volume, muffle=0.0):
    """Scatter bird calls around the loop."""
    for _ in range(calls):
        chirp = bird_chirp(random.uniform(2600, 4200)) * volume * random.uniform(0.5, 1.0)
        if muffle:
            chirp = low_pass(chirp, muffle)
        add_looped(buffer, chirp, int(random.uniform(0, len(buffer))))


def breeze(seconds):
    """A soft breeze that slowly grows and fades (wind through the trees)."""
    wind = smooth_noise(seconds, 0.985)
    t = np.arange(len(wind)) / SAMPLE_RATE
    swell = 0.55 + 0.45 * np.sin(2 * np.pi * t / seconds * 3) * np.sin(2 * np.pi * t / seconds * 2 + 1)
    return wind * swell


def clock_ticks(seconds):
    """A wall clock: tick, tock, every second (the tock a little lower)."""
    buffer = silence(seconds)
    for second in range(int(seconds)):
        length = int(0.03 * SAMPLE_RATE)
        t = np.arange(length) / SAMPLE_RATE
        freq = 2400 if second % 2 == 0 else 1900
        tick = np.sin(2 * np.pi * freq * t) * np.exp(-t * 180) + random.standard_normal(length) * np.exp(-t * 300) * 0.3
        add_looped(buffer, tick, second * SAMPLE_RATE)
    return buffer


def fridge_hum(seconds):
    """The low, soft hum of a fridge (with a little rumble)."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    hum = np.sin(2 * np.pi * 50 * t) * 0.5 + np.sin(2 * np.pi * 100 * t) * 0.25 + np.sin(2 * np.pi * 150 * t) * 0.1
    return hum * 0.6 + smooth_noise(seconds, 0.97) * 0.4


# ---------------------------------------------------------------------------
# The background sounds
# ---------------------------------------------------------------------------

def make_kitchen():
    buffer = fridge_hum(AMBIENCE_SECONDS) * 0.12 + clock_ticks(AMBIENCE_SECONDS) * 0.5
    add_birds(buffer, 4, 0.08, muffle=0.6)   # a bird outside the window, through the glass
    save("ambience_kitchen.wav", buffer, 0.5)


def make_garden():
    buffer = breeze(AMBIENCE_SECONDS) * 0.35
    add_birds(buffer, 22, 0.5)
    save("ambience_garden.wav", buffer)


# Things children shout while playing (said by the computer voices, then made higher and far away)
PLAYGROUND_WORDS = [
    "Over here!", "Pass the ball!", "My turn!", "Catch me!", "Yay!", "Come on!", "You're it!",
    "Goal!", "Wait for me!", "Let's play!", "Ha ha ha!", "Again!", "Run, run!", "I got it!",
]


def make_school():
    buffer = smooth_noise(AMBIENCE_SECONDS, 0.98) * 0.15   # the soft hum of a busy place
    folder = tempfile.mkdtemp()
    generate_audio.OUTPUT_FOLDER = folder
    clips = []
    for i, words in enumerate(PLAYGROUND_WORDS):
        info = {"file_name": f"kid_{i}.wav", "text": words, "gender": "female" if i % 2 else "male",
                "rate": generate_audio.NORMAL_SPEECH_RATE}
        try:
            clips.append(load_wav(generate_audio.generate_dialogue_file(info)))
        except Exception as error:
            # The computer voices may be missing: then the playground is just birds and the hum
            print("Could not make a playground voice:", error)

    # Each shout: higher (a child), muffled and quieter (far away), with a small echo off the school walls
    for _ in range(46):
        if not clips:
            break
        clip = clips[int(random.integers(0, len(clips)))]
        voice = pitch_up(clip, random.uniform(1.25, 1.5))
        voice = low_pass(voice, random.uniform(0.55, 0.75)) * random.uniform(0.15, 0.4)
        echo = np.concatenate([silence(0.09), voice * 0.35])
        start = int(random.uniform(0, len(buffer)))
        add_looped(buffer, voice, start)
        add_looped(buffer, echo, start)
    add_birds(buffer, 8, 0.12, muffle=0.3)
    save("ambience_school.wav", buffer)


# Things people say at a birthday party (grown-ups and children, chatting in the next room)
PARTY_WORDS = [
    "Happy birthday!", "This cake looks yummy!", "Ha ha ha!", "Look at all the balloons!", "Wow!",
    "Where are the presents?", "Hip hip hooray!", "Come and play!", "Ooh, magic!", "More juice, please!",
    "Yay!", "That's so funny!", "Let's dance!", "Ha ha!",
]


def cup_clink():
    """The little 'ting' of a cup or a spoon."""
    samples = int(0.25 * SAMPLE_RATE)
    t = np.arange(samples) / SAMPLE_RATE
    freq = random.uniform(2200, 3400)
    return (np.sin(2 * np.pi * freq * t) + 0.4 * np.sin(2 * np.pi * freq * 2.7 * t)) * np.exp(-t * 22)


def make_party():
    buffer = smooth_noise(AMBIENCE_SECONDS, 0.985) * 0.12   # the soft hum of a room full of people
    folder = tempfile.mkdtemp()
    generate_audio.OUTPUT_FOLDER = folder
    clips = []
    for i, words in enumerate(PARTY_WORDS):
        info = {"file_name": f"party_{i}.wav", "text": words, "gender": "female" if i % 2 else "male",
                "rate": generate_audio.NORMAL_SPEECH_RATE}
        try:
            clips.append(load_wav(generate_audio.generate_dialogue_file(info)))
        except Exception as error:
            # The computer voices may be missing: then the party is just the hum and the cups
            print("Could not make a party voice:", error)

    # Voices from the next room: some grown-up, some children (higher), softened by the walls
    for _ in range(52):
        if not clips:
            break
        clip = clips[int(random.integers(0, len(clips)))]
        voice = pitch_up(clip, random.uniform(0.9, 1.45))
        voice = low_pass(voice, random.uniform(0.45, 0.65)) * random.uniform(0.15, 0.35)
        add_looped(buffer, voice, int(random.uniform(0, len(buffer))))
    for _ in range(14):
        add_looped(buffer, cup_clink() * random.uniform(0.05, 0.12), int(random.uniform(0, len(buffer))))
    save("ambience_party.wav", buffer, 0.5)


# ---------------------------------------------------------------------------
# Music: soft, friendly mystery tunes
# ---------------------------------------------------------------------------

NOTE_NAMES = {"C": 0, "C#": 1, "D": 2, "D#": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "G#": 8, "A": 9, "A#": 10, "B": 11}


def note_frequency(name, octave):
    """The pitch of a note, e.g. note_frequency('A', 4) = 440 Hz."""
    semitones = NOTE_NAMES[name] + (octave - 4) * 12 - 9
    return 440.0 * 2 ** (semitones / 12)


def pluck(freq, seconds, brightness=0.5):
    """A plucked string (like a guitar or pizzicato violin), made the 'Karplus-Strong' way."""
    period = max(2, int(SAMPLE_RATE / freq))
    samples = int(seconds * SAMPLE_RATE)
    ring = random.uniform(-1, 1, period)
    out = np.empty(samples)
    keep = 0.5 + brightness * 0.49
    for i in range(samples):
        out[i] = ring[i % period]
        ring[i % period] = keep * ring[i % period] + (1 - keep) * ring[(i + 1) % period]
    return out * envelope(samples, 0.002, 2.5)


def marimba(freq, seconds):
    """A wooden marimba note: a warm tone with a bright knock at the start, fading fast."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * freq * t) + 0.35 * np.sin(2 * np.pi * freq * 4 * t) * np.exp(-t * 30)
    return tone * envelope(len(t), 0.003, 5.0)


def soft_bass(freq, seconds):
    """A round, soft bass note."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * freq * t) + 0.25 * np.sin(2 * np.pi * freq * 2 * t)
    return tone * envelope(len(t), 0.01, 3.0)


def flute(freq, seconds):
    """A gentle flute-like note with a little wobble (vibrato)."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    wobble = 1 + 0.006 * np.sin(2 * np.pi * 5 * t)
    tone = np.sin(2 * np.pi * freq * wobble * t) + 0.15 * np.sin(2 * np.pi * freq * 2 * t)
    shape = np.clip(t / 0.06, 0, 1) * np.clip((seconds - t) / 0.08, 0, 1)
    return tone * shape


def brush(seconds):
    """A soft brushed drum hit."""
    samples = int(seconds * SAMPLE_RATE)
    return low_pass(random.standard_normal(samples), 0.6) * envelope(samples, 0.002, 25)


def make_tune(name, tempo, scale, chords, lead, lead_octave, lead_volume, bass_volume, seed):
    """One looping tune.
    scale  = the notes the tune uses, e.g. ["D", "E", "F", "G", "A", "B", "C"]
    chords = a root note for every two bars (the bass plays it, the plucks pick its notes)
    lead   = which instrument plays the tune: 'pluck', 'marimba' or 'flute'"""
    beat = 60.0 / tempo
    bars = len(chords) * 2
    buffer = silence(bars * 4 * beat)
    tune_random = np.random.default_rng(seed)

    # A short melody idea (motif), used in an A A B A pattern so the tune is easy to remember
    def motif():
        steps, notes = 0, []
        for _ in range(8):
            steps = int(np.clip(steps + tune_random.choice([-2, -1, 1, 1, 2]), -3, 6))
            notes.append(steps if tune_random.random() > 0.2 else None)  # a few rests
        return notes
    motif_a, motif_b = motif(), motif()
    phrases = [motif_a, motif_a, motif_b, motif_a]

    for section, root in enumerate(chords):
        bar_start = section * 2 * 4 * beat
        root_index = scale.index(root)

        # Bass: the root note on beats 1 and 3, the fifth on beat 2 and 4 (a gentle walking feel)
        for b in range(8):
            degree = root_index if b % 2 == 0 else (root_index + 4) % len(scale)
            freq = note_frequency(scale[degree], 2)
            add_looped(buffer, soft_bass(freq, beat * 0.95) * bass_volume, int((bar_start + b * beat) * SAMPLE_RATE))

        # Soft brushes on beats 2 and 4
        for b in (1, 3, 5, 7):
            add_looped(buffer, brush(0.12) * 0.05, int((bar_start + b * beat) * SAMPLE_RATE))

        # The melody: eighth notes from the motif of this section, on top of the chord
        phrase = phrases[section % len(phrases)]
        for i, step in enumerate(phrase * 2):
            if step is None:
                continue
            degree = root_index + step + 2
            octave = lead_octave + degree // len(scale)
            freq = note_frequency(scale[degree % len(scale)], octave)
            start = int((bar_start + i * beat / 2) * SAMPLE_RATE)
            if lead == "marimba":
                sound = marimba(freq, beat * 1.2)
            elif lead == "flute":
                sound = flute(freq, beat * 0.5)
            else:
                sound = pluck(freq, beat * 1.0, 0.55)
            add_looped(buffer, sound * lead_volume, start)

    save(f"music_{name}.wav", buffer, 0.55)


def make_music():
    # Menu: curious and friendly, in A minor, plucked
    make_tune("menu", 92, ["A", "B", "C", "D", "E", "F", "G"], ["A", "F", "D", "E", "A", "F", "G", "E"], "pluck", 4, 0.5, 0.45, 1)
    # Kitchen: bouncy and cosy, in D (dorian), plucked
    make_tune("kitchen", 100, ["D", "E", "F", "G", "A", "B", "C"], ["D", "G", "D", "A", "D", "G", "C", "A"], "pluck", 4, 0.5, 0.45, 2)
    # Garden: light and sunny, in G major, on a flute
    make_tune("garden", 96, ["G", "A", "B", "C", "D", "E", "F#"], ["G", "C", "D", "G", "E", "C", "D", "D"], "flute", 5, 0.22, 0.4, 3)
    # School: bright and cheerful, in C major, on a marimba
    make_tune("school", 108, ["C", "D", "E", "F", "G", "A", "B"], ["C", "F", "G", "C", "A", "F", "G", "G"], "marimba", 4, 0.45, 0.4, 4)
    # Birthday party: bouncy and happy, in F major, bright plucked strings
    make_tune("party", 118, ["F", "G", "A", "A#", "C", "D", "E"], ["F", "A#", "C", "F", "D", "A#", "C", "C"], "pluck", 5, 0.45, 0.42, 5)


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

def main():
    wanted = sys.argv[1:] or ["ambience", "music"]
    if "ambience" in wanted:
        make_kitchen()
        make_garden()
        make_school()
        make_party()
    if "music" in wanted:
        make_music()
    if "party" in wanted:
        make_party()
        make_tune("party", 118, ["F", "G", "A", "A#", "C", "D", "E"], ["F", "A#", "C", "F", "D", "A#", "C", "C"], "pluck", 5, 0.45, 0.42, 5)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

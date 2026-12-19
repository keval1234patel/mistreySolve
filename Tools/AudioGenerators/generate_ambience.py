"""
generate_ambience.py

Makes the background sounds and the music for the game, and saves them in
Assets/Common/Resources/Sounds/ (AmbientSound.cs loads them from there):

    ambience_kitchen.wav  - a ticking clock, the fridge humming, now and then a bird outside
    ambience_garden.wav   - a soft breeze and birdsong
    ambience_school.wav   - children playing far away in the playground, and a few birds
    ambience_carnival.wav - the happy hum of the fair (no words): rides rumbling, popcorn popping, the strength
                            bell going DING, slide whistles, a clown's honking horn and fireworks far away
    ambience_beach.wav    - the seaside (no words): waves rolling in and crashing every 7 seconds (just like the waves
                            on screen), seagulls calling, the sea breeze, splashes, a beach ball, a ship's horn far
                            away and the ice-cream van's chime
    music_menu.wav        - the menu tune: curious and friendly
    music_kitchen.wav     - a bouncy, cosy kitchen mystery tune
    music_garden.wav      - a light, sunny garden tune
    music_school.wav      - a bright, cheerful school tune (marimba)
    music_party.wav       - a happy party song: a written melody, chords, bouncy bass and a light dance beat
    music_carnival.wav    - a merry fairground waltz on a band organ, with oom-pah-pah and bells
    music_beach.wav       - a sunny island tune: steel drums, a strummed ukulele, bass, bongos and a shaker
    ambience_railway.wav  - the railway station (no words): the steam engine chuffing slowly and hissing, people
                            murmuring, pigeons cooing, the station chime and a train's horn far away
    music_railway.wav     - a busy, chugging station tune, plucked, in D major
    ambience_space.wav    - inside the space station (no words): the machines humming, air from the vents, soft
                            computer beeps, Bolt the robot's bleeps and a crackly radio from Earth
    music_space.wav       - a slow, dreamy, floating tune on a soft flute
    ambience_zoo.wav      - a sunny zoo (no words): a breeze, lots of birds, monkeys chattering, a parrot, an
                            elephant trumpeting and a lion rumbling very far away
    music_zoo.wav         - a happy, bouncy zoo tune on a marimba, in F major
    ambience_museum.wav   - a big, quiet museum hall (no words): a soft hum of far-away visitors, echoing footsteps
                            on the marble floor, a ticking clock and a gentle chime now and then
    music_museum.wav      - a calm, curious tune on a soft flute, in E minor

Everything is made by this script (no downloads), so it is free to use. All the loops join up
perfectly: anything that rings on past the end is added back at the start.

How to use:
    python generate_ambience.py          -> makes everything
    python generate_ambience.py music    -> only the music
    python generate_ambience.py ambience -> only the background sounds
    python generate_ambience.py party    -> only the birthday party's tune
    python generate_ambience.py carnival -> only the carnival's background sound and tune
    python generate_ambience.py beach    -> only the beach's background sound and tune
    python generate_ambience.py railway  -> only the railway station's background sound and tune
    python generate_ambience.py space    -> only the space station's background sound and tune
    python generate_ambience.py zoo      -> only the zoo's background sound and tune
    python generate_ambience.py museum   -> only the museum's background sound and tune

The birthday party has music only (no background chatter), so there is no ambience_party.wav.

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


# ---------------------------------------------------------------------------
# The birthday party song
# ---------------------------------------------------------------------------
# Unlike the other tunes, this one is written out note by note, like sheet music, so it has a
# catchy melody that repeats in an A A B A pattern. It plays at a happy dancing speed in C major with:
#   a bright electric-piano melody (with a little sparkly bell on top), short chord "stabs" between
#   the beats, a bouncy bass that jumps between low and high notes, and a light dance beat
#   (kick drum, hand claps and a shaker), with a little drum fill at the end of every 8 bars.

PARTY_TEMPO = 124                    # beats per minute: a happy dancing speed
PARTY_SEED = 77                      # fixed random numbers for the drums, so the song is always the same

# The chords, one per bar. Section A is used three times, section B once (A A B A = 32 bars, about a minute).
PARTY_CHORDS_A = ["C", "G", "Am", "F", "C", "G", "F", "G"]
PARTY_CHORDS_B = ["F", "G", "Em", "Am", "F", "G", "C", "G"]

# The notes of each chord (played around the middle of the piano) and its lowest note for the bass
CHORD_NOTES = {
    "C": [("C", 4), ("E", 4), ("G", 4)],
    "G": [("B", 3), ("D", 4), ("G", 4)],
    "Am": [("C", 4), ("E", 4), ("A", 4)],
    "F": [("C", 4), ("F", 4), ("A", 4)],
    "Em": [("B", 3), ("E", 4), ("G", 4)],
}
CHORD_ROOT = {"C": "C", "G": "G", "Am": "A", "F": "F", "Em": "E"}

# The melody, bar by bar: (beat in the bar, note, how many beats it lasts). "E5" = the note E in octave 5.
PARTY_MELODY_A = [
    [(0, "E5", 0.5), (0.5, "G5", 0.5), (1, "C6", 1), (2, "G5", 0.5), (2.5, "E5", 0.5), (3, "G5", 1)],
    [(0, "D5", 0.5), (0.5, "G5", 0.5), (1, "B5", 1), (2, "A5", 0.5), (2.5, "G5", 0.5), (3, "D5", 1)],
    [(0, "C5", 0.5), (0.5, "E5", 0.5), (1, "A5", 1), (2, "G5", 0.5), (2.5, "A5", 0.5), (3, "C6", 1)],
    [(0, "A5", 1.5), (1.5, "G5", 0.5), (2, "F5", 1.5)],
    [(0, "E5", 0.5), (0.5, "G5", 0.5), (1, "C6", 0.5), (1.5, "D6", 0.5), (2, "E6", 1), (3, "C6", 1)],
    [(0, "D6", 0.5), (0.5, "B5", 0.5), (1, "G5", 1), (2, "A5", 0.5), (2.5, "B5", 0.5), (3, "D6", 1)],
    [(0, "C6", 0.5), (0.5, "A5", 0.5), (1, "F5", 0.5), (1.5, "A5", 0.5), (2, "G5", 1), (3, "E5", 0.5), (3.5, "F5", 0.5)],
    [(0, "G5", 1.5), (2, "D5", 0.5), (2.5, "F5", 0.5), (3, "B5", 1)],
]
PARTY_MELODY_B = [
    [(0, "A5", 1), (1, "C6", 1), (2, "A5", 0.5), (2.5, "F5", 0.5), (3, "A5", 1)],
    [(0, "B5", 1), (1, "D6", 1), (2, "B5", 0.5), (2.5, "G5", 0.5), (3, "B5", 1)],
    [(0, "G5", 0.5), (0.5, "B5", 0.5), (1, "E6", 1), (2, "D6", 0.5), (2.5, "B5", 0.5), (3, "G5", 1)],
    [(0, "A5", 0.5), (0.5, "C6", 0.5), (1, "E6", 1.5), (3, "C6", 1)],
    [(0, "F5", 0.5), (0.5, "A5", 0.5), (1, "C6", 0.5), (1.5, "A5", 0.5), (2, "C6", 1), (3, "A5", 1)],
    [(0, "G5", 0.5), (0.5, "B5", 0.5), (1, "D6", 0.5), (1.5, "B5", 0.5), (2, "D6", 1), (3, "B5", 1)],
    [(0, "C6", 0.5), (0.5, "G5", 0.5), (1, "E5", 0.5), (1.5, "G5", 0.5), (2, "C6", 2)],
    [(0, "B5", 0.5), (0.5, "C6", 0.5), (1, "D6", 1), (2, "G5", 0.5), (2.5, "A5", 0.5), (3, "B5", 1)],
]

# How loud each instrument is in the mix
PARTY_MELODY_VOLUME = 0.42
PARTY_BELL_VOLUME = 0.1
PARTY_CHORD_VOLUME = 0.1
PARTY_BASS_VOLUME = 0.5
PARTY_KICK_VOLUME = 0.55
PARTY_CLAP_VOLUME = 0.22
PARTY_SHAKER_VOLUME = 0.05


def note_from_text(text):
    """'E5' -> the pitch of E in octave 5. 'A#4' works too."""
    return note_frequency(text[:-1], int(text[-1]))


def electric_piano(freq, seconds):
    """A warm, bright electric piano: a soft bell-like 'ding' that fades, with a gentle wobble."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    wobble = 1 + 0.003 * np.sin(2 * np.pi * 5.5 * t)
    tone = (np.sin(2 * np.pi * freq * wobble * t)
            + 0.3 * np.sin(2 * np.pi * freq * 2 * t) * np.exp(-t * 6)     # brighter at the start
            + 0.12 * np.sin(2 * np.pi * freq * 7 * t) * np.exp(-t * 40))  # the little 'tine' knock
    fade_out = np.clip((seconds - t) / 0.05, 0, 1)                     # ends softly, no click
    return tone * envelope(len(t), 0.004, 2.2) * fade_out


def bell(freq, seconds):
    """A tiny sparkly glockenspiel bell."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * freq * t) + 0.4 * np.sin(2 * np.pi * freq * 2.76 * t) * np.exp(-t * 12)
    return tone * envelope(len(t), 0.002, 6.0)


def chord_stab(notes, seconds):
    """A short, bouncy organ chord (all the notes of the chord at once)."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    sound = np.zeros(len(t))
    for name, octave in notes:
        f = note_frequency(name, octave)
        sound += np.sin(2 * np.pi * f * t) + 0.45 * np.sin(2 * np.pi * f * 2 * t) + 0.2 * np.sin(2 * np.pi * f * 3 * t)
    fade_out = np.clip((seconds - t) / 0.03, 0, 1)
    return sound * envelope(len(t), 0.004, 9.0) * fade_out


def bouncy_bass(freq, seconds):
    """A round bass note that stops quickly, so the bass line bounces."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * freq * t) + 0.3 * np.sin(2 * np.pi * freq * 2 * t) + 0.1 * np.sin(2 * np.pi * freq * 3 * t)
    fade_out = np.clip((seconds - t) / 0.02, 0, 1)
    return tone * envelope(len(t), 0.005, 5.0) * fade_out


def kick():
    """A soft dance kick drum: a low 'boom' that drops in pitch."""
    t = np.arange(int(0.25 * SAMPLE_RATE)) / SAMPLE_RATE
    pitch = 50 + 90 * np.exp(-t * 30)                  # starts at 140 Hz and falls to 50 Hz
    phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
    return np.sin(phase) * np.exp(-t * 14)


def clap(drum_random):
    """A hand clap: three quick bursts of noise, like several people clapping together."""
    samples = int(0.18 * SAMPLE_RATE)
    noise = drum_random.standard_normal(samples)
    noise = noise - low_pass(noise, 0.7)               # keep the bright 'slap', remove the rumble
    t = np.arange(samples) / SAMPLE_RATE
    shape = np.exp(-t * 28)
    for delay in (0.0, 0.011, 0.022):                  # the three little bursts
        start = int(delay * SAMPLE_RATE)
        shape[start:start + int(0.006 * SAMPLE_RATE)] += 0.8
    return noise * shape


def shaker(drum_random, accent):
    """A short 'tss' of a shaker (louder on the off-beats when accent is True)."""
    samples = int(0.06 * SAMPLE_RATE)
    noise = drum_random.standard_normal(samples)
    noise = noise - low_pass(noise, 0.5)               # only the hiss
    return noise * envelope(samples, 0.004, 70) * (1.0 if accent else 0.5)


def make_party_music():
    beat = 60.0 / PARTY_TEMPO
    bar = 4 * beat
    chords = PARTY_CHORDS_A + PARTY_CHORDS_A + PARTY_CHORDS_B + PARTY_CHORDS_A
    melody = PARTY_MELODY_A + PARTY_MELODY_A + PARTY_MELODY_B + PARTY_MELODY_A
    buffer = silence(len(chords) * bar)
    drum_random = np.random.default_rng(PARTY_SEED)

    # Make each drum sound once and reuse it (it is quicker, and real drum loops sound like that too)
    kick_sound = kick() * PARTY_KICK_VOLUME
    clap_sounds = [clap(drum_random) * PARTY_CLAP_VOLUME for _ in range(3)]
    shaker_sounds = [shaker(drum_random, accent) * PARTY_SHAKER_VOLUME for accent in (False, True)]

    def at(seconds):
        return int(seconds * SAMPLE_RATE)

    for bar_index, chord in enumerate(chords):
        start = bar_index * bar
        end_of_section = bar_index % 8 == 7    # the last bar before the music starts a new 8 bars

        # Bouncy bass: eighth notes, jumping between the low root note and the same note an octave up
        root = CHORD_ROOT[chord]
        for i in range(8):
            octave = 2 if i % 2 == 0 else 3
            add_looped(buffer, bouncy_bass(note_frequency(root, octave), beat * 0.45) * PARTY_BASS_VOLUME, at(start + i * beat / 2))

        # Chord stabs on the "and" between the beats (the bouncy party feel)
        for i in range(4):
            add_looped(buffer, chord_stab(CHORD_NOTES[chord], beat * 0.35) * PARTY_CHORD_VOLUME, at(start + i * beat + beat / 2))

        # The beat: kick on 1 and 3 (plus a little extra kick before 3), claps on 2 and 4, shaker all the time
        for b in (0, 2):
            add_looped(buffer, kick_sound, at(start + b * beat))
        add_looped(buffer, kick_sound * 0.6, at(start + 1.5 * beat))
        for b in (1, 3):
            add_looped(buffer, clap_sounds[(bar_index + b) % 3], at(start + b * beat))
        for i in range(16):
            accented = 1 if i % 2 == 1 else 0   # every other shake is louder
            add_looped(buffer, shaker_sounds[accented], at(start + i * beat / 4))

        # A little drum fill at the end of every 8 bars: claps on every half-beat of the last beat and a half
        if end_of_section:
            for half in (2.5, 3.0, 3.5):
                add_looped(buffer, clap_sounds[int(half * 2) % 3] * 0.8, at(start + half * beat))

        # The melody on the electric piano (an octave lower than written, so it is warm, not shrill),
        # with a quiet sparkly bell playing the written notes on top
        for beat_in_bar, note, length in melody[bar_index]:
            freq = note_from_text(note)
            when = at(start + beat_in_bar * beat)
            add_looped(buffer, electric_piano(freq / 2, length * beat * 0.95 + 0.25) * PARTY_MELODY_VOLUME, when)
            add_looped(buffer, bell(freq, 0.6) * PARTY_BELL_VOLUME, when)

    save("music_party.wav", buffer, 0.55)


# ---------------------------------------------------------------------------
# The carnival: a fairground waltz, and the sounds of the fair (no words anywhere)
# ---------------------------------------------------------------------------
# The music is a merry waltz (three beats in a bar: OOM-pah-pah) played on a band organ, the kind found
# on old carousels: a bright pipe-organ melody, a big bass note on the first beat, organ chords on the
# other two, a bass drum and soft snare, a sparkly bell on the first beat of every bar, and a cymbal at
# the start of every 8 bars. Like the party song it is written out note by note, in an A A B A pattern.

CARNIVAL_TEMPO = 160                     # beats per minute (a lively waltz)
CARNIVAL_SEED = 99                       # fixed random numbers for the drums
CARNIVAL_CHORDS_A = ["C", "C", "G7", "G7", "G7", "G7", "C", "C"]
CARNIVAL_CHORDS_B = ["F", "F", "C", "C", "G", "G", "C", "G"]
WALTZ_CHORD_NOTES = {
    "C": [("C", 4), ("E", 4), ("G", 4)],
    "G": [("B", 3), ("D", 4), ("G", 4)],
    "G7": [("B", 3), ("F", 4), ("G", 4)],
    "F": [("C", 4), ("F", 4), ("A", 4)],
}
WALTZ_ROOT = {"C": ("C", "G"), "G": ("G", "D"), "G7": ("G", "D"), "F": ("F", "C")}  # (root, fifth) for the bass

# The melody, bar by bar: (beat in the bar, note, how many beats it lasts)
CARNIVAL_MELODY_A = [
    [(0, "E5", 1), (1, "G5", 1), (2, "C6", 1)],
    [(0, "B5", 1), (1, "C6", 2)],
    [(0, "D6", 1), (1, "B5", 1), (2, "G5", 1)],
    [(0, "F5", 2), (2, "G5", 1)],
    [(0, "A5", 1), (1, "G5", 1), (2, "F5", 1)],
    [(0, "D5", 1), (1, "E5", 1), (2, "F5", 1)],
    [(0, "E5", 1), (1, "G5", 0.5), (1.5, "E5", 0.5), (2, "C5", 1)],
    [(0, "C5", 2), (2, "G4", 1)],
]
CARNIVAL_MELODY_B = [
    [(0, "A5", 1), (1, "C6", 1), (2, "A5", 1)],
    [(0, "F5", 1), (1, "A5", 1), (2, "C6", 1)],
    [(0, "G5", 2), (2, "E5", 1)],
    [(0, "C5", 1), (1, "E5", 1), (2, "G5", 1)],
    [(0, "B5", 1), (1, "D6", 1), (2, "B5", 1)],
    [(0, "G5", 1), (1, "A5", 1), (2, "B5", 1)],
    [(0, "C6", 1), (1, "G5", 1), (2, "E5", 1)],
    [(0, "D5", 1), (1, "G5", 1), (2, "B5", 1)],
]

# How loud each instrument is in the mix
WALTZ_MELODY_VOLUME = 0.3
WALTZ_BELL_VOLUME = 0.1
WALTZ_CHORD_VOLUME = 0.075
WALTZ_BASS_VOLUME = 0.55
WALTZ_DRUM_VOLUME = 0.45
WALTZ_SNARE_VOLUME = 0.07


def calliope(freq, seconds, breath_random):
    """A band-organ pipe: a bright, round whistle with a little wobble and a breath of air at the start."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    wobble = 1 + 0.005 * np.sin(2 * np.pi * 6.2 * t)
    tone = (np.sin(2 * np.pi * freq * wobble * t)
            + 0.45 * np.sin(2 * np.pi * freq * 2 * wobble * t)
            + 0.2 * np.sin(2 * np.pi * freq * 3 * wobble * t))
    breath = breath_random.standard_normal(len(t)) * 0.08 * np.exp(-t * 30)
    shape = np.clip(t / 0.025, 0, 1) * np.clip((seconds - t) / 0.06, 0, 1) * (0.85 + 0.15 * np.exp(-t * 4))
    return (tone + breath) * shape


def cymbal(drum_random):
    """A soft cymbal crash that rings for a while."""
    samples = int(1.6 * SAMPLE_RATE)
    noise = drum_random.standard_normal(samples)
    noise = noise - low_pass(noise, 0.4)
    return noise * envelope(samples, 0.003, 2.5)


def make_carnival_music():
    beat = 60.0 / CARNIVAL_TEMPO
    bar = 3 * beat
    chords = CARNIVAL_CHORDS_A + CARNIVAL_CHORDS_A + CARNIVAL_CHORDS_B + CARNIVAL_CHORDS_A
    melody = CARNIVAL_MELODY_A + CARNIVAL_MELODY_A + CARNIVAL_MELODY_B + CARNIVAL_MELODY_A
    buffer = silence(len(chords) * bar)
    drum_random = np.random.default_rng(CARNIVAL_SEED)
    kick_sound = kick() * WALTZ_DRUM_VOLUME
    snare_sound = clap(drum_random) * WALTZ_SNARE_VOLUME
    cymbal_sound = cymbal(drum_random) * 0.06

    def at(seconds):
        return int(seconds * SAMPLE_RATE)

    for bar_index, chord in enumerate(chords):
        start = bar_index * bar
        root, fifth = WALTZ_ROOT[chord]

        # OOM: a big bass note on the first beat (the root, and the fifth every other bar), with the bass drum
        bass_note = root if bar_index % 2 == 0 else fifth
        add_looped(buffer, bouncy_bass(note_frequency(bass_note, 2), beat * 0.9) * WALTZ_BASS_VOLUME, at(start))
        add_looped(buffer, kick_sound, at(start))

        # pah-pah: organ chords and a soft snare on beats two and three
        for b in (1, 2):
            add_looped(buffer, chord_stab(WALTZ_CHORD_NOTES[chord], beat * 0.6) * WALTZ_CHORD_VOLUME, at(start + b * beat))
            add_looped(buffer, snare_sound, at(start + b * beat))

        # A cymbal at the start of every 8 bars, and a little snare roll at the end of each 8
        if bar_index % 8 == 0:
            add_looped(buffer, cymbal_sound, at(start))
        if bar_index % 8 == 7:
            for i in range(6):
                add_looped(buffer, snare_sound * (0.5 + i * 0.1), at(start + 1.5 * beat + i * beat / 4))

        # The melody on the organ pipes, with a sparkly bell on the first note of the bar
        for beat_in_bar, note, length in melody[bar_index]:
            freq = note_from_text(note)
            when = at(start + beat_in_bar * beat)
            add_looped(buffer, calliope(freq, length * beat * 0.92, drum_random) * WALTZ_MELODY_VOLUME, when)
            if beat_in_bar == 0:
                add_looped(buffer, bell(freq * 2, 0.7) * WALTZ_BELL_VOLUME, when)

    save("music_carnival.wav", buffer, 0.55)


# ---------- The sounds of the fair (no words) ----------

def popcorn_pops(fair_random):
    """A little burst of popcorn popping: a quick run of tiny clicks."""
    samples = int(0.8 * SAMPLE_RATE)
    sound = np.zeros(samples)
    for _ in range(int(fair_random.integers(5, 10))):
        start = int(fair_random.uniform(0, samples - 400))
        click = fair_random.standard_normal(300) * np.exp(-np.arange(300) / 40.0)
        sound[start:start + 300] += click
    return sound - low_pass(sound, 0.6)


def bell_ding():
    """The strength-test bell: a bright metal DING that rings on."""
    t = np.arange(int(1.8 * SAMPLE_RATE)) / SAMPLE_RATE
    tone = (np.sin(2 * np.pi * 1320 * t) + 0.6 * np.sin(2 * np.pi * 1320 * 2.4 * t) * np.exp(-t * 4)
            + 0.3 * np.sin(2 * np.pi * 1320 * 3.9 * t) * np.exp(-t * 8))
    return tone * envelope(len(t), 0.002, 2.2)


def slide_whistle(going_up):
    """A funny slide whistle: wheee (up) or wheeoo (down)."""
    t = np.arange(int(0.7 * SAMPLE_RATE)) / SAMPLE_RATE
    low, high = 600.0, 1700.0
    pitch = low + (high - low) * (t / t[-1] if going_up else 1 - t / t[-1])
    phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
    shape = np.clip(t / 0.05, 0, 1) * np.clip((t[-1] - t) / 0.1, 0, 1)
    return np.sin(phase) * shape


def clown_horn():
    """A clown's squeezy horn: HONK-HONK (two buzzy notes)."""
    sound = np.zeros(int(0.6 * SAMPLE_RATE))
    for k, start in enumerate((0.0, 0.28)):
        t = np.arange(int(0.2 * SAMPLE_RATE)) / SAMPLE_RATE
        freq = 380 if k == 0 else 340
        honk = np.sign(np.sin(2 * np.pi * freq * t)) * 0.6 + np.sin(2 * np.pi * freq * 2 * t) * 0.3
        honk = low_pass(honk, 0.5) * np.clip(t / 0.01, 0, 1) * np.clip((t[-1] - t) / 0.03, 0, 1)
        sound[int(start * SAMPLE_RATE):int(start * SAMPLE_RATE) + len(honk)] += honk
    return sound


def firework_far(fair_random):
    """A firework far away: a soft low BOOM, then a crackle of sparks."""
    samples = int(1.6 * SAMPLE_RATE)
    t = np.arange(samples) / SAMPLE_RATE
    boom = low_pass(fair_random.standard_normal(samples), 0.97) * 6 * np.exp(-t * 6)
    crackle = np.zeros(samples)
    for _ in range(40):
        start = int(fair_random.uniform(0.15, 1.3) * SAMPLE_RATE)
        crackle[start:start + 60] += fair_random.standard_normal(60) * np.exp(-np.arange(60) / 12.0)
    return boom + (crackle - low_pass(crackle, 0.5)) * 0.5 * np.exp(-t * 1.2)


def ride_rumble(seconds):
    """The rides turning: a low, steady rumble with a gentle clack-clack every so often."""
    rumble = smooth_noise(seconds, 0.995) * 0.5
    t = np.arange(len(rumble)) / SAMPLE_RATE
    clacks = np.zeros(len(rumble))
    for k in range(int(seconds / 0.9)):
        start = int(k * 0.9 * SAMPLE_RATE)
        clack = np.sin(2 * np.pi * 180 * t[:800]) * np.exp(-t[:800] * 60)
        clacks[start:start + 800] += clack
    return rumble + clacks * 0.15


def make_carnival():
    fair_random = np.random.default_rng(42)
    # The hum of a crowd far away (just a soft murmur, no words), and the rides turning
    crowd = smooth_noise(AMBIENCE_SECONDS, 0.9)
    crowd = (crowd - low_pass(crowd, 0.985)) * 0.35
    t = np.arange(len(crowd)) / SAMPLE_RATE
    crowd *= 0.8 + 0.2 * np.sin(2 * np.pi * t / AMBIENCE_SECONDS * 3)  # it swells and settles, gently
    buffer = crowd + ride_rumble(AMBIENCE_SECONDS) * 0.6

    def somewhere():
        return int(fair_random.uniform(0, len(buffer)))

    for _ in range(14):
        add_looped(buffer, popcorn_pops(fair_random) * 0.25, somewhere())
    for _ in range(4):
        add_looped(buffer, bell_ding() * 0.18, somewhere())
    for i in range(4):
        add_looped(buffer, slide_whistle(i % 2 == 0) * 0.12, somewhere())
    for _ in range(3):
        add_looped(buffer, clown_horn() * 0.16, somewhere())
    for _ in range(8):
        add_looped(buffer, firework_far(fair_random) * 0.3, somewhere())
    save("ambience_carnival.wav", buffer, 0.45)


# ---------------------------------------------------------------------------
# The beach: a sunny island tune, and the sounds of the seaside (no words anywhere)
# ---------------------------------------------------------------------------
# The music is a happy calypso: a steel-drum melody (written out note by note, A A B A), a ukulele strumming
# the chords between the beats, a round bass, bongos and a shaker. It is in C major, at an easy, swaying speed.

BEACH_TEMPO = 112                        # beats per minute: relaxed and swaying
BEACH_SEED = 123
BEACH_CHORDS_A = ["C", "F", "G", "C", "C", "F", "G", "C"]
BEACH_CHORDS_B = ["F", "C", "G", "C", "F", "C", "G", "G"]
UKULELE_CHORDS = {
    "C": [("G", 4), ("C", 4), ("E", 4), ("C", 5)],
    "F": [("A", 4), ("C", 4), ("F", 4), ("A", 4)],
    "G": [("G", 4), ("D", 4), ("G", 4), ("B", 4)],
}
BEACH_ROOT = {"C": ("C", "G"), "F": ("F", "C"), "G": ("G", "D")}

# The melody, bar by bar: (beat in the bar, note, how many beats it lasts)
BEACH_MELODY_A = [
    [(0, "E5", 0.5), (0.5, "G5", 0.5), (1.5, "G5", 0.5), (2, "A5", 0.5), (2.5, "G5", 1), (3.5, "E5", 0.5)],
    [(0, "F5", 0.5), (0.5, "A5", 0.5), (1.5, "A5", 0.5), (2, "C6", 1), (3, "A5", 1)],
    [(0, "G5", 0.5), (0.5, "B5", 0.5), (1.5, "D6", 0.5), (2, "B5", 0.5), (2.5, "G5", 1), (3.5, "D5", 0.5)],
    [(0, "E5", 1.5), (1.5, "D5", 0.5), (2, "C5", 2)],
    [(0, "G5", 0.5), (0.5, "E5", 0.5), (1.5, "G5", 0.5), (2, "C6", 0.5), (2.5, "B5", 0.5), (3, "A5", 1)],
    [(0, "A5", 0.5), (0.5, "F5", 0.5), (1.5, "A5", 0.5), (2, "C6", 1), (3, "D6", 1)],
    [(0, "D6", 0.5), (0.5, "B5", 0.5), (1, "G5", 0.5), (1.5, "A5", 0.5), (2, "B5", 1), (3, "D6", 1)],
    [(0, "C6", 2), (2.5, "G5", 0.5), (3, "E5", 0.5), (3.5, "D5", 0.5)],
]
BEACH_MELODY_B = [
    [(0, "A5", 1), (1, "A5", 0.5), (1.5, "C6", 0.5), (2, "A5", 0.5), (2.5, "F5", 1.5)],
    [(0, "G5", 1), (1, "G5", 0.5), (1.5, "E5", 0.5), (2, "G5", 0.5), (2.5, "C6", 1.5)],
    [(0, "B5", 0.5), (0.5, "A5", 0.5), (1, "G5", 0.5), (1.5, "A5", 0.5), (2, "B5", 1), (3, "D6", 1)],
    [(0, "C6", 1.5), (1.5, "G5", 0.5), (2, "E5", 2)],
    [(0, "F5", 0.5), (0.5, "A5", 0.5), (1, "C6", 0.5), (1.5, "D6", 0.5), (2, "C6", 0.5), (2.5, "A5", 1.5)],
    [(0, "E5", 0.5), (0.5, "G5", 0.5), (1, "C6", 0.5), (1.5, "E6", 0.5), (2, "D6", 0.5), (2.5, "C6", 1.5)],
    [(0, "B5", 1), (1, "D6", 1), (2, "B5", 0.5), (2.5, "G5", 1.5)],
    [(0, "A5", 0.5), (0.5, "B5", 0.5), (1, "D6", 1), (2, "G5", 2)],
]

# How loud each instrument is in the mix
PAN_VOLUME = 0.42
PAN_SPARKLE_VOLUME = 0.08
UKULELE_VOLUME = 0.09
BEACH_BASS_VOLUME = 0.5
BONGO_VOLUME = 0.25
BEACH_SHAKER_VOLUME = 0.045


def steel_pan(freq, seconds):
    """A steel drum: a bright, ringing metal note with a quick 'ping' at the start."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    tone = (np.sin(2 * np.pi * freq * t)
            + 0.5 * np.sin(2 * np.pi * freq * 2 * t) * np.exp(-t * 3)
            + 0.25 * np.sin(2 * np.pi * freq * 3.01 * t) * np.exp(-t * 6)
            + 0.15 * np.sin(2 * np.pi * freq * 4.2 * t) * np.exp(-t * 14))
    fade_out = np.clip((seconds - t) / 0.06, 0, 1)
    return tone * envelope(len(t), 0.004, 2.4) * fade_out


def ukulele_strum(notes, beach_random):
    """A quick strum of a ukulele chord: the strings plucked one after another, very fast."""
    sound = np.zeros(int(0.5 * SAMPLE_RATE))
    for i, (name, octave) in enumerate(notes):
        string = pluck(note_frequency(name, octave), 0.45, 0.6) * (0.9 + beach_random.uniform(0, 0.2))
        start = int(i * 0.012 * SAMPLE_RATE)
        sound[start:start + len(string)] += string[:len(sound) - start]
    return sound


def bongo(high):
    """A bongo drum: a short, round 'tok' that drops a little in pitch."""
    t = np.arange(int(0.18 * SAMPLE_RATE)) / SAMPLE_RATE
    start = 420 if high else 300
    pitch = start * (1 + 0.3 * np.exp(-t * 40))
    phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
    return np.sin(phase) * np.exp(-t * 22)


def make_beach_music():
    beat = 60.0 / BEACH_TEMPO
    bar = 4 * beat
    chords = BEACH_CHORDS_A + BEACH_CHORDS_A + BEACH_CHORDS_B + BEACH_CHORDS_A
    melody = BEACH_MELODY_A + BEACH_MELODY_A + BEACH_MELODY_B + BEACH_MELODY_A
    buffer = silence(len(chords) * bar)
    beach_random = np.random.default_rng(BEACH_SEED)
    shakes = [shaker(beach_random, accent) * BEACH_SHAKER_VOLUME for accent in (False, True)]
    bongos = [bongo(False) * BONGO_VOLUME, bongo(True) * BONGO_VOLUME]

    def at(seconds):
        return int(seconds * SAMPLE_RATE)

    for bar_index, chord in enumerate(chords):
        start = bar_index * bar
        root, fifth = BEACH_ROOT[chord]

        # Bass: the root on beat 1, a bounce on "2 and", the fifth on beat 3 (the calypso swing)
        for when, note, octave in ((0, root, 2), (1.5, root, 2), (2, fifth, 2), (3.5, root, 3)):
            add_looped(buffer, bouncy_bass(note_frequency(note, octave), beat * 0.45) * BEACH_BASS_VOLUME, at(start + when * beat))

        # Ukulele: strums on the off-beats, skipping beat one (down, up-down, up)
        for when in (0.5, 1.5, 2.5, 3, 3.5):
            add_looped(buffer, ukulele_strum(UKULELE_CHORDS[chord], beach_random) * UKULELE_VOLUME, at(start + when * beat))

        # Bongos and a shaker on every half beat
        for when, high in ((0, False), (1, True), (1.5, True), (2.5, False), (3, True)):
            add_looped(buffer, bongos[1 if high else 0], at(start + when * beat))
        for i in range(8):
            add_looped(buffer, shakes[i % 2], at(start + i * beat / 2))

        # The steel-drum melody (an octave lower than written, so it rings warm), with a soft bell an octave above
        for beat_in_bar, note, length in melody[bar_index]:
            freq = note_from_text(note)
            when = at(start + beat_in_bar * beat)
            add_looped(buffer, steel_pan(freq / 2, length * beat + 0.3) * PAN_VOLUME, when)
            add_looped(buffer, bell(freq, 0.5) * PAN_SPARKLE_VOLUME, when)

    save("music_beach.wav", buffer, 0.55)


# ---------- The sounds of the seaside (no words) ----------

BEACH_SECONDS = 42      # six waves of 7 seconds each, so the loop joins up wave to wave
WAVE_SECONDS = 7        # the same as the waves on screen (BeachMotion.WaveSeconds)


def wave_crash(beach_random):
    """One wave: the water rises with a low rumble, crashes in a burst of white noise, and hisses back down the sand."""
    samples = int(WAVE_SECONDS * SAMPLE_RATE)
    t = np.arange(samples) / SAMPLE_RATE
    noise = beach_random.standard_normal(samples)
    rumble = low_pass(noise, 0.985) * 8
    crash = low_pass(noise, 0.75)
    hiss = noise - low_pass(noise, 0.6)
    rise = np.clip(t / 1.6, 0, 1) * np.exp(-np.clip(t - 1.6, 0, None) * 1.2)      # the wave building and breaking
    wash = np.clip((t - 1.4) / 0.4, 0, 1) * np.exp(-np.clip(t - 1.8, 0, None) * 0.9)  # the hiss as it runs up and back
    return rumble * rise * 0.6 + crash * rise * 0.9 + hiss * wash * 0.35


def gull_call(beach_random):
    """A seagull: two or three high 'kee-ow' cries, each sliding down in pitch."""
    sound = np.zeros(int(1.6 * SAMPLE_RATE))
    for k in range(int(beach_random.integers(2, 4))):
        t = np.arange(int(0.38 * SAMPLE_RATE)) / SAMPLE_RATE
        pitch = 1900 - 800 * (t / t[-1]) ** 0.7 + 40 * np.sin(2 * np.pi * 28 * t)
        phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
        cry = np.sin(phase) + 0.5 * np.sin(2 * phase) + 0.25 * np.sin(3 * phase)
        cry *= np.clip(t / 0.03, 0, 1) * np.clip((t[-1] - t) / 0.12, 0, 1)
        start = int(k * 0.45 * SAMPLE_RATE)
        sound[start:start + len(cry)] += cry
    return low_pass(sound, 0.3)


def splash(beach_random):
    """Someone splashing in the shallow water."""
    samples = int(0.5 * SAMPLE_RATE)
    noise = beach_random.standard_normal(samples)
    return (noise - low_pass(noise, 0.7)) * envelope(samples, 0.01, 9)


def ball_bounce():
    """A beach ball bouncing: two soft, hollow 'bonk's."""
    sound = np.zeros(int(0.9 * SAMPLE_RATE))
    for k, start in enumerate((0.0, 0.5)):
        t = np.arange(int(0.25 * SAMPLE_RATE)) / SAMPLE_RATE
        pitch = 160 * (1 + 0.6 * np.exp(-t * 30))
        thump = np.sin(2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE) * np.exp(-t * 18) * (1 - 0.4 * k)
        sound[int(start * SAMPLE_RATE):int(start * SAMPLE_RATE) + len(thump)] += thump
    return sound


def ship_horn():
    """A big ship's horn far out at sea: a long, deep, two-note 'parp'."""
    t = np.arange(int(2.6 * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sign(np.sin(2 * np.pi * 110 * t)) * 0.4 + np.sin(2 * np.pi * 165 * t) * 0.6
    shape = np.clip(t / 0.25, 0, 1) * np.clip((t[-1] - t) / 0.5, 0, 1)
    return low_pass(tone * shape, 0.85)


def van_chime():
    """The ice-cream van's chime, far along the promenade: a little music-box tune."""
    tune = ["E5", "G5", "C6", "G5", "A5", "G5", "E5", "C5", "D5", "E5", "G5", "C6"]
    beat = 0.22
    sound = np.zeros(int((len(tune) * beat + 1.0) * SAMPLE_RATE))
    for i, note in enumerate(tune):
        ding = bell(note_from_text(note), 0.8)
        start = int(i * beat * SAMPLE_RATE)
        sound[start:start + len(ding)] += ding
    return low_pass(sound, 0.5)


def make_beach():
    beach_random = np.random.default_rng(64)
    buffer = smooth_noise(BEACH_SECONDS, 0.97) * 0.25                 # the endless soft sound of the sea
    wind = smooth_noise(BEACH_SECONDS, 0.995) * 0.6
    t = np.arange(len(wind)) / SAMPLE_RATE
    buffer += wind * (0.5 + 0.5 * np.sin(2 * np.pi * t / BEACH_SECONDS * 2)) # the breeze comes and goes

    def somewhere():
        return int(beach_random.uniform(0, len(buffer)))

    for k in range(BEACH_SECONDS // WAVE_SECONDS):                      # a wave every 7 seconds
        add_looped(buffer, wave_crash(beach_random) * 0.55, int(k * WAVE_SECONDS * SAMPLE_RATE))
    for _ in range(9):
        add_looped(buffer, gull_call(beach_random) * 0.13, somewhere())
    for _ in range(5):
        add_looped(buffer, splash(beach_random) * 0.12, somewhere())
    add_looped(buffer, ball_bounce() * 0.25, somewhere())
    add_looped(buffer, ball_bounce() * 0.2, somewhere())
    add_looped(buffer, ship_horn() * 0.12, int(9 * SAMPLE_RATE))
    add_looped(buffer, van_chime() * 0.09, int(25 * SAMPLE_RATE))
    save("ambience_beach.wav", buffer, 0.5)



# ---------- The sounds of the railway station (no words) ----------

RAILWAY_SECONDS = 40    # one loop


def steam_hiss(station_random, seconds):
    """The steam engine letting off steam: a soft, breathy hiss that swells and fades."""
    samples = int(seconds * SAMPLE_RATE)
    noise = station_random.standard_normal(samples)
    hiss = noise - low_pass(noise, 0.5)
    t = np.arange(samples) / SAMPLE_RATE
    return hiss * np.sin(np.pi * t / seconds) ** 2


def idle_chuff(station_random):
    """One slow 'chuff' of an engine waiting at the platform: a puff of low noise."""
    samples = int(0.5 * SAMPLE_RATE)
    noise = station_random.standard_normal(samples)
    return low_pass(noise, 0.9) * 4 * envelope(samples, 0.02, 7)


def train_horn_far():
    """A train's horn far away down the line: two long, soft, mellow notes together."""
    t = np.arange(int(2.2 * SAMPLE_RATE)) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * 311 * t) + np.sin(2 * np.pi * 392 * t) + 0.3 * np.sin(2 * np.pi * 622 * t)
    shape = np.clip(t / 0.15, 0, 1) * np.clip((t[-1] - t) / 0.4, 0, 1)
    return low_pass(tone * shape, 0.6)


def station_chime():
    """The station's announcement chime: ding - dong - ding (the announcement after it has no words)."""
    sound = np.zeros(int(2.4 * SAMPLE_RATE))
    for i, note in enumerate(["E5", "C5", "G5"]):
        ding = bell(note_from_text(note), 1.2)
        start = int(i * 0.55 * SAMPLE_RATE)
        sound[start:start + len(ding)] += ding
    return sound


def pigeon_coo(station_random):
    """A pigeon: a soft, low 'coo-roo-coo', wobbling in pitch."""
    sound = np.zeros(int(1.3 * SAMPLE_RATE))
    for k, (length, pitch) in enumerate(((0.25, 420), (0.35, 380), (0.3, 440))):
        t = np.arange(int(length * SAMPLE_RATE)) / SAMPLE_RATE
        wobble = pitch * (1 + 0.06 * np.sin(2 * np.pi * 9 * t))
        coo = np.sin(2 * np.pi * np.cumsum(wobble) / SAMPLE_RATE) * np.sin(np.pi * t / length)
        start = int(k * 0.38 * SAMPLE_RATE)
        sound[start:start + len(coo)] += coo
    return low_pass(sound, 0.6)


def make_railway():
    station_random = np.random.default_rng(57)
    buffer = smooth_noise(RAILWAY_SECONDS, 0.985) * 0.35          # the murmur of people waiting on the platform

    def somewhere():
        return int(station_random.uniform(0, len(buffer)))

    for k in range(RAILWAY_SECONDS // 2):                          # the engine chuffing slowly while it waits
        add_looped(buffer, idle_chuff(station_random) * 0.18, int(k * 2.0 * SAMPLE_RATE))
    for start in (4, 19, 31):                                       # steam hissing out now and then
        add_looped(buffer, steam_hiss(station_random, 3.0) * 0.25, int(start * SAMPLE_RATE))
    for _ in range(6):
        add_looped(buffer, pigeon_coo(station_random) * 0.12, somewhere())
    add_looped(buffer, station_chime() * 0.14, int(11 * SAMPLE_RATE))
    add_looped(buffer, train_horn_far() * 0.08, int(27 * SAMPLE_RATE))
    save("ambience_railway.wav", buffer, 0.5)



# ---------- The sounds of the space station (no words) ----------

SPACE_SECONDS = 40    # one loop


def machine_hum(seconds):
    """The station's machines: a deep, steady hum with a slow, gentle wobble."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    hum = np.sin(2 * np.pi * 55 * t) + 0.5 * np.sin(2 * np.pi * 110 * t) + 0.2 * np.sin(2 * np.pi * 165 * t)
    return hum * (0.85 + 0.15 * np.sin(2 * np.pi * t / 8.0))


def computer_beeps(space_random):
    """A few quick, soft computer beeps (like the control desk thinking)."""
    sound = np.zeros(int(1.2 * SAMPLE_RATE))
    for k in range(int(space_random.integers(2, 5))):
        t = np.arange(int(0.08 * SAMPLE_RATE)) / SAMPLE_RATE
        beep = np.sin(2 * np.pi * space_random.choice([880, 1046, 1318, 1568]) * t) * envelope(len(t), 0.005, 30)
        start = int(k * 0.15 * SAMPLE_RATE)
        sound[start:start + len(beep)] += beep
    return sound


def robot_bleep():
    """Bolt the robot: a happy little 'bee-boo-beep' that slides up and down."""
    sound = np.zeros(int(0.9 * SAMPLE_RATE))
    for k, (start_pitch, end_pitch) in enumerate(((700, 1100), (1100, 600), (800, 1400))):
        t = np.arange(int(0.18 * SAMPLE_RATE)) / SAMPLE_RATE
        pitch = start_pitch + (end_pitch - start_pitch) * t / t[-1]
        bleep = np.sign(np.sin(2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE)) * 0.5 * np.sin(np.pi * t / t[-1])
        start = int(k * 0.24 * SAMPLE_RATE)
        sound[start:start + len(bleep)] += bleep
    return low_pass(sound, 0.5)


def radio_crackle(space_random):
    """A crackly radio message from Earth, far away (just crackle and a soft tone - no words)."""
    samples = int(1.8 * SAMPLE_RATE)
    noise = space_random.standard_normal(samples)
    crackle = (noise - low_pass(noise, 0.4)) * (space_random.random(samples) > 0.97)
    t = np.arange(samples) / SAMPLE_RATE
    tone = np.sin(2 * np.pi * 1200 * t) * 0.3 * (np.sin(2 * np.pi * 3 * t) > 0)
    return (crackle * 2 + tone) * np.sin(np.pi * t / t[-1])


def make_space():
    space_random = np.random.default_rng(42)
    buffer = machine_hum(SPACE_SECONDS) * 0.25                        # the machines, always humming
    buffer += smooth_noise(SPACE_SECONDS, 0.9) * 0.15                 # the soft rush of air from the vents

    def somewhere():
        return int(space_random.uniform(0, len(buffer)))

    for _ in range(8):
        add_looped(buffer, computer_beeps(space_random) * 0.08, somewhere())
    for start in (6, 23):
        add_looped(buffer, robot_bleep() * 0.12, int(start * SAMPLE_RATE))
    add_looped(buffer, radio_crackle(space_random) * 0.08, int(15 * SAMPLE_RATE))
    add_looped(buffer, radio_crackle(space_random) * 0.07, int(33 * SAMPLE_RATE))
    save("ambience_space.wav", buffer, 0.45)


# ---------- The sounds of the zoo (no words) ----------

ZOO_SECONDS = 40    # one loop
ZOO_TUNE = ("zoo", 112, ["F", "G", "A", "A#", "C", "D", "E"], ["F", "A#", "C", "F", "D", "A#", "C", "C"], "marimba", 4, 0.45, 0.4, 13)


def slide_tone(start_pitch, end_pitch, seconds, buzz=0.0):
    """One sliding note, from start_pitch to end_pitch, softly in and out (buzz adds a rough, reedy edge)."""
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    pitch = start_pitch + (end_pitch - start_pitch) * t / t[-1]
    phase = 2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE
    tone = np.sin(phase) + buzz * (np.sin(2 * phase) * 0.6 + np.sin(3 * phase) * 0.4)
    return tone * np.sin(np.pi * t / t[-1]) ** 0.7


def elephant_trumpet():
    """An elephant far away: a brassy 'pa-RAAA' that rises and wobbles, then drops."""
    rise = slide_tone(380, 620, 0.25, buzz=0.9)
    hold = slide_tone(620, 560, 0.7, buzz=0.9)
    t = np.arange(len(hold)) / SAMPLE_RATE
    hold *= 1 + 0.25 * np.sin(2 * np.pi * 9 * t)
    return low_pass(np.concatenate([rise, hold]), 0.55)


def monkey_chatter(zoo_random):
    """Monkeys playing: a quick 'ooh-ooh-ooh-aah-aah'."""
    calls = []
    for k in range(int(zoo_random.integers(4, 7))):
        low = zoo_random.uniform(450, 600) if k < 3 else zoo_random.uniform(700, 900)
        calls.append(slide_tone(low, low * 1.6, 0.13, buzz=0.4))
        calls.append(silence(0.06))
    return low_pass(np.concatenate(calls), 0.4)


def parrot_squawk(zoo_random):
    """A parrot: a short, scratchy 'rawk!'"""
    length = int(0.22 * SAMPLE_RATE)
    t = np.arange(length) / SAMPLE_RATE
    tone = slide_tone(1500, 1100, 0.22, buzz=1.0)[:length]
    scratch = zoo_random.standard_normal(length) * 0.4
    return (tone + scratch) * np.sin(np.pi * t / t[-1])


def lion_roar_far():
    """A lion very far away: a low, soft rumble that swells and fades (not scary)."""
    seconds = 1.6
    t = np.arange(int(seconds * SAMPLE_RATE)) / SAMPLE_RATE
    pitch = 110 + 40 * np.sin(np.pi * t / seconds)
    rumble = np.sin(2 * np.pi * np.cumsum(pitch) / SAMPLE_RATE) + smooth_noise(seconds, 0.9)[:len(t)] * 0.6
    return low_pass(rumble * np.sin(np.pi * t / seconds) ** 2, 0.7)


def make_zoo():
    zoo_random = np.random.default_rng(7)
    buffer = breeze(ZOO_SECONDS) * 0.25                              # a soft breeze through the trees
    add_birds(buffer, 18, 0.4)                                       # lots of happy birds
    add_looped(buffer, elephant_trumpet() * 0.1, int(9 * SAMPLE_RATE))
    add_looped(buffer, elephant_trumpet() * 0.07, int(31 * SAMPLE_RATE))
    for start in (4, 19, 35):
        add_looped(buffer, monkey_chatter(zoo_random) * 0.09, int(start * SAMPLE_RATE))
    for start in (14, 26):
        add_looped(buffer, parrot_squawk(zoo_random) * 0.07, int(start * SAMPLE_RATE))
    add_looped(buffer, lion_roar_far() * 0.12, int(23 * SAMPLE_RATE))
    save("ambience_zoo.wav", buffer, 0.5)


# ---------- The sounds of the museum (no words) ----------

MUSEUM_SECONDS = 40    # one loop
MUSEUM_TUNE = ("museum", 88, ["E", "F#", "G", "A", "B", "C", "D"], ["E", "C", "A", "B", "E", "G", "D", "B"], "flute", 5, 0.22, 0.4, 17)


def echo(sound, delays, volumes):
    """A sound in a big stone hall: the sound, then softer, more muffled copies of it a little later."""
    longest = int(max(delays) * SAMPLE_RATE)
    out = np.concatenate([sound, silence(max(delays) + 0.05)])
    for delay, volume in zip(delays, volumes):
        start = int(delay * SAMPLE_RATE)
        copy = low_pass(sound, 0.6) * volume
        out[start:start + len(copy)] += copy
    return out[:len(sound) + longest + int(0.05 * SAMPLE_RATE)]


def footstep(step_random):
    """One soft footstep on a marble floor: a short, muffled tap."""
    length = int(0.07 * SAMPLE_RATE)
    t = np.arange(length) / SAMPLE_RATE
    tap = step_random.standard_normal(length) * np.exp(-t * 90) + np.sin(2 * np.pi * 180 * t) * np.exp(-t * 60) * 0.6
    return low_pass(tap, 0.75)


def footsteps_walking(step_random, steps):
    """Someone walking slowly across the hall, their steps echoing, getting a little louder then softer."""
    gap = step_random.uniform(0.5, 0.62)
    out = silence(steps * gap + 1.0)
    for k in range(steps):
        loud = np.sin(np.pi * (k + 0.5) / steps)
        add_looped(out, echo(footstep(step_random), [0.11, 0.24], [0.35, 0.15]) * loud, int(k * gap * SAMPLE_RATE))
    return out


def make_museum():
    museum_random = np.random.default_rng(23)
    buffer = smooth_noise(MUSEUM_SECONDS, 0.99) * 0.3                  # the soft hum of visitors far away in the halls
    buffer += clock_ticks(MUSEUM_SECONDS) * 0.035                      # the clock above the guard's desk
    for start in (2, 14, 27):
        add_looped(buffer, footsteps_walking(museum_random, int(museum_random.integers(7, 12))) * 0.16, int(start * SAMPLE_RATE))
    for start, note in ((10, "E"), (33, "B")):                         # a gentle chime, now and then
        add_looped(buffer, echo(bell(note_frequency(note, 5), 1.6), [0.2, 0.45], [0.3, 0.12]) * 0.05, int(start * SAMPLE_RATE))
    save("ambience_museum.wav", buffer, 0.45)


def make_music():
    # Menu: curious and friendly, in A minor, plucked
    make_tune("menu", 92, ["A", "B", "C", "D", "E", "F", "G"], ["A", "F", "D", "E", "A", "F", "G", "E"], "pluck", 4, 0.5, 0.45, 1)
    # Kitchen: bouncy and cosy, in D (dorian), plucked
    make_tune("kitchen", 100, ["D", "E", "F", "G", "A", "B", "C"], ["D", "G", "D", "A", "D", "G", "C", "A"], "pluck", 4, 0.5, 0.45, 2)
    # Garden: light and sunny, in G major, on a flute
    make_tune("garden", 96, ["G", "A", "B", "C", "D", "E", "F#"], ["G", "C", "D", "G", "E", "C", "D", "D"], "flute", 5, 0.22, 0.4, 3)
    # School: bright and cheerful, in C major, on a marimba
    make_tune("school", 108, ["C", "D", "E", "F", "G", "A", "B"], ["C", "F", "G", "C", "A", "F", "G", "G"], "marimba", 4, 0.45, 0.4, 4)
    # Birthday party: a real little party song (written out note by note, not made up at random)
    make_party_music()
    # Carnival: a merry fairground waltz on a band organ
    make_carnival_music()
    # Beach: a sunny island tune on steel drums and ukulele
    make_beach_music()
    # Railway: a busy, chugging tune in D major, plucked, like a train on its way
    make_tune("railway", 120, ["D", "E", "F#", "G", "A", "B", "C#"], ["D", "G", "A", "D", "B", "G", "A", "A"], "pluck", 4, 0.5, 0.45, 8)
    # Space: a slow, dreamy, floating tune on a soft flute
    make_tune("space", 84, ["A", "B", "C#", "D", "E", "F#", "G#"], ["A", "F#", "D", "E", "A", "C#", "D", "E"], "flute", 5, 0.25, 0.4, 11)
    # Zoo: a happy, bouncy tune in F major, on a marimba
    make_tune(*ZOO_TUNE)
    # Museum: a calm, curious tune in E minor, on a soft flute
    make_tune(*MUSEUM_TUNE)


# ---------------------------------------------------------------------------
# Main program
# ---------------------------------------------------------------------------

def main():
    wanted = sys.argv[1:] or ["ambience", "music"]
    if "ambience" in wanted:
        make_kitchen()
        make_garden()
        make_school()
        make_carnival()
        make_beach()
        make_railway()
        make_space()
        make_zoo()
        make_museum()
    if "music" in wanted:
        make_music()
    if "party" in wanted:
        make_party_music()
    if "carnival" in wanted:
        make_carnival()
        make_carnival_music()
    if "beach" in wanted:
        make_beach()
        make_beach_music()
    if "space" in wanted:
        make_space()
        make_tune("space", 84, ["A", "B", "C#", "D", "E", "F#", "G#"], ["A", "F#", "D", "E", "A", "C#", "D", "E"], "flute", 5, 0.25, 0.4, 11)
    if "zoo" in wanted:
        make_zoo()
        make_tune(*ZOO_TUNE)
    if "museum" in wanted:
        make_museum()
        make_tune(*MUSEUM_TUNE)
    if "railway" in wanted:
        make_railway()
        make_tune("railway", 120, ["D", "E", "F#", "G", "A", "B", "C#"], ["D", "G", "A", "D", "B", "G", "A", "A"], "pluck", 4, 0.5, 0.45, 8)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

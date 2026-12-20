"""
generate_kokoro_voices.py

Makes every character's voice lines with Kokoro, a free text-to-speech model that sounds much more natural
than the two built-in Windows voices. It runs offline on this computer (no internet needed after the first
download) and its licence (Apache 2.0) lets you use the voices in a game you sell.

It uses the SAME lines and the SAME output files as generate_puzzle_voices.py (the line lists live there),
so the game needs no changes: e.g. "osei_again" is still saved as SpacePuzzles/Resources/EarlyAlarm/osei_again.wav.

What you need (once):
    pip install kokoro-onnx soundfile
    The two model files (about 350 MB) are downloaded into kokoro_models/ the first time you run this.

How to use:
    python generate_kokoro_voices.py Greetings        -> everyone's "Say hello" (a quick way to hear every voice)
    python generate_kokoro_voices.py EarlyAlarm       -> one puzzle's voices
    python generate_kokoro_voices.py                  -> every puzzle (takes a while)
    python generate_kokoro_voices.py --all-voices     -> one test sentence in EVERY English Kokoro voice,
                                                         saved in kokoro_models/voice_samples/, to help pick other voices

To change a character's voice: edit their entry in CHARACTER_VOICES below, then run their puzzles again.
"""

# os builds file paths, re finds times and words in the text, sys reads the command line
import os
import re
import sys

# urllib downloads the model files the first time
import urllib.request

# numpy does the sound maths, soundfile writes the .wav files
import numpy
import soundfile

# The Kokoro voice model (runs with onnxruntime, no GPU needed)
from kokoro_onnx import Kokoro

# The existing generators: we reuse their lists of lines and the folders they go to
import generate_audio
import generate_puzzle_voices


# ---------------------------------------------------------------------------
# Settings
# ---------------------------------------------------------------------------

# This script's folder, and the folder for the model files (they are big, so .gitignore keeps them out of git)
SCRIPT_FOLDER = os.path.dirname(os.path.abspath(__file__))
MODEL_FOLDER = os.path.join(SCRIPT_FOLDER, "kokoro_models")
MODEL_FILE = os.path.join(MODEL_FOLDER, "kokoro-v1.0.onnx")
VOICES_FILE = os.path.join(MODEL_FOLDER, "voices-v1.0.bin")

# Where the model files are downloaded from (the kokoro-onnx project's releases)
DOWNLOAD_ADDRESS = "https://github.com/thewh1teagle/kokoro-onnx/releases/download/model-files-v1.0/"

# Where "--all-voices" puts its test files (not part of the game; inside kokoro_models, so git ignores them too)
SAMPLES_FOLDER = os.path.join(MODEL_FOLDER, "voice_samples")

# The sentence every voice says in "--all-voices"
SAMPLE_SENTENCE = "Hello! Somebody took the cake at 5:30, and I think I know who did it."

# Loudness: every line is made equally loud, with its loudest moment at 90% of the maximum
PEAK_LOUDNESS = 0.9

# A tiny bit of silence before and after each line (in seconds), so the first word is never cut off
EDGE_SILENCE_SECONDS = 0.05

# The language accent Kokoro reads with: American English, or British English (closer to Indian English)
AMERICAN = "en-us"
BRITISH = "en-gb"


# Make one character's voice.
#   voice: a Kokoro voice name, or a mix of voices with how much of each, e.g. {"af_sarah": 0.6, "hf_alpha": 0.4}
#          (mixing in an Indian voice "hf_.../hm_..." gives a soft Indian accent)
#   speed: 1.0 = normal, smaller = slower, bigger = quicker
#   pitch: 1.0 = no change, a little bigger = a little higher (used gently, for children), smaller = deeper
#   lang:  AMERICAN or BRITISH reading
def Voice(voice, speed=1.0, pitch=1.0, lang=AMERICAN):
    return {"voice": voice, "speed": speed, "pitch": pitch, "lang": lang}


# Which voice each character uses. Kokoro has no children's voices, so the children use young, light voices
# raised only a tiny bit (raising more would sound like a cartoon chipmunk). Voice names: a = American,
# b = British, h = Hindi (Indian), i = Italian; then f = female, m = male.
CHARACTER_VOICES = {
    # The family (kitchen, and everywhere else)
    "rohan": Voice({"af_sky": 0.55, "am_puck": 0.45}, speed=1.0, pitch=1.06),   # a lively boy
    "meera": Voice("af_heart", speed=1.0, pitch=1.06),                          # a bright, curious girl
    "dad": Voice("am_michael", speed=0.95),                                     # calm and warm
    "mom": Voice({"af_sarah": 0.6, "hf_alpha": 0.4}, speed=1.05, lang=BRITISH), # quick and busy
    "dadi": Voice({"hf_beta": 0.65, "bf_alice": 0.35}, speed=0.88, pitch=0.96, lang=BRITISH),  # a gentle grandma
    "raju": Voice({"hm_omega": 0.6, "am_adam": 0.4}, speed=0.95, lang=BRITISH),  # the family's friendly helper

    # School
    "aarav": Voice({"af_nova": 0.5, "am_echo": 0.5}, speed=1.05, pitch=1.08),   # a lively boy
    "priya": Voice("af_kore", speed=1.0, pitch=1.08),                           # a clever girl
    "sharma": Voice({"bf_emma": 0.7, "hf_alpha": 0.3}, speed=0.95, lang=BRITISH),  # the teacher: calm and clear
    "kapoor": Voice({"bm_george": 0.6, "hm_psi": 0.4}, speed=0.9, lang=BRITISH),   # the principal: deep and slow
    "gopal": Voice({"hm_psi": 0.6, "am_eric": 0.4}, speed=1.05, lang=BRITISH),     # the watchman: quick and cheerful

    # Birthday party
    "mystico": Voice("bm_fable", speed=0.9, lang=BRITISH),                      # the magician: slow and theatrical

    # Carnival
    "singh": Voice({"am_onyx": 0.55, "hm_omega": 0.45}, speed=0.95, lang=BRITISH),  # big and cheerful
    "bubbles": Voice("am_puck", speed=1.1, pitch=1.1),                          # a bouncy clown
    "rosa": Voice("af_aoede", speed=1.05),                                      # warm and chatty

    # Beach
    "kiran": Voice("af_river", speed=1.08),                                     # a sporty lifeguard
    "joe": Voice("am_eric", speed=1.0, pitch=1.03),                             # the jolly ice-cream man
    "pinto": Voice("am_santa", speed=0.88),                                     # an old sea captain

    # Railway
    "bose": Voice({"bm_daniel": 0.6, "hm_omega": 0.4}, speed=0.95, lang=BRITISH),  # the proper station master
    "lata": Voice({"hf_alpha": 0.6, "af_bella": 0.4}, speed=1.05, lang=BRITISH),   # the warm, chatty chai seller
    "fernandes": Voice("am_fenrir", speed=1.0),                                 # the hearty engine driver

    # Space station
    "asha": Voice({"af_bella": 0.6, "hf_beta": 0.4}, speed=0.97, lang=BRITISH),    # the calm commander
    "osei": Voice("bm_lewis", speed=0.93, lang=BRITISH),                        # the thoughtful scientist
    "marco": Voice({"am_liam": 0.6, "im_nicola": 0.4}, speed=1.08),             # the loud, happy Italian chef

    # Zoo
    "tara": Voice({"af_jessica": 0.6, "hf_beta": 0.4}, speed=1.03),            # the cheerful zookeeper
    "gupta": Voice({"hm_omega": 0.55, "bm_george": 0.45}, speed=0.97, pitch=0.98, lang=BRITISH),  # the jolly shopkeeper
    "leo": Voice({"am_echo": 0.6, "am_liam": 0.4}, speed=1.05, pitch=1.02),    # the young, keen zoo guide

    # Museum
    "das": Voice({"hm_psi": 0.55, "bm_lewis": 0.45}, speed=0.94, pitch=0.98, lang=BRITISH),  # the kind, careful guard
    "iyer": Voice({"bf_isabella": 0.6, "hf_alpha": 0.4}, speed=0.96, lang=BRITISH),         # the calm, clever curator
    "nina": Voice({"bf_lily": 0.5, "af_alloy": 0.5}, speed=1.06, pitch=1.02),               # the bubbly young guide
}

# Words Kokoro says wrongly, spelled the way they sound (only used for speaking - the game's text is unchanged)
SAY_IT_LIKE = {
    "Namaste": "Nahmastay",
    "Dadi": "Dahdee",
    "Arre": "Uh-ray",
    "Osei": "Ohsay",
    "Asha": "Aasha",
    "Priya": "Preeya",
    "Kiran": "Keerun",
    "Buona": "Bwohna",
    "ji": "jee",
    "Mr.": "Mister",
    "Mrs.": "Missis",
    "Dr.": "Doctor",
    "Iyer": "Eye-yer",
}

# Words in capitals that should be spelled out letter by letter (all other capital words are just said louder)
SPELLED_WORDS = {"TV"}

# Number words for reading clock times
NUMBER_WORDS = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
                "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
TENS_WORDS = {2: "twenty", 3: "thirty", 4: "forty", 5: "fifty"}


# Every puzzle's lines, by folder name. Puzzle 1 ("The Missing Cake") keeps its lines in generate_audio.py,
# so they are added here too.
ALL_LINES = dict(generate_puzzle_voices.ALL_PUZZLE_LINES)
ALL_LINES["MissingCake"] = {line["file_name"][:-len(".wav")]: line["text"] for line in generate_audio.DIALOGUE_LINES}

# The folder each puzzle's voices are saved in
LINE_FOLDERS = dict(generate_puzzle_voices.PUZZLE_FOLDERS)
LINE_FOLDERS["MissingCake"] = generate_puzzle_voices.RESOURCES_FOLDER


# ---------------------------------------------------------------------------
# Getting the text ready to speak
# ---------------------------------------------------------------------------

# Say a number from 0 to 59 in words
def number_in_words(number):
    if number < 20:
        return NUMBER_WORDS[number]
    tens, ones = divmod(number, 10)
    return TENS_WORDS[tens] + ("" if ones == 0 else " " + NUMBER_WORDS[ones])


# Say a clock time the natural way: "5:00" -> "five", "11:40" -> "eleven forty", "5:05" -> "five oh five".
# (The game always WRITES times in digits; this is only how the voice reads them aloud.)
def time_in_words(match):
    hours, minutes = int(match.group(1)), int(match.group(2))
    if minutes == 0:
        return number_in_words(hours)
    if minutes < 10:
        return number_in_words(hours) + " oh " + NUMBER_WORDS[minutes]
    return number_in_words(hours) + " " + number_in_words(minutes)


# Make a line easy for Kokoro to read naturally
def text_to_speak(text):
    text = text.replace("*", "")                                          # no stars around words like *Yawn*
    text = re.sub(r"\b(\d{1,2}):(\d{2})\b", time_in_words, text)          # clock times in words
    text = re.sub(r"\s+-\s+", ", ", text)                                  # a dash between words is a short pause
    for word, spoken in SAY_IT_LIKE.items():
        text = re.sub(r"(?<![\w.])" + re.escape(word) + r"(?![\w])", spoken, text)
    # Capital words like "MY" are said as normal words (Kokoro might spell some of them out letter by letter)
    text = re.sub(r"\b[A-Z]{2,}\b", lambda m: m.group(0) if m.group(0) in SPELLED_WORDS else m.group(0).lower(), text)
    return text


# ---------------------------------------------------------------------------
# Making the sound
# ---------------------------------------------------------------------------

# Download the model files if they are not here yet
def make_sure_model_is_here():
    os.makedirs(MODEL_FOLDER, exist_ok=True)
    for path in (MODEL_FILE, VOICES_FILE):
        if os.path.exists(path):
            continue
        print("Downloading", os.path.basename(path), "(only the first time)...")
        try:
            urllib.request.urlretrieve(DOWNLOAD_ADDRESS + os.path.basename(path), path)
        except Exception as error:
            # No internet, or the download address moved
            sys.exit("Could not download " + os.path.basename(path) + ": " + str(error))


# Turn a voice name or a mix of voices into Kokoro's voice "style" numbers
def voice_style(kokoro, voice):
    if isinstance(voice, str):
        return kokoro.get_voice_style(voice)
    return sum(kokoro.get_voice_style(name) * share for name, share in voice.items())


# Raise or lower a voice a little by stretching or squeezing the sound (like playing a record faster or slower)
def change_pitch(samples, pitch):
    if pitch == 1.0:
        return samples
    new_length = int(len(samples) / pitch)
    old_positions = numpy.arange(new_length) * pitch
    return numpy.interp(old_positions, numpy.arange(len(samples)), samples).astype(numpy.float32)


# ---------- Sounds that are not words: "Shhh" and "Mmm" ----------
# Kokoro reads these out as letters ("S, H, H, H" and "M, M, M"), so they are made in another way.
SHHH = re.compile(r"\b[Ss][Hh]{2,}\b[.,!]*\s*")      # "Shhh! " or "shh, "
SHHH_SECONDS = 0.6
PAUSE_AFTER_SHHH = 0.2
PAUSE_BEFORE_SHHH = 0.3
SHHH_LOUDNESS = 0.35                                   # compared with the loudest part of the character's speech
MMM = re.compile(r"\b[Mm]{2,}\b")
MMM_SOUND = "m\u02c8\u02d0\u02d0"                      # one long "m" (in Kokoro's sound letters)


# A long, soft "Shhh" in this character's own voice: take the "sh" from a sentence full of them, and hold it
# (Kokoro can't hold it by itself: it adds a vowel, like "shuh")
def make_shhh(kokoro, style, speed, lang):
    samples, sample_rate = kokoro.create("Show me the shiny shoe shop.", voice=style, speed=speed, lang=lang)
    size = int(sample_rate * 0.02)
    window = numpy.hanning(size)
    pitches = numpy.fft.rfftfreq(size, 1 / sample_rate)
    frames = [numpy.abs(numpy.fft.rfft(samples[start:start + size] * window)) ** 2
              for start in range(0, len(samples) - size, size // 2)]
    frames = [power for power in frames if power.sum() > 0.002 * max(f.sum() for f in frames)]   # no silence

    # The "sh" parts are hissy (mostly high sounds); the vowels are much lower
    hiss = [(power * pitches).sum() / power.sum() for power in frames]
    hush = [power / power.sum() for power, high in zip(frames, hiss) if 3500 < high < 7000]
    if not hush:
        raise ValueError("no 'sh' sound found in this voice")
    colour = numpy.sqrt(numpy.mean(hush, axis=0))      # what this voice's "sh" sounds like

    # Soft noise with that same colour, fading in quickly and out slowly (the same every time it is made)
    count = int(sample_rate * SHHH_SECONDS)
    noise = numpy.fft.rfft(numpy.random.default_rng(1).standard_normal(count))
    noise *= numpy.interp(numpy.fft.rfftfreq(count, 1 / sample_rate), pitches, colour)
    shhh = numpy.fft.irfft(noise, count)
    time = numpy.arange(count) / sample_rate
    shhh *= numpy.clip(time / 0.06, 0, 1) * numpy.clip((SHHH_SECONDS - time) / 0.22, 0, 1)
    return (shhh / numpy.max(numpy.abs(shhh))).astype(numpy.float32), sample_rate


# Say some words; a "Mmm" in them is said as one long "m"
def say_words(kokoro, text, style, speed, lang):
    if not MMM.search(text):
        return kokoro.create(text, voice=style, speed=speed, lang=lang)
    sounds = ""
    at = 0
    for mmm in MMM.finditer(text):
        before = text[at:mmm.start()].strip()
        if before:
            sounds += kokoro.tokenizer.phonemize(before, lang) + " "
        sounds += MMM_SOUND
        at = mmm.end()
    rest = text[at:]
    comma = re.match(r"[.,!?]*", rest).group(0)        # keep the pause right after the "Mmm"
    sounds += comma + " " + kokoro.tokenizer.phonemize(rest[len(comma):].strip(), lang)
    return kokoro.create(sounds, voice=style, speed=speed, lang=lang, is_phonemes=True)


# Say a whole line: the words as usual, with a real "Shhh" wherever the line has one
def say_line(kokoro, text, style, speed, lang):
    if not SHHH.search(text):
        return say_words(kokoro, text, style, speed, lang)
    shhh, sample_rate = make_shhh(kokoro, style, speed, lang)
    words = [say_words(kokoro, part, style, speed, lang)[0] if part.strip() else None for part in SHHH.split(text)]
    loudest = max((numpy.max(numpy.abs(w)) for w in words if w is not None), default=1.0)

    def pause(seconds):
        return numpy.zeros(int(sample_rate * seconds), dtype=numpy.float32)

    pieces = []
    for i, spoken in enumerate(words):
        if i > 0:
            pieces += ([pause(PAUSE_BEFORE_SHHH)] if pieces else []) + [shhh * loudest * SHHH_LOUDNESS, pause(PAUSE_AFTER_SHHH)]
        if spoken is not None:
            pieces.append(spoken)
    return numpy.concatenate(pieces), sample_rate


# Speak one line with a character's voice and save it as a 16-bit .wav file
def speak_line(kokoro, character_voice, text, path):
    pitch = character_voice["pitch"]
    # Raising the pitch also speeds the voice up, so Kokoro speaks a little slower first to make up for it
    samples, sample_rate = say_line(kokoro, text_to_speak(text), voice_style(kokoro, character_voice["voice"]),
                                    character_voice["speed"] / pitch, character_voice["lang"])
    samples = change_pitch(samples, pitch)

    loudest = numpy.max(numpy.abs(samples))
    if loudest > 0:
        samples = samples * (PEAK_LOUDNESS / loudest)
    silence = numpy.zeros(int(sample_rate * EDGE_SILENCE_SECONDS), dtype=numpy.float32)
    samples = numpy.concatenate([silence, samples, silence])

    soundfile.write(path, samples, sample_rate, subtype="PCM_16")


# Make every voice file of one puzzle. A file name like "osei_again" uses Dr. Osei's voice:
# the part before "_" says whose voice it is.
def make_puzzle_voices(kokoro, puzzle_folder):
    output_folder = os.path.join(LINE_FOLDERS[puzzle_folder], puzzle_folder)
    os.makedirs(output_folder, exist_ok=True)
    for file_name, text in ALL_LINES[puzzle_folder].items():
        character = file_name.split("_")[0]
        path = os.path.join(output_folder, file_name + ".wav")
        try:
            speak_line(kokoro, CHARACTER_VOICES[character], text, path)
            print("Created", path)
        except Exception as error:
            # e.g. a character with no voice in CHARACTER_VOICES, or the file is open in another program
            print("Error creating", path, ":", error)


# Say the test sentence in every English voice Kokoro has, so you can listen and pick
def make_all_voice_samples(kokoro):
    os.makedirs(SAMPLES_FOLDER, exist_ok=True)
    english = [name for name in kokoro.get_voices() if name[0] in "abh"]  # American, British and Indian voices
    for name in english:
        lang = AMERICAN if name[0] == "a" else BRITISH
        path = os.path.join(SAMPLES_FOLDER, name + ".wav")
        speak_line(kokoro, Voice(name, lang=lang), SAMPLE_SENTENCE, path)
        print("Created", path)


# Make the puzzles named on the command line, or every puzzle if none is named
def main():
    make_sure_model_is_here()
    kokoro = Kokoro(MODEL_FILE, VOICES_FILE)

    if "--all-voices" in sys.argv:
        make_all_voice_samples(kokoro)
        return

    wanted = sys.argv[1:] or list(ALL_LINES)
    for puzzle_folder in wanted:
        if puzzle_folder not in ALL_LINES:
            print("Unknown puzzle:", puzzle_folder)
            continue
        make_puzzle_voices(kokoro, puzzle_folder)


# Only run main() when this file is executed directly (not when imported)
if __name__ == "__main__":
    main()

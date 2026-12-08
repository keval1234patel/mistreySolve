# Audio generators

Python scripts that create the game's sounds. They save straight into the Unity project, into the
folders the game loads sounds from. You only need them to make new sounds or change existing ones.

> **Voices: always use Kokoro.** Make every voice line with `generate_kokoro_voices.py` (natural, free, offline).
> The old Windows-voice scripts (`generate_puzzle_voices.py`, `generate_audio.py`) are no longer used to make voices.
> They only hold the lines that the Kokoro script reads. Needs `pip install kokoro-onnx soundfile`.

## What you need

- Python 3
- Two packages: `pip install pyttsx3 numpy`
- Windows text-to-speech voices (Microsoft David and Zira come with Windows)

## The scripts

| Script | What it makes | Saved to |
|---|---|---|
| `generate_audio.py` | Puzzle 1 voices (`rohan.wav`, `meera.wav`, `dad.wav`) and the "clue found" ding (`clue_found.wav`) | `Assets/StarterPuzzles/Resources/MissingCake/` and `Assets/Common/Audio/` |
| `generate_puzzle_voices.py` | The voices of every other puzzle (kitchen, garden, school, birthday party, carnival and beach), and every character's "Say hello" greeting | `Assets/<Category>/Resources/<Puzzle>/` and `Assets/Common/Resources/Greetings/` |
| `generate_kokoro_voices.py` | **The natural voices (use this one for voices).** The same lines and files as `generate_puzzle_voices.py` and puzzle 1, but spoken by Kokoro, a free offline voice model, with its own voice for every character (set in `CHARACTER_VOICES`). Needs `pip install kokoro-onnx soundfile`; the model files (about 350 MB) download into `kokoro_models/` the first time and are kept out of git. `--all-voices` saves a test sentence in every English Kokoro voice to `kokoro_models/voice_samples/`, to help choose voices. | the same folders as the two scripts above |
| `generate_ambience.py` | Background sounds for each place (kitchen clock and fridge, garden birds and breeze, children playing at school; the birthday party has music only; the carnival's rides, popcorn, bells, slide whistles and far-away fireworks, with no words; the beach's waves, seagulls, splashes and the ice-cream van's chime), and the seven music tunes (menu, kitchen, garden, school, a written-out party song, a carnival waltz and a steel-drum beach tune). All made by the script itself, no downloads. | `Assets/Common/Resources/Sounds/` |
| `generate_celebration.py` | The 2-second fanfare and firecrackers played when a puzzle is solved (`puzzle_solved.wav`) | `Assets/Common/Audio/` |

## How to run them

Open a terminal in this folder, then:

```
python generate_audio.py
python generate_kokoro_voices.py Greetings    # natural voices: everyone's "Say hello"
python generate_kokoro_voices.py              # natural voices: every puzzle (about 45 minutes)
python generate_puzzle_voices.py MuddyFootprints
python generate_puzzle_voices.py Greetings   # every "Say hello", including the party ones (e.g. meera_party.wav)
python generate_puzzle_voices.py CandyFloss  # one carnival puzzle's voices
python generate_ambience.py carnival     # the carnival's background sound and waltz
python generate_ambience.py beach        # the beach's background sound and island tune
python generate_puzzle_voices.py
python generate_celebration.py
```

- `generate_puzzle_voices.py` with a puzzle name makes only that puzzle's voices; with no name it makes all of them.
- Running a script **replaces** the existing sound files. Unity re-imports them when you switch back to it.

## Different voices for every character

Windows only has two built-in voices, David (a man) and Zira (a woman). To give all twelve characters
their own voice, `generate_puzzle_voices.py` changes the speed and the pitch of each recording
(see `SUSPECT_VOICES` in the script):

| Character | Voice |
|---|---|
| Rohan | David |
| Meera | Zira |
| Dad | David, slower |
| Raju (gardener) | David, deeper and calmer |
| Aarav | David, higher (a lively boy) |
| Priya | Zira, higher (a young girl) |
| Mrs. Sharma (teacher) | Zira, a little deeper, calm and clear |
| Mr. Kapoor (principal) | David, much deeper and slow |
| Gopal (watchman) | David, a little deeper and quick |
| Mom | Zira, a little deeper than Meera and quick |
| Dadi (grandma) | Zira, deeper and slow |
| Mr. Mystico (magician) | David, slow and theatrical |

## Adding voices for a new puzzle

1. Open `generate_puzzle_voices.py` and add the puzzle to `PUZZLE_LINES` (kitchen), `GARDEN_PUZZLE_LINES`
   (garden) or `SCHOOL_PUZZLE_LINES` (school) or `PARTY_PUZZLE_LINES` (party), with the same lines the suspects say in the puzzle's C# file.
2. Run `python generate_puzzle_voices.py <PuzzleFolder>`.
3. In the puzzle's C# file, give each suspect their line with `Say(suspect, "rohan", "...")`.

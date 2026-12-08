# Coding Standards

Rules to follow whenever making changes to this project.

## 1. Always read the Unity console after making changes

- After every code or scene change, read the Unity console and check for errors, warnings and exceptions.
- If anything is broken, fix it and read the console again until it is clean.
- Fixes must not change how the game plays. Prefer the safest fix that keeps current behaviour.
- How to read it:
  - Use the Unity MCP console tool (`read_console`) when it is available.
  - If the MCP tools are not loaded, read the project log instead: `Logs/Editor.log` (look for `error CS`, `Exception`, `NullReference`, `warning`).
- Ignore Unity's own network or licensing noise, such as `Curl error` or `Licensing::Module`.

## 2. Popups must fit their text

- If text in a popup or panel is long and gets cut off, make the popup a little bigger so all the text fits.
- Grow the popup only as much as needed, and keep it centred and on-screen at common resolutions.
- Do not shrink the font or shorten the text to make it fit, unless asked.

## 3. Use the Kokoro model to make all voice audio

- From now on, make every character voice line with Kokoro: `Tools/AudioGenerators/generate_kokoro_voices.py`.
- Do not use the old Windows voices (`generate_puzzle_voices.py` or `generate_audio.py`) to make voice files any more. Those scripts only hold the line lists that the Kokoro script reads.
- To add or change a line: edit the line in `generate_puzzle_voices.py` (it must match the C# script), then run `python generate_kokoro_voices.py <PuzzleFolder>`.
- A new character needs a voice in `CHARACTER_VOICES` in `generate_kokoro_voices.py`. Keep voices natural: change the pitch only a little.
- The Kokoro model files (`Tools/AudioGenerators/kokoro_models/`, about 350 MB) are git-ignored and not part of the game. The script downloads them again if they are missing.

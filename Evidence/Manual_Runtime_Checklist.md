# Manual runtime evidence checklist

Use this during a real run of the Unity game. Check a box only after the action succeeds in the running game. Save the screen recording or screenshots with the date and build/version in the filename.

## Before recording

- [ ] Open the current Unity project and confirm the version shown in ProjectSettings/ProjectVersion.txt.
- [ ] Record the commit or version being tested.
- [ ] Start a screen recording with game audio if available. Keep the controls and game state visible.
- [ ] Do not edit old footage to make it look like a new test.

## Required runtime demonstrations

### R01 — working project foundation

- [ ] Show the game starting, the current scene, and a playable level.
- [ ] Show the main controls and a complete short gameplay segment.
- [ ] Point out which code and assets you personally made or changed.

### R02 — saved progress

- [ ] Complete or unlock a level, then exit the game completely.
- [ ] Reopen the game and show the same progress restored.
- [ ] If practical, also show the invalid-save recovery test without overwriting your normal save.

### R03 — branching story

- [ ] Play the evacuation ending from the final relay.
- [ ] Restart or load a clean test save and play the archive ending.
- [ ] Keep each ending screen visible long enough to read.

### R04 — persistent settings

- [ ] Change a robot color or cosmetic.
- [ ] Exit and reopen the game.
- [ ] Show the setting still selected.

### R06 — reusable dialogue

- [ ] Trigger dialogue in two different situations or sectors.
- [ ] Show the text and interaction that advances it.
- [ ] Explain where a developer adds another dialogue entry.

### R09 — modular architecture

- [ ] Show the architecture map in Evidence/ARCHITECTURE.md.
- [ ] Open the named source files and explain one input-to-gameplay path and each class responsibility.
- [ ] Identify the documented change and its focused regression checks.

### R11 — safe input and data handling

- [ ] Show the documented threat and validation rules in Evidence/SECURITY.md.
- [ ] Demonstrate invalid input handling with a test save or automated checks.
- [ ] Do not expose private tokens, personal data, or your normal save file.

### R12 — performance improvement

- [ ] Show the before/after measurement and repeatable benchmark steps in Evidence/PERFORMANCE.md.
- [ ] Explain what changed, what was measured, and the limits of the benchmark.

### R13 — external playtest and revision

- [ ] Have three real, consenting people try the game independently.
- [ ] Ask each person to complete the same short task without coaching.
- [ ] Save their actual feedback. Do not write answers for them.
- [ ] Pick one observed issue, make a fix, and retest the same task.
- [ ] Record the fix and retest evidence in the playtest log.

## Files to save

Use clear names, for example:

- `Evidence/Runtime_R02_SaveRestore_YYYY-MM-DD.mp4`
- `Evidence/Runtime_R03_Endings_YYYY-MM-DD.mp4`
- `Evidence/Runtime_R04_Settings_YYYY-MM-DD.mp4`
- `Evidence/Playtest_Log_YYYY-MM-DD.md`

Keep the capture focused and honest. A code-model check is useful evidence, but it does not replace a live demonstration when the requirement asks for one.

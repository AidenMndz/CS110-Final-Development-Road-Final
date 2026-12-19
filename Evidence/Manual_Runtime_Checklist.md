# Recording checklist

Start with the current standalone macOS build. Name each recording with the requirement ID, feature, and date. Keep the full action visible; do not splice separate attempts into one continuous test.

## Prepare

- [ ] Confirm the current app opens and note its build name/version.
- [ ] Start the screen recording with the game window and readable controls visible.
- [ ] Save the finished files in `Evidence/` and add links to [README.md](README.md).
- [ ] If a feature fails, record the failure accurately and report it instead of claiming it passed.

## Selected requirement demonstrations

### R01 — Working project foundation

- [ ] Show the standalone app opening, main menu, controls, and a playable level.
- [ ] Capture a short unedited gameplay segment.
- [ ] Explain which code you worked on and how to run the project.

### R02 — Save and restore progress

- [ ] Make a visible progress change, close the app fully, reopen it, and show the change restored.
- [ ] Demonstrate invalid-save recovery only with a separate test save/profile.

### R03 — Branching story or mission state

- [ ] Show the evacuation ending.
- [ ] Show the archive ending from a separate run or clean save.
- [ ] Show the choice/condition that leads to each outcome.

### R04 — Persistent settings

- [ ] Change a robot color or cosmetic, close and reopen the app, and show the setting persisted.

### R06 — Reusable dialogue

- [ ] Trigger dialogue in two situations or sectors.
- [ ] Show how the player advances the dialogue.
- [ ] Explain where another dialogue entry is added in the project.

### R08 — Accessible controls and interface

- [ ] Show keyboard controls, readable contrast, and clear feedback in the game.
- [ ] Show one accessibility improvement being tried by a user and record what changed for them.

### R09 — Modular architecture

- [ ] Open [ARCHITECTURE.md](ARCHITECTURE.md) and explain the module diagram in your own words.
- [ ] Trace one input from `RelayOutpost` through `Delivery` to the visible game result.
- [ ] Explain the documented change and its focused regression checks.

### R10 — Automated regression tests

- [ ] Show the command and result for `dotnet run --project Checks/Checks.csproj -p:UseAppHost=false`.
- [ ] Show the injected-defect result from `bash Checks/verify-defect.sh`.
- [ ] Explain one normal case, one boundary case, and one failure case.

### R11 — Secure input and data handling

- [ ] Explain the threats and validation rules in [SECURITY.md](SECURITY.md).
- [ ] Show invalid values handled safely using tests or a separate test profile.
- [ ] Do not expose personal data, credentials, or your normal save file.

### R12 — Performance improvement

- [ ] Show the before/after results and method in [PERFORMANCE.md](PERFORMANCE.md).
- [ ] Explain what was optimized, what was measured, and the benchmark limits.

### R15 — Three distinct levels or scenarios

- [ ] Show three meaningfully different scenarios, including visual or puzzle differences.
- [ ] Identify the shared systems used across them.

### R22 — Repeatable build and release pipeline

- [ ] Show the build command or Unity build action and its successful result.
- [ ] Show the versioned artifact name and the checks run before building.
- [ ] Explain how to return to the prior working build using the notes in the project README.

## If R13 is selected — External playtest and revision

- [x] Three people submitted consented form responses; see [Playtest_Log_2026-12-18.md](Playtest_Log_2026-12-18.md).
- [ ] Record one tester repeating the route after the lift-guidance fix and whether they find the remaining cells without help.
- [ ] Add the live retest result and recording link to the playtest log.

## Add recordings here

Use clear filenames, for example:

- `Runtime_R01_Standalone_YYYY-MM-DD.mp4`
- `Runtime_R02_SaveRestore_YYYY-MM-DD.mp4`
- `Runtime_R03_BothEndings_YYYY-MM-DD.mp4`
- `Runtime_R04_Settings_YYYY-MM-DD.mp4`
- `Runtime_R06_Dialogue_YYYY-MM-DD.mp4`
- `Runtime_R08_Accessibility_YYYY-MM-DD.mp4`
- `Runtime_R09_CodeWalkthrough_YYYY-MM-DD.mp4`
- `Runtime_R10_RegressionTests_YYYY-MM-DD.mp4`
- `Runtime_R15_ThreeScenarios_YYYY-MM-DD.mp4`
- `Runtime_R22_BuildPipeline_YYYY-MM-DD.mp4`

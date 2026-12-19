# Evidence index

This folder contains project evidence. Match it to the requirements currently selected in the course portal before submitting.

## Source and automated checks

- Updated lift guidance: `Assets/Delivery.cs` and `Assets/RelayOutpost.cs`.
- Test source: `Checks/Program.cs`.
- Latest automated run: [Verification_2026-12-18.md](Verification_2026-12-18.md).
- Full test output: [GameplayChecks_2026-12-18.txt](GameplayChecks_2026-12-18.txt). The suite ran with exit code 0 and 370 passing checks.

These are model-level checks. They do not establish that every feature works in the Unity interface or standalone player. The lift-feedback change still needs a live game retest.

## External playtest feedback

See [Playtest_Log_2026-12-18.md](Playtest_Log_2026-12-18.md). The form has three responses from the student's mother and two brothers, with consent recorded. Ask the instructor whether family testers meet the course's external-tester rule. The log includes their feedback and the selected clarity fix. A live retest of that fix is still pending.

## Other evidence

- `ARCHITECTURE.md` — module responsibilities and design notes.
- `PERFORMANCE.md` — benchmark method and before/after measurements.
- `SECURITY.md` — data-handling considerations.
- `Runtime_Demo_2026-12-17.md` — notes about an earlier gameplay recording. Confirm the video file is present in the submission repo before relying on it.
- `Build_v1.2.md` — earlier build notes. The latest Unity build was reported successful to `Builds/EscapeBot2-v1.2-mac.app`; visually verify the standalone before claiming runtime verification.

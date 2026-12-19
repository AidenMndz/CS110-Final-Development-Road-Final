# Final project evidence checklist

**Start here for grading.** This index links each reported requirement to its code and evidence, then states what still needs a live demonstration or explanation.

The latest scope I have from you is **R01–R04, R06, R08–R12, R15, and R22**. Check the saved selection in the course portal. R13 is listed separately because the playtest materials are in this repo, though it was not on that latest scope list.

## Status key

- 🟢 Evidence is in the repository. This does not guarantee the instructor awards the points.
- 🟡 Code or written evidence is present, but a live recording, retest, or your explanation is still needed.
- 🔴 The required artifact is not in this repository yet.

| Status | Requirement | Evidence links | What remains |
|---|---|---|---|
| 🟡 | **R01 — Working project foundation** | [Project guide](../README.md) · [Unity scene](../Assets/Outpost.unity) · [Core gameplay](../Assets/Delivery.cs) · [Automated checks](../Checks/Program.cs) | Add the current standalone gameplay recording to `Evidence/`. Give your own short explanation of the code you worked on. |
| 🟡 | **R02 — Save and restore progress** | [Profile save code](../Assets/EscapeBotProfile.cs) · [Profile validation](../Assets/ProfileValidation.cs) · [Test output](GameplayChecks_2026-12-18.txt) | Record saving progress, fully closing/reopening the standalone app, and showing the progress restored. Show invalid-save recovery if required by the rubric. |
| 🟡 | **R03 — Branching story or mission state** | [Ending logic](../Assets/ArchiveRescue.cs) · [Campaign logic](../Assets/Delivery.cs) · [Automated checks](../Checks/Program.cs) · [Test output](GameplayChecks_2026-12-18.txt) | Record both endings in the running game and show the conditions that lead to each. |
| 🟡 | **R04 — Settings that persist** | [Profile save code](../Assets/EscapeBotProfile.cs) · [Profile validation](../Assets/ProfileValidation.cs) · [Test output](GameplayChecks_2026-12-18.txt) | Record changing a robot setting, restarting the app, and showing the setting restored. |
| 🟡 | **R06 — Reusable dialogue or interaction system** | [Dialogue system](../Assets/RadioDialogue.cs) · [Story data](../Assets/SectorStory.cs) · [Runtime demo notes](Runtime_Demo_2026-12-17.md) | Add the actual video to this repo. Record dialogue in two situations and explain how new dialogue content is added. |
| 🟡 | **R08 — Accessible controls and interface** | [Input and interface](../Assets/RelayOutpost.cs) · [Runtime checklist](Manual_Runtime_Checklist.md) | Record keyboard controls, readable contrast, and clear feedback. Show one accessibility improvement tested with a user; the current playtest log does not document that test. |
| 🟡 | **R09 — Modular architecture** | [Architecture diagram and change example](ARCHITECTURE.md) · [Related source](../Assets/RelayOutpost.cs) · [Gameplay state](../Assets/Delivery.cs) · [Level data](../Assets/OutpostLevel.cs) | Record your own walkthrough of class responsibilities, one change, and how related tests cover it. |
| 🟢 | **R10 — Automated regression tests** | [Test source](../Checks/Program.cs) · [Latest 370-check output](GameplayChecks_2026-12-18.txt) · [Mutation test result](MutationChecks.txt) · [Run mutation test](../Checks/verify-defect.sh) | Evidence is present. Be ready to explain normal, boundary, and failure cases, including the injected defect result. |
| 🟡 | **R11 — Secure input and data handling** | [Security notes](SECURITY.md) · [Validation source](../Assets/ProfileValidation.cs) · [Profile source](../Assets/EscapeBotProfile.cs) · [Test output](GameplayChecks_2026-12-18.txt) | Record or explain the relevant threats, validation, and safe error handling. PlayerPrefs validation tests do not prove Unity save/reopen integration. |
| 🟢 | **R12 — Measure and improve performance** | [Benchmark method and results](PERFORMANCE.md) · [Before samples](PerformanceBefore.txt) · [After samples](PerformanceAfter.txt) · [Benchmark code](../Performance/Program.cs) | Evidence is present. Explain the measured change and that the benchmark measures a focused calculation, not full game frame rate. |
| 🟡 | **R15 — Three distinct levels or scenarios** | [Level definitions](../Assets/OutpostLevel.cs) · [Gameplay checks](../Checks/Program.cs) · [Test output](GameplayChecks_2026-12-18.txt) | Record at least three visibly different scenarios in the standalone game. Automated model checks do not show the Unity scenes. |
| 🟡 | **R22 — Repeatable build and release pipeline** | [Build instructions](../Tools/build-macos.sh) · [Build notes](Build_v1.2.md) · [Project guide and recovery notes](../README.md) · [Build attempt log](BuildAttempt.txt) | Record the current versioned build and checks running. Confirm the artifact/version name and recovery steps. The latest app has not been visually verified in this evidence set. |

## Conditional: R13 — External playtest and revision

The Google Form produced three consented responses. The summary, selected clarity fix, and automated retest are in [Playtest_Log_2026-12-18.md](Playtest_Log_2026-12-18.md). The live retest is still pending. If R13 is selected, record one tester repeating the route after the fix and whether they find the remaining cells without help.

## Important submission note

The repo contains [notes about an earlier editor recording](Runtime_Demo_2026-12-17.md), but the actual gameplay video is **not currently in this GitHub repository**. Add the current standalone recording under `Evidence/` and link it here before submitting. Do not treat a code-model test as proof of a feature in the running game.

## Latest automated verification

Run from the project root:

```sh
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false
```

The run recorded on 2026-12-18 exited successfully with **370 passing checks**. See [verification details](Verification_2026-12-18.md) and the [full output](GameplayChecks_2026-12-18.txt).

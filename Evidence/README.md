# EscapeBot² evidence guide

This index maps the reported CS110 requirement IDs to the project source and supporting evidence files. Open the linked files for the implementation, test output, diagrams, and notes.

## Requirement evidence map

| Requirement | Project source and supporting evidence |
|---|---|
| **R01 — Working project foundation** | [Project guide and run instructions](../README.md) · [Unity scene](../Assets/Outpost.unity) · [Gameplay and mission logic](../Assets/Delivery.cs) · [Automated checks](../Checks/Program.cs) · [Verification record](Verification_2026-12-18.md) |
| **R02 — Save and restore progress** | [Profile persistence](../Assets/EscapeBotProfile.cs) · [Profile validation](../Assets/ProfileValidation.cs) · [Automated checks and output](GameplayChecks_2026-12-18.txt) |
| **R03 — Branching story or mission state** | [Ending logic](../Assets/ArchiveRescue.cs) · [Mission state](../Assets/Delivery.cs) · [State-transition checks](../Checks/Program.cs) · [Test output](GameplayChecks_2026-12-18.txt) |
| **R04 — Settings that persist** | [Profile persistence](../Assets/EscapeBotProfile.cs) · [Input validation](../Assets/ProfileValidation.cs) · [Automated checks and output](GameplayChecks_2026-12-18.txt) |
| **R06 — Reusable dialogue or interaction system** | [Dialogue system](../Assets/RadioDialogue.cs) · [Story content](../Assets/SectorStory.cs) · [Runtime demonstration notes](Runtime_Demo_2026-12-17.md) |
| **R08 — Accessible controls and interface** | [Controls, HUD, and input handling](../Assets/RelayOutpost.cs) · [Player-facing controls](../README.md) · [Playtest feedback record](Playtest_Log_2026-12-18.md) |
| **R09 — Modular architecture** | [Architecture diagram and change example](ARCHITECTURE.md) · [Plain-language explanation](R09_Architecture_Explanation.md) · [Input and presentation](../Assets/RelayOutpost.cs) · [Gameplay state](../Assets/Delivery.cs) · [Level data](../Assets/OutpostLevel.cs) · [Test source](../Checks/Program.cs) |
| **R10 — Automated regression tests** | [Test source](../Checks/Program.cs) · [Latest test output: 370 passing checks](GameplayChecks_2026-12-18.txt) · [Earlier injected-defect result](MutationChecks.txt) · [Mutation test script](../Checks/verify-defect.sh) |
| **R11 — Secure input and data handling** | [Security notes](SECURITY.md) · [Profile validation](../Assets/ProfileValidation.cs) · [Profile persistence](../Assets/EscapeBotProfile.cs) · [Automated checks and output](GameplayChecks_2026-12-18.txt) |
| **R12 — Measure and improve performance** | [Performance method and results](PERFORMANCE.md) · [Before samples](PerformanceBefore.txt) · [After samples](PerformanceAfter.txt) · [Benchmark source](../Performance/Program.cs) |
| **R15 — Three distinct levels or scenarios** | [Level and puzzle definitions](../Assets/OutpostLevel.cs) · [Campaign and scene implementation](../Assets/Delivery.cs) · [Scenario checks](../Checks/Program.cs) · [Test output](GameplayChecks_2026-12-18.txt) |
| **R22 — Repeatable build and release pipeline** | [Build and recovery instructions](../README.md#repeatable-macos-build) · [Build script](../Tools/build-macos.sh) · [Version 1.2 build record](Build_v1.2.md) · [Build log](BuildAttempt.txt) |

## Additional project records

- [Playtest responses and feedback summary](Playtest_Log_2026-12-18.md)
- [Project whiteboard](EscapeBot2_Whiteboard.png) · [Editable vector version](EscapeBot2_Whiteboard.svg)
- [Latest automated verification details](Verification_2026-12-18.md) · [Full check output](GameplayChecks_2026-12-18.txt)

- [Mirror mode and robot switching gameplay recording (480p)](MirrorMode_CharacterSwitch_2026-12-18_480p.mov)

# EscapeBot²

EscapeBot² is a 20-level escape-room puzzle game for Unity 6000.7.0f1. Collect three main-deck cells and one satellite cell (two from Sector 11 onward), restore the relay, and reach the exit. Level 11 introduces Atlas and Ember, two robots in sealed chambers. Their panels open routes for each other and toggle shared lights. Later levels combine linked panels, tighter routes, and low rails.

## Grader quick links

- [Requirement-by-requirement evidence checklist](Evidence/README.md) — direct links to code and evidence, plus remaining recording tasks.
- [Latest automated verification](Evidence/Verification_2026-12-18.md) — 370 checks passed.
- [Manual recording checklist](Evidence/Manual_Runtime_Checklist.md) — live demonstrations to capture.

## Play

Open this folder in Unity Hub. Open `Assets/Outpost.unity` and press Play.

| Control | Action |
| --- | --- |
| WASD | Move relative to the camera |
| Left / Right arrow | Orbit the third-person camera |
| E | Use a lift, inspect a paper, or interact with a panel or relay |
| 1 / 2 / 3 | Enter Sun, Moon, or Comet at the seal reader |
| Tab | Switch robots on Levels 11–20 |
| M | Mirror movement and jumps across chambers |
| Esc | Open or close the main menu |
| Space | Jump over low rails |
| C | Toggle overhead planning view and third-person camera |
| H or Hint button | Show or hide a hint |
| Enter | Advance after clearing a level |
| R | Restart the current level or replay after completing Level 20 |

The Robot Workshop saves separate paint colors and cosmetics for Atlas and Ember. Each completed sector unlocks one cosmetic style. You can replay unlocked sectors from the main menu.

A panel label such as `A → A C` means panel A toggles lights A and C. Light every panel to unlock the shared vault. On two-robot levels, Atlas powers the exit after both chambers have yielded their cells.

From sector 3, Atlas must inspect the crew paperwork before authorizing the relay. The berth lift cycles through the decks. From sector 8, the mess slip and observation copy contain different parts of the sequence. H recalls inspected clues.

Take Atlas up one deck and cross the west bridge. Follow the illuminated satellite switches with E to release the reserve cells. Return over the bridge and cycle the lift back to the berth.

## Project files

- `EscapeBotProfile.cs` saves campaign unlocks and both robots' looks locally.
- `Delivery.cs` handles movement, jumps, panel state, pickups, progression rules, and hints.
- `OutpostLevel.cs` defines the 20 sectors, layouts, and switch effects.
- `OutpostFacility.cs` builds and updates the 3D facility and robot models.
- `RelayOutpost.cs` handles input, camera, HUD, and campaign transitions.

Run `dotnet run --project Checks/Checks.csproj` with the .NET 10 SDK to verify the gameplay model. The checks solve all 20 levels and exercise blocked doors, partition collision, robot switching, panel effects, jumping, and exit conditions.

## Space backdrops

Levels 1–5 share a blue planet, 6–10 a violet nebula and rose planet, 11–15 a teal ringed planet, and 16–20 a rust-colored giant. The backdrop is visible in both camera modes.

The station sits inside a fixed sky dome. Orbiting the camera changes which part of the sky you see. The Workshop renders the selected robot and its equipped cosmetics in a live 3D preview. The opening station log is editable on the Relay Outpost component in the scene.

## The archive campaign

Atlas is a delivery robot. Ember guards a recording of the station evacuation. Each sector introduces a new radio log and a scenery layout. Press Enter to reveal or advance dialogue, or Esc to skip it. Atlas and Ember have different synthesized radio tones. Late twin sectors use different circuit cross-links. H suggests a switch from a valid remaining solution.

Sector 20 has two outcomes. Reach the exit after powering the relay to evacuate. Or stay by the powered relay with Atlas and tune the archive with the number keys **1, 2, 1, 1, 2, 2**. Carry the recovered archive through the exit to get the second ending. Incorrect input resets or restarts the sequence, and evacuation stays available.

## Repeatable macOS build

Use Unity 6000.7.0f1 with macOS standalone support and the .NET 10 SDK. Run `dotnet run --project Checks/Checks.csproj` from the project root. In Unity, use **EscapeBot2 → Build Versioned macOS Player**, or run Unity with `-batchmode -quit -projectPath "$PWD" -executeMethod EscapeBotBuild.Mac -logFile build.log`. Set `ESCAPEBOT_BUILD_OUTPUT` to a separate versioned `.app` path for a second build. Open each app and check the title menu, first radio scene, first sector and resume after restart.

The default output is `Builds/EscapeBot2-v1.1-mac.app`. Keep an earlier working app in a separate folder. To recover, open that app or rebuild the previous Git tag or commit with its required Unity version. The build does not wipe existing progress. Use a separate test profile for destructive save tests.

## Evidence

[Gameplay checks](Evidence/GameplayChecks.txt) include all 20 sectors and both finale outcomes. They run the gameplay model. For runtime evidence, capture the opening radio scene, a single-robot gate, a late twin chamber, both ending screens, and Workshop and progress before and after a restart. External playtesting needs three actual players, feedback, a revision, and a retest.

## Code evidence and verification

See [Evidence/README.md](Evidence/README.md) for the evidence map and remaining
manual checks. Run `bash Checks/verify-defect.sh` for an isolated regression
test with an injected defect. The security notes and performance measurements
are in [Evidence/SECURITY.md](Evidence/SECURITY.md) and
[Evidence/PERFORMANCE.md](Evidence/PERFORMANCE.md).

For a versioned macOS build, close the project in Unity and run
`bash Tools/build-macos.sh v1.2`. The script runs the checks before building.
Set UNITY_BIN if needed. See Evidence/BuildAttempt.txt for the recorded
batch-build attempt and its environment limitation.

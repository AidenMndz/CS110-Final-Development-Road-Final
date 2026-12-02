# EscapeBot²

EscapeBot² is a 20-level escape-room puzzle game for Unity 6.6 (6000.6.11f1). Collect three power cells, restore the relay, and reach the exit. Level 11 introduces Atlas and Ember, two robots in sealed chambers. Their panels open routes for each other and toggle shared lights. Later levels combine linked panels, tighter routes, and low rails.

## Play

Open this folder in Unity Hub. Open `Assets/Outpost.unity` and press Play.

| Control | Action |
| --- | --- |
| WASD | Move relative to the camera |
| Q / E | Orbit the third-person camera |
| F | Interact with a nearby panel or relay |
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

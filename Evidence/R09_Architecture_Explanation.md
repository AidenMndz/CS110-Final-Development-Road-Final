# R09 — Architecture explanation

## How the parts fit together

`RelayOutpost` connects the Unity scene to the game logic. It reads player input, updates the camera and interface, and sends movement or interaction commands to `Delivery`.

`Delivery` holds the current gameplay state. It tracks robot positions, collected cells, the active deck, switches, doors, and mission progress. It uses `OutpostLevel` for level layouts and switch effects, so the same gameplay rules can work across different levels.

`OutpostFacility` builds and updates the 3D station and robots based on the current game state. `EscapeBotProfile` stores local campaign progress and robot settings. `ProfileValidation` checks saved values before the game uses them. `Checks/Program.cs` exercises gameplay rules without needing to render the Unity scene.

## Example data flow

When the player presses E near a switch, `RelayOutpost.Update` detects the key and calls `Delivery.Activate`. `Delivery` checks the active level and the robot's position. If the robot is close enough to a switch, `Delivery` reads that switch's effect from `OutpostLevel`, updates the lights and door state, and updates the status message. `RelayOutpost` then passes the new state to `OutpostFacility` and draws the updated interface.

## Focused code change: satellite button positions

Satellite button positions are fixed for a level. `Delivery` now calculates the valid positions once when the level is created and stores them in `podPoints`. `PodPoint` returns a cached position for a valid index. For an index outside the cache, it uses `CalculatePodPoint`, which preserves the original calculation behavior.

This keeps the change inside the gameplay model. It does not require rewriting input handling, level data, or 3D rendering. The automated checks compare cached positions with the original sine-and-cosine formula for every level.

## Test and measurement references

- [Test source](../Checks/Program.cs)
- [Latest automated test output](GameplayChecks_2026-12-18.txt)
- [Performance method and results](PERFORMANCE.md)

The latest recorded regression run passed 370 checks. The performance document reports the focused benchmark method, results, and limits.

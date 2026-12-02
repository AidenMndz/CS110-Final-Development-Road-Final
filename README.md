# Relay Outpost

Collect three power cells, restore the relay, and deliver the cargo through the exit. This Unity and C# project continues the Relay Outpost prototype from CS110 Action 12A.

## Open and play

1. Extract the ZIP. In Unity Hub, select Add project from disk and choose the Relay-Outpost-Unity folder.
2. Open with your installed Unity 6 editor. If Hub asks you to select an editor or upgrade the project, select your Unity 6 installation.
3. Open Assets/Outpost.unity. Press Play and click inside the Game view.
4. Move with the arrow keys. Walk over the three power cells. Press E near the relay. Walk through the opened gate and reach the exit. Press R to replay or H to toggle the range indicator.

The game reads Unity's legacy keyboard input. If Unity reports an input backend error, select Input Manager (Old) or Both in Project Settings → Player → Active Input Handling and restart the editor.

## How it works

Delivery.cs stores the cell positions in an array and tracks each pickup in a Boolean array. Its movement method clamps the courier to the map, checks the wall and gate, and updates the mission state. RelayOutpost.cs reads the keys and draws the map, range indicator, and status.

## Verify

Run `dotnet run --project Checks/Checks.csproj` with the .NET 10 SDK to check the C# gameplay rules. The checks cover range, missing cells, repeated pickups, the closed gate, relay activation, exit completion, and replay.

In Unity, press E from spawn. Move to the relay before picking up the cells and press E again. Collect the cells, activate the relay, and cross the gate. Press R and confirm the counter returns to zero. This playthrough checks the scene and controls alongside the gameplay rules.

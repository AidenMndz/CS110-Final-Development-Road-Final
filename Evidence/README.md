# Evidence map

| Requirement | Existing evidence | Remaining verification |
|---|---|---|
| R01 | README.md, Assets/Outpost.unity, gameplay code, GameplayChecks.txt | Run in Unity and explain your own contributions |
| R02 | Assets/EscapeBotProfile.cs, ProfileValidation.cs, validation tests | Close and reopen Unity or the player to show restored progress |
| R03 | Assets/ArchiveRescue.cs, Delivery.cs, ending tests | Show both endings in the game |
| R04 | Assets/EscapeBotProfile.cs, validation tests | Show saved cosmetics after restarting |
| R06 | Assets/RadioDialogue.cs, SectorStory.cs, Delivery.cs | Show dialogue and switches in the game |
| R08 | Keyboard controls and hints in RelayOutpost.cs | Get real user feedback, make an accessibility improvement and retest |
| R09 | ARCHITECTURE.md and the change in Delivery.cs | Review the diagram and explain the data flow |
| R10 | GameplayChecks.txt, MutationChecks.txt, Checks/verify-defect.sh | Demonstrate the test results if requested |
| R11 | SECURITY.md and validation tests | Verify save integration in Unity |
| R12 | PERFORMANCE.md, PerformanceBefore.txt, PerformanceAfter.txt | Explain the benchmark and its limits |
| R15 | GameplayChecks.txt, Assets/OutpostLevel.cs | Show levels 1, 2 and 20 in Unity |
| R22 | Tools/build-macos.sh, Assets/Editor/EscapeBotBuild.cs, BuildAttempt.txt | Produce and verify versioned builds; document recovery |

## Code walkthrough

1. Trace E from RelayOutpost.Update to Delivery.Activate.
2. Find the cell and authorization checks in Delivery. Explain what happens
   when the player attempts to activate the relay early.
3. Trace a panel effect from OutpostLevel.Effect to the changed light state.
4. Explain how EscapeBotProfile uses ProfileValidation before storing values.
5. Compare the original and cached PodPoint implementations using the
   performance evidence. Explain the memory and startup tradeoff.

Use these prompts to prepare your own explanation of the code and accurately
describe your contributions and any assistance used.

## Reproduce

Run `dotnet run --project Checks/Checks.csproj -p:UseAppHost=false` from the
project root. Run `bash Checks/verify-defect.sh` for the isolated mutation test.
The mutation script changes only a temporary copy.

For a macOS player, close the project in Unity and run
`bash Tools/build-macos.sh v1.2` with Unity 6000.7.0f1 and macOS build support.
Set UNITY_BIN if Unity is installed elsewhere. Build another version using a
different version name. Open each app and check the menu and first sector.
Keep the earlier working app for recovery. If a new build fails, use the
previous app or rebuild the earlier Git commit with its matching Unity version.

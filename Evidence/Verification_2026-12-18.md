# Automated verification — 2026-12-18

## Result

Command run from the Unity project root:

```sh
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false
```

Result: exit code 0; 370 `PASS` checks. The full captured console output is in [GameplayChecks_2026-12-18.txt](GameplayChecks_2026-12-18.txt).

Two checks cover the recent tester-feedback fix: the first-time lift instruction names the satellite deck, and the lift status explains where the remaining cells are and how to return.

## Limits

These automated checks exercise the gameplay model. They do not verify the Unity interface or replace a live standalone-game retest. The injected-defect mutation script was not rerun for this latest change.

## Changed source

- `Assets/Delivery.cs` — clearer initial and lift status messages.
- `Assets/RelayOutpost.cs` — lift marker names the destination deck.
- `Checks/Program.cs` — regression checks for the new messages.

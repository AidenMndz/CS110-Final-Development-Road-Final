# Verification record — 2026-12-17

## Automated gameplay checks

Command:

```sh
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false
```

Result: exit code 0. All 368 recorded gameplay and validation checks passed. The suite covers all 20 sectors, both archive outcomes, linked panels and doors, robot switching, satellite access, invalid profile values, and cached button geometry.

## Defect detection check

Command:

```sh
bash Checks/verify-defect.sh
```

Result: exit code 0. The baseline passed 368 checks. The script injected a defect where the relay ignored missing cells, and the `Require all cells` check detected it. The script reported that it left the original project unchanged.

## Versioned macOS build

The command-line build attempt stopped before project import because Unity Package Manager could not open its `/tmp/Unity-Upm-*.sock` socket (`listen EPERM`). I then built v1.2 from the open Unity Editor using `EscapeBot2 > Build Versioned macOS Player`. The Editor build succeeded and the standalone app launched to its sector menu with the new logo. See `Evidence/Build_v1.2.md` for the smoke-check scope and known limitations.

## Manual evidence still needed

Capture the game running in Unity to demonstrate the save and restore flows, both endings, dialogue interactions, levels 1, 2, and 20, and secure input behavior. The external playtest requirement needs feedback from three real testers, a documented fix, and a retest.

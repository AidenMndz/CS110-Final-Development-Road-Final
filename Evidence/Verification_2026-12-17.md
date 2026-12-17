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

Command:

```sh
bash Tools/build-macos.sh v1.2
```

Result: no player build was produced. Unity Package Manager stopped before project import completed with `listen EPERM` while opening its `/tmp/Unity-Upm-*.sock` socket. This run verifies the automated checks and defect detection, but does not verify a playable macOS build.

## Manual evidence still needed

Capture the game running in Unity to demonstrate the save and restore flows, both endings, dialogue interactions, levels 1, 2, and 20, and secure input behavior. The external playtest requirement needs feedback from three real testers, a documented fix, and a retest.

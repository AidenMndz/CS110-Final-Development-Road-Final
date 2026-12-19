# Evidence map

Last reported selected scope: R01–R04, R06, and R09–R13. Confirm the saved selection in the course portal before relying on this list. The three-person external playtest (R13) is still for the student to complete with real, consenting testers; do not invent tester feedback.

| Status | Requirement | Evidence now present | Still needed |
|---|---|---|---|
| 🟡 | R01 — working project foundation | Unity source, scene, automated checks, and `EscapeBot2_Gameplay_Demo_2026-12-17.mp4` | Explain personal code contributions; instructor assesses the project |
| 🟡 | R02 — save and restore progress | Profile persistence code and validation checks | Save, close/reopen the game, and show restored progress |
| 🟡 | R03 — branching story or mission state | Two modeled outcomes and automated state tests | Trigger and record both outcomes in the running game |
| 🟡 | R04 — settings that persist | Robot customization settings and validation checks | Change a setting, restart, and show it restored |
| 🟡 | R06 — reusable dialogue or interaction system | Data-driven dialogue code; runtime dialogue appears in the demo | Demonstrate it in more than one situation and explain how new content is added |
| 🟡 | R09 — modular architecture | `ARCHITECTURE.md` and modular source change | Walk through class responsibilities and explain the change |
| 🟢 | R10 — automated regression tests | `GameplayChecks.txt`, `MutationChecks.txt`, and `Checks/verify-defect.sh`; 368 checks pass and the injected relay defect is caught | Be ready to explain the test run and detected defect |
| 🟡 | R11 — secure input and data handling | `SECURITY.md` and profile validation tests | Explain threats and show safe handling in the running game |
| 🟡 | R12 — measure and improve performance | `PERFORMANCE.md` and before/after benchmark results | Explain the repeatable method, measured change, and benchmark limits |
| 🔴 | R13 — external playtest and revision | No tester evidence recorded | Get feedback from three real testers, document a problem and fix, then retest; check with the instructor whether family members qualify |

## Runtime recording

`EscapeBot2_Gameplay_Demo_2026-12-17.mp4` is a local evidence file. It shows the workshop, sector 1 gameplay, crew-note inspection, power-cell counter, station posters, and dialogue. See `Runtime_Demo_2026-12-17.md` for timestamps and limits.

## Build status

The game was observed running in Unity Editor Play Mode. No standalone macOS player has been produced or verified. The earlier batch build stopped before player build due to Unity Package Manager IPC errors; see `BuildAttempt.txt`. Do not describe this as a successful release build.

## Code walkthrough prompts

1. Trace E from `RelayOutpost.Update` to `Delivery.Activate`.
2. Find the cell and authorization checks in `Delivery`. Explain an early relay attempt.
3. Trace a panel effect from `OutpostLevel.Effect` to the light state.
4. Explain how `EscapeBotProfile` uses `ProfileValidation` before saving.
5. Compare the original and cached `PodPoint` implementations using the performance evidence.

Use these prompts to prepare your own explanation and accurately describe your contributions and assistance.

## Reproduce automated checks

From the project root:

```sh
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false
bash Checks/verify-defect.sh
```

The mutation script works on a temporary copy. The build script is documented in `Tools/build-macos.sh`; a standalone app must be built and opened before claiming release verification.


## Playtest materials

See [Playtest_Log_2026-12-18.md](Playtest_Log_2026-12-18.md) for the three submitted tester responses, the selected issue, the code change, and the pending live retest. The testers were family members, so confirm with the instructor whether they qualify as external testers.


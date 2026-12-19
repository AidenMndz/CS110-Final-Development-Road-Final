# External playtest log — 2026-12-18

## Participants and consent

The Google Form shows 3 submitted responses. All 3 answered Yes to the consent question. The student reports the testers were their mother and two brothers. The form did not collect names or email addresses. Confirm with the instructor whether family testers satisfy the external-playtest requirement.

## What they tried

The testers used the student's laptop and tried different parts of the game:
- One played the final level.
- One played the level where the second robot is introduced.
- One completed the first level.

The testers did not all use the same level or task, so treat this feedback as exploratory rather than a controlled comparison.

## Feedback summary

- All three reported no major glitch or unexpected failure.
- One tester did not realize the level had a second floor and needed help finding the remaining power cells.
- Other suggestions were to slow robot movement, make puzzles harder, and smooth the lift transition.
- All three said they would play another level. They mentioned the finale, casual play, puzzle solving, and power-cell objective as positives.

## Issue selected and change made

**Issue:** A tester missed the second floor and needed help finding the remaining cells.

**Change:** The opening status now tells players to use E at the lift to reach the satellite deck. The lift marker names the destination. After a lift ride, the status tells players where the remaining cells are and how to return.

**Files changed:** `Assets/Delivery.cs`, `Assets/RelayOutpost.cs`.

## Retest evidence

Two automated regression checks were added: one checks the initial lift instruction, and one checks the satellite-deck message after using the lift. The automated suite passed after the change.

**Live game retest:** Pending. Reopen the game, start a level, confirm the first-floor instruction and lift marker are clear, ride to the satellite deck, and confirm the cell-location message appears. Save a short recording or screenshots. Ask one tester to repeat the route and record whether they find the remaining cells without help.

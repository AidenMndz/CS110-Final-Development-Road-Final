# R11 · Secure input and data handling

## Scope and threats

EscapeBot² stores local campaign progress and robot cosmetics in Unity PlayerPrefs.
These preferences are user-editable. They provide no authentication, encryption,
or protection against a user deliberately changing their own progress. The game
does not use accounts, network requests, or private user records for this feature.

Malformed or out-of-range preferences could unlock invalid levels, select an
invalid cosmetic, or supply non-finite color values. Invalid robot indices could
also cause an array access error when saving.

## Controls

- Assets/ProfileValidation.cs clamps integer ranges and handles NaN and infinity.
- Assets/EscapeBotProfile.cs applies validation on load and save. It bounds
  progress and cosmetic indexes and rejects invalid robot indices on save.
- Settings use fixed internal keys. No credentials or personal information are
  collected by this profile system.
- Local progress is not a security boundary. A public competitive system would
  require server-side validation and authenticated storage.

## Verification

Checks/Program.cs exercises negative and excessive progress, invalid style
indexes, non-finite color values, and values outside the unit range.
Evidence/GameplayChecks.txt records the passing results. These tests cover the
pure validation functions. A Unity save/reopen test is still needed to verify
PlayerPrefs integration and restoration in the running game.

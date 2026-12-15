# R09 · Architecture and change record

```mermaid
flowchart TD
  U["RelayOutpost · input, camera, interface"]
  D["Delivery · movement and puzzle state"]
  L["OutpostLevel · layouts and switch effects"]
  P["EscapeBotProfile · local settings"]
  V["OutpostFacility · 3D visuals"]
  T["Checks · regression suite"]
  U --> D
  U --> P
  U --> V
  D --> L
  T --> D
```

Input in RelayOutpost calls Delivery. Delivery updates puzzle state using
OutpostLevel data. RelayOutpost passes the state to the facility and draws the HUD.
EscapeBotProfile manages local preferences separately.

## Change example

Delivery previously calculated each satellite button's position with sine and
cosine on every PodPoint call. The current version computes the valid positions
once per Delivery instance. The level data, input handling and rendering APIs
remain unchanged. Compare Assets/Delivery.cs with commit
23717afa2b87091d21c5efdf1990e998d3345047. The regression suite checks the
cached positions against the original formula for every level.

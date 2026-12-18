# Standalone macOS build — v1.2

Date: December 17, 2026

## Build

- Built from the Unity Editor with `EscapeBot2 > Build Versioned macOS Player`.
- Result: successful macOS standalone app at `Builds/EscapeBot2-v1.2-mac.app`.
- Compressed handoff: `Builds/EscapeBot2-v1.2-mac.zip`.

## Launch smoke check

- Opened the built app, reached the title/sector menu, and confirmed the new EscapeBot² logo renders.
- The latest player log shows Unity initialization and scene startup with no shader or startup exceptions.
- This is a launch check, not a complete playthrough of every sector or ending.

## Fix included

The standalone player originally stripped Unity's built-in `Standard` and `Unlit/Texture` shaders used by procedural station scenery. The project now includes local `StationSurface` and `StationBackdrop` shaders loaded from `Resources`, so they are retained in player builds.

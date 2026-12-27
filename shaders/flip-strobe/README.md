# Droid Flip Strobe

Made for two spheres: they strobe in turn, and every flash fills more of the ball: growing rhombi, stars, cubes, belts … the full ball hits on the beat, then the other one answers · ping-pong, hourglass, speed-up · hard strobe light

A strobe that is thrown back and forth between two spheres. While one strobes, every flash fills more of its geometry: rhombi that grow in every panel, frames, stars on the pointed corners, cubes, rows, belts, or panel by panel from the side that faces the other sphere. The last flash is the whole ball and lands on the beat; then the other sphere answers. Turns, Ping-Pong (flash by flash), Hourglass (one fills with what the other loses) and Speed Up (shorter and shorter turns, then both together). Contains hard strobe light. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_FlipStrobe_Equirect.fs` | `madmapper/Droid Flip Strobe Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_FlipStrobe_Atlas.fs` | `madmapper/Droid Flip Strobe Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_FlipStrobe_Matrix.fs` | `madmapper/Droid Flip Strobe Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Flip Strobe <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Flip Strobe Matrix/DroidFlipStrobeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Flip Strobe**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Strobe

| Control | Type | Range / options | Default |
|---|---|---|---|
| Play | long | Turns, Ping-Pong, Hourglass, Speed Up, Auto | Turns |
| Turn | long | 1/2 Beat, 1 Beat, 2 Beats, 4 Beats | 1 Beat |
| Flashes per Turn | float | 1 – 8 | 4 |
| Flash Length | float | 0.1 – 1 | 0.45 |
| Afterglow | float | 0 – 1 | 0.25 |
| Turn on Kicks | bool | on / off | off |
| Auto Beats | float | 8 – 64 | 16 |

### Fill

| Control | Type | Range / options | Default |
|---|---|---|---|
| Figure | long | Rhombi, Frames, Stars, Cubes, Rows, Belt, From the Other Sphere, Shuffle, Change | Change |
| Shrink | bool | on / off | off |
| Level | float | 0 – 1 | 0.3 |

### Duo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Role | long | Single, Sphere A, Sphere B, Centre | Single |
| Mode | long | Shared Space, Mirror, Echo, Unison, Call & Response, Split Frequencies, Handover | Shared Space |
| Distance | float | 2 – 10 | 3 |
| Axis Angle | float | 0 – 360 | 0 |
| Echo Beats | float | 0 – 16 | 2 |
| Turn Kicks | float | 1 – 16 | 1 |
| Handover Beats | float | 2 – 64 | 8 |
| Contrast | float | 0 – 1 | 0.9 |
| Beat Clock (player) | float | -1 – 1e+06 | -1 |
| Kick Clock (player) | float | -1 – 1e+06 | -1 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Punch | float | 0 – 1 | 0.5 |
| Follow | float | 0 – 1 | 0.3 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Sphere A | color | RGBA | #ffffff |
| Sphere B | color | RGBA | #ffffff |
| Background | float | 0 – 0.3 | 0 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

### Mapping

| Control | Type | Range / options | Default |
|---|---|---|---|
| Flip Y | bool | on / off | off |
| Show Panels | bool | on / off | off |

### Matrix

| Control | Type | Range / options | Default |
|---|---|---|---|
| Flip X | bool | on / off | off |
| Flip Y | bool | on / off | off |
| Transpose | bool | on / off | off |
| Snake | bool | on / off | off |
| Test LED 1-8-64 | bool | on / off | off |
| Sub-LED X (player) | float | -0.5 – 0.5 | 0 |
| Sub-LED Y (player) | float | -0.5 – 0.5 | 0 |

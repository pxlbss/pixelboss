# Droid Lighthouse

One narrow blade of light turns round a dark ball and leaves a soft afterglow · with two balls one hands the beam over to the other

One narrow blade of light turns round a dark ball, with a sharp front edge and a soft afterglow behind it. Up to four beams, full height or a lamp at the horizon. The kick makes the beam flash and the bass draws out the afterglow. Duo section, Shared Space: when the beam points at the other body, it hands the light over; the other one takes it round once and gives it back. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Lighthouse_Equirect.fs` | `madmapper/Droid Lighthouse Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Lighthouse_Atlas.fs` | `madmapper/Droid Lighthouse Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Lighthouse_Matrix.fs` | `madmapper/Droid Lighthouse Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Lighthouse <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Lighthouse Matrix/DroidLighthouseMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Lighthouse**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Beam

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 1 – 4 | 1 |
| Width | float | 0 – 1 | 0.25 |
| Height | float | 0.1 – 1 | 1 |
| Afterglow | float | 0 – 1 | 0.45 |
| Afterglow Level | float | 0 – 1 | 0.5 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Turn Beats | float | 1 – 64 | 8 |
| Reverse | bool | on / off | off |
| Tilt | float | -90 – 90 | 0 |
| Sway | float | 0 – 1 | 0 |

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
| Kick Beam | float | 0 – 1 | 0.6 |
| Bass Afterglow | float | 0 – 1 | 0.4 |
| Kick Flash | float | 0 – 2.5 | 0.3 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Light | color | RGBA | #ffd180 |
| Afterglow | color | RGBA | #ff4c0a |
| White Core | float | 0 – 1 | 0.6 |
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

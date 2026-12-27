# Droid Eclipse

A total eclipse of the sun: a black ball with a hair-thin ring of light, a faint corona behind it, and the diamond ring that breaks through on the kick · turns slowly, so everybody gets to see it

A total eclipse of the sun: the ball is black, a hair-thin ring of light runs round it and a faint corona streams away behind it. On the kick the sun breaks through at one point, like the diamond ring. The ring turns slowly round the hanging axis, so everybody gets to see it from the front. Without music the diamond comes every few beats. Duo section: the diamond changes from one body to the other. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Eclipse_Equirect.fs` | `madmapper/Droid Eclipse Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Eclipse_Atlas.fs` | `madmapper/Droid Eclipse Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Eclipse_Matrix.fs` | `madmapper/Droid Eclipse Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Eclipse <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Eclipse Matrix/DroidEclipseMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Eclipse**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Ring

| Control | Type | Range / options | Default |
|---|---|---|---|
| Size | float | 0.5 – 1 | 0.88 |
| Both Sides | bool | on / off | on |
| Width | float | 0 – 1 | 0.15 |
| Brightness | float | 0 – 1 | 0.45 |
| Corona | float | 0 – 1 | 0.5 |
| Rays | float | 0 – 1 | 0.6 |

### Diamond

| Control | Type | Range / options | Default |
|---|---|---|---|
| Size | float | 0 – 1 | 0.45 |
| Flare | float | 0 – 1 | 0.6 |
| Length | float | 0.1 – 4 | 0.7 |
| Every Beats | float | 1 – 32 | 4 |
| Hold | float | 1 – 16 | 4 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Turn Beats | float | 8 – 256 | 64 |
| Front | float | -180 – 180 | 0 |
| Tilt | float | -90 – 90 | 8 |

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
| Kick Diamond | float | 0 – 1 | 1 |
| Bass Corona | float | 0 – 1 | 0.5 |
| Kick Flash | float | 0 – 2.5 | 0 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Silver, Gold, Red, Custom A/B | Silver |
| Sun | color | RGBA | #ffe6bf |
| Corona | color | RGBA | #6699ff |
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

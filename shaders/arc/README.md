# Droid Arc

Made for two spheres: high voltage between them · one charges up on the side that faces the other, and on the kick the lightning runs over the ball, jumps across and bursts over the other one · next kick back · as bolts or along the edges of the panels

High voltage between two spheres. One sphere charges up on the side that faces the other one. On the kick lightning runs over it to that point, jumps the gap and branches out over the other sphere; the next kick sends it back. Thin plasma threads crackle between the strikes. Bolts run freely over the ball or along the edges of the panels. Contains flashing light. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Arc_Equirect.fs` | `madmapper/Droid Arc Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Arc_Atlas.fs` | `madmapper/Droid Arc Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Arc_Matrix.fs` | `madmapper/Droid Arc Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Arc <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Arc Matrix/DroidArcMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Arc**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Arc

| Control | Type | Range / options | Default |
|---|---|---|---|
| Play | long | There and Back, Both at Once, Storm | There and Back |
| Style | long | Bolts, Panel Edges | Bolts |
| Bolts | float | 1 – 6 | 3 |
| Forks | float | 0 – 1 | 0.6 |
| Jagged | float | 0 – 1 | 0.5 |
| Width | float | 0 – 1 | 0.65 |
| Travel Time | float | 0.05 – 1 | 0.3 |
| Afterglow | float | 0.05 – 1 | 0.6 |
| on the Beat | bool | on / off | off |

### Charge

| Control | Type | Range / options | Default |
|---|---|---|---|
| Plasma | float | 0 – 1 | 0.45 |
| Glow | float | 0 – 1 | 0.6 |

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
| Strike Flash | float | 0 – 1 | 0.45 |
| Hat Sparks | float | 0 – 1 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Lightning | color | RGBA | #336bff |
| Core | color | RGBA | #ffffff |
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

# Droid Firefly

Fireflies on a dark ball: they blink at random, slowly fall into step until all of them flash together on the beat, then scatter again

Fireflies on a dark ball. Each one blinks in its own time. Slowly neighbours fall into step, groups grow together, and in the end all of them flash as one on the beat; then they scatter again. One round takes "Beats per Round". With music the synchronous flashes follow the kicks. "In Step by Hand" pulls them together with a fader. Duo section: the second body follows the first. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Firefly_Equirect.fs` | `madmapper/Droid Firefly Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Firefly_Atlas.fs` | `madmapper/Droid Firefly Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Firefly_Matrix.fs` | `madmapper/Droid Firefly Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Firefly <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Firefly Matrix/DroidFireflyMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Firefly**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Fireflies

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 12 – 160 | 80 |
| Size | float | 0 – 1 | 0.35 |
| Wander | float | 0 – 1 | 0.4 |
| Rest Glow | float | 0 – 1 | 0.12 |

### Sync

| Control | Type | Range / options | Default |
|---|---|---|---|
| Beats per Round | float | 16 – 256 | 96 |
| In Step by Hand | float | 0 – 1 | 0 |
| Flash Every Beats | float | 0.5 – 8 | 2 |
| Flash Length | float | 0.1 – 2 | 0.5 |
| Glow Together | float | 0 – 1 | 0.4 |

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
| Kick Sync | float | 0 – 1 | 1 |
| Kick Flash | float | 0 – 2.5 | 0 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Firefly | color | RGBA | #bfff1f |
| Variety | float | 0 – 1 | 0.25 |
| White Core | float | 0 – 1 | 0.4 |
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

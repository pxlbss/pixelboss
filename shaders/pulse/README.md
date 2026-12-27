# Droid Pulse

10 beat-exact sequencer patterns: snake follows the wiring, binary counter, zone fill …

Beat-exact, monochrome sequencer patterns for the rhombic triacontahedron sphere. 10 patterns, hard edges at LED width, BPM sync. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Pulse_Equirect.fs` | `madmapper/Droid Pulse Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Pulse_Atlas.fs` | `madmapper/Droid Pulse Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Pulse_Matrix.fs` | `madmapper/Droid Pulse Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Pulse <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Pulse Matrix/DroidPulseMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Pulse**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Pattern

| Control | Type | Range / options | Default |
|---|---|---|---|
| Pattern | long | Snake, Orbits, Spiral, Rain, Ripple, Vertex Seq, Zone Fill, Wipe, Binary, Glitter | Spiral |
| Axis | long | Vertical, Zone 1, Zone 2, Zone 3, Zone 4, Zone 5, Zone 6, Tumble | Vertical |
| Count | float | 1 – 8 | 3 |
| Width (LEDs) | float | 0.3 – 4 | 1 |
| Softness | float | 0 – 1 | 0 |
| Tail | float | 0 – 1 | 0.6 |
| Rate | float | 0.25 – 4 | 1 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| React Brightness | float | 0 – 1.5 | 0.45 |
| React Width | float | 0 – 2 | 1 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color | color | RGBA | #ffffff |
| Background | float | 0 – 0.3 | 0 |
| Invert | bool | on / off | off |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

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

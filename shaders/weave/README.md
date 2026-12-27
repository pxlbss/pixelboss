# Droid Weave

8 tile-connecting patterns that alternate on a cycle and melt into each other with a blurred crossfade

Alternating, tile-connecting patterns for the rhombic triacontahedron sphere. 8 patterns whose lines run continuously across the panel borders (zone weave, truchet arcs, rosettes, zone lines, pentagon and triangle cells, interference, ring chain). Patterns alternate on a beat cycle and melt into each other with a blurred crossfade. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Weave_Equirect.fs` | `madmapper/Droid Weave Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Weave_Atlas.fs` | `madmapper/Droid Weave Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Weave_Matrix.fs` | `madmapper/Droid Weave Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Weave <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Weave Matrix/DroidWeaveMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Weave**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Sequence

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Cycle All, Shuffle, A <-> B, Hold A | Cycle All |
| Pattern A | long | Zone Weave, Truchet Arcs, Rosettes, Zone Lines, Pentagon Cells, Triangle Cells, Interference, Ring Chain | Zone Weave |
| Pattern B | long | Zone Weave, Truchet Arcs, Rosettes, Zone Lines, Pentagon Cells, Triangle Cells, Interference, Ring Chain | Pentagon Cells |
| Cycle Beats | float | 2 – 64 | 16 |
| Blend | float | 0.05 – 1 | 0.5 |
| Blur | float | 0 – 4 | 0.6 |
| Transition | long | Fade, Wipe Down, From Spikes, Panel by Panel | Fade |

### Pattern

| Control | Type | Range / options | Default |
|---|---|---|---|
| Width (LEDs) | float | 0.3 – 4 | 1.3 |
| Softness | float | 0 – 1 | 0.15 |
| Density | float | 0.6 – 1.8 | 1 |
| Flow | float | 0 – 2 | 0.5 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| React Brightness | float | 0 – 1 | 0.45 |
| Blur on Kick | float | 0 – 1 | 0.3 |
| Width on Kick | float | 0 – 1.5 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color A | color | RGBA | #ffffff |
| Color B | color | RGBA | #ff8c33 |
| Background | float | 0 – 0.3 | 0 |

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

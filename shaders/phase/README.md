# Droid Phase

Phase music after Steve Reich: two voices of the same rhythm cell drift apart step by step and back to unison

Phase music after Steve Reich: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Two (or three) voices play the same rhythm cell (Clapping Music, Piano Phase, tresillo, son clave) as glowing spirals twisting in opposite directions. One voice holds the beat, the other slides one step ahead every few bars and locks there, so the voices clap together, interlock, and come back to unison. Kicks drive the first voice, snare and hats the second. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Phase_Equirect.fs` | `madmapper/Droid Phase Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Phase_Atlas.fs` | `madmapper/Droid Phase Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Phase_Matrix.fs` | `madmapper/Droid Phase Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Phase <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Phase Matrix/DroidPhaseMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Phase**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Instruments Drive Voices | float | 0 – 2.5 | 0.6 |
| Hit Boost | float | 0 – 6 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Kick | float | 0 – 1 | 0 |
| Kick Activity | float | 0 – 1 | 1 |
| Snare | float | 0 – 1 | 0 |
| Snare Activity | float | 0 – 1 | 1 |
| Hat | float | 0 – 1 | 0 |
| Hat Activity | float | 0 – 1 | 1 |

### Phase

| Control | Type | Range / options | Default |
|---|---|---|---|
| Pattern | long | Clapping Music (12), Piano Phase (12), Tresillo (8), Son Clave (16) | Clapping Music (12) |
| Voices | float | 2 – 3 | 2 |
| Bars Per Step | float | 1 – 8 | 2 |
| Drift Share | float | 0.05 – 1 | 0.5 |

### Shape

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spiral Twist | float | 0 – 2 | 0.6 |
| Bump Width | float | 0.1 – 0.5 | 0.28 |
| Clap Flash | float | 0 – 1.5 | 1 |
| Axis Tilt | float | 0 – 1 | 0.3 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spin | float | -1 – 1 | 0.05 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.08 |
| Voice Contrast | float | 0 – 0.5 | 0.5 |
| Saturation | float | 0 – 1 | 0.85 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0.02 |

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

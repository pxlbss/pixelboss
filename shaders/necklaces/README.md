# Droid Necklaces

Five step-sequencer rings (8, 7, 5, 3, 4 steps) tick in polyrhythm, one per instrument · hits flash and ripple over the ball

A drum machine wrapped round the ball: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Five rings are circular step sequencers with 8, 7, 5, 3 and 4 steps (Euclidean patterns), one playhead turn per bar, so they tick in polyrhythm and meet on the downbeat. Each ring belongs to an instrument (hats, snare, level, snare, kick) and fades when it drops out; a hit bead flashes, brighter when the instrument really hits, and sends a ripple over the ball. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Necklaces_Equirect.fs` | `madmapper/Droid Necklaces Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Necklaces_Atlas.fs` | `madmapper/Droid Necklaces Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Necklaces_Matrix.fs` | `madmapper/Droid Necklaces Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Necklaces <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Necklaces Matrix/DroidNecklacesMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Necklaces**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Rings Follow Instruments | float | 0 – 2 | 0.7 |
| Hit Boost | float | 0 – 6 | 0.8 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Kick | float | 0 – 1 | 0 |
| Kick Age | float | 0 – 10 | 10 |
| Kick Activity | float | 0 – 1 | 1 |
| Snare | float | 0 – 1 | 0 |
| Snare Age | float | 0 – 10 | 10 |
| Snare Activity | float | 0 – 1 | 1 |
| Hat | float | 0 – 1 | 0 |
| Hat Age | float | 0 – 10 | 10 |
| Hat Activity | float | 0 – 1 | 1 |

### Necklace

| Control | Type | Range / options | Default |
|---|---|---|---|
| Rings | float | 1 – 5 | 5 |
| Bead Size | float | 0.4 – 2 | 1 |
| Ripples | float | 0 – 1.5 | 0.8 |
| Ripple Speed | float | 0.3 – 3 | 1 |
| Ticking Playhead | float | 0 – 2.5 | 0 |
| Bars Per Turn | float | 1 – 4 | 1 |
| Axis Tilt | float | 0 – 1 | 0.25 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spin | float | -1 – 1 | 0.05 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0 |
| Ring Spread | float | 0 – 1 | 0.7 |
| Saturation | float | 0 – 1 | 0.9 |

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

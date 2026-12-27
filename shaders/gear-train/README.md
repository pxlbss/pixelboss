# Droid Gear Train

Five meshing gears tick to the beat and come round at different rates · polyrhythm as clockwork, one gear per instrument

A gear train on the ball: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Five meshing gears with 8, 6, 12, 4 and 10 teeth tick one tooth per 8th note, locked to the beat, so they come round at different rates; each marker tooth flashes at the top, sparks fly where the teeth engage. Each gear belongs to an instrument (kick, snare, hats, kick, level); the kick jolts the driver and the jolt runs through the train. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_GearTrain_Equirect.fs` | `madmapper/Droid Gear Train Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_GearTrain_Atlas.fs` | `madmapper/Droid Gear Train Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_GearTrain_Matrix.fs` | `madmapper/Droid Gear Train Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Gear Train <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Gear Train Matrix/DroidGearTrainMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Gear Train**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Gears Follow Instruments | float | 0 – 1.5 | 0.6 |
| Hit Boost | float | 0 – 6 | 0.8 |
| Kick Jolt | float | 0 – 2.25 | 0.7 |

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

### Gears

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 3 – 5 | 5 |
| Size | float | 0.7 – 1.3 | 1 |
| Tick | long | 1 tooth per beat, 1 tooth per 8th, 1 tooth per 16th | 1 tooth per 8th |
| Tick Snap | float | 0 – 1 | 0.8 |
| Spring | float | 0 – 1 | 0.5 |
| Marker Flash | float | 0 – 6 | 1 |
| Mesh Sparks | float | 0 – 6 | 0.8 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spin | float | -1 – 1 | 0.05 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.1 |
| Gear Spread | float | 0 – 1 | 0.5 |
| Saturation | float | 0 – 1 | 0.6 |
| Metal Shine | float | 0 – 2 | 0.6 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0.01 |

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

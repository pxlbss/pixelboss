# Droid Zoetrope

Four wheels spin as fast as their band is loud and cross into flipping moire cells · kicks whip them, colliding arms spark

Spinning wheels that cross each other: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Four wheels (bass spokes, counter spiral, rings, fine treble spokes) spin around wandering axes, each as fast as its band is loud. Where an odd number of arms overlap the colour flips, so every crossing makes moving moire cells; colliding arms throw white sparks. Kicks whip the wheels forward and back and flash the pattern (at most once per kick). Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Zoetrope_Equirect.fs` | `madmapper/Droid Zoetrope Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Zoetrope_Atlas.fs` | `madmapper/Droid Zoetrope Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Zoetrope_Matrix.fs` | `madmapper/Droid Zoetrope Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Zoetrope <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Zoetrope Matrix/DroidZoetropeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Zoetrope**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Flash | float | 0 – 1 | 0.35 |
| Kick Whip | float | 0 – 1.5 | 0.8 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Age 2 | float | 0 – 10 | 10 |
| Onset Age 3 | float | 0 – 10 | 10 |
| Onset Age 4 | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |
| Spin Bass | float | 0 – 1000 | 0 |
| Spin Mid | float | 0 – 1000 | 0 |
| Spin High | float | 0 – 1000 | 0 |

### Wheels

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spin Speed | float | 0 – 4 | 1.5 |
| Idle Spin | float | 0 – 1 | 0.15 |
| Layers | float | 1 – 4 | 4 |
| Arms | float | 0.5 – 2 | 1 |
| Arm Width | float | 0.1 – 0.9 | 0.32 |
| Axis Wander | float | 0 – 1 | 0.5 |

### Interaction

| Control | Type | Range / options | Default |
|---|---|---|---|
| Colour Flip | float | 0 – 1 | 0.8 |
| Sparks | float | 0 – 3 | 0.7 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.62 |
| Contrast | float | 0 – 0.5 | 0.5 |
| Layer Spread | float | 0 – 0.5 | 0.12 |
| Kick Hue | float | 0 – 0.5 | 0.1 |
| Saturation | float | 0 – 1 | 0.9 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0 |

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

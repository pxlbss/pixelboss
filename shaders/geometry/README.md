# Droid Geometry

Panel, position on the rhombus, corners and the 6 zone belts · auto cycle

Geometry shader for the rhombic triacontahedron sphere. Knows for every point its panel, its position on the rhombus, the corners and the 6 zone belts of the body. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle crossfades through 7 layer scenes. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Geometry_Equirect.fs` | `madmapper/Droid Geometry Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Geometry_Atlas.fs` | `madmapper/Droid Geometry Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Geometry_Matrix.fs` | `madmapper/Droid Geometry Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Geometry <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Geometry Matrix/DroidGeometryMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Geometry**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |

### Layer

| Control | Type | Range / options | Default |
|---|---|---|---|
| Edges | float | 0 – 2.25 | 0.6 |
| Zone Belts | float | 0 – 1.5 | 0.9 |
| Panel Hits | float | 0 – 3.75 | 0.7 |
| Rhombus Ripples | float | 0 – 3 | 0.5 |
| Corner Stars | float | 0 – 6 | 0.7 |
| Panel EQ | float | 0 – 1.5 | 0 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |

### Shape

| Control | Type | Range / options | Default |
|---|---|---|---|
| Edge Width | float | 0.02 – 0.3 | 0.08 |
| Hit Rate | float | 0.5 – 8 | 2 |
| Hit Amount | float | 0 – 1 | 0.25 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.62 |
| Hue Spread | float | 0 – 1 | 0.45 |
| Saturation | float | 0 – 1 | 0.85 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 3 | 1 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0.03 |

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

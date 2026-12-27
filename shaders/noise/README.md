# Droid Noise

Organic noise like the MadMapper material: bright cells, soft dark veins that wander and morph · Veins / Glow Lines / Clouds / Contours · warp, flow, spin · bass swells, kicks widen the veins · 6 palettes

Organic noise for the rhombic triacontahedron sphere (LED matrix, 30 droidmatrix fixtures): bright cells divided by soft dark veins that wander and morph, like the MadMapper Noise material, but computed in 3D on the sphere, so there is no seam and no pole distortion. Styles Veins (the MadMapper look), Glow Lines (the veins light up), Clouds and Contours. Warp bends the pattern into liquid shapes, Flow lets it drift down from the hanging point. The bass swells it, kicks widen the veins or flash it. Duo section for two spheres.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Noise_Equirect.fs` | `madmapper/Droid Noise Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Noise_Atlas.fs` | `madmapper/Droid Noise Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Noise_Matrix.fs` | `madmapper/Droid Noise Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Noise <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Noise Matrix/DroidNoiseMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Noise**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Bass Swell | float | 0 – 1 | 0.6 |
| Kick Veins | float | 0 – 4 | 1.2 |
| Pump | float | 0 – 3 | 0.6 |
| Bass Flow | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Spin Bass | float | 0 – 1000 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |

### Noise

| Control | Type | Range / options | Default |
|---|---|---|---|
| Style | long | Veins, Glow Lines, Clouds, Contours | Veins |
| Scale | float | 0.5 – 6 | 1.6 |
| Detail | float | 0 – 1 | 0.15 |
| Warp | float | 0 – 2 | 0.4 |
| Vein Width | float | 0 – 0.4 | 0.06 |
| Softness | float | 0 – 0.5 | 0.12 |
| Contour Bands | float | 1 – 8 | 2 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 3 | 0.6 |
| Flow | float | -2 – 2 | 0 |
| Spin | float | -1 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Cream, White, Ice, Ember, Acid, Rainbow | Cream |
| Hue | float | 0 – 1 | 0 |
| Invert | bool | on / off | off |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.3 | 0 |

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

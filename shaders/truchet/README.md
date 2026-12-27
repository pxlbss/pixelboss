# Droid Truchet

Blob truchet around the whole sphere: dots on a rhombus grid melt into pills over a two-colour ground · auto cycle

Blob truchet that wraps the rhombic triacontahedron sphere. Every panel is cut into a grid of small rhombi; round dots sit on the grid corners and melt into pills and chains over a slow two-colour ground, seamless across all panel edges. Styles Blob, Classic, Outline; morph, swirl and beat pops; bass swell, kick invert. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through 3 styles x 3 grid sizes. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Truchet_Equirect.fs` | `madmapper/Droid Truchet Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Truchet_Atlas.fs` | `madmapper/Droid Truchet Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Truchet_Matrix.fs` | `madmapper/Droid Truchet Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Truchet <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Truchet Matrix/DroidTruchetMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Truchet**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Truchet

| Control | Type | Range / options | Default |
|---|---|---|---|
| Style | long | Blob, Classic, Outline | Blob |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Grid | long | 1 per Panel, 2 x 2, 3 x 3, 4 x 4 | 2 x 2 |
| Dot Size | float | 0.3 – 1.6 | 1.15 |
| Density | float | 0 – 1 | 0.75 |
| Region Scale | float | 0.4 – 3 | 1.3 |
| Balance | float | -1 – 1 | 0 |
| Softness | float | 0 – 4 | 0.1 |
| Edge | float | 0 – 3 | 0.3 |
| Edge Width | float | 0 – 4 | 0.3 |
| Outline Fill | float | 0 – 1 | 0.2 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Morph | float | 0 – 2 | 0.7 |
| Swirl | float | -2 – 2 | 0.4 |
| Pop | float | 0 – 4 | 0 |
| Pop Beats | float | 1 – 16 | 4 |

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
| Bass Swell | float | 0 – 4 | 0.7 |
| Kick Invert | float | 0 – 1 | 0.8 |
| Kick Flash | float | 0 – 2 | 0.35 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Tiles, Ice, Acid, Sunset, Mono, Custom A/B | Tiles |
| Color A | color | RGBA | #ff6b0a |
| Color B | color | RGBA | #db14b8 |
| Level B | float | 0 – 1 | 0.2 |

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

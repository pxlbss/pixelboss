# Droid Cubes

Cubes on the 20 corners where three panels meet: lit like real cubes, spinning light, Necker flips, jumping cubes · auto cycle

Cubes on the 20 corners where three panels meet. Each such corner reads as the corner of a cube; the shader lights it like one, spins the light, flips it inside out like a Necker cube and lets whole cubes jump around the sphere. Modes Tumbling Blocks, Whole Cubes, Wireframe, Cubes on Blocks. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 4 modes. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Cubes_Equirect.fs` | `madmapper/Droid Cubes Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Cubes_Atlas.fs` | `madmapper/Droid Cubes Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Cubes_Matrix.fs` | `madmapper/Droid Cubes Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Cubes <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Cubes Matrix/DroidCubesMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Cubes**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Cubes

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Tumbling Blocks, Whole Cubes, Wireframe, Cubes on Blocks | Whole Cubes |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Count | float | 1 – 8 | 8 |
| Jump Beats | float | 1 – 32 | 8 |
| Stagger | float | 0 – 0.8 | 0.4 |
| Blocks Level | float | 0 – 1 | 0.25 |

### Shading

| Control | Type | Range / options | Default |
|---|---|---|---|
| Contrast | float | 0.2 – 1 | 0.75 |
| Light Angle | float | 0 – 360 | 30 |
| Light Height | float | 0 – 80 | 25 |
| Edge | float | 0 – 1 | 0 |
| Edge Glow | float | 0 – 1 | 0 |
| Edge Width (LEDs) | float | 0.5 – 3 | 1 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Spin | float | -2 – 2 | 0.25 |
| Spin Wave | float | 0 – 1 | 0 |
| Flip Beats | float | 0 – 16 | 4 |
| Flip Spread | float | 0 – 1 | 0.3 |
| Flip Softness | float | 0 – 2.5 | 0.5 |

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
| Kick Flip | float | 0 – 1 | 0.7 |
| Bass Pop | float | 0 – 2 | 0.4 |
| Kick Flash | float | 0 – 2 | 0.5 |
| Bass Light Spin | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Spin Bass | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | White, Duotone A/B, Escher Wood, Neon Faces, Rainbow Cubes | Escher Wood |
| Color A | color | RGBA | #66d9ff |
| Color B | color | RGBA | #0d0040 |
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

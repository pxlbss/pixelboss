# Droid Illusion

3D illusions: lattice, warp tunnel, sonar shells, gyroid, cube cage, voxels, helix, starfield flowing through both spheres. Best with 2 Balls · auto cycle

3D illusions for one or two rhombic triacontahedron spheres. Volumetric structures live in one shared 3D space and the sphere surfaces show their cross sections: dot lattice, warp tunnel, sonar shells, gyroid, cube cage, voxels, double helix, starfield. Everything flows through both spheres. Set Role = Sphere A / Sphere B per sphere. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 8 effects. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Illusion_Equirect.fs` | `madmapper/Droid Illusion Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Illusion_Atlas.fs` | `madmapper/Droid Illusion Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Illusion_Matrix.fs` | `madmapper/Droid Illusion Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Illusion <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Illusion Matrix/DroidIllusionMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Illusion**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Illusion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Effect | long | Dot Lattice, Warp Tunnel, Sonar Shells, Gyroid, Cube Cage, Voxels, Helix, Starfield | Dot Lattice |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Scale | float | 0.3 – 2 | 0.7 |
| Tumble | float | 0 – 2 | 0.5 |
| Flow | float | -3 – 3 | 1 |
| Count | float | 1 – 4 | 2 |
| Density | float | 0.05 – 1 | 0.35 |
| Tail | float | 0 – 1 | 0.5 |
| Rate Beats | float | 0.25 – 16 | 1 |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Width (LEDs) | float | 0.5 – 6 | 1.5 |
| Softness | float | 0 – 1 | 0.3 |
| Glow | float | 0 – 1 | 0.4 |

### Duo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Role | long | Single, Sphere A, Sphere B, Centre | Single |
| Mode | long | Shared Space, Call & Response, Split Frequencies, Handover | Shared Space |
| Distance | float | 2 – 10 | 3 |
| Axis Angle | float | 0 – 360 | 0 |
| Turn Kicks | float | 1 – 16 | 1 |
| Handover Beats | float | 2 – 64 | 8 |
| Contrast | float | 0 – 1 | 0.9 |
| Beat Clock (player) | float | -1 – 1e+06 | -1 |
| Kick Clock (player) | float | -1 – 1e+06 | -1 |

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
| Kick Flash | float | 0 – 4 | 0.5 |
| Bass Scale | float | 0 – 1 | 0.5 |
| Kick Punch | float | 0 – 2.5 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color Mode | long | Gradient A > B, Mono A, A / B by Layer, Rainbow | Gradient A > B |
| Color A | color | RGBA | #33ffcc |
| Color B | color | RGBA | #994cff |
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

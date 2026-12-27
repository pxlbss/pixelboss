# Droid Orbit

Made for two spheres: glowing bodies with tails fly around and between A and B. Switch the preview to 2 Balls · auto cycle

Two-sphere orbit for the rhombic triacontahedron spheres. Glowing bodies with comet tails fly in one shared 3D space around and between sphere A and sphere B: figure 8, stadium, halo around both, or piercing straight through. Tilt the orbit plane to cut through the spheres at an angle. Set Role = Sphere A / Sphere B per sphere; Single = one sphere with a circular orbit. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 4 paths. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Orbit_Equirect.fs` | `madmapper/Droid Orbit Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Orbit_Atlas.fs` | `madmapper/Droid Orbit Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Orbit_Matrix.fs` | `madmapper/Droid Orbit Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Orbit <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Orbit Matrix/DroidOrbitMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Orbit**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Orbit

| Control | Type | Range / options | Default |
|---|---|---|---|
| Path | long | Figure 8, Stadium, Halo, Pierce | Figure 8 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Radius | float | 0.3 – 2.5 | 1.05 |
| Tilt | float | -90 – 90 | 25 |
| Height | float | -1.2 – 1.2 | 0 |
| Precess | float | 0 – 1 | 0.3 |
| Lap Beats | float | 2 – 64 | 16 |

### Bodies

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 1 – 4 | 2 |
| Counter-Rotate | bool | on / off | off |
| Size | float | 0.1 – 1 | 0.45 |
| Tail | float | 0 – 4 | 0.5 |
| Light Wash | float | 0 – 3 | 0.5 |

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
| Kick Flare | float | 0 – 1 | 0.8 |
| Bass Radius | float | 0 – 2.5 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color Mode | long | Gradient A > B, Mono A, Alternate A / B, Rainbow | Gradient A > B |
| Color A | color | RGBA | #ffcc73 |
| Color B | color | RGBA | #4066ff |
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

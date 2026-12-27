# Droid Strobe

3D strobe flashes racing through the body: sweeps, bursts, comets, lightning, panel strobe, shatter · auto cycle

3D strobe flashes for the rhombic triacontahedron sphere. Light fronts, bursts, comets, lightning and shatter waves race through the body and sweep across its surface, beat-exact. 8 effects plus random per flash, up to 4 layers, hard strobe gate, kick gate and kick flash. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 8 effects. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Strobe_Equirect.fs` | `madmapper/Droid Strobe Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Strobe_Atlas.fs` | `madmapper/Droid Strobe Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Strobe_Matrix.fs` | `madmapper/Droid Strobe Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Strobe <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Strobe Matrix/DroidStrobeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Strobe**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Effect

| Control | Type | Range / options | Default |
|---|---|---|---|
| Effect | long | Plane Sweep, Spike Burst, Comets, Lightning, Panel Strobe, Shell Scan, Belt Chase, Shatter, Random per Flash | Random per Flash |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Rate | long | 1 Bar, 1/2, 1/4, 1/8, 1/16 | 1/4 |
| Sweep | float | 0.1 – 1 | 0.8 |
| Layers | float | 1 – 4 | 1 |
| Width (LEDs) | float | 0.5 – 6 | 2 |
| Tail | float | 0 – 1 | 0.35 |
| Softness | float | 0 – 3 | 0.2 |

### Strobe

| Control | Type | Range / options | Default |
|---|---|---|---|
| Gate | float | 0 – 1 | 0 |
| Gate Rate | long | 1/8, 1/16, 1/32 | 1/16 |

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
| Kick Gate | float | 0 – 1 | 0 |
| Kick Flash | float | 0 – 1 | 0.25 |
| Fire on Kick | bool | on / off | on |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color Mode | long | Mono, A / B Alternate, Random Hue, White Core | Mono |
| Color A | color | RGBA | #ffffff |
| Color B | color | RGBA | #3380ff |
| Background | float | 0 – 0.3 | 0 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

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

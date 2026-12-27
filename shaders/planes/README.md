# Droid Planes

Cutting planes in the shared space of both spheres: sweep, MRI stack, rotor, scissor, pendulum, random cuts, halves, 3D grid. Best with 2 Balls · auto cycle

Cutting planes for one or two rhombic triacontahedron spheres. Planes live in one shared 3D space; where a plane cuts a sphere it draws a ring of light, so cuts travel from sphere A to sphere B. 8 effects: sweep, stack (MRI slices), rotor, scissor, pendulum, random cuts, halves, 3D grid. Display as line, line + glow or filled side. Set Role = Sphere A / Sphere B per sphere. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 8 effects. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Planes_Equirect.fs` | `madmapper/Droid Planes Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Planes_Atlas.fs` | `madmapper/Droid Planes Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Planes_Matrix.fs` | `madmapper/Droid Planes Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Planes <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Planes Matrix/DroidPlanesMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Planes**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Planes

| Control | Type | Range / options | Default |
|---|---|---|---|
| Effect | long | Sweep, Stack, Rotor, Scissor, Pendulum, Random Cuts, Halves, Grid | Sweep |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Display | long | Line, Line + Glow, Fill | Line + Glow |
| Count | float | 1 – 4 | 2 |
| Tilt | float | -90 – 90 | 15 |
| Turn | float | -180 – 180 | 0 |
| Spin | float | 0 – 1 | 0.15 |
| Spacing | float | 0.15 – 1.5 | 0.45 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Rate Beats | float | 1 – 32 | 8 |
| Ping-Pong | bool | on / off | on |
| Flow | float | 0 – 4 | 1 |
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Width (LEDs) | float | 0.5 – 6 | 1.6 |
| Softness | float | 0 – 1.5 | 0.3 |
| Glow | float | 0 – 1.5 | 0.45 |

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

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Flash | float | 0 – 2.5 | 0.5 |
| Bass Width | float | 0 – 1 | 0.5 |
| Kick Punch | float | 0 – 2.5 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Color Mode | long | A / B by Plane, Mono A, A / B by Sphere, Rainbow | A / B by Plane |
| Color A | color | RGBA | #4ce6ff |
| Color B | color | RGBA | #ff4c99 |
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

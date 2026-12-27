# Droid Yarn

Made for two spheres: one glowing thread, wound round a ball · it unwinds from one sphere and winds up on the other, a pull on every beat, the bright end races round both · then back, wound another way

One thread of light for two spheres. It is wound round one of them; on every beat it is pulled a little further, comes off that sphere turn by turn and winds up on the other one. The bright ends race round both balls. When the thread has moved over completely, both flash and it goes back, wound round another axis. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Yarn_Equirect.fs` | `madmapper/Droid Yarn Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Yarn_Atlas.fs` | `madmapper/Droid Yarn Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Yarn_Matrix.fs` | `madmapper/Droid Yarn Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Yarn <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Yarn Matrix/DroidYarnMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Yarn**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Yarn

| Control | Type | Range / options | Default |
|---|---|---|---|
| Beats | float | 2 – 64 | 16 |
| Turns | float | 2 – 9 | 6 |
| Thickness | float | 0 – 1 | 0.5 |
| Winding | long | Change, Round the Ball, Crosswise | Change |
| Pull | float | 0 – 1 | 0.8 |
| Pull on Kicks | bool | on / off | off |
| Bright End | float | 0 – 1 | 0.8 |
| Running Light | float | 0 – 1 | 0.5 |
| Spin | float | 0 – 1 | 0.3 |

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
| Bass Thickness | float | 0 – 1 | 0.4 |
| Hat Glints | float | 0 – 1 | 0.5 |
| Kick Flash | float | 0 – 2.5 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Thread | color | RGBA | #ff290d |
| End | color | RGBA | #ffd999 |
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

# Droid Shadow

Made for two spheres: invisible lamps fly round both, light them like solid bodies, and each sphere throws its real shadow on the other · a second lamp colours the shadows · kick lamps, a lamp that passes between them, or one ball lights the other

Two solid bodies in one room. An invisible lamp flies round both spheres; every panel is as bright as its angle to the lamp says, and when one sphere stands in the light its round shadow crosses the other one. A second lamp in another colour comes from the opposite side and fills the shadows. Orbit, Figure Eight (the lamp passes between the spheres), Kick Lamps (every kick is a flash from somewhere else) and Lamp and Mirror (one sphere glows and lights the other, in turn). Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Shadow_Equirect.fs` | `madmapper/Droid Shadow Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Shadow_Atlas.fs` | `madmapper/Droid Shadow Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Shadow_Matrix.fs` | `madmapper/Droid Shadow Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Shadow <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Shadow Matrix/DroidShadowMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Shadow**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Lamp

| Control | Type | Range / options | Default |
|---|---|---|---|
| Path | long | Orbit, Figure Eight, Kick Lamps, Each Other, Auto | Orbit |
| Turn Beats | float | 2 – 64 | 8 |
| Tilt | float | 0 – 1 | 0.25 |
| Distance | float | 0.2 – 4 | 1.2 |
| Second Lamp | float | 0 – 1 | 0.6 |
| Auto Beats | float | 8 – 128 | 32 |

### Body

| Control | Type | Range / options | Default |
|---|---|---|---|
| Facets | float | 0 – 1 | 0.6 |
| Contrast | float | 0 – 1 | 0.15 |
| Shadow Softness | float | 0 – 1 | 0.05 |
| Shadow Depth | float | 0 – 1 | 1 |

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
| Kick Flash | float | 0 – 2.5 | 0.5 |
| Bass Lamp | float | 0 – 1 | 0.4 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Lamp | color | RGBA | #ffb861 |
| Second Lamp | color | RGBA | #0529ff |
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

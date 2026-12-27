# Droid Swap

Made for two spheres: there is only light for one ball, and both share it · on every beat glowing panels close on one sphere and pop open at the same place on the other · panel by panel, halves, rows, stars, scattered

Two spheres share the light of one. Every panel glows on one of them only and is missing at the same place on the other. On the beat or on every kick panels jump: a panel closes to its middle on one sphere and pops open on the other with a white flash. One by One moves the whole ball over panel by panel and back again; Halves, Rows, Belt, Scattered and Stripes trade the whole picture at once. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Swap_Equirect.fs` | `madmapper/Droid Swap Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Swap_Atlas.fs` | `madmapper/Droid Swap Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Swap_Matrix.fs` | `madmapper/Droid Swap Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Swap <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Swap Matrix/DroidSwapMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Swap**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Swap

| Control | Type | Range / options | Default |
|---|---|---|---|
| Pattern | long | One by One, Halves, Rows, Belt, Scattered, Stripes, Auto | Auto |
| Order | long | Near Side First, Top Down, Shuffle | Near Side First |
| Steps | float | 2 – 32 | 8 |
| Every | long | 1/2 Beat, 1 Beat, 2 Beats, 4 Beats | 1 Beat |
| on Kicks | bool | on / off | off |
| Jump Time | float | 0.1 – 1 | 0.45 |

### Panel

| Control | Type | Range / options | Default |
|---|---|---|---|
| Size | float | 0.25 – 1 | 1 |
| Hollow | float | 0 – 1 | 0 |
| Ghost | float | 0 – 0.5 | 0 |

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
| Jump Flash | float | 0 – 1 | 0.8 |
| Pump | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Sphere A | color | RGBA | #ff5c08 |
| Sphere B | color | RGBA | #0a6bff |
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

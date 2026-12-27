# Droid Lava

Lava lamp: a pool of wax, blobs neck off, rise as stretched drops, cool and sink · light from below, glowing liquid · Breath / Heartbeat / Bass / Kick pulse, 8 palettes

A lava lamp inside the rhombic triacontahedron sphere. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. A pool of wax lies in the bottom cap, the bulb heats it, blobs swell, neck off and rise slowly as stretched drops, cool and flatten at the top and sink back. Soft subsurface glow, light from below, glowing liquid. Pulse: Breath or Heartbeat on the BPM grid (with a heat wave climbing up), or Bass / Kick from the audio. 8 palettes, Color Auto Cycle crossfades through them. Duo: shared space puts each blob in sphere A or B; mirror, echo, unison. 1 beat = 0.5 s.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Lava_Equirect.fs` | `madmapper/Droid Lava Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Lava_Atlas.fs` | `madmapper/Droid Lava Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Lava_Matrix.fs` | `madmapper/Droid Lava Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Lava <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Lava Matrix/DroidLavaMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Lava**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Lava

| Control | Type | Range / options | Default |
|---|---|---|---|
| Blobs | float | 1 – 8 | 6 |
| Size | float | 0.15 – 0.6 | 0.3 |
| Goo | float | 0 – 1 | 0.6 |
| Pool | float | 0 – 1 | 0.5 |
| Depth | float | 0.7 – 1.25 | 0.95 |

### Flow

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0.1 – 3 | 1 |
| Stretch | float | 0 – 3 | 0.8 |
| Wobble | float | 0 – 3 | 0.6 |

### Pulse

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Off, Breath, Heartbeat, Bass, Kick | Breath |
| Amount | float | 0 – 1 | 0.5 |
| Beats | float | 1 – 16 | 4 |
| Heat Wave | float | 0 – 2 | 0.6 |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Softness | float | 0 – 3 | 0.5 |
| Core Glow | float | 0 – 1 | 0.6 |
| Bulb Light | float | 0 – 1 | 0.6 |
| Rim | float | 0 – 1 | 0.35 |
| Halo | float | 0 – 2.5 | 0.5 |
| Liquid | float | 0 – 1 | 0.4 |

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
| Kick Burst | float | 0 – 1 | 0.7 |
| Bass Heat | float | 0 – 4 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Classic, Magma, Purple Haze, Toxic, Ocean, Sunset, Rainbow, Tint A/B | Classic |
| Variety | float | 0 – 1 | 0.3 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 8 – 128 | 32 |
| Tint A | color | RGBA | #ff4c0d |
| Tint B | color | RGBA | #590066 |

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

# Droid Sound

Spectrum rings, spike pulse, bass wave, aurora, sparkle · auto cycle

Sound-reactive shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. The 12 spikes sit exactly on the body's five-fold corners. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle crossfades through 6 layer scenes. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Sound_Equirect.fs` | `madmapper/Droid Sound Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Sound_Atlas.fs` | `madmapper/Droid Sound Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Sound_Matrix.fs` | `madmapper/Droid Sound Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Sound <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Sound Matrix/DroidSoundMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Sound**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Flash | float | 0 – 1 | 0.6 |
| Pump | float | 0 – 2 | 0.6 |
| Kick Hue | float | 0 – 0.5 | 0.33 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| Onset Count | float | 0 – 1000 | 0 |
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Layer

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum Rings | float | 0 – 4.5 | 0.7 |
| Spike Pulse | float | 0 – 6 | 1 |
| Bass Wave | float | 0 – 6 | 0.8 |
| Aurora | float | 0 – 6 | 0.5 |
| Sparkle | float | 0 – 6 | 0.6 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.58 |
| Hue Spread | float | 0 – 1 | 0.5 |
| Saturation | float | 0 – 1 | 1 |
| Hue Drift | float | 0 – 1 | 0.15 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 3 | 1 |
| Spin | float | -1 – 1 | 0.15 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0.04 |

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

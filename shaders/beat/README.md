# Droid Beat

Ripple (spectrum history scrolling down the ball) and Bloom (rings from every kick) · made for the Droid Player beat detection

Beat-reactive shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Ripple: the last 2 s of the spectrum scroll down the ball (angle = frequency). Bloom: every kick drops a stone at a random spot and a coloured ring spreads from it. With the Droid Player the kicks come from its beat detection; elsewhere a 120 BPM clock gated by the bass stands in. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Beat_Equirect.fs` | `madmapper/Droid Beat Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Beat_Atlas.fs` | `madmapper/Droid Beat Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Beat_Matrix.fs` | `madmapper/Droid Beat Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Beat <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Beat Matrix/DroidBeatMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Beat**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| History | audioFFT | 32 bands | audio input |
| Kick Flash | float | 0 – 1 | 0.4 |
| Pump | float | 0 – 2 | 0.5 |
| Kick Hue | float | 0 – 0.5 | 0.33 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |
| Onset Age 2 | float | 0 – 10 | 10 |
| Onset Age 3 | float | 0 – 10 | 10 |
| Onset Age 4 | float | 0 – 10 | 10 |

### Layer

| Control | Type | Range / options | Default |
|---|---|---|---|
| Ripple | float | 0 – 3 | 1 |
| Bloom | float | 0 – 1.5 | 1 |

### Ripple

| Control | Type | Range / options | Default |
|---|---|---|---|
| History | float | 0.25 – 1 | 1 |
| Loudness Band | float | 0 – 2 | 0.3 |
| Rise From Bottom | bool | on / off | off |

### Bloom

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0.5 – 4 | 1.8 |
| Width | float | 0.03 – 0.4 | 0.14 |
| Fade | float | 0.3 – 12 | 1.2 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.92 |
| Hue Spread | float | 0 – 1 | 0.5 |
| Saturation | float | 0 – 1 | 1 |
| Hue Drift | float | 0 – 1 | 0.1 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spin | float | -1 – 1 | 0.1 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0.02 |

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

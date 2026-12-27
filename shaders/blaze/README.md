# Droid Blaze

The whole ball on fire: flames rage with the bass, kicks send flares up, the treble throws sparks

The whole ball on fire, raging with the music: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Flames lick up towards the hanging point; bass and mids make the fire rage (hotter, more of the ball burning, more turbulence), every kick sends a flare of heat up from the bottom, the treble throws sparks. Quiet passages die back to embers. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Blaze_Equirect.fs` | `madmapper/Droid Blaze Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Blaze_Atlas.fs` | `madmapper/Droid Blaze Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Blaze_Matrix.fs` | `madmapper/Droid Blaze Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Blaze <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Blaze Matrix/DroidBlazeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Blaze**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Rage | float | 0 – 3 | 1 |
| Kick Flare | float | 0 – 1.5 | 0.8 |
| Pump | float | 0 – 2.5 | 0.25 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Fire

| Control | Type | Range / options | Default |
|---|---|---|---|
| Heat | float | 0 – 1.5 | 0.5 |
| Scale | float | 0.5 – 4 | 1.8 |
| Speed | float | 0 – 3 | 1 |
| Tongues | float | 1 – 4 | 2.2 |
| Turbulence | float | 0 – 2 | 1 |
| Hot Bottom | float | 0 – 4 | 0.5 |
| Sparks | float | 0 – 6 | 0.7 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue Shift | float | 0 – 1 | 0 |
| White Hot | float | 0 – 4 | 0.6 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Ember Glow | float | 0 – 0.5 | 0.06 |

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

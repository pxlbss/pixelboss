# Droid Rain

A thunderstorm: real drops cling, break loose on the kicks, wind down the ball and ring in the pool · lightning on the big hits · in a breakdown the rain hangs in mid-air until the drop

Rain: on the rhombic triacontahedron sphere. A thunderstorm. Every drop is real: it lands, clings, swells, breaks loose, winds its way down the ball, swallows the drops it meets, leaves a wet trail and falls into the pool at the bottom, where rings spread. The louder the music the harder it rains. Kicks shake the drops loose and make the pool slosh, snares splash, hi-hats are spray, the bass rumbles in the cloud round the hanging point, and lightning strikes on big kicks. In a breakdown the rain stops in mid-air, trembles and creeps upwards, until the drop slams it all down. In Shared Space both balls stand in one storm: lightning leaps from one to the other, and when the water rises here it falls there. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Rain_Equirect.fs` | `madmapper/Droid Rain Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Rain_Atlas.fs` | `madmapper/Droid Rain Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Rain_Matrix.fs` | `madmapper/Droid Rain Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Rain <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Rain Matrix/DroidRainMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Rain**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Rain

| Control | Type | Range / options | Default |
|---|---|---|---|
| Amount | float | 0 – 3 | 1 |
| Drop Size | float | 0.5 – 2 | 1 |
| Fall Speed | float | 0.2 – 3 | 1 |
| Meander | float | 0 – 2 | 1 |
| Wind | float | 0 – 1.5 | 0.3 |
| Trail Time | float | 0.1 – 5 | 1.1 |
| Drop Shine | float | 0 – 2 | 0.9 |

### Pool

| Control | Type | Range / options | Default |
|---|---|---|---|
| Depth | float | 0 – 2 | 1 |
| Rings | float | 0 – 2 | 1 |

### Storm

| Control | Type | Range / options | Default |
|---|---|---|---|
| Cloud | float | 0 – 2 | 0.8 |
| Lightning | float | 0 – 2 | 1 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spread | float | 0 – 1 | 0.45 |
| Palette | long | Journey, Spectrum, Aurora, Ember, Deep Sea, Neon, Opal | Journey |
| Shift | float | 0 – 1 | 0 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Shake | float | 0 – 1.3 | 1 |
| Snare Splash | float | 0 – 2 | 0.9 |
| Hat Spray | float | 0 – 2 | 0.8 |
| Breakdown Freeze | float | 0 – 1 | 1 |
| Build & Drop | float | 0 – 2 | 1 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Kick Age | float | 0 – 10 | 10 |
| Snare Age | float | 0 – 10 | 10 |
| Hat Age | float | 0 – 10 | 10 |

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

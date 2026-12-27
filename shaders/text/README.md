# Droid Text

PAPALAPAP in pixel letters looping round the sphere: equator, tilted ring, twin rings, stack, over the top, gyro, zone belts, tumble, spiral

PAPALAPAP in pixel letters running round the rhombic triacontahedron sphere in a seamless loop. Seamless loop (…PAPALAPAPALAPA…) or word with separator. Arrangements Equator, Tilted Ring, Twin Rings, Stack, Over the Top, Gyro, Zone Belts, Tumble, Spiral, Auto Cycle; band and knockout styles, wave, bounce, letter pop. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Text_Equirect.fs` | `madmapper/Droid Text Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Text_Atlas.fs` | `madmapper/Droid Text Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Text_Matrix.fs` | `madmapper/Droid Text Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Text <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Text Matrix/DroidTextMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Text**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Layout

| Control | Type | Range / options | Default |
|---|---|---|---|
| Arrangement | long | Equator, Tilted Ring, Twin Rings, Stack, Over the Top, Gyro, Zone Belts, Tumble, Spiral, Auto Cycle | Equator |
| Size | float | 0.8 – 3 | 1 |
| Tilt | float | 0 – 90 | 25 |
| Spacing | float | 25 – 70 | 38 |
| Spiral Turns | float | 1 – 3 | 1 |
| Repeats (0 = auto) | float | 0 – 4 | 0 |
| Cycle Beats | float | 4 – 64 | 16 |

### Letters

| Control | Type | Range / options | Default |
|---|---|---|---|
| Bold | bool | on / off | on |
| Tracking | float | 1 – 3 | 1 |
| Loop | long | Seamless, Word + Space, Word + Dot, Word + Diamond | Seamless |
| Gap | float | 0 – 20 | 2 |
| Softness | float | 0 – 1 | 0.3 |
| Style | long | Plain, Band, Knockout | Plain |
| Band Padding | float | 0 – 3 | 1 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Scroll | float | -4 – 4 | 1 |
| Precess | float | 0 – 4 | 1 |
| Wave | float | 0 – 1 | 0 |
| Bounce | float | 0 – 1 | 0 |
| Letter Pop | float | 0 – 1 | 0 |
| Pop Rate | float | 0.25 – 4 | 1 |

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
| Kick Flash | float | 0 – 3 | 0.6 |
| Bass Pump | float | 0 – 4 | 0.3 |
| Bass Scroll | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Spin Bass | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Color A, Rainbow Letters, A/B Wave, P A L Colours, Fire | Rainbow Letters |
| Color A | color | RGBA | #ff4099 |
| Color B | color | RGBA | #2699ff |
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

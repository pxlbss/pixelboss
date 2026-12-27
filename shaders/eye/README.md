# Droid Eye

The eye of the 40C3 logo: echo lines in its shape over the whole ball, one eye in every panel that lies on its side, a crowd that follows one point, or big eyes going round · blinks, looks around, lashes jump on the kick · auto cycle

The eye of the 40C3 logo (rhombus, pupil, three lashes) on the sphere. Echo: lines in the shape of the eye run from it over the whole ball. Panel Eyes: every panel that lies on its side is an eye, the others stay dark. Crowd: eyes on the pointed corners, all follow one point. Big Eyes: huge eyes going round. Auto Cycle steps through them. The eyes blink and look around, lashes jump with the kick. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Eye_Equirect.fs` | `madmapper/Droid Eye Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Eye_Atlas.fs` | `madmapper/Droid Eye Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Eye_Matrix.fs` | `madmapper/Droid Eye Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Eye <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Eye Matrix/DroidEyeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Eye**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Layout

| Control | Type | Range / options | Default |
|---|---|---|---|
| Pattern | long | Echo, Panel Eyes, Crowd, Big Eyes, Auto Cycle | Echo |
| Size | float | 0.5 – 1.6 | 1 |
| Gap | float | 0 – 1 | 0.12 |
| Cycle Beats | float | 4 – 64 | 16 |

### Eye

| Control | Type | Range / options | Default |
|---|---|---|---|
| Style | long | Solid, Outline, Knockout | Solid |
| Pupil | float | 0.5 – 1.5 | 1 |
| Iris Glow | float | 0 – 3 | 0 |
| Echo Lines | float | 0 – 1 | 1 |
| Lashes | bool | on / off | on |
| Softness | float | 0 – 1.5 | 0.3 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Scroll | float | -4 – 4 | 1 |
| Look Around | float | 0 – 4 | 0.7 |
| Blink | float | 0 – 1 | 0.5 |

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
| Kick Flash | float | 0 – 2 | 0.5 |
| Kick Lashes | float | 0 – 1 | 0.6 |
| Kick Blink | float | 0 – 1 | 0 |
| Bass Pump | float | 0 – 2.5 | 0.4 |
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
| Palette | long | Color A, A / B Alternate, 40C3 Colours, Rainbow | Color A |
| Color A | color | RGBA | #4ccc1f |
| Color B | color | RGBA | #eb5d9d |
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

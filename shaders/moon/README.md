# Droid Moon

The ball is the moon with its real seas and craters: the phases run through as seen from the Earth, new moon to full moon and back · smooth, in eight steps or fixed · earthshine, craters flash on the kick

The ball is the moon, with its real seas and bright craters. The sunlight travels round it, so from the front you see the phases as from the Earth: new moon, waxing from the right, full moon, waning to the left. Month runs through them smoothly, Eight Steps goes from phase to phase, Fixed stays at one. From the other side of the ball you see the opposite phase; "Front and Back" shows the same phase on both sides. Earthshine on the night side, craters flash on the kick. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Moon_Equirect.fs` | `madmapper/Droid Moon Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Moon_Atlas.fs` | `madmapper/Droid Moon Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Moon_Matrix.fs` | `madmapper/Droid Moon Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Moon <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Moon Matrix/DroidMoonMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Moon**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Phase

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Month, Eight Steps, Fixed | Month |
| Beats per Month | float | 8 – 256 | 64 |
| Moon Age | float | 0 – 1 | 0.35 |

### Moon

| Control | Type | Range / options | Default |
|---|---|---|---|
| Seas | float | 0 – 1 | 0.8 |
| Hills | float | 0 – 1 | 0.5 |
| Bright Craters | float | 0 – 1 | 0.6 |
| Shadow Softness | float | 0 – 1 | 0.35 |
| Earthshine | float | 0 – 1 | 0.3 |

### View

| Control | Type | Range / options | Default |
|---|---|---|---|
| Seen From | long | One Side, Front and Back | One Side |
| Front | float | -180 – 180 | 0 |
| Tilt | float | -180 – 180 | 0 |
| Turn | float | -2 – 2 | 0 |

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
| Kick Flash | float | 0 – 2.5 | 0.4 |
| Kick Craters | float | 0 – 1 | 0.6 |
| Bass Earthshine | float | 0 – 1 | 0.35 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Moonlight, Silver Blue, Harvest Moon, Blood Moon, Custom A/B | Moonlight |
| Sunlight | color | RGBA | #ffe6b8 |
| Night Side | color | RGBA | #4c80ff |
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

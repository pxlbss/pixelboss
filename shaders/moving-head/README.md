# Droid Moving Head

The sphere as a moving head: a lens with gobo, colour wheel, prism, iris and shutter pans and tilts over the surface

Turns the rhombic triacontahedron sphere into a moving head. A lens pans and tilts over the surface with gobo wheel, colour wheel, prism, iris, focus, shutter and dimmer; movement FX Circle, Figure 8, sweeps, Ballyhoo, Snap, Spin; up to 4 heads with fan. Lens types Spot, Wash Rings, Beam. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_MovingHead_Equirect.fs` | `madmapper/Droid Moving Head Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_MovingHead_Atlas.fs` | `madmapper/Droid Moving Head Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_MovingHead_Matrix.fs` | `madmapper/Droid Moving Head Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Moving Head <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Moving Head Matrix/DroidMovingHeadMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Moving Head**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Movement

| Control | Type | Range / options | Default |
|---|---|---|---|
| FX | long | Home, Circle, Figure 8, Pan Sweep, Tilt Sweep, Ballyhoo, Snap, Spin | Figure 8 |
| FX Beats | float | 1 – 32 | 8 |
| Pan Size | float | 0 – 180 | 70 |
| Tilt Size | float | 0 – 80 | 35 |
| Pan | float | -180 – 180 | -90 |
| Tilt | float | -70 – 70 | 0 |
| Snap Time | float | 0.05 – 1 | 0.3 |

### Heads

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 1 – 4 | 1 |
| Fan | float | 0 – 120 | 90 |
| FX Phase | float | 0 – 360 | 90 |

### Lens

| Control | Type | Range / options | Default |
|---|---|---|---|
| Type | long | Spot, Wash Rings, Beam | Spot |
| Iris | float | 8 – 70 | 38 |
| Focus | float | 0 – 3 | 0.1 |
| Hotspot | float | 0 – 4 | 0.5 |
| Halo | float | 0 – 1 | 0.35 |
| Halo Size | float | 0 – 1 | 0.4 |
| Ring Chase | float | 0 – 2 | 0.5 |

### Gobo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Gobo | long | Open, Dots, Star, Breakup, Bars, Ring, Flower | Open |
| Rotation | float | -4 – 4 | 0.5 |
| Prism | long | Off, 3 Facet, 5 Facet | Off |
| Prism Rotation | float | -4 – 4 | 0.5 |
| Prism Spread | float | 0.3 – 1.5 | 0.8 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Wheel | long | White, Red, Orange, Yellow, Green, Cyan, Blue, Magenta, UV, Custom | White |
| Scroll per Beat | float | 0 – 2 | 0 |
| Spread Heads | float | 0 – 4 | 1 |
| CTO | float | 0 – 1 | 0 |
| Custom | color | RGBA | #ff4ccc |
| Background | float | 0 – 0.3 | 0 |

### Shutter

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Open, Strobe, Pulse, Random, Kick | Open |
| Rate per Beat | float | 0.25 – 8 | 2 |
| Dimmer | float | 0 – 1 | 1 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |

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
| Bass Dimmer | float | 0 – 1 | 0.3 |
| Bass Zoom | float | 0 – 1 | 0.6 |
| Kick Punch | float | 0 – 2.5 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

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

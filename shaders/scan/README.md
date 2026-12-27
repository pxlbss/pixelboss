# Droid Scan

Sound-reactive planes from Lines: kick, bass or level drive vertical and horizontal scans, wobble follows the music, BZA mode fires a plane per kick and bass hit and rings on claps

Sound-reactive scan planes for the rhombic triacontahedron sphere, built from the Planes pattern of Lines. Sound Planes: parallel planes scan vertically, horizontally or both at once, each scan moved by its own part of the music (e.g. kick drives the vertical scan, bass the horizontal one), with a wobble that follows the music. BZA: every kick sends one plane down the sphere, every bass hit one plane across it, claps and hi-hats send dimmer rings over the surface. Hits are detected in a small persistent state pass (ISF PASSES); hosts without persistent buffers fall back to planes that follow the level envelope. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Scan_Equirect.fs` | `madmapper/Droid Scan Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Scan_Atlas.fs` | `madmapper/Droid Scan Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Scan_Matrix.fs` | `madmapper/Droid Scan Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Scan <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Scan Matrix/DroidScanMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Scan**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Scan

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Sound Planes, BZA | Sound Planes |
| Direction | long | Vertical, Horizontal, Both | Both |
| Count | float | 1 – 8 | 3 |
| Width (LEDs) | float | 0.3 – 4 | 1 |
| Softness | float | 0 – 1 | 0 |
| Horizontal Angle | float | 0 – 360 | 0 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| Vertical Drive | long | Constant, Amplitude, Bass, Kick, Mids, Highs | Kick |
| Horizontal Drive | long | Constant, Amplitude, Bass, Kick, Mids, Highs | Bass |
| Drive Amount | float | 0 – 6 | 3 |

### Wobble

| Control | Type | Range / options | Default |
|---|---|---|---|
| Amount | float | 0 – 1 | 0.3 |
| Drive | long | Constant, Amplitude, Bass, Kick, Mids, Highs | Mids |
| Waves | float | 1 – 8 | 3 |
| Speed | float | 0 – 4 | 1 |

### BZA

| Control | Type | Range / options | Default |
|---|---|---|---|
| Travel Time | float | 0.15 – 3 | 0.7 |
| Kick Direction | long | Down, Up, Alternate | Down |
| Bass Direction | long | Left to Right, Right to Left, Alternate, Random Angle | Alternate |
| Ring Source | long | Claps, Hi-Hats, Claps + Hi-Hats | Claps + Hi-Hats |
| Ring Level | float | 0 – 1 | 0.35 |
| Trail | float | 0 – 1 | 0.3 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Kick Sensitivity | float | 0 – 1 | 0.6 |
| Bass Sensitivity | float | 0 – 1 | 0.6 |
| Ring Sensitivity | float | 0 – 1 | 0.6 |
| React Brightness | float | 0 – 1 | 0.3 |
| React Width | float | 0 – 2 | 0.5 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Vertical | color | RGBA | #ffffff |
| Horizontal | color | RGBA | #ffffff |
| Rings | color | RGBA | #ffffff |
| Background | float | 0 – 0.3 | 0 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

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

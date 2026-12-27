# Droid Fireball

Fireballs with flaming tails, burning wave, ignite, inferno, meteor shower, orbit, embers

Fire effects for the rhombic triacontahedron sphere. Fireballs fly through 3D space and skim or cut through the body with a flaming comet tail in warm colours; a burning front (shell scan), a fireball that hits and turns into flames, inferno, meteor shower, orbit and embers. Flames rise towards the hanging point. 5 palettes, kick flare, bass height. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Fireball_Equirect.fs` | `madmapper/Droid Fireball Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Fireball_Atlas.fs` | `madmapper/Droid Fireball Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Fireball_Matrix.fs` | `madmapper/Droid Fireball Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Fireball <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Fireball Matrix/DroidFireballMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Fireball**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Effect

| Control | Type | Range / options | Default |
|---|---|---|---|
| Effect | long | Fireball, Fire Wave, Ignite, Inferno, Meteor Shower, Orbit, Embers, Auto Mix | Fireball |
| Cycle Beats | float | 1 – 32 | 8 |

### Fireball

| Control | Type | Range / options | Default |
|---|---|---|---|
| Size | float | 0.1 – 1 | 0.45 |
| Altitude | float | -0.6 – 0.6 | 0.05 |
| Tail | float | 0 – 1.5 | 0.6 |
| Flicker | float | 0 – 4 | 0.6 |

### Fire

| Control | Type | Range / options | Default |
|---|---|---|---|
| Flame Height | float | 0 – 1 | 0.55 |
| Flow | float | 0 – 3 | 1 |
| Turbulence | float | 0 – 1 | 0.4 |
| Embers | float | 0 – 2.5 | 0.25 |
| Base Glow | float | 0 – 0.5 | 0 |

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
| Kick Flare | float | 0 – 1 | 0.8 |
| Bass Height | float | 0 – 1.5 | 0.6 |
| Kick Sparks | float | 0 – 3 | 0.7 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Fire, Blue Flame, Toxic Green, Purple Plasma, Tint Color | Fire |
| Tint | color | RGBA | #ff591a |
| Heat | float | 0.2 – 2 | 1 |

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

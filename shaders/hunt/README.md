# Droid Hunt

A glowing jelly creature roams the sphere and engulfs seeds while comet-like hunters with light tails chase it, all sound-reactive

A glowing jelly creature, 40-70 % of the sphere's size, roams the rhombic triacontahedron sphere and engulfs glowing seeds that slide into its body and grow back later, while comet-like hunters with light tails chase it. Bass swells the creature, the kick makes it gulp and the hunters dash, highs make the seeds twinkle. Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Hunt_Equirect.fs` | `madmapper/Droid Hunt Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Hunt_Atlas.fs` | `madmapper/Droid Hunt Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Hunt_Matrix.fs` | `madmapper/Droid Hunt Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Hunt <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Hunt Matrix/DroidHuntMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Hunt**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Creature

| Control | Type | Range / options | Default |
|---|---|---|---|
| Size | float | 0.4 – 0.7 | 0.55 |
| Wobble | float | 0 – 2 | 0.6 |
| Nucleus | float | 0 – 4 | 0.7 |
| Cilia | float | 0 – 4 | 0.6 |

### Seeds

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 30 – 200 | 110 |
| Size | float | 0.5 – 2 | 1 |
| Respawn Beats | float | 4 – 64 | 24 |
| Pull | float | 0 – 1 | 0.7 |

### Hunters

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 0 – 4 | 3 |
| Distance | float | 5 – 70 | 28 |
| Size | float | 0.5 – 2 | 1 |
| Tail | float | 0.2 – 6 | 1 |
| Weave | float | 0 – 3 | 0.5 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Pace | float | 0.2 – 3 | 1 |
| Turns | float | 0 – 1.5 | 0.8 |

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
| Bass Swell | float | 0 – 1 | 0.5 |
| Kick Gulp | float | 0 – 1.5 | 0.6 |
| Kick Dash | float | 0 – 4 | 0.5 |
| Twinkle | float | 0 – 4 | 0.6 |
| Kick Flash | float | 0 – 1 | 0.1 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Deep Sea, Neon, Lava, Mono, Custom | Deep Sea |
| Creature | color | RGBA | #1ae6cc |
| Seeds | color | RGBA | #ffbf4c |
| Hunters | color | RGBA | #ff1a73 |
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

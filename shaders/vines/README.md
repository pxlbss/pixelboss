# Droid Vines

Plants growing round the sphere: vines with unfolding leaves and flowers bloom, wilt and regrow; in 2 Balls they climb from one sphere to the other

Plants grow over the rhombic triacontahedron sphere: vines sprout from the spikes, wind round the body, alternate leaves unfold behind the tip, a flower opens at the end, then everything wilts and regrows somewhere new (or grows on endlessly). Leaves sway with the bass, tips glow on the kick, pollen sparkles with the highs. Duo (Shared Space): the main vine climbs from sphere A to sphere B. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Vines_Equirect.fs` | `madmapper/Droid Vines Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Vines_Atlas.fs` | `madmapper/Droid Vines Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Vines_Matrix.fs` | `madmapper/Droid Vines Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Vines <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Vines Matrix/DroidVinesMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Vines**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Growth

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Grow, Bloom, Wilt, Endless | Grow, Bloom, Wilt |
| Cycle Beats | float | 8 – 128 | 32 |
| Vines | float | 1 – 8 | 4 |
| Length | float | 0.4 – 1.9 | 1.1 |
| Stagger | float | 0 – 4 | 0.5 |
| Grow Speed | float | 0.2 – 4 | 1 |
| Trail | float | 0.3 – 1.9 | 1 |

### Plant

| Control | Type | Range / options | Default |
|---|---|---|---|
| Stem | float | 0.5 – 3.75 | 1 |
| Wiggle | float | 0 – 1.5 | 0.8 |
| Leaf Size | float | 0.5 – 2 | 1 |
| Leaf Spacing | float | 0.6 – 2 | 1 |
| Leaf Density | float | 0 – 1 | 0.9 |
| Vein | float | 0 – 4 | 0.5 |
| Flower | float | 0 – 2 | 1 |
| Sway | float | 0 – 1 | 0.5 |
| Pollen | float | 0 – 4 | 0.5 |
| Ground | float | 0 – 2 | 0.3 |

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
| Bass Pulse | float | 0 – 1.5 | 0.7 |
| Kick Tip | float | 0 – 4 | 0.8 |
| Kick Flash | float | 0 – 3 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Spring, Jungle, Neon Garden, Autumn, Bioluminescent, Custom | Spring |
| Leaves | color | RGBA | #4ce64c |
| Flowers | color | RGBA | #ff66b2 |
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

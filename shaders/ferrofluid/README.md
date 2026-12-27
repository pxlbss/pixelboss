# Droid Ferrofluid

One black liquid, one magnet, one light: black and smooth until the bass makes a crown of spikes snap up and climb the ball in spirals · melts in breakdowns, locks solid on the drop

Ferrofluid: on the rhombic triacontahedron sphere. Ferrofluid as it really behaves: one black liquid body, one magnet behind it, one light. Below a tipping point the surface is black and smooth, and only its movement catches the light: slow swells, ripples from every kick, a trembling bulge over the magnet. When the bass pushes the field past that point a crown of spikes snaps up, in even rows that climb the ball in spirals, and follows the magnet; they only melt when the field gets much weaker. In a breakdown it melts and the bulge grows, on a drop the whole ball locks into spikes. In Shared Space each ball is the magnet of the other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Ferrofluid_Equirect.fs` | `madmapper/Droid Ferrofluid Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Ferrofluid_Atlas.fs` | `madmapper/Droid Ferrofluid Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Ferrofluid_Matrix.fs` | `madmapper/Droid Ferrofluid Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Ferrofluid <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Ferrofluid Matrix/DroidFerrofluidMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Ferrofluid**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Spikes

| Control | Type | Range / options | Default |
|---|---|---|---|
| Count | float | 24 – 84 | 48 |
| Climb | float | -4 – 4 | 1 |
| Spiral | float | -3 – 3 | 1 |
| Tip Glint | float | 0 – 2 | 1 |

### Magnet

| Control | Type | Range / options | Default |
|---|---|---|---|
| Strength | float | 0 – 2 | 1 |
| Glide | float | 0 – 4 | 1 |

### Light

| Control | Type | Range / options | Default |
|---|---|---|---|
| Travel | float | -4 – 4 | 1 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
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
| Kick Pull | float | 0 – 2 | 1 |
| Kick Ripples | float | 0 – 2 | 1 |
| Drop Burst | float | 0 – 1.5 | 1 |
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

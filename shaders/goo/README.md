# Droid Goo

Gooey blobs dripping from the top like honey or growing from the bottom like seaweed, swaying in a liquid whose viscosity and wobble you set · drops stretch, snap and fall

Gooey strands that hang from the hanging point like honey dripping from the ceiling, grow up from the bottom like seaweed under water, or both: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Soft metaball strands with a drop at each tip melt into each other and sway in a liquid: a wave runs from the anchored base to the free tip. Liquid Viscosity goes from water (quick, wavy) to honey (slow, smooth, long stretchy necks), Liquid Wobble sets how much it all wobbles. With Drip Rate the drops stretch, snap off and fall (in Rising they float up) while the strand springs back. The bass swells the goo, kicks push it. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Goo_Equirect.fs` | `madmapper/Droid Goo Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Goo_Atlas.fs` | `madmapper/Droid Goo Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Goo_Matrix.fs` | `madmapper/Droid Goo Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Goo <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Goo Matrix/DroidGooMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Goo**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Bass Swell | float | 0 – 2.25 | 0.5 |
| Kick Push | float | 0 – 2.25 | 0.6 |
| Pump | float | 0 – 3 | 0.15 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |

### Goo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Direction | long | Hanging (drips from the top), Rising (grows from the bottom), Both | Hanging (drips from the top) |
| Strands | float | 3 – 24 | 8 |
| Length | float | 0.15 – 1 | 0.55 |
| Thickness | float | 0.3 – 2 | 1 |
| Drop Size | float | 0 – 2 | 1 |
| Neck | float | 0 – 4 | 0.5 |
| Pool | float | 0 – 2 | 0.35 |
| Drip Rate | float | 0 – 1 | 0.3 |
| Edge Softness | float | 0 – 3 | 0.3 |

### Liquid

| Control | Type | Range / options | Default |
|---|---|---|---|
| Wobble | float | 0 – 2 | 1 |
| Viscosity | float | 0 – 1 | 0.5 |
| Current | float | -1 – 1 | 0.2 |
| Turbulence | float | 0 – 1 | 0.35 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Honey, Slime, Kelp, Lava, Jelly, Custom (Hue) | Honey |
| Hue | float | 0 – 1 | 0.08 |
| Saturation | float | 0 – 1 | 1 |
| Water | float | 0 – 1 | 0.3 |

### Light

| Control | Type | Range / options | Default |
|---|---|---|---|
| Gloss | float | 0 – 4 | 0.6 |
| Inner Glow | float | 0 – 3 | 0.6 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0 |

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

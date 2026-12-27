# Droid Oil

Real fluid dynamics: oil drifts, curls and pulls into drops in a dark liquid, from thin like petrol to thick like honey · every kick shoots jets in that roll up into turbulence, the bass stirs

Oil in a dark liquid on the rhombic triacontahedron sphere (LED matrix, 30 droidmatrix fixtures). A real fluid simulation, not noise: the vorticity equation (2D Navier-Stokes) is solved on the surface of the ball, without seam or pole, and the oil is carried along, stretched into threads and pulls itself together again. Viscosity goes from thin like petrol to thick like honey. The beat makes the turbulence: every kick shoots jets into the liquid that roll up into vortices, the bass stirs it, the hi-hats ruffle it. The simulation lives in a persistent state pass (ISF PASSES); hosts without persistent buffers show a simpler oil pattern without real flow. Duo section for two spheres.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Oil_Equirect.fs` | `madmapper/Droid Oil Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Oil_Atlas.fs` | `madmapper/Droid Oil Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Oil_Matrix.fs` | `madmapper/Droid Oil Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Oil <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Oil Matrix/DroidOilMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Oil**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Fluid

| Control | Type | Range / options | Default |
|---|---|---|---|
| Viscosity | float | 0 – 1 | 0.35 |
| Speed | float | 0 – 3 | 1 |
| Stir | float | 0 – 3 | 1 |
| Jet Size | float | 0.1 – 0.7 | 0.32 |

### Oil

| Control | Type | Range / options | Default |
|---|---|---|---|
| Amount | float | 0 – 1 | 0.42 |
| Blob Size | float | 0 – 1 | 0.5 |
| Tension | float | 0 – 1 | 0.5 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Turbulence | float | 0 – 3 | 1 |
| Bass Stir | float | 0 – 3 | 1 |
| Hat Ripples | float | 0 – 3 | 0.6 |
| Kick Light | float | 0 – 2 | 0.8 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Kick Age | float | 0 – 10 | 10 |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Gloss | float | 0 – 2 | 0.8 |
| Edge Light | float | 0 – 2 | 0.6 |
| Liquid Light | float | 0 – 2 | 0.35 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Amber, Petrol, Oil Film, Ink, Magma, Tint A/B | Amber |
| Hue | float | 0 – 1 | 0 |
| Tint A | color | RGBA | #ff8c14 |
| Tint B | color | RGBA | #001f59 |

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

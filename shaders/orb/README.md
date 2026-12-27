# Droid Orb

A glowing orb inside the sphere, seen as its cross-section: soft or hard wall, layers, shell, plasma; floats, orbits, passes through · auto cycle

Fills the rhombic triacontahedron sphere with a glowing orb and shows its cross-section: the LED shell cuts through the orb, so you see a disc whose colour follows the depth inside the orb. Wall Blur turns the hard edge into a soft glow. Styles Solid, Layers, Shell, Plasma; paths Still, Float, Orbit, Rise and Sink, Pass Through, Breathe; up to 4 orbs that melt together. Duo section: orbs swim between both spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red. Auto Cycle steps through the 4 styles. One step every "Cycle Beats" (1 beat = 0.5 s).

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Orb_Equirect.fs` | `madmapper/Droid Orb Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Orb_Atlas.fs` | `madmapper/Droid Orb Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Orb_Matrix.fs` | `madmapper/Droid Orb Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Orb <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Orb Matrix/DroidOrbMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Orb**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Orb

| Control | Type | Range / options | Default |
|---|---|---|---|
| Style | long | Solid, Layers, Shell, Plasma | Solid |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 2 – 64 | 16 |
| Count | float | 1 – 4 | 1 |
| Size | float | 0.2 – 1.6 | 0.8 |
| Goo | float | 0 – 2.5 | 0.5 |

### Wall

| Control | Type | Range / options | Default |
|---|---|---|---|
| Blur | float | 0 – 1 | 0.3 |
| Glow | float | 0 – 1.5 | 0.4 |
| Width | float | 0 – 2.5 | 0.3 |

### Inside

| Control | Type | Range / options | Default |
|---|---|---|---|
| Gradient | float | 0 – 3 | 0.5 |
| Layers | float | 1 – 8 | 3 |
| Layer Flow | float | -2 – 2 | 0.5 |
| Outside Level | float | 0 – 1.5 | 0.3 |

### Path

| Control | Type | Range / options | Default |
|---|---|---|---|
| Path | long | Still, Float, Orbit, Rise and Sink, Pass Through, Breathe | Float |
| Path Beats | float | 1 – 64 | 16 |
| Offset | float | 0 – 1.5 | 0.6 |
| Pan | float | -180 – 180 | -90 |
| Tilt | float | -90 – 90 | 0 |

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
| Migrate | float | 0 – 1 | 0.6 |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Bass Size | float | 0 – 1 | 0.6 |
| Kick Pulse | float | 0 – 1 | 0.7 |
| Kick Blur | float | 0 – 2 | 0 |
| Kick Flash | float | 0 – 2.5 | 0.4 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Sun, Moon, Plasma, Royal Purple, Toxic, Custom A/B | Sun |
| Core | color | RGBA | #ffe699 |
| Rim | color | RGBA | #e61a66 |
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

# Droid Crack

A black shell with light inside: glowing cracks creep along the panel edges, then the whole ball bursts open and slowly closes again · bass and kicks force the cracks apart · Open by Hand fader for the drop

A black shell with light inside. Glowing cracks creep along the edges of the panels and grow while the tension builds. Every "Beats per Burst" the shell bursts open from one corner, and the panels close again from the middle outwards. The bass and the kicks force the cracks apart. "Open by Hand" opens the shell with a fader, for the drop. Duo section: the burst runs from one body to the other. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Crack_Equirect.fs` | `madmapper/Droid Crack Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Crack_Atlas.fs` | `madmapper/Droid Crack Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Crack_Matrix.fs` | `madmapper/Droid Crack Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Crack <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Crack Matrix/DroidCrackMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Crack**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Crack

| Control | Type | Range / options | Default |
|---|---|---|---|
| Cracks | float | 0 – 1 | 0.4 |
| Width | float | 0 – 1 | 0.3 |
| Roughness | float | 0 – 1 | 0.5 |
| Glow | float | 0 – 1 | 0.5 |
| Flicker | float | 0 – 1 | 0.4 |

### Burst

| Control | Type | Range / options | Default |
|---|---|---|---|
| Beats per Burst | float | 4 – 128 | 32 |
| Strength | float | 0 – 1 | 1 |
| Closing Beats | float | 0.5 – 16 | 5 |
| Spread | float | 0 – 1 | 0.5 |
| Open by Hand | float | 0 – 1 | 0 |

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
| Bass Opens | float | 0 – 1 | 0.5 |
| Kick Opens | float | 0 – 1 | 0.5 |
| Kick Flash | float | 0 – 2.5 | 0.4 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Ember, White, Ice, Acid Green, Custom | Ember |
| Light | color | RGBA | #ff590d |
| Heat | float | 0 – 1 | 0.6 |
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

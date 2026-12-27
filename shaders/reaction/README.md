# Droid Reaction

Reaction-diffusion (Turing) patterns over the whole sphere: labyrinth, spots, holes, stripes, parameter map, coral growth, mitosis

Reaction-diffusion (Turing) patterns over the whole rhombic triacontahedron sphere, seamless across all panels. Modes Labyrinth, Spots, Holes, Stripes, Parameter Map, Coral Growth, Mitosis, Auto Cycle; wavelength set in LEDs. Bass feeds the pattern, kick ripples. Duo section: one pattern through both spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Reaction_Equirect.fs` | `madmapper/Droid Reaction Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Reaction_Atlas.fs` | `madmapper/Droid Reaction Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Reaction_Matrix.fs` | `madmapper/Droid Reaction Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Reaction <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Reaction Matrix/DroidReactionMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Reaction**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Pattern

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Labyrinth, Spots, Holes, Stripes, Parameter Map, Coral Growth, Mitosis, Auto Cycle | Labyrinth |
| Scale (LEDs) | float | 3.5 – 16 | 6 |
| Balance | float | -1 – 1 | 0 |
| Sharpness Soft | float | 0 – 4 | 0.15 |
| Stripe Order | float | 0 – 1 | 0.5 |
| Uniform Width | float | 0 – 1 | 0.75 |
| Edge Glow | float | 0 – 4 | 0.25 |
| Depth | float | 0 – 4 | 0.5 |
| Grow Beats | float | 4 – 64 | 16 |
| Cycle Beats | float | 4 – 64 | 32 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |
| Flow | float | 0 – 2 | 0.5 |
| Turn | float | 0 – 2 | 0.4 |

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
| Bass Feed | float | 0 – 4 | 0.9 |
| Kick Ripple | float | 0 – 4 | 0.9 |
| Kick Flash | float | 0 – 2.5 | 0.55 |
| Bass Flow | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Spin Bass | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Zebra, Coral Reef, Bio, Royal Purple, Toxic, Custom A/B | Coral Reef |
| Color A | color | RGBA | #ff8033 |
| Color B | color | RGBA | #000d33 |
| Background | float | 0 – 0.45 | 0 |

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

# Droid Oscillators

Thousands of coupled clocks: in step the ball breathes with the beat, but every kick tears the pattern and spiral waves spin out of the wounds, chase and swallow each other until the clocks agree again · with two balls they answer each other

Oscillators: on the rhombic triacontahedron sphere. The ball is a sheet of thousands of oscillators, each pulling at its neighbours (the complex Ginzburg-Landau equation, solved on the sphere). When they agree the whole ball breathes with the beat. A kick tears a pair of holes into the sheet, and out of each hole a spiral wave winds itself up, one left-handed, one right-handed; the spirals sweep over the ball in time with the beat, push each other away, swallow each other. A drop throws whole patches out of step at once. In calm music they find together again and the light settles down. In Shared Space the balls pull at each other where they face, and answer each other on alternate beats. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Oscillators_Equirect.fs` | `madmapper/Droid Oscillators Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Oscillators_Atlas.fs` | `madmapper/Droid Oscillators Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Oscillators_Matrix.fs` | `madmapper/Droid Oscillators Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Oscillators <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Oscillators Matrix/DroidOscillatorsMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Oscillators**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Oscillators

| Control | Type | Range / options | Default |
|---|---|---|---|
| Wave Every | long | Beat, 2 Beats, 4 Beats | 2 Beats |
| Wave Size | float | 0.5 – 2 | 1 |
| Wildness | float | 0 – 2 | 1 |
| Kick Tears | float | 0 – 2 | 1 |
| Drop Scatter | float | 0 – 1 | 1 |
| Beat Lock | float | 0 – 2 | 0.5 |
| Contrast | float | 0 – 1 | 0.55 |
| Hue Range | float | 0 – 1 | 0.45 |
| Follow Music | float | 0 – 1 | 1 |
| Quiet Glow | float | 0 – 1 | 0.25 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Journey, Spectrum, Aurora, Ember, Deep Sea, Neon, Opal | Journey |
| Shift | float | 0 – 1 | 0 |

### Badge

| Control | Type | Range / options | Default |
|---|---|---|---|
| Chunk | float | 0 – 1 | 0 |
| LED Size | float | 0.1 – 2 | 0.55 |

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

# Droid Equalizer

See the frequencies four ways: a sunflower of whirls, one long spiral, rolling mountain lines, or meters on the panels · every band moves, from bass to treble · a new view on every drop

Equalizer: on the rhombic triacontahedron sphere. Four ways to see the frequencies. Sunflower: 32 bands sit like the seeds of a sunflower whose arms wind and unwind; each is a whirl of nested squares that swells with its band, pushes its neighbours aside and turns a quarter on every hit, the inner rings trailing behind. Spiral: all frequencies on one ribbon from the bass pole to the treble pole; a needle writes the last bar into it, so a steady beat becomes a standing figure. Ridges: the spectrum as mountain lines that roll over the ball. Meter: every panel is one band and fills up. Every band is measured against its own loudest, so quiet ones move as much as loud ones. In Shared Space the bass of both balls sits where they face each other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Equalizer_Equirect.fs` | `madmapper/Droid Equalizer Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Equalizer_Atlas.fs` | `madmapper/Droid Equalizer Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Equalizer_Matrix.fs` | `madmapper/Droid Equalizer Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Equalizer <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Equalizer Matrix/DroidEqualizerMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Equalizer**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### View

| Control | Type | Range / options | Default |
|---|---|---|---|
| Style | long | Change on Drop, Sunflower, Spiral, Ridges, Meter | Change on Drop |
| Size | float | 0.4 – 1.8 | 1 |
| Winding | float | 0 – 3 | 1 |
| Spin | float | -3 – 3 | 1 |
| Flow Speed | float | 0 – 3 | 1 |
| Axis Sway | float | 0 – 1.5 | 0.6 |

### Meter

| Control | Type | Range / options | Default |
|---|---|---|---|
| Peak Hold | float | 0 – 2 | 1 |
| Fill | long | Up, row by row, Out from the centre, Up, level like water | Up, row by row |

### Sunflower

| Control | Type | Range / options | Default |
|---|---|---|---|
| Twist | float | 0 – 3 | 1 |

### Spiral

| Control | Type | Range / options | Default |
|---|---|---|---|
| Turns | float | 4 – 10 | 7 |

### Ridges

| Control | Type | Range / options | Default |
|---|---|---|---|
| Lines | float | 5 – 14 | 9 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Journey, Spectrum, Aurora, Ember, Deep Sea, Neon, Opal | Spectrum |
| Drift | float | 0 – 4 | 1 |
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
| Lowest Band | float | 0 – 0.5 | 0 |
| Highest Band | float | 0.5 – 1 | 1 |
| Drop Burst | float | 0 – 1.5 | 1 |
| Build & Drop | float | 0 – 2 | 1 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| BPM | float | 40 – 240 | 120 |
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

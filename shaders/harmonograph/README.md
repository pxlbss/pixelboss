# Droid Harmonograph

A thread of light woven round the whole ball: it draws the musical interval that is playing · kicks swing it open, the thread hums, pens race along it · with two balls the pens leap across

Harmonograph: on the rhombic triacontahedron sphere. A thread of light woven round the whole ball by two pendulums, as the harmonographs of the 19th century drew the sound of musical intervals: a fifth swings 3:2, a major third 5:4. This one draws the interval that the music plays (the two strongest notes; without the note analysis of Pixelboss one figure after the other). Glowing pens race along the thread, the mids make it hum like a string, the crossings spark with the hi-hats, and an afterglow drifts off like smoke. Every kick pushes the pendulums, so the figure swings open and settles. In a breakdown it closes to a single trembling ring, and the drop flings it open into a new figure. In Shared Space each ball has its own interval, they turn against each other, and the pens leap from one to the other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Harmonograph_Equirect.fs` | `madmapper/Droid Harmonograph Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Harmonograph_Atlas.fs` | `madmapper/Droid Harmonograph Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Harmonograph_Matrix.fs` | `madmapper/Droid Harmonograph Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Harmonograph <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Harmonograph Matrix/DroidHarmonographMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Harmonograph**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Pendulum

| Control | Type | Range / options | Default |
|---|---|---|---|
| Figure | long | From the music, 1:2 octave, 5:8, 4:7 seventh, 3:5 sixth, 4:5 third, 2:3 fifth, 5:7 tritone | From the music |
| New Figure Every | long | 2 Bars, 4 Bars, 8 Bars, 16 Bars | 4 Bars |
| Opening | float | 0.2 – 1.4 | 1.1 |
| Nested Lines | float | 0 – 1.5 | 1 |
| Turning | float | 0 – 3 | 1 |
| Sway | float | 0 – 2 | 1 |

### Thread

| Control | Type | Range / options | Default |
|---|---|---|---|
| Pens | long | 1, 2, 3, 4, 6 | 3 |
| Pen Speed | float | 0 – 3 | 1 |
| Pen Tail | float | 0.1 – 4 | 1.1 |
| Glow | float | 0 – 1 | 0.5 |
| Thickness | float | 0.6 – 2.5 | 1 |

### Afterglow

| Control | Type | Range / options | Default |
|---|---|---|---|
| Amount | float | 0 – 2 | 1 |
| Time | float | 0.1 – 4 | 0.9 |
| Drift | float | 0 – 3 | 1 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spread | float | 0 – 1 | 0.5 |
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
| Kick Push | float | 0 – 2 | 1 |
| Hum | float | 0 – 2 | 0.8 |
| Crossing Sparks | float | 0 – 2 | 0.8 |
| Build & Drop | float | 0 – 2 | 1 |
| Notes | audioFFT | 32 bands | audio input |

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

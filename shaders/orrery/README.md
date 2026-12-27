# Droid Orrery

A clockwork of comets: up to 13 rings, neighbours turning against each other, so they line up, twist into helices, braid, scatter and line up again · each ring glows with its band · with two balls they fly figure eights round both

Orrery: on the rhombic triacontahedron sphere. Comets orbit the ball on up to 13 rings, the bass at the bottom, the treble at the top. Every ring makes one round more per cycle than the ring below it, locked to the beat: the comets start in one line, wind up into helices, fall apart into a swarm and all meet again when the cycle ends. In Braid neighbouring rings turn against each other, so two mirrored helices pass through one another; in Pendulum Wave all turn the same way. Gears is the old orrery: opposite directions at freer speeds. Each band feeds the light and the tails of its ring, kicks throw the comets forward, and the stack of rings sways like a spinning top. In Shared Space the comets fly figure eights: once round A, over to B, once round B the other way. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Orrery_Equirect.fs` | `madmapper/Droid Orrery Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Orrery_Atlas.fs` | `madmapper/Droid Orrery Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Orrery_Matrix.fs` | `madmapper/Droid Orrery Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Orrery <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Orrery Matrix/DroidOrreryMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Orrery**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Orrery

| Control | Type | Range / options | Default |
|---|---|---|---|
| Motion | long | Braid, Pendulum Wave, Gears | Braid |
| Rings | long | 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 | 9 |
| Comets | long | 1, 2, 3, 4, 6 | 2 |
| Cycle | long | 16 Beats, 32 Beats, 64 Beats, 128 Beats | 64 Beats |
| Laps | float | 0 – 16 | 6 |
| Tail | float | 0.05 – 2 | 0.7 |
| Comet Size | float | 0.4 – 2 | 1 |
| Sway | float | 0 – 1 | 0.35 |
| Tracks | float | 0 – 1 | 0.12 |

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
| Kick Throw | float | 0 – 2 | 1 |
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

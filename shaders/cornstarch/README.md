# Droid Cornstarch

The creature from cornstarch on a loud speaker: kicks make it solid, it throws up fat fingers, strikes poses and hops along · a colony of up to 12, every one with a body, a dance and an instrument of its own · left alone it slumps into a puddle, on the drop it grabs the whole ball

Cornstarch: on the rhombic triacontahedron sphere. Cornstarch and water on a loud speaker: solid when it is hit, liquid when it is left alone. A pale blob throws up fat fingers with every kick, strikes a new pose on each one and hops along. One, two, or a colony of 4, 6 or 12 that covers the ball like tiles; every creature has a body and a dance of its own, and each colour listens to another instrument. In a breakdown it slumps into a puddle, on a drop the fingers grab the whole ball. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Cornstarch_Equirect.fs` | `madmapper/Droid Cornstarch Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Cornstarch_Atlas.fs` | `madmapper/Droid Cornstarch Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Cornstarch_Matrix.fs` | `madmapper/Droid Cornstarch Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Cornstarch <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Cornstarch Matrix/DroidCornstarchMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Cornstarch**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Creature

| Control | Type | Range / options | Default |
|---|---|---|---|
| Squeeze | float | 0 – 2 | 1 |
| Variety | float | 0 – 1 | 0.8 |
| Fingers | float | 5 – 9 | 7 |
| Reach | float | 0.3 – 2 | 1 |
| Fatness | float | 0.6 – 1.6 | 1 |
| Population | long | One, Two, Four, Six, Twelve, New on every Drop | Six |
| Puddle | float | 0 – 2 | 1 |
| Dance | float | 0 – 2 | 1 |
| Crawl | float | 0 – 3 | 1 |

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
| Kick Jump | float | 0 – 2 | 1 |
| Snare Knobs | float | 0 – 1.5 | 1 |
| Hat Shiver | float | 0 – 2 | 1 |
| Drop Grab | float | 0 – 1.5 | 1 |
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

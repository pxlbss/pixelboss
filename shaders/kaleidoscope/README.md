# Droid Kaleidoscope

The whole ball is a kaleidoscope with 24, 48 or 120 mirrors: mandalas pour endlessly out of their centres, made of the music of the last seconds, stained glass shatters on the kicks · drops change the mirrors · with two balls one pours out what the other drinks in

Kaleidoscope: on the rhombic triacontahedron sphere. The mirrors of a tetrahedron, an octahedron or an icosahedron (which are the edges of the ball's own 30 panels) fold one small picture over the whole ball in 24, 48 or 120 copies. Mandala: bands of light pour endlessly out of the centres while their shape turns from triangles into stars into pentagons, and what they carry is the spectrum of the last seconds, so every hit is born in the middle and travels outward. Stained Glass: shards with dark leading, one breaks on every kick. Beads: glowing drops that melt into each other. Drops in the music change the mirrors and the picture; big kicks turn the cage. Hi-hats sparkle in every copy at once, and the facets glint like a cut gem. In Shared Space A pours the mandala out and B drinks it in. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Kaleidoscope_Equirect.fs` | `madmapper/Droid Kaleidoscope Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Kaleidoscope_Atlas.fs` | `madmapper/Droid Kaleidoscope Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Kaleidoscope_Matrix.fs` | `madmapper/Droid Kaleidoscope Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Kaleidoscope <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Kaleidoscope Matrix/DroidKaleidoscopeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Kaleidoscope**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Kaleidoscope

| Control | Type | Range / options | Default |
|---|---|---|---|
| Picture | long | Change with the music, Mandala, Stained Glass, Beads | Change with the music |
| Mirrors | long | Change with the music, 24 (tetrahedron), 48 (octahedron), 120 (the ball's panels) | Change with the music |
| Speed | float | 0 – 3 | 1 |
| Zoom | float | -2 – 2 | 1 |
| Bands | float | 0.5 – 4 | 1.7 |
| Morph | float | 0 – 2 | 1 |
| Music Bands | float | 0 – 1 | 0.7 |
| Mirror Seams | float | 0 – 1 | 0.35 |
| Glints | float | 0 – 2 | 0.6 |
| Sparkle | float | 0 – 2 | 1 |
| Cage Turn | float | 0 – 2 | 1 |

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

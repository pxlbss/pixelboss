# Droid Figure

Skull, alien, astronaut, torus knot or spiky star inside the ball, seen from all sides · jaw, arms and spikes move on the kicks · a new model on every drop

Figure: on the rhombic triacontahedron sphere. A 3D model inside the ball: a skull, an alien, an astronaut, a torus knot, a spiky star or an elephant. Every LED sends a ray into the ball and shows the surface it meets. The model walks round the ball, twirls and bounces. On a kick the skull drops its jaw, the alien's head swells, the astronaut throws up arms and legs, the knot gets thick and the star shoots out its spikes, and neon outlines run away from it. A new model jumps out on every drop. Three sides of the ball show it, each from its own angle; the skull and the alien have a face on each. In Shared Space the balls show two models that walk as mirror images, and on a drop the one on B leaps to A. More models: tools/make_figure_models.py. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Figure_Equirect.fs` | `madmapper/Droid Figure Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Figure_Atlas.fs` | `madmapper/Droid Figure Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Figure_Matrix.fs` | `madmapper/Droid Figure Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Figure <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Figure Matrix/DroidFigureMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Figure**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Figure

| Control | Type | Range / options | Default |
|---|---|---|---|
| Model | long | Change on Drop, Skull, Alien, Astronaut, Torus Knot, Spiky Star, Elephant | Change on Drop |
| Size | float | 0.2 – 1.2 | 0.95 |
| Views | long | One Side, Front & Rear, Three Sides | Three Sides |
| True Shape | float | 0 – 1 | 0.8 |
| Walk Distance | float | 0 – 0.6 | 0 |
| Beats Per Lap | float | 4 – 128 | 32 |
| Beats Per Twirl | float | 2 – 64 | 16 |
| Twirl | float | 0 – 1 | 0.3 |
| Tumble | float | 0 – 1 | 0.3 |
| Bounce | float | 0 – 2.5 | 0.6 |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Eye Glow | float | 0 – 2 | 1 |
| Depth Shading | float | 0 – 3 | 0.6 |
| Shine | float | 0 – 4 | 0.5 |
| Rim Glow | float | 0 – 2.5 | 0.7 |
| Aura | float | 0 – 3 | 0.7 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Height Spread | float | 0 – 2.5 | 0.35 |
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
| Kick Move | float | 0 – 2 | 1 |
| Kick Whip | float | 0 – 1.5 | 0.6 |
| Kick Outlines | float | 0 – 2 | 0.9 |
| Bass Pulse | float | 0 – 0.3 | 0.08 |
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

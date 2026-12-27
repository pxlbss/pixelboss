# Droid Beat Ripples

The ball is a planet of water: every hit drops in its colour, the rings race round it, meet again on the far side and flash · they bend the light beneath like a lens · with two balls they cross over from one to the other

Beat Ripples: on the rhombic triacontahedron sphere. Every hit falls on the ball like a drop, in the colour of its pitch: kicks big and slow, snares medium, hi-hats small and quick. The rings run round the ball and, as on a real sphere, all meet again at the opposite point, where they flash and run back. Crossing rings sparkle, and the water bends the slow glow underneath it like a lens. In silence a soft rain goes on. In Shared Space the drops fall on the two balls in turn, and the rings cross over through the sides that face each other. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_BeatRipples_Equirect.fs` | `madmapper/Droid Beat Ripples Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_BeatRipples_Atlas.fs` | `madmapper/Droid Beat Ripples Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_BeatRipples_Matrix.fs` | `madmapper/Droid Beat Ripples Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Beat Ripples <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Beat Ripples Matrix/DroidBeatRipplesMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Beat Ripples**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Ripples

| Control | Type | Range / options | Default |
|---|---|---|---|
| Drops | long | Everywhere, Top down (badge), Pointed corners | Everywhere |
| Travel Time | float | 0.4 – 5 | 1.5 |
| Ring Width | float | 0.4 – 2.5 | 1 |
| Wavelets | float | 0 – 1 | 0.55 |
| Life | float | 0.3 – 3 | 1.2 |
| Lens | float | 0 – 2 | 1 |
| Deep Glow | float | 0 – 1 | 0.35 |
| Quiet Rain | float | 0 – 1 | 0.6 |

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

# Droid Beam Hit

What happens when a real beam hits the ball? · shockwaves that meet again on the far side, the ball burns, shatters, splits the light like a prism, is shot through, or soaks the beam up and explodes · on the kick, or in sync with the real beams from the desk

The answer of the ball to a beam of light that hits it. Six reactions: Shockwave (rings run round the ball and meet on the far side), Burn (the spot melts, glows and cools down), Shatter (the panels break into splinters and come back), Prism (the white beam leaves the far side as a spectrum), Shot Through (a hole in front, a burst behind) and Overload (the ball soaks the light up and explodes when the beam goes off). Fires on kicks, on the beat, or together with the real beams: learn the dimmer channel of the moving head on Beam Dimmer A / B. Contains flashing light. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_BeamHit_Equirect.fs` | `madmapper/Droid Beam Hit Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_BeamHit_Atlas.fs` | `madmapper/Droid Beam Hit Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_BeamHit_Matrix.fs` | `madmapper/Droid Beam Hit Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Beam Hit <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Beam Hit Matrix/DroidBeamHitMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Beam Hit**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Hit

| Control | Type | Range / options | Default |
|---|---|---|---|
| Reaction | long | Shockwave, Burn, Shatter, Prism, Shot Through, Overload, Change | Change |
| Reaction Time | float | 0.5 – 6 | 2 |
| Force | float | 0 – 1 | 0.6 |
| Panel Edges | float | 0 – 1 | 0.6 |
| Hot Spot | float | 0 – 1 | 0.8 |

### Beam

| Control | Type | Range / options | Default |
|---|---|---|---|
| Trigger | long | Kicks, Beat, Desk or Pad | Kicks |
| Every | long | 1, 2, 4, 8, 16 | 4 |
| Length | float | 0.1 – 8 | 1 |
| Dimmer A | float | 0 – 1 | 0 |
| Dimmer B | float | 0 – 1 | 0 |
| Two Spheres | long | Both, In Turn, Ricochet | Ricochet |
| From | long | Set by Hand, Somewhere Else Each Time | Somewhere Else Each Time |
| Angle A | float | 0 – 360 | 270 |
| Height A | float | -90 – 90 | 20 |
| Angle B | float | 0 – 360 | 270 |
| Height B | float | -90 – 90 | 20 |

### Duo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Role | long | Single, Sphere A, Sphere B, Centre | Single |
| Mode | long | Shared Space, Mirror, Echo, Unison, Call & Response, Split Frequencies, Handover | Shared Space |
| Distance | float | 2 – 10 | 3 |
| Axis Angle | float | 0 – 360 | 0 |
| Echo Beats | float | 0 – 16 | 2 |
| Beam On A (player) | float | -1 – 1e+06 | -1 |
| Beam Off A (player) | float | -1 – 1e+06 | -1 |
| Beam Number A (player) | float | -1 – 1e+06 | -1 |
| Beam On B (player) | float | -1 – 1e+06 | -1 |
| Beam Off B (player) | float | -1 – 1e+06 | -1 |
| Beam Number B (player) | float | -1 – 1e+06 | -1 |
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
| Kick Flash | float | 0 – 2.5 | 0.6 |
| Hat Sparks | float | 0 – 1 | 0.5 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Beam | color | RGBA | #ffb85c |
| Glow | color | RGBA | #ff1201 |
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

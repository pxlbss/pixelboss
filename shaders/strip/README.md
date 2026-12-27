# Droid Strip

Scott Lawson's audio-reactive LED strip on the ball: Spectrum, Scroll and Energy, mirrored round an origin

The audio-reactive LED strip (Scott Lawson) wrapped round the ball: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. The strip's centre becomes an origin on the ball (the top, both poles, a spot that jumps on the kick or wanders), the distance along the strip the distance across the ball. Spectrum: the bands as rings from the origin, red = what stands out, green = what changes, blue = the smoothed level. Scroll: the colour of the music (red bass, green mids, blue treble) born at the origin, flowing outwards. Energy: three caps grow with bass, mids and treble. Spectrogram: the other dimension too, round = pitch, out = time, a sonogram wrapped round the ball. Phonograph: a record groove locked to the beat, one turn per bar, so a repeating rhythm stands as spokes. Drum: a spectrogram on a turning drum, height = pitch, round = time, colour = loudness. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Strip_Equirect.fs` | `madmapper/Droid Strip Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Strip_Atlas.fs` | `madmapper/Droid Strip Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Strip_Matrix.fs` | `madmapper/Droid Strip Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Strip <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Strip Matrix/DroidStripMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Strip**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| History | audioFFT | 32 bands | audio input |
| History 8 s | audioFFT | 32 bands | audio input |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Onset Age | float | 0 – 10 | 10 |
| Onset Count | float | 0 – 1000 | 0 |
| Position | float | 0 – 4 | 0 |
| BPM | float | 40 – 240 | 120 |
| Spin Mid | float | 0 – 1000 | 0 |

### Strip

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Spectrum, Scroll, Energy, Spectrogram, Phonograph, Drum | Spectrogram |
| Origin | long | Top (hanging point), Top and bottom, Bottom, Jumps on the kick, Wanders | Top (hanging point) |
| Scroll Seconds | float | 0.3 – 2 | 1.5 |
| Scroll Fade | float | 0 – 3 | 0.5 |
| Scroll Punch | float | 0 – 0.95 | 0.75 |
| Energy Reach | float | 0.2 – 1.5 | 0.9 |
| Softness | float | 0 – 0.45 | 0.08 |
| Wander Speed | float | 0 – 1 | 0.15 |
| Twist | float | -2 – 2 | 0.3 |
| Swirl With Mids | float | 0 – 1 | 0.3 |

### Spectrogram

| Control | Type | Range / options | Default |
|---|---|---|---|
| Seconds | float | 1 – 8 | 4 |
| / Phonograph Colors | long | Rainbow by pitch, Heat, Bass, mids, treble | Rainbow by pitch |

### Phonograph

| Control | Type | Range / options | Default |
|---|---|---|---|
| Bars | float | 1 – 4 | 4 |
| Grooves | float | 0 – 3 | 0.5 |
| Now Hand | float | 0 – 1 | 0.5 |

### Drum

| Control | Type | Range / options | Default |
|---|---|---|---|
| Seconds | float | 2 – 8 | 8 |
| Motion | long | Pen goes round, Paper scrolls past the pen | Pen goes round |
| Colors | long | Heat, Rainbow by pitch, Ice | Heat |
| Background | float | 0 – 0.9 | 0.6 |
| Pen Line | float | 0 – 3 | 0.4 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Rotate | float | 0 – 1 | 0 |
| Saturation | float | 0 – 1 | 1 |
| Contrast | float | 0.5 – 3 | 1 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.3 | 0 |

### Duo

| Control | Type | Range / options | Default |
|---|---|---|---|
| Role | long | Single, Sphere A, Sphere B, Centre | Single |
| Mode | long | Unison, Call & Response, Split Frequencies, Handover | Unison |
| Axis Angle | float | 0 – 360 | 0 |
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

# Droid Note Wheel

The 12 notes live on the 12 pointed corners: every note that sounds sends standing waves over the ball, chords weave a living figure like sand on a ringing plate, and beams join the notes · or all notes on one spiral

Note Wheel: on the rhombic triacontahedron sphere. The body has 12 pointed corners and music has 12 notes, so every note lives on a corner: fifths side by side, the tritone on the opposite side of the ball. A note that sounds makes its corner bloom and sends rings over the whole ball, low notes wide, high ones fine; where the rings of a chord meet they form a standing figure, as sand does on a ringing plate (cymatics). Beams join the notes that sound together. Spiral winds all octaves up the ball in one line, one turn per octave. Uses the note analysis of Pixelboss; without it (MadMapper, the simulated beat) a chord progression plays, as loud as the spectrum. In Shared Space A sings the low half, B the high half, and their waves cross over. Everything it remembers lives in a persistent state pass (ISF PASSES). Duo section for two spheres. Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_NoteWheel_Equirect.fs` | `madmapper/Droid Note Wheel Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_NoteWheel_Atlas.fs` | `madmapper/Droid Note Wheel Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_NoteWheel_Matrix.fs` | `madmapper/Droid Note Wheel Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Note Wheel <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Note Wheel Matrix/DroidNoteWheelMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Note Wheel**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Note

| Control | Type | Range / options | Default |
|---|---|---|---|
| Wheel Picture | long | Crystal, Spiral | Crystal |
| Wheel Figure | float | 0 – 2 | 1 |
| Wheel Fineness | float | 0.4 – 2 | 1 |
| Wheel Bloom | float | 0 – 2 | 1 |
| Wheel Beams | float | 0 – 2 | 0.8 |
| Wheel Ring Speed | float | 0 – 3 | 1 |
| Wheel Key Glow | float | 0 – 1 | 0.25 |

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

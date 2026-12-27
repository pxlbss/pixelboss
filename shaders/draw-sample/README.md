# Draw Sample

Example output of Pixelboss Draw: 6 drawn elements in a quarter of each rhombus, 10 animations (spin, grow, wave, spikes, sparkle, shuffle …), 5 colour modes

Pixelboss Draw: 6 drawn element(s) in a quarter of each rhombus (16 LEDs, split along the diagonals), filled into all 4 quarters and all 30 panels and animated. LED matrix atlas, 30 droidmatrix fixtures. Use "Test LED 1-8-64" to check the matrix order.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Matrix | `isf/Droid_DrawSample_Matrix.fs` | `madmapper/Droid Draw Sample Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Draw Sample <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Draw Sample Matrix/DroidDrawSampleMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Draw Sample**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Element

| Control | Type | Range / options | Default |
|---|---|---|---|
| Select | long | Arrow, Diagonals, Full, Edge, Dots, Hook | Arrow |
| Symmetry | long | As Drawn, Rotate, Mirror | Rotate |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 1 – 64 | 8 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Animation | long | Hold, Spin, Grow, Draw, Wave, Spikes, Sparkle, Flip, Shuffle, Spectrum | Spin |
| Step Beats | float | 0.25 – 8 | 1 |
| Count | float | 0.5 – 4 | 1 |
| Tail | float | 0 – 1 | 0.5 |
| Density | float | 0.05 – 1 | 0.35 |
| Auto Cycle | bool | on / off | off |
| Cycle Beats | float | 4 – 128 | 32 |
| Speed | float | 0 – 4 | 1 |
| BPM Sync | bool | on / off | off |

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| React Brightness | float | 0 – 1 | 0.6 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Mode | long | Solid, Alternate Quarters, Vertical Gradient, Rainbow, Rows | Solid |
| Color | color | RGBA | #ffb86b |
| Color B | color | RGBA | #93a4ff |
| Hue Speed | float | 0 – 4 | 1 |
| Background | float | 0 – 0.3 | 0 |
| Invert | bool | on / off | off |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |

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
| Swap Grid X/Y | bool | on / off | on |
| Test LED 1-8-64 | bool | on / off | off |
| Sub-LED X (player) | float | -0.5 – 0.5 | 0 |
| Sub-LED Y (player) | float | -0.5 – 0.5 | 0 |

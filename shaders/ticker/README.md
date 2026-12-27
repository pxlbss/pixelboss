# Ticker

Your own text runs round the ball: type it in, in the 40C3 font, Hack or Block · ring, front & back, spiral, three rings, or word by word on the beat

Your own text runs round the rhombic triacontahedron sphere. Type up to 72 characters into the text field of Pixelboss or the preview page. Three fonts: Jersey 10 (the 40C3 font), Hack and Archivo Black. Layouts: one ring, a ticker that reads the same from the front and the back, a spiral for long texts, three rings, or one word after another on the beat. In Shared Space the text runs from one sphere to the other. Hosts without a text field (MadMapper) show the text that is set as default in the file.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Equirect | `isf/Droid_Ticker_Equirect.fs` | `madmapper/Droid Ticker Equirect/` | Equirectangular image (2:1). North pole = hanging point. Works with the equirect pixel mapping. |
| Atlas | `isf/Droid_Ticker_Atlas.fs` | `madmapper/Droid Ticker Atlas/` | LED atlas, 6 × 5 tiles, one tile per panel (A1 … D7), 255 strip fixtures. |
| Matrix | `isf/Droid_Ticker_Matrix.fs` | `madmapper/Droid Ticker Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Ticker <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Ticker Matrix/DroidTickerMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Ticker**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Text

| Control | Type | Range / options | Default |
|---|---|---|---|
| Characters 1-3 | float | 0 – 2.09715e+06 | 939313 |
| Characters 4-6 | float | 0 – 2.09715e+06 | 579238 |
| Characters 7-9 | float | 0 – 2.09715e+06 | 858672 |
| Characters 10-12 | float | 0 – 2.09715e+06 | 29697 |
| Characters 13-15 | float | 0 – 2.09715e+06 | 592021 |
| Characters 16-18 | float | 0 – 2.09715e+06 | 20 |
| Characters 19-21 | float | 0 – 2.09715e+06 | 0 |
| Characters 22-24 | float | 0 – 2.09715e+06 | 0 |
| Characters 25-27 | float | 0 – 2.09715e+06 | 0 |
| Characters 28-30 | float | 0 – 2.09715e+06 | 0 |
| Characters 31-33 | float | 0 – 2.09715e+06 | 0 |
| Characters 34-36 | float | 0 – 2.09715e+06 | 0 |
| Characters 37-39 | float | 0 – 2.09715e+06 | 0 |
| Characters 40-42 | float | 0 – 2.09715e+06 | 0 |
| Characters 43-45 | float | 0 – 2.09715e+06 | 0 |
| Characters 46-48 | float | 0 – 2.09715e+06 | 0 |
| Characters 49-51 | float | 0 – 2.09715e+06 | 0 |
| Characters 52-54 | float | 0 – 2.09715e+06 | 0 |
| Characters 55-57 | float | 0 – 2.09715e+06 | 0 |
| Characters 58-60 | float | 0 – 2.09715e+06 | 0 |
| Characters 61-63 | float | 0 – 2.09715e+06 | 0 |
| Characters 64-66 | float | 0 – 2.09715e+06 | 0 |
| Characters 67-69 | float | 0 – 2.09715e+06 | 0 |
| Characters 70-72 | float | 0 – 2.09715e+06 | 0 |
| Font | long | 40C3 (Jersey 10), Hack, Block | 40C3 (Jersey 10) |
| Layout | long | Ring, Front & Back, Spiral, Three Rings, Word by Word | Front & Back |
| Size | float | 5 – 24 | 12 |
| Bold | float | -1 – 2 | 0 |
| Letter Spacing | float | -0.1 – 0.6 | 0.02 |
| Gap | float | 0 – 6 | 1 |
| Style | long | Plain, Outline, Cut Out | Plain |
| Softness | float | 0 – 1 | 0.2 |
| Front Side | float | 0 – 360 | 0 |

### Motion

| Control | Type | Range / options | Default |
|---|---|---|---|
| Scroll | float | -16 – 16 | 4 |
| Scroll in Steps | bool | on / off | off |
| Beats per Word | float | 0.5 – 16 | 1 |
| Tilt | float | 0 – 60 | 0 |
| Wave | float | 0 – 1 | 0 |
| Bounce | float | 0 – 1 | 0 |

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

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.5 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Kick Flash | float | 0 – 3 | 0.6 |
| Bass Pump | float | 0 – 4 | 0.3 |
| Bass Scroll | float | 0 – 1 | 0.5 |
| Kick Stretch | float | 0 – 1 | 0.2 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Onset | float | 0 – 1 | 0 |
| Spin Bass | float | 0 – 1000 | 0 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Palette | long | Color A, A/B Words, A/B Fade, 40C3 Words, Rainbow | Color A |
| Color A | color | RGBA | #4ccc1f |
| Color B | color | RGBA | #ff1f73 |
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

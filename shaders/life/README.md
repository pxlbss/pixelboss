# Droid Life

Conway's Game of Life on the LEDs, one generation per beat · kicks seed life, hats sprinkle, snares plague (Droid Player only)

Conway's Game of Life on the LEDs: shader for the rhombic triacontahedron sphere. Works in 3D on the sphere, so there is no seam and no pole distortion. Every LED is a cell, its neighbours are the 8 nearest LEDs, so life runs on across the panel seams. The Droid Player runs the simulation: one generation per beat, kicks seed blobs of life, hats sprinkle births, snares can wipe out a patch, a dead or frozen colony is reseeded on the downbeat. Newborn cells flash, colour shifts with age, dying cells leave trails. Player only (MadMapper shows a stand-in flicker). Use "Test LED 1-8-64" to check the matrix order: LED 1 white, LED 2-8 grey, LED 64 red.

## Files

| Mapping | ISF source | MadMapper material | Notes |
|---|---|---|---|
| Matrix | `isf/Droid_Life_Matrix.fs` | `madmapper/Droid Life Matrix/` | 30 tiles = 30 droidmatrix fixtures (8 × 8). Used by MadMapper and Pixelboss. |

The ISF file is the source. The MadMapper material is generated from it by `tools/build.py`: it adds `RESOURCE_TYPE`, turns labels into `Group/Control` menus, drops `main()`, and for Matrix adds the **Matrix › Swap Grid X/Y** switch (on by default).

## Install

- **MadMapper:** copy the folder `madmapper/Droid Life <Mapping>/` into `~/Documents/MadMapper/Materials`, then click Refresh next to "Local" in the Materials library.
- **Pixelboss:** copy `madmapper/Droid Life Matrix/DroidLifeMatrix.fs` into the player's `shaders/` folder and click **Reload shaders**.
- **Preview:** open the Sphere Shader page and pick **Life**.

## Controls

Controls as in the Matrix version. The other mappings have the same controls except the mapping-specific ones under Mapping and Matrix.

### Audio

| Control | Type | Range / options | Default |
|---|---|---|---|
| Spectrum | audioFFT | 32 bands | audio input |
| Gain | float | 0 – 6 | 1.2 |
| Bass Threshold | float | 0 – 1 | 0.15 |
| Detected Kicks | bool | on / off | on |
| Pump | float | 0 – 1 | 0.3 |

### Beat

| Control | Type | Range / options | Default |
|---|---|---|---|
| From Player | bool | on / off | off |
| Kick | float | 0 – 1 | 0 |

### Life

| Control | Type | Range / options | Default |
|---|---|---|---|
| Cells (from the player) | image |  |  |
| Generations | long | 1 per beat, 1 per 8th, 1 per 16th | 1 per 8th |
| Start Density | float | 0.05 – 0.6 | 0.3 |
| Kick Seeds | float | 0 – 3 | 1 |
| Hat Sprinkle | float | 0 – 2 | 0.5 |
| Snare Plague | float | 0 – 1 | 0 |

### Look

| Control | Type | Range / options | Default |
|---|---|---|---|
| Birth Flash | float | 0 – 1.5 | 0.8 |
| Trail Length | float | 0.05 – 3 | 0.6 |
| Trail Glow | float | 0 – 1.5 | 0.7 |

### Color

| Control | Type | Range / options | Default |
|---|---|---|---|
| Hue | float | 0 – 1 | 0.33 |
| Age Shift | float | 0 – 1 | 0.5 |
| Saturation | float | 0 – 1 | 0.85 |

### Master

| Control | Type | Range / options | Default |
|---|---|---|---|
| Brightness | float | 0 – 2 | 1 |
| Base Glow | float | 0 – 0.5 | 0 |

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

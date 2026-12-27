# Pixelboss

Audio-reactive shaders and a player for **Pixelbob**, a mirrored LED sphere made of 30 rhombic panels (a rhombic triacontahedron) with 8 × 8 LEDs each.

A collaborative art project by **Jonathan Bachrach** & **David Bizer aka Polydisco**.

You don't need a sphere to join in: the preview shows every shader on a 3D model in the browser.

## Try it

```
python3 -m http.server 8000 --directory web
```

Open http://localhost:8000, pick a shader and play music. The live version is at https://droid.polydisco.com.

**Want to try it on the real Pixelbob?** Ask David (Polydisco) for the network cable, then see [Drive the real spheres](#drive-the-real-spheres).

## Drive the real spheres

**Pixelboss**, the player, renders the shaders per LED and sends Art-Net or sACN: see [player/README.md](player/README.md). The addressing of the two spheres is in here, so a fork can drive them as it is:

| Sphere | Patch | Universe offset | Art-Net universes |
|---|---|---|---|
| A (RD30-1) | `player/patch.csv` | 0 | 3–16 |
| B (RD30-2) | `player/patch_rd30-2.csv` | 20 | 23–36 |

Colour order GRB, 510 channels per universe. `hardware/Fallback Art-Net 40C3.json` holds this whole setup: Setup → Config backup → Import file…, then Load. Please ask us before you send to the spheres at an event: two senders at once make the LEDs flicker.

### Power: 30 % at most

**Do not run Pixelbob above 30 % brightness without asking us first.** Pixelboss starts at **25 %** (Setup → LED safety: *Power limit* and *Boost to* are both 0.25). If you drive the spheres with MadMapper or your own software, nothing limits the power for you: keep the output at or below 30 % yourself.

## Make your own shader

1. Copy a folder in `shaders/`, for example `shaders/breath/`, and give it a new name.
2. Rename the files in `isf/` to `Droid_<Name>_<Mapping>.fs`, and set `name`, `summary`, `created` and `order` in `shader.json`. Put your own name into `CREDIT` in every `.fs` file.
3. Change the picture. Every shader works in 3D on the ball: `dir` is the direction from the centre to the LED.
4. Add a line to `shaders/tags.txt`, and to `shaders/help.txt` for new controls.
5. Run `python3 tools/build.py` and reload the preview.

`shaders/<name>/isf/` is the source. (File names and MadMapper materials still start with "Droid", Pixelbob's working title.) `madmapper/`, the READMEs of the shaders, `bodies/`, `player/shaders*/` and the shader lists in `web/` are generated: don't edit them.

Some shaders are written by a script in `tools/make_*.py` (Oil, Cornstarch, Ferrofluid, Figure, the Lubdub shaders and more). Change them there, run the script, then `tools/build.py`. For your own 3D model in Figure see `tools/make_figure_models.py`.

Send us your shader as a pull request. By doing so you agree to publish it under the licence below.

## Licence

[AGPL-3.0](LICENSE), (c) 2026 Jonathan Bachrach & David Bizer aka Polydisco. You may use, change and share everything here, also commercially. If you pass on a changed version, or let others use it over a network, you have to give them your source code under the same licence. Parts by others: [THIRD_PARTY.md](THIRD_PARTY.md).

The design of the hardware (panels, electronics, mechanics) is not part of this repository.

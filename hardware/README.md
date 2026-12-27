# Hardware setup

One Advatek PixLite T8-S Mk3 (192.168.0.50) drives both Pixelbob spheres over Art-Net, 510 channels per universe, colour order GRB.

**Never above 30 % brightness without asking us first.** Pixelboss and the setup below start at 25 %.

| Sphere | Patch | Controller outputs | Universe offset | Universes |
|---|---|---|---|---|
| A (RD30-1) | `player/patch.csv` | 1–4 | 0 | 3–16 |
| B (RD30-2) | `player/patch_rd30-2.csv` | 5–8 | 20 | 23–36 |

An sACN setup exists too: offsets 97 (universes 100–113) and 117 (120–133). Controller and player must use the same one.

`Fallback Art-Net 40C3.json` is the player's side of the Art-Net setup: **Setup → Config backup → Import file…**, then **Load**.

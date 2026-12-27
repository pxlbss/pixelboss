# Pixelboss

Runs all shaders on Pixelbob, the LED sphere, without MadMapper and sends the result straight to the Advatek controllers. It runs on macOS, Windows and Linux, and you control it from a browser, on the same computer or on your phone.

## Start

You need Python 3.10 or newer from python.org. On Windows, tick **"Add python.exe to PATH"** during install.

| | |
|---|---|
| **Mac** | Double-click `start_mac.command`. The first time, macOS may block it: right-click it → **Open** → **Open**. |
| **Windows** | Double-click `start_windows.bat`. When Windows asks about the firewall, allow it on **private networks** so your phone can reach the control page. |
| **Linux** | Run `./start_linux.sh` in a terminal (options pass through, e.g. `--headless`, `--body rd12`). It needs `python3-venv`, and for audio `libportaudio2` (Debian/Ubuntu: `sudo apt install python3-venv libportaudio2`). If MIDI support does not install, add `libasound2-dev build-essential`. With a firewall on, open port 8080 for the phone (and UDP 6454 / 5568 for DMX in). |

The first start needs internet for about a minute, to install numpy, moderngl and sounddevice into a local `.venv` folder (`.venv-win` on Windows, so a Mac and a Windows PC can share one Dropbox folder). After that it runs offline.

The control page opens on its own. The console window shows the address for your phone, for example `http://192.168.0.20:8080`.

**Headless or autostart (installation PC):** run `autostart_windows.bat` once. The player then starts minimised at login, without a browser window. Also set Windows to log in automatically (Win+R → `netplwiz`), so the sphere comes back after a power cut.

## Sphere or dodecahedron

The player drives one body at a time. Choose it under **Setup → Output → Body**, then restart the player. From the command line: `python DroidPlayer.py --body rd12`.

| | Sphere | Dodecahedron |
|---|---|---|
| Panels | 30 × 8 × 8 = 1920 LEDs | 12 × 10 × 10 = 1200 LEDs |
| Settings and presets | `config.json`, `state.json` | `config_rd12.json`, `state_rd12.json` |
| Patch | `patch.csv` | `patch_rd12.csv` |
| Shaders | `shaders/` | `shaders_rd12/` |

Each body keeps its own controller IP, colour order, presets and control values. The rest of this page describes the sphere; for the dodecahedron see the section at the end.

## Network: Advatek PixLite T-8S + R4D

1. Give the computer a fixed IP in the controller's subnet. The Advatek factory default is `192.168.0.50`, so use for example `192.168.0.20 / 255.255.255.0`.
2. Close MadMapper, or switch its output off. Two senders at once make the LEDs flicker.
3. Go to **Setup → Output** and set the **Controller IP**. Choose **Art-Net** or **sACN (E1.31)**, whichever the T-8S is set to in PixLite Assistant. The current setup (and the default) is Art-Net with Universe offset **0** (sphere A, universes 3–16) and **20** (sphere B, 23–36). sACN from universe 100 (offsets 97 and 117) is prepared but did not run on the real controller yet; see `hardware/README.md`. Leave colour order at **GRB**.
4. Run **Setup → Test patterns → Walk universes**. Universes 3–8, 10–13 and 14–16 should light up one after another (with the sACN setup: 100–105, 107–110, 111–113).
   - If the wrong area lights up, or nothing does, set **Universe offset** to `-1` or `+1`. Art-Net counts universes from 0, while some tools number them from 1. sACN has no such shift: the numbers are the same everywhere.
5. Check the mapping with **LED 1-8-64**, **Walk panels** and **Hanging point**. They should look exactly like Test LED 1-8-64 did in MadMapper.

## Config backup: save a setup and go back to it

**Setup → Config backup** keeps the whole setup of the installation: protocol, controller IPs, universe offsets, colour order, the patch files themselves, DMX in, the two-color fixture, the learned MIDI / DMX controls, gamma, power limit and boost. Not in it: looks, presets, the library, the audio input and the web port.

- **Save config** stores what is running now under a name, with a note if you like (for example which controller file belongs to it). The line at the top says whether the running setup is already saved.
- **Load** switches to a saved config at once, without a restart, patch files included. What was running is backed up first.
- **Export** / **Import file…** move a config as a `.json` file to another computer or into a mail. An imported config is only listed; press Load to use it.
- **Automatic backups:** the player keeps a copy by itself at the start, a few seconds after every change and before every Load (the newest 60).

Everything is in `configs/` (the automatic ones in `configs/auto/`), as plain files. The folder is not in the repository and updates never write to it. **The PixLite controller has its own config:** export it in Advatek Assistant as well, and always switch controller and player together. A copy of the congress setup is in the repository: `hardware/Fallback Art-Net 40C3.json`.

## Patch

`patch.csv` is your "Droid 30 Adressierung" sheet as it is. Both formats work: `10|1-192` and `10-385 to 11-66`. 510 channels per universe, 3 channels per LED.

| Chain | Panels | Universes |
|---|---|---|
| B + C | B1–B8, C1–C7 | 3 → 8 (C1 starts at 6/7) |
| A | A1–A8 | 10 → 13 |
| D | D1–D7 | 14 → 16 |

If you rewire, edit `patch.csv` and restart.

## Using it

- **Shader:** pick a shader. All of its controls appear, grouped like in MadMapper. Double-click a slider to reset it. Click the number next to a slider to type an exact value, e.g. 16 for a Beats control (Enter takes it, Esc cancels, values outside the range are limited to it). Changes save on their own and are restored at the next start.
- **Your own text:** the shader **Ticker** has a text field at the top of its controls: type up to 72 characters (ä ö ü ß é € work, `<3` becomes ♥, `->` becomes →). Fonts: Jersey 10 (40C3), Hack, Block. Layouts: Ring, Front & Back, Spiral (long texts), Three Rings, Word by Word on the beat. **Scroll** sets the speed, 0 = the text stands still. Presets, playlists and the library keep the text. With two spheres in Shared Space the text runs from one to the other. MadMapper has no text field and shows the default text.
- **Pictures:** the button at the top right of the Shaders box switches between names and pictures of the shaders. After adding a shader, run `python3 tools/thumbs.py` in the repository to draw its picture; without one the button shows the name only.
- **Tags:** the buttons above the shaders (Calm, Punchy, Strobe, Liquid, Geometry, Picture, Simple, Duo) filter the list; two tags show only what has both. The number is how many shaders are left. Next to them: search, sorting (Pad order, Newest, A–Z) and **☆ Favourite** for the shader that is on (kept per browser). This only changes the page: the pads of the MIDI controller stay where they are, and *Pad order* without a filter shows their layout. The tags are in `shaders/tags.txt` in the repository (`tools/build.py` makes `tags.json` from it and warns about a shader without tags); the code is `web/tags.js`, shared with the website.
- **More room:** every box except the preview folds by a click on its title (Tempo, Master, Shaders …). The page remembers it per browser, like the pictures.
- **Sound boost** (the Sound box under the preview): one fader that makes every shader react more to the music. 0 = the shader as it is. Going up, the shaders hear bigger differences, their own Audio controls move towards the maximum, the picture gets darker between the hits, and every kick pushes the movement ahead. It is global (not part of presets) and can be learned on MIDI / DMX. The box also says when the player hears the simulated beat instead of an input. (`droid/react.py`)
- **Sound without the boost:** since 2026-12-22 the quiet shaders (Lava, Strobe, Text, Cubes, Moving Head, Vines, Reaction, Fireball, Planes, Illusion, Truchet, Noise, Girih, Orb, Lines, Pulse, Weave, Draw Sample, Orbit) have their own reactions, on by default and set under **Audio**. In silence they look as before. A shader whose controls you changed earlier may still have old Audio values saved: **Reset to defaults** gets the new ones.
- **What does this control do?** Rest the mouse on a control for a moment (touch: hold its name). A card shows one sentence, what the control needs ("Needs: Arrangement = Spiral") and small live pictures of the running shader: lowest and highest value, or every option of a menu. It closes as soon as you go on. The texts are in `shaders/help.txt` (`tools/build.py` makes `help.json` from it); the card is `web/tip.js`, shared with the website. Controls without any function (Motion BPM Sync in 16 shaders) are hidden.
- **Wider ranges** (2026-12-22): about 150 controls that changed little now reach much further to the right. Default values and saved presets look the same; a fader learned on MIDI / DMX covers the new range, so the same fader position gives a stronger value.
- **Dimmed controls** change nothing with the present settings: they belong to another mode, or need two spheres (Duo). The player finds out by trying them next to the running shader, a few seconds after you pick it. **Hide unused** hides them; they come back as soon as they do something. Not for Scan and Life, whose controls cannot be tested this way.
- **Tempo:** TAP (3+ taps), type the BPM, or nudge. With **BPM Sync** on, every shader's "Beats" timing follows the tempo.
- **Presets:** save the current look under a name, then tap it to crossfade there. **Auto cycle** steps through the presets and/or shaders you tick, every N beats, optionally shuffled.
- **Library:** the **Library** tab is the same library as on droid.polydisco.com (see below).
- **Audio:** choose the input (mic or line-in, USB interface). **Simulated beat** is for testing without sound. Raise Gain until the bass bars reach near the top on loud parts.
- **Master:** brightness and crossfade time. In **Setup**: gamma, and a **power limit**: the highest value Brightness can reach, on the slider and on a MIDI fader or DMX channel (the whole fader then runs from 0 to the limit). Even full white stays below it. It starts at **0.25 (25 %)**. **On Pixelbob, do not go above 0.30 (30 %) without asking us first.**
- **Two colors:** every shader in color A and color B, on top of whatever is running; it stays on when the shader or preset changes. See "Two-color mode" below.
- **Duo:** **Setup → + Second sphere** adds sphere B. The player sets Duo Role A/B automatically, and one clock drives both. If `patch_rd30-2.csv` is present (the congress setup), sphere B is set up as **RD30-2** right away: same controller IP as sphere A, that patch, 20 universes after sphere A. Otherwise it gets its own controller IP. See `hardware/README.md` for the objects, the controller config and how to map a new sphere.
- **Duo Modes** (in the shader's Duo controls), besides Shared Space, Mirror, Echo and Unison:
  - **Call & Response:** the kicks go to A and B in turn. The one whose turn it is flares up, the other listens in the dark. *Turn Kicks* = kicks per turn.
  - **Split Frequencies:** A hears only the bass and pumps, B hears only the hi-hats and glitters. What a shader does on a kick, B does on a hat.
  - **Handover:** the energy grows on one sphere for *Handover Beats*, gathers on the side facing the other one, jumps over and bursts there. Then the way back.
  - *Contrast* sets how dark the waiting sphere gets and how strong the flashes are.
  - The spheres swap on the kicks the player detects. After more than two beats without a kick they go on swapping on the beat. Handover follows the tempo, so set it (TAP).
- **Preview:** the line below it says DARK when Brightness is at 0 or Blackout is on. Otherwise always drawn at full brightness, whatever **Brightness**, Boost and the power limit are set to, so you can still see the look when the LEDs are turned down. It goes black with Brightness at 0 and with Blackout.
- **Boost:** top right. While you hold it (mouse or finger), or hold the **Space bar**, Brightness goes up to **Boost to** (Setup → LED safety, default 0.25, on Pixelbob at most 0.30 without asking us) and comes back when you let go. Boost is set on its own and **can go past the power limit**, so choose a value your power supplies can take on full white. In the Games tab Space starts the game instead. Boost can also be learned on a MIDI pad or DMX channel; it is on while the pad is pressed or the channel is above 50 %.
- **Blackout:** top right. It stays off until you tap it again.
- **Look:** the pages come in two looks: **40C3** (the 40C3 congress style: almost black, Jersey 10 and Hack, one colour per subject: teal = sound, orange = tempo and motion, yellow = master, violet = colour, green = shaders, lilac = pattern and library, coral = duo and presets, sand = mapping and setup; default) and **Classic** (the original). Switch under **Setup → Look**. The choice is kept per browser and also applies to the viewer window and the phone game pages; the LEDs are not affected. The fonts are in `web/fonts/` (SIL OFL / Hack licence), so it works offline. The website has the same two looks (`web/theme.css`; switch under **LED Display → Page look**).

## Library: presets, playlists and timelines

The **Library** tab works like the Library tab on droid.polydisco.com, and it is the same library.

- **Presets:** **Save current look** stores the shader that is on with all its controls. Tap a preset to fade there. Filter by person, favourites (★, kept on this device) or shader. A selected preset can be renamed, updated with the current look, duplicated, deleted, or copied with **Keep in player** into the player's own presets (Presets tab), for Auto cycle and MIDI.
- **Playlists:** add presets, give each its length in beats, set BPM and crossfade. **Play** runs it on the sphere right away, also before it is saved, and changes take effect while it plays.
- **Timeline:** blocks of presets along a song. Choose the song: one of the website's private tracks (needs the library password and internet once), or **Load audio file…** (mp3, m4a, wav …). The page decodes it and sends it to the player, which keeps it in `songs/`. The player then **plays the song itself** on this computer's audio output, the blocks change exactly on the song's beats, and the shaders hear the song directly, without a microphone. **Detect BPM** reads the tempo from the waveform, **Tap tempo** and **First beat = playhead** fine-tune the grid. Tap the timeline to move the playhead, drag the edge between two blocks to change a length, drag elsewhere to scroll. Without a song a timeline runs on its own clock.
- **Quick play:** everything that can run: playlists, timelines and files exported on the website (**Import file…**). A timeline plays with its song when the song is on the player, otherwise on its own clock (press Play on the song's first beat). Entries whose shader the player doesn't have are skipped. A saved playlist that is playing resumes after a restart. **Use its BPM** sets the tempo to the playlist's or timeline's BPM.

Everything is saved on the player at once (`library.json`, shared by sphere and dodecahedron), so it all works offline. To share with the website, enter the library password once (the same as for the private tracks) and your name. Then the player uploads its changes and downloads the website's library at every start, a moment after each change, with **Sync library**, and every minute while changes are still waiting. The top of the tab says when it last synced and how many changes wait for upload.

## MIDI controllers and DMX in

Faders, knobs and pads of any MIDI controller can drive the player (tried in software only so far, with the messages an AKAI APC mini MK2 and a Novation Launchpad MK2 send). Plug the controller in; it is found within a few seconds and listed under **Setup → MIDI**.

1. Press **Learn MIDI / DMX** (top right). Everything that can be driven gets a dashed frame.
2. Click what you want to control: a shader control, Brightness, Crossfade, Blur, BPM, a shader button, a preset's **Go**, TAP, Beat 1, BPM Sync, Next, Auto cycle on / off, Shuffle, the Auto cycle beats, Boost or Blackout. While learning, clicks do not change anything.
3. Move the fader or press the pad. Done; click the next thing, or press **Learn MIDI / DMX** again to leave.

- **Faders and knobs** run a slider over its whole range, step through a menu, or switch a checkbox at the middle.
- **Pads and buttons** switch a checkbox on / off, go to the next entry of a menu, jump a slider between lowest and highest, and trigger shaders, presets and the buttons.
- A fader learned on a shader control works in **every shader that has a control of that name** (Speed, Hue, Gain …). In Setup → MIDI, "all shaders" / "only <shader>" limits it to one shader. One fader or pad drives one thing; learning it again replaces the old assignment.
- **Auto cycle beats** move in steps: 4, 8, 16, 32, 64, 128. A fader runs through them, a pad goes to the next one. Other lengths can still be typed in.
- Assigned controls show an orange dot. Setup → MIDI lists all assignments, removes them one by one or all at once, and shows the last message that came in.
- The assignments are saved with the state (`state.json`), separately for sphere and dodecahedron.
- The pads do not light up yet.

### DMX from a lighting desk

**Akai APC mini (mk1 / mk2):** works without Learn. The five left pad columns pick the shaders, five per row in the order of the shader buttons, starting at the top left pad. A pad you learn for something else does that instead. On the mk2 the pads must be in the normal clip mode, not Drum or Note. From the 41st shader on they go down column 6.

- **Pads stay where they are:** a new shader goes to the end of the shader buttons and pads, or into the place of one that is gone. The order is saved in `state.json` (`pads`). To sort them A to Z again, delete that entry while the player is closed.
- **Cheat sheet:** **Setup → MIDI and DMX in → Cheat sheet** (or `http://<address>:8080/cheatsheet`) shows what every pad and fader does right now, drawn like the APC mini. It follows every change and prints on one A4 page. Other controllers and DMX channels are listed below it.
- What you learn on a Mac also works on Windows with the same APC mini, and the other way round.

The same Learn works with DMX channels. DMX comes in over the network as **Art-Net** (on by default, UDP port 6454, any universe) or **sACN / E1.31** (switch it on under Setup → MIDI and DMX in; UDP port 5568, unicast for any universe, multicast for the universe set there). A desk that only has DMX sockets needs an Art-Net or sACN node in between. Tested here with network packets from a script, not with a desk.

- Use a universe the LEDs do not use, and send it to this computer's IP address.
- Press **Learn MIDI / DMX**, click the control, then raise the channel clearly (more than about 6 %). Stop running chases on the desk while learning: the channel that moves most is taken.
- A channel runs sliders over their whole range (0–255), steps through menus, and switches checkboxes at 50 %. Shaders, presets and buttons fire when their channel goes above 50 %.
- The first packet after the player starts only sets the starting point; a control follows its channel from the first change on.
- Setup shows which universes arrive. The player ignores its own LED output.

MIDI needs the package `rtmidi2` (with Python 3.9 `python-rtmidi`, as rtmidi2 1.5 has no Windows wheels for it). The launchers install it at the next start while online (once; delete `.venv/midi_tried.txt`, on Windows `.venv-win\midi_tried.txt`, to try again), or run `pip install -r requirements-midi.txt` in the player's environment. Without it the player runs as before and Setup → MIDI says so.

## Two-color mode

For matching the sphere to the stage light: the **Two colors** box (below Master) shows every shader in two colors of your choice. Each LED keeps the brightness the shader gave it; only its color is replaced by A, B or a blend of the two. It works on the rendered LEDs, so new shaders get it automatically. It is a global setting, not part of presets. Games and test patterns keep their own colors. (Since 2026-12-22, `droid/twocolor.py`.)

- **Two-Color** (at the top of every page tab, next to Boost, and in the box) switches it on and off. Learn it on a MIDI pad: each press toggles. On a DMX channel it toggles when the channel goes above 50 %.
- In the box, **Mix** fades between the shader's own colors (0) and only A and B (1).
- **Color A / Color B:** the slider sets the hue, the color field any color.
- **Balance A / B:** 0 = everything A, middle = as the shader splits it, 1 = everything B. Double-click: middle.
- **Split by** decides which LED gets which color. **Auto** uses the shader's own colors (the warmer half becomes A, the cooler half B), dark / bright when the shader shows only one color, and top / bottom when it is also equally bright everywhere (Lines, Pulse, Girih). The other entries force one of these.
- The button, Mix, Balance and both hues can be learned on MIDI or DMX like everything else.

### As a fixture on the lighting desk

**Setup → MIDI and DMX in → Two-color fixture:** tick it and set the universe and start channel. It is off by default. Nothing has to be learned; the desk patches a fixture with 8 channels (8 bit):

| Channel | Function |
|---|---|
| 1 | Mix: 0 = the shader's own colors, 255 = only A and B |
| 2, 3, 4 | Color A red, green, blue |
| 5, 6, 7 | Color B red, green, blue |
| 8 | Balance: 0 = all A, 127 = middle, 255 = all B |

- Use a universe the LEDs do not use (the spheres use Art-Net 3–16 and 23–36, or 100–113 and 120–133 with the sACN setup), and do not learn these 8 channels for something else.
- For sACN multicast, set the same universe in the **sACN, universe** field above it. Unicast and Art-Net work with any universe. Universes are numbered as they arrive, see "Receiving" there.
- The desk's values count from its first packet on, also after a restart of the player. After that the last change wins, so the page still works while the desk holds still.
- If the desk stops sending, the last colors stay.
- Tested with Art-Net and sACN packets from a script, not with a desk yet.

## Games: Snake and Pac-Man (2 players)

The **Games** tab turns the sphere into a 2-player game. Each player steers from their own phone, so both can walk around the sphere while playing. Pick **Snake** or **Pac-Man** at the top of the tab; joined phones stay joined when you switch.

1. Open the **Games** tab and scan the QR code for Player 1 or Player 2 (same Wi-Fi). Or open `http://<address>:8080/snake` on the phone and pick a player.
2. Press **Start**, on the computer or on a phone. The sphere crossfades from the shader to the game, and **Game mode off** fades back.
3. Steer with the big buttons on the phone. They turn relative to your own heading, so they work from wherever you stand.

Both games move on the beat (default 2 steps per beat), so a faster BPM means a faster game. Keyboard test on the computer, with the Games tab open: Player 1 = A / D (S = back), Player 2 = ← / → (↓ = back), Space = Start.

### Snake

The phone has **LEFT** and **RIGHT**; two quick taps make a U-turn. Eat the gold to grow, and don't hit any tail, yours or the other player's. Hitting the other head is a draw. The first to win 3 rounds wins the match. With one player it is practice mode. Speed, rounds, food, start length and colours are set in the tab.

There are no walls on the sphere: the 1920 LEDs form one closed grid, and a snake going straight comes back to where it started after 80 steps.

### Pac-Man

The maze follows the panels. On every panel a ring of corridor runs one LED inside the border, around a dark 4 × 4 centre, and gates in the middle of the panel edges connect the rings of neighbouring panels. Each level opens a different random set of gates (always all connected), so every level is a new maze, and there are no dead ends.

- The phone has **LEFT**, **BACK** and **RIGHT**. LEFT / RIGHT wait for the next crossing where that turn is possible; BACK turns around at once. Corners with only one way on are taken automatically.
- Eat the dots (10 points). The 6 white power dots (50) turn the ghosts blue for a few seconds: eat them for 200, 400, 800, 1600.
- 4 ghosts with their own habits: red chases you, pink aims 4 LEDs ahead of you, cyan goes for the player further away, orange chases from afar and wanders off up close. Every 27 s they scatter for 7 s.
- 3 lives each. Caught players come back after 2 s, blinking and safe for a moment. Clear all dots for the next level: a new maze and faster ghosts. With 2 players, the higher score wins when both are out of lives.
- Lives, number of ghosts, speed and colours are set in the tab.

## How it works

Instead of rendering an image and having fixtures sample it, the player evaluates each shader **once per LED**: 64 × 30 = 1920 pixels, about 1–3 ms per frame. The `.fs` files in `shaders/` are the Matrix ISF sources from `shaders/<name>/isf/` in this repository, copied here by `tools/build.py`; do not edit them here. The player only supplies what MadMapper normally supplies: TIME, the audio spectrum, and the tile coordinate of each LED. Shaders with an ISF persistent pass (`PASSES` with `PERSISTENT`, e.g. Scan's hit memory) get it too: pass 0 draws into a small float buffer once per frame, pass 1 renders the LEDs. The output was checked to be identical to the Matrix canvas, pixel for pixel. You can drop updated Matrix `.fs` files into `shaders/` (ISF or MadMapper material format both work) and click **Reload shaders**.

`config.json` (network) and `state.json` (current state, presets) are created on first start and are not in the repository, nor are `library.json` (the library, with the password's hash) and `songs/` (the timelines' songs as WAV).

**Offline install:** if the computer has no internet, put the Python packages as wheel files into a folder `wheels/` next to `DroidPlayer.py` (on another computer: `pip download -d wheels -r requirements.txt -r requirements-midi.txt --only-binary=:all: --platform <platform> --python-version <x.y>`). The launchers install from there instead of the internet.

## Dodecahedron

- **Patch** (`patch_rd12.csv`, from the MadMapper project "BiesenDroid"): chains D, B, C, A on universes 0–1, 2–3, 4–5, 6–7. In each chain the top panel starts at channel 1, the middle one at 301 and the bottom one at channel 91 of the next universe. Universes count from 0; if nothing lights up, try **Universe offset** `+1`.
- **Colour order** starts as GRB. The MadMapper fixture is set to BRG, so check it with the test pattern **Red / green / blue cycle** and change it under Setup → Output if the colours are swapped.
- **Check the mapping** with **LED 1-10-100**, **Panel names** and **Hanging point**. If a panel shows its number turned or mirrored, that panel's entry in `orient` in `tools/bodies.py` needs changing (then run `python3 tools/build.py`).
- **Shaders:** all except Draw Sample. They are generated from the sphere's shaders by `tools/build.py`; do not edit `shaders_rd12/`.
- **Games:** Snake and Pac-Man run on the 1200 LEDs. A Pac-Man panel has a ring of corridor around a dark 6 × 6 centre.

Settings: `config.json` (network, fps, web port). Current state and presets: `state.json`.

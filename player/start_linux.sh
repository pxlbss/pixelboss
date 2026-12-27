#!/bin/bash
# Pixelboss – start on Linux: ./start_linux.sh  (options pass through, e.g. --headless, --body rd12)
# First start installs what it needs into .venv (needs internet once, or a wheels/ folder).
cd "$(dirname "$0")"
pause() { [ -t 0 ] && read -n 1 -s -r -p "Press any key to close"; echo; }
PY=""
for c in python3.13 python3.12 python3.11 python3.10 python3; do
  if command -v $c >/dev/null 2>&1 && $c -c 'import sys; sys.exit(sys.version_info < (3, 10))' >/dev/null 2>&1; then PY=$c; break; fi
done
if [ -z "$PY" ]; then
  echo "Python 3.10 or newer is not installed. Debian/Ubuntu: sudo apt install python3 python3-venv"
  pause; exit 1
fi
# offline install: if a wheels/ folder is here, install from it instead of the internet
PIPSRC=""; [ -d wheels ] && PIPSRC="--no-index --find-links wheels"
ARCH=$(uname -m)
if [ ! -f .venv/installed.txt ] && [ -x .venv/bin/python ] && .venv/bin/python -c 'import numpy, moderngl, sounddevice' >/dev/null 2>&1; then
  echo "ok $ARCH" > .venv/installed.txt
fi
if [ "$(cat .venv/installed.txt 2>/dev/null)" != "ok $ARCH" ]; then
  if [ -n "$PIPSRC" ]; then echo "First start: setting up from wheels/ (offline) ..."; else echo "First start: setting up (needs internet once, about a minute) ..."; fi
  rm -rf .venv
  $PY -m venv .venv || { echo "Could not create the environment. Debian/Ubuntu: sudo apt install python3-venv"; pause; exit 1; }
  [ -z "$PIPSRC" ] && .venv/bin/python -m pip install --upgrade pip >/dev/null
  .venv/bin/python -m pip install $PIPSRC -r requirements.txt || { echo "Install failed (see above)."; pause; exit 1; }
  echo "ok $ARCH" > .venv/installed.txt
fi
# what the Python packages need from the system: say so, the player starts anyway
if ! .venv/bin/python -c 'import sounddevice' >/dev/null 2>&1; then
  echo "Audio input is off: PortAudio is missing. Debian/Ubuntu: sudo apt install libportaudio2"
fi
# MIDI: fetch it once, the player also runs without
if [ ! -f .venv/midi_tried.txt ] && ! .venv/bin/python -c 'import rtmidi2' >/dev/null 2>&1; then
  echo "Installing MIDI support ..."
  .venv/bin/python -m pip install $PIPSRC -r requirements-midi.txt >/dev/null 2>&1 || echo "Could not install MIDI support (Debian/Ubuntu may need: sudo apt install libasound2-dev build-essential). The player starts without MIDI. To try again, delete .venv/midi_tried.txt."
  echo tried > .venv/midi_tried.txt
fi
exec .venv/bin/python DroidPlayer.py "$@"

#!/bin/bash
# Pixelboss – double-click to start (macOS). First start installs what it needs.
cd "$(dirname "$0")"
# On Apple Silicon, run Python natively (arm64). An Intel Python under Rosetta gets
# an arm64-only moderngl from pip and fails with "name 'mgl' is not defined".
RUN=""
ARCH=$(uname -m)
if [ "$(sysctl -n hw.optional.arm64 2>/dev/null)" = "1" ]; then RUN="arch -arm64"; ARCH=arm64; fi
PY=""
for c in python3.13 python3.12 python3.11 python3.10 python3; do
  if command -v $c >/dev/null 2>&1 && $RUN $c -c '' >/dev/null 2>&1; then PY=$c; break; fi
done
if [ -z "$PY" ]; then
  echo "Python 3 is not installed. Get it from https://www.python.org/downloads/ and start again."
  read -n 1 -s -r -p "Press any key to close"; exit 1
fi
# offline install: if a wheels/ folder is here, install from it instead of the internet
PIPSRC=""; [ -d wheels ] && PIPSRC="--no-index --find-links wheels"
# an environment from an older version without the marker: keep it if it works
if [ ! -f .venv/installed.txt ] && [ -x .venv/bin/python ] && $RUN .venv/bin/python -c 'import numpy, moderngl, sounddevice' >/dev/null 2>&1; then
  echo "ok $ARCH" > .venv/installed.txt
fi
if [ "$(cat .venv/installed.txt 2>/dev/null)" != "ok $ARCH" ]; then
  echo "First start: setting up (needs internet once, about a minute) ..."
  rm -rf .venv
  $RUN $PY -m venv .venv || { echo "Could not create the environment."; read -n 1; exit 1; }
  [ -z "$PIPSRC" ] && $RUN .venv/bin/python -m pip install --upgrade pip >/dev/null
  $RUN .venv/bin/python -m pip install $PIPSRC -r requirements.txt || { echo "Install failed (see above)."; read -n 1; exit 1; }
  echo "ok $ARCH" > .venv/installed.txt
fi
# packages added after the first install (MIDI): fetch them once, the player also runs without
if [ ! -f .venv/midi_tried.txt ] && ! $RUN .venv/bin/python -c 'import rtmidi2' >/dev/null 2>&1; then
  echo "Installing MIDI support (needs internet once) ..."
  $RUN .venv/bin/python -m pip install $PIPSRC -r requirements-midi.txt >/dev/null 2>&1 || echo "Could not install MIDI support. The player starts without MIDI. To try again, delete .venv/midi_tried.txt."
  echo tried > .venv/midi_tried.txt
fi
$RUN .venv/bin/python DroidPlayer.py "$@"

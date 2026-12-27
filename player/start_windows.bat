@echo off
rem Pixelboss - double-click to start (Windows). First start installs what it needs.
cd /d "%~dp0"
rem offline install: if a wheels folder is here, install from it instead of the internet
set PIPSRC=
if exist "wheels\" set PIPSRC=--no-index --find-links wheels
if exist ".venv-win\installed.txt" goto run
echo First start: setting up (needs internet once, about a minute) ...
set PY=
where py >nul 2>nul && set PY=py -3
if "%PY%"=="" where python >nul 2>nul && set PY=python
if "%PY%"=="" (
  echo Python 3 is not installed. Get it from https://www.python.org/downloads/
  echo and tick "Add python.exe to PATH" during install. Then start again.
  pause
  exit /b 1
)
%PY% -m venv .venv-win || (echo Could not create the environment. & pause & exit /b 1)
if "%PIPSRC%"=="" ".venv-win\Scripts\python.exe" -m pip install --upgrade pip >nul
".venv-win\Scripts\python.exe" -m pip install %PIPSRC% -r requirements.txt || (echo Install failed, see above. & pause & exit /b 1)
echo ok> ".venv-win\installed.txt"
:run
rem packages added after the first install (MIDI): fetch them once, the player also runs without
if exist ".venv-win\midi_tried.txt" goto start
".venv-win\Scripts\python.exe" -c "import rtmidi2" >nul 2>nul
if errorlevel 1 (
  echo Installing MIDI support ^(needs internet once^) ...
  ".venv-win\Scripts\python.exe" -m pip install %PIPSRC% -r requirements-midi.txt >nul 2>nul || echo Could not install MIDI support. The player starts without MIDI. To try again, delete .venv-win\midi_tried.txt.
)
echo tried> ".venv-win\midi_tried.txt"
:start
".venv-win\Scripts\python.exe" DroidPlayer.py %*
if errorlevel 1 pause

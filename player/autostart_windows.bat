@echo off
rem Makes Pixelboss start by itself (without opening a browser) when this user logs in.
rem Run it once. To undo: delete "Pixelboss.bat" from the Startup folder (Win+R, shell:startup).
set TARGET=%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\Pixelboss.bat
rem the old name, from before the rename: remove it so the player does not start twice
if exist "%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\Droid Player.bat" del "%APPDATA%\Microsoft\Windows\Start Menu\Programs\Startup\Droid Player.bat"
(
  echo @echo off
  echo timeout /t 10 /nobreak ^>nul
  echo cd /d "%~dp0"
  echo start "Pixelboss" /min start_windows.bat --headless
) > "%TARGET%"
echo Autostart installed: %TARGET%
echo Tip: set Windows to log in automatically (netplwiz) so the sphere starts after a power cut.
pause

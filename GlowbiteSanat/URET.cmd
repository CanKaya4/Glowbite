@echo off
setlocal DisableDelayedExpansion
set "GB_ORIGIN=%CD%"
cd /d "%~dp0" || exit /b 1
call "Arac\Betik\blender_bul.cmd"
if errorlevel 1 exit /b 1
"%GBBL%" -b --factory-startup --disable-autoexec -t 3 --python-exit-code 1 -P "%CD%\Arac\atolye.py" -- %*
exit /b %errorlevel%

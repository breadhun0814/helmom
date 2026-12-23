@echo off
cd /d "%~dp0"
start "" "%~dp0Sightline.exe" -gallery-preview -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile Gallery.log

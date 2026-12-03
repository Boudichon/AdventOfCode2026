@echo off
rem Launcher: run from the repo root, e.g. "aoc 3 2", "aoc bench 3", or "aoc" for the menu.
rem Builds in Release so benchmark timings are meaningful.
dotnet run --project "%~dp0src\AoC" -c Release -- %*
exit /b %ERRORLEVEL%
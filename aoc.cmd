@echo off
rem Runs the app in Release, so benchmarks mean something: aoc, aoc run 3, aoc bench 3, aoc --help.
dotnet run --project "%~dp0src\AdventOfCode" -c Release -- %*

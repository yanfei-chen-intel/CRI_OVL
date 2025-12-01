@echo off
SETLOCAL EnableDelayedExpansion
SET ERROR=0

c:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe .\UserCode\TRCRunner\TRCRunner.csproj
IF ERRORLEVEL 1 SET ERROR=1
IF %ERROR% EQU 1 exit 1
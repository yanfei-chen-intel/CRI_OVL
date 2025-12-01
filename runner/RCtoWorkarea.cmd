@echo off
SETLOCAL EnableDelayedExpansion
SET sourcePath=%1%
SET destinationPath=%2%
ECHO sourcePath is %sourcePath%
ECHO destinationPath is %destinationPath%
robocopy %sourcePath%   %destinationPath%     /E /MIR /XA:H /R:10 /W:10
exit 0
ECHO Successfully copy repo to workarea
echo.
echo.
pause

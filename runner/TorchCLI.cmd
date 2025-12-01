@echo off
SETLOCAL EnableDelayedExpansion
SET ERROR=0

set defaultproj=SDS

if "%~1"=="" (
    set proj=%defaultproj%
) else (
    set proj=%1
)

setlocal EnableDelayedExpansion
set "startTime=%time: =0%"

setlocal EnableDelayedExpansion

REM ========================================================================================

IF "%3%" NEQ "" (
    SET workingPath=%3%
) ELSE (
    SET workingPath="%~dp0\.."
)

ECHO workingPath is %workingPath%

REM cd /d %workingPath%\DG2128TOS310\%1%\

REM Get SLN
setlocal EnableDelayedExpansion
set "SLNPATH=%CD%\BMG_GPU.sln"
ECHO SLNPATH is %SLNPATH%

REM Get TPPROJ
setlocal EnableDelayedExpansion
set "TPPROJPATH=%CD%\POR_TP\%proj%\%proj%.tpproj"
ECHO TPPROJPATH is %TPPROJPATH%

REM cd /d %TorchCLI%

set MSBUILDDISABLENODEREUSE=1

REM ========================================================================================
REM COMPILE TORCH TP
CALL :TORCH_COMPILE

GOTO END

REM ========================================================================================
:TORCH_COMPILE
ECHO.
ECHO ======================================================================================================================
ECHO Current Directory: %CD%
ECHO Compiling Project=%1 Configuration=%2 Platform=Any CPU
ECHO.

set TorchExe=I:\tpapps\TORCH\Prod22\CLI\Torch.exe
set "PostTorchExe=C:\temp\Torch\"

%TorchExe% build -s "%SLNPATH%" -p "%TPPROJPATH%" -l  %PostTorchExe%

IF ERRORLEVEL 1 SET ERROR=1
GOTO :EOF

REM ========================================================================================
:END

REM Get End and Elapsed Time.
set "endTime=%time: =0%"
set "end=!endTime:%time:~8,1%=%%100)*100+1!"  &  set "start=!startTime:%time:~8,1%=%%100)*100+1!"
set /A "elap=((((10!end:%time:~2,1%=%%100)*60+1!%%100)-((((10!start:%time:~2,1%=%%100)*60+1!%%100), elap-=(elap>>31)*24*60*60*100"
set /A "cc=elap%%100+100,elap/=100,ss=elap%%60+100,elap/=60,mm=elap%%60+100,hh=elap/60+100"
echo Start:    %startTime%
echo End:      %endTime%
echo Elapsed:  %hh:~1%%time:~2,1%%mm:~1%%time:~2,1%%ss:~1%%time:~8,1%%cc:~1%

IF %ERROR% EQU 1 (
    ECHO Error detected during compilation.
    exit 1
) ELSE (
    ECHO Successfully compiled everything.
    pause
)


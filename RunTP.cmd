@echo off
REM ^ Tells the script to not display every command and its output in the terminal which is done otherwise by default. However the 'echo off' line will be displayed unless you add a '@' in front. 											

setlocal enableextensions

REM Ver1 - Inital rev that loads, inits and does PGmemory dump.
REM Ver2 - Measures and stores load and init times.
REM Ver3 - Autounload at start, ituff auto start, and save ituff at TP unload
REM Ver4 - Stops if your tape fails to init.

REM Set window size to something more sensible
REM MODE 140,30

set logdir=I:\program\1001\eng\hdmtprogs\bmg_sds\github_logs
set socfile=SDX_BMG_G21_X1

if "%~1"=="" (
    set proj=SDS
) else (
    set proj=%1
)

net use

copy %~dp0HDMT613-896_HWConfig.xml C:\HDMT3\HdmtOutputFiles\TesterHwConfig.xml
%HDMTTOS%\Runtime\Release\HdmtSupervisorService\HdmtTosCtrl.exe restarttos
%HDMTTOS%\Runtime\Release\HdmtSupervisorService\HdmtTosCtrl.exe sitestatus

dir C:\HDMT3\HdmtInputFiles\
dir C:\HDMT3\HdmtOutputFiles\

REM Let's unload a TP, incase there's already a tape loaded.
REM %HDMTTOS%\Runtime\Release\singlescriptcmd.exe unloadTP 

REM Create a folder for all console capture output.
if not exist %logdir% mkdir %logdir%

REM Create a folder for all console capture output.
if not exist %~dp0PDEdebug mkdir %~dp0PDEdebug

REM Create a dateseed for log file naming, that won't have spaces due to non-24hour numbers.
set hh=%time:~-11,2%
set /a hh=%hh%+100
set hh=%hh:~1%
set dateseed=%date:~10,4%%date:~4,2%%date:~7,2%_%hh%%time:~3,2%%time:~6,2%

set working_dir=%cd%
echo working_dir is %working_dir%
set PORDIR=POR_TP/%proj%/
set COMMONDIR=Shared/Common/

REM Let's get the parent directory name in case this is a renamed tape.
for %%a in ("%~dp0\.") do set "parent=%%~nxa"
REM for %%a in ("%cd%") do set "parent=%%~nxa"
echo %parent%

REM Store console for storing load and initing.
%HDMTTOS%\Runtime\Release\singlescriptcmd.exe startConsolidatedLogging %~dp0PDEdebug\loadinitlog_%dateseed%.log true
REM cls

REM get the time and remove whitepsace formating.
set STARTTIME=%time% 
set "STARTTIME=%STARTTIME: =0%"
setlocal disabledelayedexpansion

REM Load my test program if it's either named or renamed, and record the load time.
if exist %~dp0BaseTestPlan.tpl (
     title LoadMyTP:%parent%
     echo Loading %~dp0
     echo Started at %STARTTIME% please wait...
     echo NOTE: Script will exit if there is a TP load fail or init fail. 1Check HDMT Site Controller console window for more info.	
     echo %~dp0
     echo %~dp0BaseTestPlan.tpl
     echo %~dp0POR_TP\%proj%\%proj%.stpl
     echo %~dp0POR_TP\%proj%\PLIST_ALL.slimplist.xml
     echo %~dp0Shared\Common\%socfile%.soc
     echo %~dp0POR_TP\%proj%\EnvironmentFile_!ENG!.env
     %HDMTTOS%\Runtime\Release\singlescriptcmd.exe loadTP %~dp0 BaseTestPlan.tpl POR_TP\%proj%\%proj%.stpl POR_TP\%proj%\PLIST_ALL.slimplist.xml Shared\Common\%socfile%.soc POR_TP\%proj%\EnvironmentFile_!ENG!.env
) else (
     if exist %~dp0EnvironmentFile_!ENG!.env (
		title LoadMyTP:%parent%
        echo Loading %~dp0
		echo Started at %STARTTIME% please wait...
		echo NOTE: Script will exit if there is a TP load fail or init fail. 2Check HDMT Site Controller console window for more info.
		%HDMTTOS%\Runtime\Release\singlescriptcmd.exe loadTP %~dp0%parent%.tpl %~dp0PLIST_ALL.xml %~dp0EnvironmentFile_!ENG!.env %~dp0%parent%.stpl %~dp0%socfile%.soc
	) else (
		title LoadMyTP:%parent%
     	echo Loading %~dp0
		echo Started at %STARTTIME% please wait...
		echo NOTE: Script will exit if there is a TP load fail or init fail. 3Check HDMT Site Controller console window for more info.
		%HDMTTOS%\Runtime\Release\singlescriptcmd.exe loadTP %~dp0%parent%.tpl %~dp0PLIST_ALL.xml %~dp0EnvironmentFile.env %~dp0%parent%.stpl %~dp0%socfile%.soc
     )
)

call:WorkOutTimeTaken
REM Record the load time.
echo My Test Program Load Time is %DURATIONH%:%DURATIONM%:%DURATIONS%

REM Let's init the tape and record the init time..
echo Initing your tape....
set STARTTIME=%time% 
set "STARTTIME=%STARTTIME: =0%"

REM Let's just run init once, init was being done twice to capture long and short init times
REM %HDMTTOS%\Runtime\Release\singlescriptcmd.exe init	
REM call:WorkOutTimeTaken
REM echo My Long Init Time is %DURATIONH%:%DURATIONM%:%DURATIONS%


REM Init the TP again to ensure that we get short init time
set STARTTIME=%time% 
set "STARTTIME=%STARTTIME: =0%"
REM When we init this time, let's ensure that the TP is initing succesfully. Using the 2nd token after "equal" sign on the last string of the init output log. If it fails to init, exit there and then.
set INITCHECK=
for /f "tokens=2delims==" %%i in ('%HDMTTOS%\Runtime\Release\singlescriptcmd.exe init') do set INITCHECK=%%i
echo test is [%INITCHECK%]

REM close the console.
%HDMTTOS%\Runtime\Release\singlescriptcmd.exe stopConsolidatedLogging

call:WorkOutTimeTaken
echo My Init Time is %DURATIONH%:%DURATIONM%:%DURATIONS%

copy %~dp0PDEdebug\loadinitlog_%dateseed%.log %logdir%

if %INITCHECK%== Pass (
    echo Init did pass.
    ) else (
    echo Init did not pass.
    echo ERROR: TP failed to init. Please check your test program.
    exit 1
    )



:WorkOutTimeTaken
set ENDTIME=%time%
set "ENDTIME=%ENDTIME: =0%"
set /A STARTTIME=(1%STARTTIME:~0,2%-100)*360000 + (1%STARTTIME:~3,2%-100)*6000 + (1%STARTTIME:~6,2%-100)*100 + (1%STARTTIME:~9,2%-100)
set /A ENDTIME=(1%ENDTIME:~0,2%-100)*360000 + (1%ENDTIME:~3,2%-100)*6000 + (1%ENDTIME:~6,2%-100)*100 + (1%ENDTIME:~9,2%-100)
set /A DURATION=ENDTIME-STARTTIME
if %ENDTIME% LSS %STARTTIME% set /A DURATION=STARTTIME-ENDTIME
REM now break the centiseconds down to hours, minutes, seconds and the remaining centiseconds
set /A DURATIONH=%DURATION% / 360000
set /A DURATIONM=(%DURATION% - %DURATIONH%*360000) / 6000
set /A DURATIONS=(%DURATION% - %DURATIONH%*360000 - %DURATIONM%*6000) / 100
set /A DURATIONHS=(%DURATION% - %DURATIONH%*360000 - %DURATIONM%*6000 - %DURATIONS%*100)
REM some formatting
if %DURATIONH% LSS 10 set DURATIONH=0%DURATIONH%
if %DURATIONM% LSS 10 set DURATIONM=0%DURATIONM%
if %DURATIONS% LSS 10 set DURATIONS=0%DURATIONS%
if %DURATIONHS% LSS 10 set DURATIONHS=0%DURATIONHS%
goto:eof

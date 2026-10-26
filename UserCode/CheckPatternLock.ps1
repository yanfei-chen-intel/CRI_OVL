# File to reside in Usercode Folder
# CakeBaseFileStandard 1.1

#Run the Release Script
# $PSScriptRoot is root folder - .\UserCode\CheckMconfigPatternsAreLocked.cake -> $PSScriptRoot\CheckMconfigPatternsAreLocked.cake
#Exit 0
# test -> open powershell with powershell in file explorer, then .\<file> to run
#https://stackoverflow.com/questions/67021861/standardoutput-string-from-c-sharp-console-application/67022051#67022051
param(
	[switch]$HideUI
)
$UI_Info = ""
if ($HideUI) {
	$UI_Info = "-g HideUI 0" #hide UI for runners
	# for runners, use 'run: .\UserCode\CheckPatternLock.ps1 -HideUI'
}

$cakeLocation = "Cake.Console.Exe"
$altCakeLocation = [IO.Path]::Combine("$PSScriptRoot", "Cake", "Cake", $cakeLocation)
if (Test-Path -LiteralPath $altCakeLocation)
{
    $cakeLocation = $altCakeLocation
}

# script run section
$pinfo = New-Object System.Diagnostics.ProcessStartInfo
$pinfo.FileName = $cakeLocation
$pinfo.RedirectStandardError = $false
$pinfo.RedirectStandardOutput = $false
$pinfo.UseShellExecute = $false
$pinfo.Arguments = "-b -nologs -g Product Runner $UI_Info -script $PSScriptRoot\CheckMconfigPatternsAreLocked.cake"
$process = New-Object System.Diagnostics.Process
$process.StartInfo = $pinfo
$process.Start()
$process.WaitForExit()

$exitcode = $process.ExitCode

if($exitcode -eq 0)
{
    Write-Host "Cake command executed successfully"
} 
else 
{
    write-host ("Cake failed with ExitCode {0} " -f $exitcode)
    Exit 1
}
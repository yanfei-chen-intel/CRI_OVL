$Torch =[Environment]::GetEnvironmentVariable("TorchAPIExecPath", "User") + "Torch.exe"
$workdir = Get-Location
$sln = $workdir.Path + "\CRI.debug.sln"
$proj = $workdir.Path + "\ENG_TP\SDS_DEBUG\SDS_DEBUG.tpproj"

If((Test-Path $proj) -and (Test-Path $sln)) {
    $proc = Start-Process -FilePath $Torch -ArgumentList "fix-tp", "-s", "`"$sln`"", "-p", "`"$proj`"" -NoNewWindow -PassThru
    $proc.WaitForExit()
    Write-Host "Cake exited with exit code $($proc.ExitCode)"
    exit(0)
} else {
    Write-Host "debug does not exist"
    exit(1)
}

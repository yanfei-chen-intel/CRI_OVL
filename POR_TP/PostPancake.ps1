#Write-Output $args #print args to console
$workdir = Get-Location
$localTemp=$args[4]
copy-item -recurse -force .\NuGet $localTemp\
copy-item -recurse -force .\UserCode $localTemp\

# move-item $localTemp\UserCode\Sprinkles_TRC.cake $localTemp\

# Create a file for TestPlan.txt
Set-Content -Path $localTemp\Reports\ExportPath.txt -Value $args[1]

# Create a .gitignore in exported program to make sure it's not commited into repo
# Windows defaults to utf-16 encoding which git will not process
Set-Content -Path $localTemp\.gitignore -Value "*" -Encoding UTF8

cd $localTemp\UserCode

# Method here runs cake in current console to support runner
If(Test-Path env:\GITHUB_ENV) {
    echo "Running in Github runner so will run Cake.Console.exe on command line."
    $proc = Start-Process Cake.Console.exe -ArgumentList "-b -script POST_TORCH.cake" -passthru
    $proc.WaitForExit()
} else {
    $proc = start-process -filepath Post_Torch.cake -passthru
    $proc.WaitForExit()
}

echo "Cake exited with following exit code"
echo $proc.ExitCode

If(!(test-path -PathType container $workdir\LOGS))
{
	#out-null hides directory creation
	New-Item -ItemType Directory -Path $workdir\LOGS | Out-Null
}

Copy-Item -recurse -force $localTemp\LOGS\* $workdir\LOGS\

# Cake returns different exit codes for passing results
If($proc.ExitCode -eq 2 -or $proc.ExitCode -eq 3 -or $proc.ExitCode -eq 0)
{
    echo "Exiting as a pass"
    exit (0)
} else {
    echo "Exiting as a fail"
    # We need to set a variable to pass to github because Blankie does not exit with failure code from here
    If(Test-Path env:\GITHUB_ENV) {
       echo "cake_post_export_failed=failed" | Out-File -FilePath $Env:GITHUB_ENV -Encoding utf8 -Append
    }
    exit (1)
}

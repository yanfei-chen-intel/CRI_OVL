# File to reside in POR_TP or POR_TP/Product Folder
# CakeBaseFileStandard 1.0

#Write-Output $args #print args to console
$workdir = Get-Location

# check export Path
#$exportDirectory = $args[1].ToLower();
#if ($exportDirectory.Contains("eng") -and $exportDirectory.Contains("hdmtprogs"))
#{
#	#this is to a I drive path, check if hub path exists in string
#	if (-not $exportDirectory.Contains("abc_sds"))
#	{
#		Write-Host "!!!!! Export TP path is not to abc_sds !!!!!"
#		Write-Host "This TP is required to be exported there instead of $($args[1])"
#		exit (1) 
#	}
#}

# copy usercode folder over to local TP
$localTemp=$args[4]
copy-item -recurse -force .\UserCode $localTemp\

# Create a .gitignore in exported program to make sure it's not commited into repo
# Windows defaults to utf-16 encoding which git will not process
Set-Content -Path $localTemp\.gitignore -Value "*" -Encoding UTF8
cd $localTemp\UserCode

# Method here runs cake in current console to support runner
If(Test-Path env:\GITHUB_ENV) {
    Write-Host "Running in Github runner so will run Cake.Console.exe on command line."
    $proc = Start-Process Cake.Console.exe -ArgumentList "-b -script POST_TORCH.cake" -passthru
    $proc.WaitForExit()
} else {
    $proc = start-process -filepath Post_Torch.cake -passthru
    $proc.WaitForExit()
}
Write-Host "Cake exited with exit code $($proc.ExitCode)"

# Cake returns different exit codes for passing results
If($proc.ExitCode -eq 2 -or $proc.ExitCode -eq 3 -or $proc.ExitCode -eq 0)
{
    Write-Host "Exiting as a pass"
    exit (0)
} else {
    Write-Host "Exiting as a fail"
    Write-Host "Blankie may fail to export the TP - please fix the Cake errors and try again"
    # We need to set a variable to pass to github because Blankie does not exit with failure code from here
    If(Test-Path env:\GITHUB_ENV) {
       Write-Host "cake_post_export_failed=failed" | Out-File -FilePath $Env:GITHUB_ENV -Encoding utf8 -Append
    }
    exit (1)
}
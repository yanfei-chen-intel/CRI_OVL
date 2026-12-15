[CmdletBinding(DefaultParameterSetName = 'PValJson')]
param(
	[Parameter(Mandatory = $true, ParameterSetName = 'PValJson')]
	[string]$PValJson,

	[Parameter(Mandatory = $true, ParameterSetName = 'PValJson')]
	[string]$TestPlanName,

	[Parameter(ParameterSetName = 'PValJson')]
	[ValidateSet('Release', 'Debug')]
	[string]$BuildMode = 'Release',

	[Parameter(Mandatory = $true, ParameterSetName = 'Files')]
	[string]$TplFile,

	[Parameter(Mandatory = $true, ParameterSetName = 'Files')]
	[string]$StplFile,

	[Parameter(Mandatory = $true, ParameterSetName = 'Files')]
	[string]$SocFile,

	[Parameter(Mandatory = $true, ParameterSetName = 'Files')]
	[string]$EnvFile,

	[Parameter(Mandatory = $true, ParameterSetName = 'Files')]
	[string]$TPBase,

	[Parameter(ParameterSetName = 'Files')]
	[string]$PlistFile,

	[Parameter(ParameterSetName = 'PValJson')]
	[string]$TPBaseOverride,

	[Parameter()]
	[string]$TosRoot,

	[Parameter()]
	[switch]$SkipHardwareConfig,

	[Parameter()]
	[int]$TimeoutSeconds = 960,

	[Alias('h')]
	[Parameter(Mandatory = $true, ParameterSetName = 'Help')]
	[switch]$Help
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Show-Usage {
	@"
SetupTesterAndLoadTp.ps1

Usage:
  .\SetupTesterAndLoadTp.ps1 -PValJson <PVal.json> -TestPlanName <name> [-BuildMode Release|Debug] [-TPBaseOverride <path>] [-TosRoot <path>] [-SkipHardwareConfig] [-TimeoutSeconds <seconds>] [-Help]
  .\SetupTesterAndLoadTp.ps1 -TPBase <path> -TplFile <file> -StplFile <file> -SocFile <file> -EnvFile <file> [-PlistFile <file>] [-TosRoot <path>] [-SkipHardwareConfig] [-TimeoutSeconds <seconds>] [-Help]

Parameters:
  -PValJson         PVAL JSON configuration file.
  -TestPlanName     Name of the TestPlan in PVAL JSON.
  -BuildMode        Environment mode: Release or Debug. Default: Release.
  -TPBase           TP base directory used as the first loadtp argument.
  -TPBaseOverride   Override TPBase or TestPlanBasePath from PVAL JSON.
  -TplFile          Full path or PVAL-relative TPL file.
  -StplFile         Full path or PVAL-relative STPL file.
  -PlistFile        Optional full path or PVAL-relative PLIST file.
  -SocFile          Full path or PVAL-relative SOC file.
  -EnvFile          Full path or PVAL-relative environment file.
  -TosRoot          Optional target TOS installation directory.
  -SkipHardwareConfig
					Skip copying TesterHwConfig to OfflineTesterHwConfig.xml.
  -TimeoutSeconds   Timeout for the loadtp command. Default: 960 seconds.
  -h, -Help         Display this usage information.

Examples:
  .\SetupTesterAndLoadTp.ps1 -PValJson .\PVal.template.json -TestPlanName ExampleTestPlan
  .\SetupTesterAndLoadTp.ps1 -TPBase I:\TPBase -TplFile .\test.tpl -StplFile .\test.stpl -SocFile .\test.soc -EnvFile .\test.env -PlistFile .\test.plist
"@ | Write-Host
}

if ($Help) {
	Show-Usage
	return
}

function Get-RegulatedTosRoot {
	$value = Get-ItemPropertyValue -Path 'HKLM:\SOFTWARE\Intel\HdmtTOS' -Name 'TosRootDir' -ErrorAction Stop
	return (Resolve-Path -LiteralPath $value).Path
}

function Resolve-TpFile {
	param(
		[Parameter(Mandatory)][string]$Value,
		[Parameter(Mandatory)][string]$Base
	)

	if ([System.IO.Path]::IsPathRooted($Value)) {
		return [System.IO.Path]::GetFullPath($Value)
	}

	return [System.IO.Path]::GetFullPath((Join-Path $Base $Value))
}

function Get-TpRelativeFile {
	param(
		[Parameter(Mandatory)][string]$FullPath,
		[Parameter(Mandatory)][string]$Base
	)

	$fullPath = [System.IO.Path]::GetFullPath($FullPath)
	$basePath = [System.IO.Path]::GetFullPath($Base).TrimEnd([char[]]@('\', '/')) + [System.IO.Path]::DirectorySeparatorChar
	if ($fullPath.StartsWith($basePath, [System.StringComparison]::OrdinalIgnoreCase)) {
		return $fullPath.Substring($basePath.Length).Replace([System.IO.Path]::DirectorySeparatorChar, '\')
	}

	return [System.IO.Path]::GetFileName($fullPath)
}

function ConvertTo-NativeArgument {
	param([AllowEmptyString()][string]$Argument)

	if ($Argument.Length -gt 0 -and $Argument -notmatch '[\s"]') {
		return $Argument
	}

	$escapedArgument = [regex]::Replace($Argument, '(\\*)"', '$1$1\"')
	$escapedArgument = [regex]::Replace($escapedArgument, '(\\+)$', '$1$1')
	return '"' + $escapedArgument + '"'
}

function Invoke-Native {
	param(
		[Parameter(Mandatory)][string]$Exe,
		[Parameter(Mandatory)][AllowEmptyString()][string[]]$ArgumentList,
		[int]$TimeoutMilliseconds = 60000,
		[switch]$SuppressOutput
	)

	$psi = [System.Diagnostics.ProcessStartInfo]::new()
	$psi.FileName = $Exe
	$psi.UseShellExecute = $false
	$psi.RedirectStandardOutput = $true
	$psi.RedirectStandardError = $true
	$psi.CreateNoWindow = $true
	$psi.Arguments = (($ArgumentList | ForEach-Object { ConvertTo-NativeArgument -Argument $_ }) -join ' ')

	$process = [System.Diagnostics.Process]::new()
	$process.StartInfo = $psi
	[void]$process.Start()
	$stdoutTask = $process.StandardOutput.ReadToEndAsync()
	$stderrTask = $process.StandardError.ReadToEndAsync()

	if (-not $process.WaitForExit($TimeoutMilliseconds)) {
		$process.Kill()
		throw "Command timed out after $TimeoutMilliseconds ms: $Exe $($ArgumentList -join ' ')"
	}

	$stdout = $stdoutTask.GetAwaiter().GetResult()
	$stderr = $stderrTask.GetAwaiter().GetResult()
	$output = (@($stdout, $stderr) | Where-Object { $_ }) -join [Environment]::NewLine
	if (-not $SuppressOutput -and $output) {
		Write-Host $output
	}

	[pscustomobject]@{
		ExitCode = $process.ExitCode
		Output = $output
	}
}

function Get-TosStatus {
	param([string]$Root)
	$singleScript = Join-Path $Root 'Runtime\Release\SingleScriptCmd.exe'
	if (-not (Test-Path -LiteralPath $singleScript)) {
		throw "SingleScriptCmd.exe was not found under $Root"
	}
	$result = Invoke-Native -Exe $singleScript -ArgumentList @('getTosStatus') -TimeoutMilliseconds 30000
	if ($result.Output -match 'TOS Not Running|no endpoint listening') { return 'NotRunning' }
	if ($result.Output -match 'Current TOS path:') { return 'Online' }
	if ($result.Output -match 'Processing command TOS_STATUS was unsuccessful') { return 'Unknown' }
	if ($result.Output -match 'offline') { return 'Offline' }
	return 'Unknown'
}

function Wait-TosStatus {
	param([string]$Root, [string[]]$ExpectedStatus, [int]$TimeoutMilliseconds = 30000)
	$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
	do {
		$status = Get-TosStatus -Root $Root
		if ($status -in $ExpectedStatus) { return $status }
		Start-Sleep -Milliseconds 500
	} while ($stopwatch.ElapsedMilliseconds -lt $TimeoutMilliseconds)
	return $status
}

function Get-TpLoadStatus {
	param([string]$Root)
	$singleScript = Join-Path $Root 'Runtime\Release\SingleScriptCmd.exe'
	$result = Invoke-Native -Exe $singleScript -ArgumentList @('istploaded') -TimeoutMilliseconds 10000
	$text = $result.Output.ToLowerInvariant()
	if ($text -match 'no tp loaded') { return 'Unloaded' }
	if ($text -match 'test program is loading') { return 'Loading' }
	if ($text -match 'tp loaded') { return 'Loaded' }
	return 'Unknown'
}

function Wait-TpLoadStatus {
	param([string]$Root, [string[]]$ExpectedStatus, [int]$TimeoutMilliseconds)
	$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
	do {
		$status = Get-TpLoadStatus -Root $Root
		if ($status -in $ExpectedStatus) { return $status }
		Start-Sleep -Milliseconds 100
	} while ($stopwatch.ElapsedMilliseconds -lt $TimeoutMilliseconds)
	return $status
}

# Resolve test-plan files from PVAL.JSON or use explicit files.
$hardwareConfig = $null
if ($PSCmdlet.ParameterSetName -eq 'PValJson') {
	if (-not (Test-Path -LiteralPath $PValJson -PathType Leaf)) {
		throw "PVAL.JSON not found: $PValJson"
	}

	$json = Get-Content -LiteralPath $PValJson -Raw | ConvertFrom-Json
	$plan = @($json.TestPlan | Where-Object { $_.TestPlanName -eq $TestPlanName })
	if ($plan.Count -ne 1) {
		throw "Expected one TestPlanName '$TestPlanName', found $($plan.Count) in $PValJson"
	}
	$plan = $plan[0]

	$tpBaseValue = if ($TPBaseOverride) {
		$TPBaseOverride
	} elseif ($plan.TPBase) {
		$plan.TPBase
	} elseif ($plan.TestPlanBasePath) {
		$plan.TestPlanBasePath
	} elseif ($json.TPBase) {
		$json.TPBase
	} else {
		$json.TestPlanBasePath
	}
	if ([string]::IsNullOrWhiteSpace($tpBaseValue)) {
		throw "TPBase or TestPlanBasePath is required in $PValJson"
	}

	$basePath = if ([System.IO.Path]::IsPathRooted($tpBaseValue)) {
		$tpBaseValue
	} else {
		Join-Path (Split-Path -Parent (Resolve-Path -LiteralPath $PValJson)) $tpBaseValue
	}
	$basePath = [System.IO.Path]::GetFullPath($basePath)
	$TPBase = $basePath

	$tplValue = if ($plan.TplFile) { $plan.TplFile } else { $json.CommonTplFile }
	$stplValue = if ($plan.StplFile) { $plan.StplFile } else { $json.CommonStplFile }
	$plistValue = if ($plan.PlistFile) { $plan.PlistFile } else { $json.CommonPlistFile }
	$socValue = if ($plan.SocFile) { $plan.SocFile } else { $json.CommonSocFile }

	$TplFile = [System.IO.Path]::GetFullPath((Join-Path $basePath $tplValue))
	$StplFile = [System.IO.Path]::GetFullPath((Join-Path $basePath $stplValue))
	$SocFile = [System.IO.Path]::GetFullPath((Join-Path $basePath $socValue))
	$PlistFile = if ($plistValue) { [System.IO.Path]::GetFullPath((Join-Path $basePath $plistValue)) } else { $null }

	if ($plan.EnvFiles.EnvFile) {
		$envValue = $plan.EnvFiles.EnvFile
	} elseif ($BuildMode -eq 'Debug' -and $plan.EnvFiles.Debug) {
		$envValue = $plan.EnvFiles.Debug
	} else {
		$envValue = $plan.EnvFiles.Release
	}
	$EnvFile = [System.IO.Path]::GetFullPath((Join-Path $basePath $envValue))

	# TP load arguments: TPBase followed by TP-relative file names.
	$TplLoadValue = $tplValue
	$StplLoadValue = $stplValue
	$PlistLoadValue = $plistValue
	$SocLoadValue = $socValue
	$EnvLoadValue = $envValue

	$hwValue = if ($plan.TesterHwConfig) { $plan.TesterHwConfig } else { $json.CommonTesterHwConfig }
	if ($hwValue) { $hardwareConfig = [System.IO.Path]::GetFullPath((Join-Path $basePath $hwValue)) }
} else {
	$TPBase = [System.IO.Path]::GetFullPath((Resolve-Path -LiteralPath $TPBase).Path)
	$TplFile = Resolve-TpFile -Value $TplFile -Base $TPBase
	$StplFile = Resolve-TpFile -Value $StplFile -Base $TPBase
	$SocFile = Resolve-TpFile -Value $SocFile -Base $TPBase
	$EnvFile = Resolve-TpFile -Value $EnvFile -Base $TPBase
	if ($PlistFile) { $PlistFile = Resolve-TpFile -Value $PlistFile -Base $TPBase }

	$TplLoadValue = Get-TpRelativeFile -FullPath $TplFile -Base $TPBase
	$StplLoadValue = Get-TpRelativeFile -FullPath $StplFile -Base $TPBase
	$PlistLoadValue = if ($PlistFile) { Get-TpRelativeFile -FullPath $PlistFile -Base $TPBase } else { $null }
	$SocLoadValue = Get-TpRelativeFile -FullPath $SocFile -Base $TPBase
	$EnvLoadValue = Get-TpRelativeFile -FullPath $EnvFile -Base $TPBase
}

if (-not $TplLoadValue) { $TplLoadValue = [System.IO.Path]::GetFileName($TplFile) }
if (-not $StplLoadValue) { $StplLoadValue = [System.IO.Path]::GetFileName($StplFile) }
if (-not $PlistLoadValue -and $PlistFile) { $PlistLoadValue = [System.IO.Path]::GetFileName($PlistFile) }
if (-not $SocLoadValue) { $SocLoadValue = [System.IO.Path]::GetFileName($SocFile) }
if (-not $EnvLoadValue) { $EnvLoadValue = [System.IO.Path]::GetFileName($EnvFile) }

if ([string]::IsNullOrWhiteSpace($TPBase)) {
	throw 'TPBase is required.'
}
$TPBase = [System.IO.Path]::GetFullPath($TPBase)
if (-not (Test-Path -LiteralPath $TPBase -PathType Container)) {
	throw "TPBase directory not found: $TPBase"
}

$requiredFiles = [ordered]@{
	'TPL' = $TplFile
	'STPL' = $StplFile
	'SOC' = $SocFile
	'ENV' = $EnvFile
}
foreach ($fileType in $requiredFiles.Keys) {
	$filePath = $requiredFiles[$fileType]
	if (-not (Test-Path -LiteralPath $filePath -PathType Leaf)) {
		throw "$fileType file not found: $filePath"
	}
	Write-Host "Found $fileType`: $filePath"
}
if ($PlistFile) {
	if (-not (Test-Path -LiteralPath $PlistFile -PathType Leaf)) {
		throw "PLIST file not found: $PlistFile"
	}
	Write-Host "Found PLIST: $PlistFile"
}

if (-not ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) {
	Write-Warning 'This script is not running as Administrator. TOS may prompt for elevated permissions.'
}

$currentRoot = Get-RegulatedTosRoot
$targetRoot = if ($TosRoot) { (Resolve-Path -LiteralPath $TosRoot).Path } else { $currentRoot }
$currentTosControl = Join-Path $currentRoot 'Runtime\Release\HdmtSupervisorService\hdmttosctrl.exe'

$envText = Get-Content -LiteralPath $EnvFile -ErrorAction Stop
$tosVersion = $null
foreach ($envLine in $envText) {
	if ($envLine -match '(?i)\bTP_TOS\b[^=]*=\s*"?([^";\s]+)') {
		$tosVersion = $Matches[1]
		break
	}
}
if ($tosVersion) {
	Write-Host "TOS version in env file TP_TOS: $tosVersion"
	if ($targetRoot -notmatch [regex]::Escape($tosVersion)) {
		throw "TOS version does not match env file TP_TOS. Env: $tosVersion; target TOS: $targetRoot"
	}
	Write-Host 'Target TOS version matches env file TP_TOS version.'
} else {
	Write-Host 'No TP_TOS version found in ENV file, skipping TOS version check.'
}

# SetupHardwareConfig: mirror PVAL's OfflineTesterHwConfig.xml update.
if (-not $SkipHardwareConfig -and $hardwareConfig) {
	$offlineConfig = $null
	foreach ($drive in @('D:', 'C:')) {
		$candidate = Join-Path "$drive\HDMT3" 'HdmtInputFiles\OfflineTesterHwConfig.xml'
		if (Test-Path -LiteralPath (Split-Path -Parent $candidate)) {
			$offlineConfig = $candidate
			break
		}
	}
	if (-not $offlineConfig) {
		$offlineConfig = Join-Path $env:SystemDrive 'HDMT3\HdmtInputFiles\OfflineTesterHwConfig.xml'
		New-Item -ItemType Directory -Path (Split-Path -Parent $offlineConfig) -Force | Out-Null
	}
	Write-Host "Copying hardware config: $hardwareConfig -> $offlineConfig"
	Copy-Item -LiteralPath $hardwareConfig -Destination $offlineConfig -Force
}

# Switch TOS if requested.
if ($targetRoot -ine $currentRoot) {
	if (-not (Test-Path -LiteralPath $currentTosControl -PathType Leaf)) {
		throw "HdmtTosCtrl.exe not found: $currentTosControl"
	}
	Write-Host "Switching TOS: $currentRoot -> $targetRoot"
	$switch = Invoke-Native -Exe $currentTosControl -ArgumentList @('switchtos', $targetRoot) -TimeoutMilliseconds 300000
	if ($switch.ExitCode -ne 0) { throw "switchtos failed with exit code $($switch.ExitCode)" }
	$currentRoot = $targetRoot
}

# Start TOS when it is offline or not running.
$status = Get-TosStatus -Root $currentRoot
if ($status -in @('Offline', 'NotRunning', 'Unknown')) {
	$targetTosControl = Join-Path $currentRoot 'Runtime\Release\HdmtSupervisorService\hdmttosctrl.exe'
	Write-Host "Starting TOS from $currentRoot (status: $status)..."
	$start = Invoke-Native -Exe $targetTosControl -ArgumentList @('startTos') -TimeoutMilliseconds 300000
	if ($start.ExitCode -ne 0) { throw "startTos failed with exit code $($start.ExitCode)" }
	$status = Wait-TosStatus -Root $currentRoot -ExpectedStatus @('Online') -TimeoutMilliseconds 30000
}
if ($status -ne 'Online') {
	throw "TOS failed to reach Online status. Current status: $status"
}

# Unload an existing TP before loading.
$tpStatus = Get-TpLoadStatus -Root $currentRoot
if ($tpStatus -eq 'Loaded') {
	Write-Host 'Another TP is loaded. Unloading it...'
	$unload = Invoke-Native -Exe (Join-Path $currentRoot 'Runtime\Release\SingleScriptCmd.exe') -ArgumentList @('unloadtp') -TimeoutMilliseconds 60000
	if ($unload.ExitCode -ne 0) { throw "unloadtp failed with exit code $($unload.ExitCode)" }
	$tpStatus = Wait-TpLoadStatus -Root $currentRoot -ExpectedStatus @('Unloaded') -TimeoutMilliseconds 15000
}

# Exact TP load format:
# loadtp <TPBase> <Tpl> <Stpl> <Plist> <Soc> <Env>
$loadArgs = [System.Collections.Generic.List[string]]::new()
[void]$loadArgs.Add('loadtp')
[void]$loadArgs.Add($TPBase)
[void]$loadArgs.Add($TplLoadValue)
[void]$loadArgs.Add($StplLoadValue)
[void]$loadArgs.Add($(if ($PlistLoadValue) { $PlistLoadValue } else { '' }))
[void]$loadArgs.Add($SocLoadValue)
[void]$loadArgs.Add($EnvLoadValue)

Write-Host 'Loading test program...'
$singleScript = Join-Path $currentRoot 'Runtime\Release\SingleScriptCmd.exe'
$load = Invoke-Native -Exe $singleScript -ArgumentList $loadArgs -TimeoutMilliseconds ($TimeoutSeconds * 1000)
if ($load.ExitCode -ne 0) { throw "loadtp failed with exit code $($load.ExitCode)" }
if ($load.Output -match 'Exception rethrown at') { throw "loadtp reported an exception:`n$($load.Output)" }

$loadStatus = Wait-TpLoadStatus -Root $currentRoot -ExpectedStatus @('Loaded') -TimeoutMilliseconds 30000
if ($loadStatus -ne 'Loaded') {
	throw "Test program did not reach Loaded status. Final status: $loadStatus"
}

Write-Host 'Initializing test program...'
$init = Invoke-Native -Exe $singleScript -ArgumentList @('init') -TimeoutMilliseconds ($TimeoutSeconds * 1000)
if ($init.ExitCode -ne 0) {
	throw "init failed with exit code $($init.ExitCode)`n$($init.Output)"
}
if ($init.Output -match '(?i)INIT (?:did not pass|fail(?:ed)?|failure)|init failed|exception rethrown') {
	throw "init failed:`n$($init.Output)"
}
if ($init.Output -and $init.Output -notmatch '(?i)INIT success') {
	throw "init did not report INIT success:`n$($init.Output)"
}
Write-Host 'Test program initialized successfully.'

Write-Host 'Setting lot-start data log destination...'
$setInstanceParam = Invoke-Native -Exe $singleScript -ArgumentList @(
	'setInstanceParam',
	'TPI_BASE::CTRL_X_ITUFF_K_LOTSTARTFLOW_X_X_X_X_START_DATALOG',
	'StreamDestination',
	'OUTPUT_TO_FILE'
) -TimeoutMilliseconds 60000
if ($setInstanceParam.ExitCode -ne 0) {
	throw "setInstanceParam failed with exit code $($setInstanceParam.ExitCode)`n$($setInstanceParam.Output)"
}

Write-Host 'Starting lot...'
$startLot = Invoke-Native -Exe $singleScript -ArgumentList @('startLot') -TimeoutMilliseconds 60000
if ($startLot.ExitCode -ne 0) {
	throw "startLot failed with exit code $($startLot.ExitCode)`n$($startLot.Output)"
}
Write-Host 'Lot started successfully.'

Write-Host 'Setup and TP load completed successfully.'
Write-Host "TOS: $currentRoot"
Write-Host "TPBase: $TPBase"
Write-Host "TPL: $TplLoadValue"
Write-Host "STPL: $StplLoadValue"
if ($PlistLoadValue) { Write-Host "PLIST: $PlistLoadValue" }
Write-Host "SOC: $SocLoadValue"
Write-Host "ENV: $EnvLoadValue"

Write-Host "TPL: $TplFile"
Write-Host "STPL: $StplFile"
if ($PlistFile) { Write-Host "PLIST: $PlistFile" }
Write-Host "SOC: $SocFile"
Write-Host "ENV: $EnvFile"

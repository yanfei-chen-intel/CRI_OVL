# Get current installed versions

if(Test-Path "C:\Program Files (x86)\Cake\Cake.Host.exe") {
	$installedcakeversion = (Get-Item "C:\Program Files (x86)\Cake\Cake.Host.exe").VersionInfo.FileVersion
} else { $installedcakeversion = "missing"}

if(Test-Path "C:\Program Files (x86)\Blankie\blankie.exe") {
	$installedblankieversion = (Get-Item "C:\Program Files (x86)\Blankie\blankie.exe").VersionInfo.FileVersion
} else { $installedblankieversion = "missing"}

# Define msi to get
$cakemsi = "C:\temp\Cake.msi"
$blankiemsi = "C:\temp\Blankie.msi"
$files = @(
    @{
        Uri = "http://blankie.intel.com/installer/Blankie.msi"
        OutFile = $blankiemsi
    },
    @{
        Uri = "http://cake.intel.com/installer/Cake.msi"
        OutFile = $cakemsi
    }
)

# Clean up prior attempts
if (test-path $cakemsi) {
Remove-Item $cakemsi
}
if (test-path $blankiemsi) {
Remove-Item $blankiemsi
}

# Download all the files
$ProgressPreference = 'SilentlyContinue'
$jobs = @()

foreach ($file in $files) {
    $jobs += Start-ThreadJob -Name $file.OutFile -ScriptBlock {
        $params = $using:file
        Invoke-WebRequest @params -UseBasicParsing 
    }
}

Write-Host "Downloads started..."
Wait-Job -Job $jobs -Timeout 10

foreach ($job in $jobs) {
    Receive-Job -Job $job
	Stop-Job -Job $job
}

# Check the msi versions to see if they need to be installed
function Get-MsiDatabaseVersion {
    param (
        [string] $fn
    )

    try {
        $FullPath = (Resolve-Path $fn).Path
        $windowsInstaller = New-Object -com WindowsInstaller.Installer

        $database = $windowsInstaller.GetType().InvokeMember(
                "OpenDatabase", "InvokeMethod", $Null, 
                $windowsInstaller, @($FullPath, 0)
            )

        $q = "SELECT Value FROM Property WHERE Property = 'ProductVersion'"
        $View = $database.GetType().InvokeMember(
                "OpenView", "InvokeMethod", $Null, $database, ($q)
            )

        $View.GetType().InvokeMember("Execute", "InvokeMethod", $Null, $View, $Null)

        $record = $View.GetType().InvokeMember(
                "Fetch", "InvokeMethod", $Null, $View, $Null
            )

        $productVersion = $record.GetType().InvokeMember(
                "StringData", "GetProperty", $Null, $record, 1
            )

        $View.GetType().InvokeMember("Close", "InvokeMethod", $Null, $View, $Null)
		[System.Runtime.Interopservices.Marshal]::ReleaseComObject($View)  | Out-Null
		[System.Runtime.Interopservices.Marshal]::ReleaseComObject($database)  | Out-Null
		[System.Runtime.Interopservices.Marshal]::ReleaseComObject($windowsInstaller)  | Out-Null

        return $productVersion

    } catch {
        Write-Warning( -join("Failed to get MSI file version for", $fn, "the error was:",$_))
    }
}

# Below checks each file serially shoudl make a for loop

$cakemsiversion = Get-MsiDatabaseVersion $cakemsi
$blankiemsiversion = Get-MsiDatabaseVersion $blankiemsi

$cakemsiversion = ([system.String]::Join(" ", $cakemsiversion)).trim()
$blankiemsiversion = ([system.String]::Join(" ", $blankiemsiversion)).trim()

Write-Output "Installed Cake version is:" $installedcakeversion
Write-Output "Latest Cake version is:" $cakemsiversion
Write-Output "Installed Blankie version is:" $installedblankieversion
Write-Output "Latest Blankie version is:" $blankiemsiversion

if($cakemsiversion -contains $installedcakeversion){
	Write-Output "Cake Versions are the same no need for install."
} elseif ($cakemsiversion -eq $null) {
	Write-Output "Cake Versions undetermined, probably failed to download the msi."
} else {
	Write-Output "Mismatch in Cake versions detected, will run Cake install."
}

if($blankiemsiversion -contains $installedblankieversion){
	Write-Output "Blankie Versions are the same no need for install."
} elseif ($blankiemsiversion -eq $null) {
	Write-Output "Blankie Versions undetermined, probably failed to download the msi."
} else {
	Write-Output "Mismatch in blankie versions detected, will run Blankie install."
}

if($cakemsiversion -notcontains $installedcakeversion -or $blankiemsiversion -notcontains $installedblankieversion){
    Start-Process -FilePath .\runner\ToolsUpgrade.bat -Wait -passthru -NoNewWindow
}

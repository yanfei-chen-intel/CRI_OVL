param (
    [Parameter(Mandatory=$true)]
    [string]$path
    
)
$subdirectories = Get-ChildItem -Path $path -Directory
foreach ($subdirectory in $subdirectories) {
	$subfolder_path = $subdirectory.FullName
    Remove-Item -Path $subfolder_path -Recurse -Force
	Write-Output "Delete folder: $subfolder_path"
}
   
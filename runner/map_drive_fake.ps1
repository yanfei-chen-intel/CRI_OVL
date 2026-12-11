#$Dir_path = "C:\WorkTP\credential"
#$User = Get-Content $Dir_path\User
#$Pass = Get-Content $Dir_path\Password | ConvertTo-SecureString
#$Credential = New-Object -TypeName System.Management.Automation.PSCredential -ArgumentList $User, $Pass

if (Test-Path "I:") {
	Write-Host 'The I: drive is already mapped.'
	net use I: /delete  /y
	New-PSDrive -Name "I" -Root "\\liut3-iLOR3.amr.corp.intel.com\workarea" -Persist -PSProvider "FileSystem"  -Scope Global}
else {
      Write-Host 'The I: drive is not mapped.'
  New-PSDrive -Name "I" -Root "\\liut3-iLOR3.amr.corp.intel.com\workarea" -Persist -PSProvider "FileSystem"  -Scope Global}

Get-PSDrive


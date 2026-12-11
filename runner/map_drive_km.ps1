if (Test-Path "I:") {
	Write-Host 'The I: drive is already mapped.'
	net use I: /delete  /y
}
else {
	Write-Host 'The I: drive is not mapped.'
}

try {
	$Dir_path = "C:\WorkTP\credential"
	$User = Get-Content $Dir_path\User
	$Pass = Get-Content $Dir_path\Password | ConvertTo-SecureString
	$Credential = New-Object -TypeName System.Management.Automation.PSCredential -ArgumentList $User, $Pass
	New-PSDrive -Name "I" -Root "\\s33file1.kssm.intel.com\sdx" -Persist -PSProvider "FileSystem" -Credential $Credential -Scope Global
}
catch {
	New-PSDrive -Name "I" -Root "\\s33file1.kssm.intel.com\sdx" -Persist -PSProvider "FileSystem" -Scope Global
}

Get-PSDrive
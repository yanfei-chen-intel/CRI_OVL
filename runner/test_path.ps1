# Simple script to detect signal files for skipping portions of runner actions

$user = $Args[0]
$ref = $Args[1]

if ($user -eq $null -or $ref -eq $null) {
    Return $False
}

$ref = $ref.replace('/', '*')

if(Test-Path -Path (Join-Path "i:\program\1001\eng\hdmtprogs\" "bmg*" "\testprogram\" $user $ref*) -PathType leaf) {
    Resolve-Path -Path (Join-Path "i:\program\1001\eng\hdmtprogs\" "bmg*" "\testprogram\" $user $ref*) | Foreach-Object {if(Test-Path $_ -PathType leaf) {Remove-Item $_}}
    Return $True
} elseif(Test-Path -Path (Join-Path "i:\program\1001\eng\hdmtprogs\" "bmg*" "\testprogram\github-runner" $user $ref*) -PathType leaf) {
    Resolve-Path -Path (Join-Path "i:\program\1001\eng\hdmtprogs\" "bmg*" "\testprogram\github-runner" $user $ref*) | Foreach-Object {if(Test-Path $_ -PathType leaf) {Remove-Item $_}}
    Return $True
} else {
    Return $False
}

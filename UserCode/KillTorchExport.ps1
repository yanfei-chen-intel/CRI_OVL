# File to reside in Usercode Folder
# CakeBaseFileStandard 1.0

Add-Type -AssemblyName PresentationCore,PresentationFramework
[System.Windows.MessageBox]::Show('Torch Export is disabled. Please use blankie tool')

#Get-ChildItem * -Include *.tpl -Recurse | Remove-Item -force
#Get-ChildItem * -Include *.stpl -Recurse | Remove-Item -force
#Get-ChildItem * -Include *.env -Recurse | Remove-Item -force
#Get-ChildItem * -Include *.soc -Recurse | Remove-Item -force
Throw "Torch Export is disabled. Please use blankie tool"
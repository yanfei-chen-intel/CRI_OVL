@Powershell (New-Object System.Net.WebClient).DownloadFile('http://cake.intel.com/installer/Cake.msi', 'C:\temp\Cake.msi')
@Powershell (New-Object System.Net.WebClient).DownloadFile('http://blankie.intel.com/installer/Blankie.msi', 'C:\temp\Blankie.msi')
@msiexec /uninstall {6B9168C7-000C-466F-9161-231615846F3C} REBOOT=ReallySuppress /qr /quiet /passive
@START /WAIT msiexec /i "C:\temp\Cake.msi"  TARGETDIR="C:\Program Files (x86)\Cake" REBOOT=ReallySuppress /qr /quiet /passive

@msiexec /uninstall {1DC694B5-1721-40DB-8AF5-8AEC986E12B3} REBOOT=ReallySuppress /qr /quiet /passive
@START /WAIT msiexec /i "C:\temp\Blankie.msi"  TARGETDIR="C:\Program Files (x86)\Blankie" REBOOT=ReallySuppress /qr /quiet /passive
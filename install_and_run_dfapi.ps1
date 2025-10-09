New-Service -Name "DFHeliosAPI" `
    -BinaryPathName "C:\inetpub\wwwroot\DF.Helios.API\DF.Helios.HelperAPI.exe" `
    -DisplayName "Datafriends Helios API" `
    -Description "Self-hosted WebAPI for Helios integration" `
    -StartupType Automatic

Start-Service DFHeliosAPI
Stop-Service DFHeliosAPI

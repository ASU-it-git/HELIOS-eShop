New-Service -Name "DFHeliosAPIPROD" `
    -BinaryPathName "C:\inetpub\wwwroot\DF.Helios.API.PROD\DF.Helios.HelperAPI.exe" `
    -DisplayName "Datafriends Helios API PROD" `
    -Description "Self-hosted WebAPI for Helios integration [PROD]" `
    -StartupType Automatic

Start-Service DFHeliosAPI
Stop-Service DFHeliosAPI

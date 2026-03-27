New-Service -Name "DFJHZ" `
    -BinaryPathName "C:\DF\DF.JHZ.Service\DF.Helios.JHZ.Automaton.exe" `
    -DisplayName "Datafriends JHZ Automaton" `
    -Description "Self-hosted Automaton for SP to Helios import of JHZ data" `
    -StartupType Automatic

Start-Service DFJHZ
Stop-Service DFJHZ

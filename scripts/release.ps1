#Requires -Version 7.7
#Requires -PSEdition Core

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

Push-Location "$PSScriptRoot/.."
try {
    & "$PSScriptRoot/build.ps1" -Configuration Release
    docker compose up --detach --build --wait --wait-timeout 60
    Write-Host 'Rally Random Picker: http://localhost:8080'
}
finally { Pop-Location }

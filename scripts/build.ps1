#Requires -Version 7.7
#Requires -PSEdition Core
param([ValidateSet('Debug', 'Release')][string]$Configuration = 'Debug')

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

# global.json is resolved from the current directory.
Push-Location "$PSScriptRoot/.."
try {
    dotnet build -c $Configuration
    dotnet test -c $Configuration --no-build
}
finally { Pop-Location }

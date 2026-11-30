$ErrorActionPreference = 'Stop'

$project = Join-Path $PSScriptRoot 'CityReportServer/src/CityReport.API'

function New-RandomSecret {
    $bytes = New-Object byte[] 48
    [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
    [Convert]::ToBase64String($bytes)
}

function New-RandomPassword {
    $bytes = New-Object byte[] 12
    [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
    'Aa1!' + ([Convert]::ToBase64String($bytes) -replace '\+', 'x' -replace '/', 'y' -replace '=', '')
}

dotnet user-secrets init --project $project | Out-Null
dotnet user-secrets set 'Jwt:Secret' (New-RandomSecret) --project $project
dotnet user-secrets set 'Seed:Admin:Password' (New-RandomPassword) --project $project
dotnet user-secrets set 'Seed:User:Password' (New-RandomPassword) --project $project

Write-Host "Secrets saved. Run 'dotnet user-secrets list --project $project' to read them."

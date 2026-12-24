param(
    [ValidateSet("x64", "ARM64")]
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
[xml]$manifest = Get-Content (Join-Path $repo "Scarlett\Package.appxmanifest")
$version = $manifest.Package.Identity.Version
$runtime = if ($Platform -eq "ARM64") { "win-arm64" } else { "win-x64" }
$output = Join-Path $repo "dist\portable-$Platform"

dotnet publish (Join-Path $repo "Scarlett\Scarlett.csproj") `
    --configuration Release `
    --runtime $runtime `
    --self-contained true `
    --output $output `
    "-p:Portable=true" `
    "-p:Version=$version"

if ($LASTEXITCODE -ne 0) {
    throw "Portable publish failed with exit code $LASTEXITCODE."
}

Write-Host "Portable Scarlett published to $output"

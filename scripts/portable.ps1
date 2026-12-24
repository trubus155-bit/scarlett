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

dotnet build (Join-Path $repo "Scarlett\Scarlett.csproj") `
    --configuration Release `
    --no-restore `
    "-p:Platform=$Platform"

if ($LASTEXITCODE -ne 0) {
    throw "Resource build failed with exit code $LASTEXITCODE."
}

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

$resourceRoot = Join-Path $repo "Scarlett\bin\$Platform\Release\net9.0-windows10.0.26100.0\$runtime"
Get-ChildItem $resourceRoot -Recurse -File -Filter "*.xbf" | ForEach-Object {
    $relative = $_.FullName.Substring($resourceRoot.Length).TrimStart('\')
    $target = Join-Path $output $relative
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
    Copy-Item $_.FullName $target -Force
}
foreach ($resource in @("resources.pri", "Scarlett.pri")) {
    $source = Join-Path $resourceRoot $resource
    if (Test-Path $source) {
        Copy-Item $source (Join-Path $output $resource) -Force
    }
}

Write-Host "Portable Scarlett published to $output"

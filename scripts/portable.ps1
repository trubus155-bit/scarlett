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
$staging = Join-Path $repo "dist\portable-$Platform-staging"

dotnet build (Join-Path $repo "Scarlett\Scarlett.csproj") `
    --configuration Release `
    --no-restore `
    "-p:Platform=$Platform"

if ($LASTEXITCODE -ne 0) {
    throw "Resource build failed with exit code $LASTEXITCODE."
}

if (Test-Path -LiteralPath $staging) {
    Remove-Item -LiteralPath $staging -Recurse -Force
}

dotnet publish (Join-Path $repo "Scarlett\Scarlett.csproj") `
    --configuration Release `
    --runtime $runtime `
    --self-contained true `
    --output $staging `
    "-p:Portable=true" `
    "-p:Version=$version"

if ($LASTEXITCODE -ne 0) {
    throw "Portable publish failed with exit code $LASTEXITCODE."
}

$resourceRoot = Join-Path $repo "Scarlett\bin\$Platform\Release\net9.0-windows10.0.26100.0\$runtime"
$publishResourceRoot = Join-Path $repo "Scarlett\bin\Release\net9.0-windows10.0.26100.0\$runtime"
if (!(Test-Path -LiteralPath $resourceRoot)) {
    throw "WinUI resource output not found: $resourceRoot"
}

$xbfFiles = @(Get-ChildItem $resourceRoot -Recurse -File -Filter "*.xbf")
if ($xbfFiles.Count -eq 0) {
    throw "No WinUI XBF resources were produced in $resourceRoot."
}
foreach ($xbf in $xbfFiles) {
    $relative = $xbf.FullName.Substring($resourceRoot.Length).TrimStart('\')
    $target = Join-Path $staging $relative
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $target) | Out-Null
    Copy-Item $xbf.FullName $target -Force
}

$assetSource = Join-Path $resourceRoot "Assets"
if (!(Test-Path -LiteralPath $assetSource)) {
    throw "Portable assets were not produced in $resourceRoot."
}
Copy-Item $assetSource $staging -Recurse -Force

foreach ($resource in @("resources.pri", "Scarlett.pri")) {
    $source = @(
        (Join-Path $resourceRoot $resource),
        (Join-Path $publishResourceRoot $resource)
    ) | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
    if (!$source) {
        throw "Required WinUI resource '$resource' was not produced in $resourceRoot or $publishResourceRoot."
    }
    Copy-Item $source (Join-Path $staging $resource) -Force
}

$symbols = Join-Path $staging "Scarlett.pdb"
if (Test-Path -LiteralPath $symbols) {
    Remove-Item -LiteralPath $symbols -Force
}

if (Test-Path -LiteralPath $output) {
    Remove-Item -LiteralPath $output -Recurse -Force
}
Move-Item -LiteralPath $staging -Destination $output

Write-Host "Portable Scarlett published to $output"

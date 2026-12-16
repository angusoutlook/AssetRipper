$ErrorActionPreference = 'Stop'

$RootDir = $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($RootDir)) {
    $RootDir = (Get-Location).Path
}

$Project = Join-Path $RootDir 'Source\AssetRipper.GUI.Free\AssetRipper.GUI.Free.csproj'
$OutputDir = Join-Path $RootDir 'builds\windows-x64'

$dotnetCommand = 'dotnet'
$localDotnet = Join-Path $RootDir '.dotnet\dotnet.exe'
if (Test-Path -LiteralPath $localDotnet) {
    $dotnetCommand = $localDotnet
}

if (-not (Test-Path -LiteralPath $Project)) {
    throw "Project file not found: $Project"
}

$dotnetVersion = & $dotnetCommand --version
if ($LASTEXITCODE -ne 0) {
    throw "Unable to run dotnet: $dotnetCommand"
}

$majorVersion = ($dotnetVersion -split '\.')[0]
if ($majorVersion -ne '11') {
    throw "Error: .NET 11 SDK is required, current version is $dotnetVersion"
}

Write-Host "Publishing AssetRipper (Windows x64)..."
Write-Host "Output directory: $OutputDir"

$resolvedRoot = [System.IO.Path]::GetFullPath($RootDir).TrimEnd([System.IO.Path]::DirectorySeparatorChar)
$resolvedOutput = [System.IO.Path]::GetFullPath($OutputDir).TrimEnd([System.IO.Path]::DirectorySeparatorChar)
$rootWithSeparator = $resolvedRoot + [System.IO.Path]::DirectorySeparatorChar
if ($resolvedOutput -eq $resolvedRoot -or -not $resolvedOutput.StartsWith($rootWithSeparator, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to remove invalid output directory: $OutputDir"
}

if (Test-Path -LiteralPath $OutputDir) {
    Remove-Item -LiteralPath $OutputDir -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

& $dotnetCommand publish $Project -c Release -r win-x64 -o $OutputDir
if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code: $LASTEXITCODE"
}

Write-Host "Publish completed: $OutputDir"

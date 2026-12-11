[CmdletBinding()]
param(
    [string]$GameDir,
    [switch]$NoInstall,
    [string[]]$Mod,
    [switch]$PassThru,
    [switch]$InstallOnly
)

& (Join-Path $PSScriptRoot 'tools/build/Build-Mods.ps1') @PSBoundParameters

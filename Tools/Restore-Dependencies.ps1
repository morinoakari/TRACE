param()
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
if (Test-Path -LiteralPath (Join-Path $projectRoot 'Temp/UnityLockfile')) {
    throw 'Close Unity for this checkout before restoring packages.'
}
$unityVersion = Get-Content -LiteralPath (Join-Path $projectRoot 'ProjectSettings/ProjectVersion.txt') -Raw
if ($unityVersion -notmatch 'm_EditorVersion: 2022\.3\.22f1') { throw 'Unexpected Unity version.' }
$lock = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'dependencies.lock.json') -Raw | ConvertFrom-Json
$downloads = Join-Path $PSScriptRoot '.downloads'
New-Item -ItemType Directory -Path $downloads -Force | Out-Null
foreach ($package in $lock.packages) {
    $destination = Join-Path $projectRoot ('Packages/' + $package.name)
    if (Test-Path -LiteralPath $destination) {
        $installed = Get-Content -LiteralPath (Join-Path $destination 'package.json') -Raw | ConvertFrom-Json
        if ($installed.version -ne $package.version) { throw "Different version found: $($package.name). No files overwritten." }
        Write-Output "$($package.name) $($package.version): already installed"
        continue
    }
    $archive = Join-Path $downloads ($package.name + '-' + $package.version + '.zip')
    if (!(Test-Path -LiteralPath $archive)) { Invoke-WebRequest -Uri $package.url -OutFile $archive -UseBasicParsing }
    if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant() -ne $package.sha256) {
        throw "Checksum mismatch for $($package.name); archive retained for inspection, nothing installed."
    }
    Expand-Archive -LiteralPath $archive -DestinationPath $destination
    $installed = Get-Content -LiteralPath (Join-Path $destination 'package.json') -Raw | ConvertFrom-Json
    if ($installed.name -ne $package.name -or $installed.version -ne $package.version) { throw 'Package identity mismatch.' }
    Write-Output "$($package.name) $($package.version): restored from official release, SHA-256 verified"
}
Write-Output 'Open this checkout with Unity 2022.3.22f1. Unity Package Manager restores the pinned registry dependencies.'

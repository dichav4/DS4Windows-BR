<#
.SYNOPSIS
DS4Windows BR: builds the portable release ZIP for GitHub Releases.

.DESCRIPTION
PowerShell version of utils/post-build.py (no Python needed). Publishes a
self-contained x64 build, checks the offline payloads, writes the VIIPER
checksum, moves satellite resources under Lang\, writes the release marker and
the managed-file manifest, then zips it as DS4Windows-BR-x64.zip with the
portable additions (viiper.exe alias, its checksum, DS4Windows.portable) and
writes SHA256SUMS.txt next to it. Upload both to the GitHub release.

.EXAMPLE
powershell -ExecutionPolicy Bypass -File utils\make-release.ps1 -Version 5.1.0
#>
param(
    [Parameter(Mandatory = $true)][string]$Version,
    [string]$OutputRoot
)
$ErrorActionPreference = "Stop"
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "Version must look like 5.1.0" }

# (Windows PowerShell 5.1 has no $PSScriptRoot inside param defaults.)
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = (Resolve-Path (Join-Path $scriptDir "..")).Path
if (-not $OutputRoot) { $OutputRoot = Join-Path $repoRoot "release" }
$OutputRoot = [IO.Path]::GetFullPath($OutputRoot)
$publishPath = Join-Path $OutputRoot "publish"
$packageDir = Join-Path $OutputRoot "DS4Windows"
# Fixed name: the README links releases/latest/download/DS4Windows-BR-x64.zip.
$zipPath = Join-Path $OutputRoot "DS4Windows-BR-x64.zip"
$sumsPath = Join-Path $OutputRoot "SHA256SUMS.txt"
foreach ($old in @($publishPath, $packageDir, $zipPath, $sumsPath)) {
    if (Test-Path -LiteralPath $old) { Remove-Item -LiteralPath $old -Recurse -Force }
}

# 1) Self-contained publish (same flags as installer/build-installer.ps1).
& dotnet publish (Join-Path $repoRoot "DS4Windows\DS4WinWPF.csproj") `
    -c Release -p:Platform=x64 -r win-x64 --self-contained true `
    -p:AssemblyVersion="$Version.0" -p:FileVersion="$Version.0" `
    -p:Version=$Version -p:InformationalVersion=$Version `
    -o $publishPath
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed." }

# 2) Offline payloads must all be there.
$required = @(
    "DS4Windows.exe", "BouncyCastle.Cryptography.dll",
    "Resources\BouncyCastle.NOTICE.txt", "Resources\DsxTriggerEffects.NOTICE.txt",
    "xbox-one-authorized-persona.json", "extras\XBOX-ONE-PERSONA-NOTICE.md",
    "coreclr.dll", "hostfxr.dll", "extras\install-viiper-backend.ps1",
    "extras\VIIPER-0.1.9-rc4.6.6-x64.exe", "extras\VIIPER-0.1.9-rc4.6.6-LICENSES.txt",
    "extras\VIIPER-0.1.9-rc4.6.6-PROVENANCE.txt", "extras\VIIPER-0.1.9-rc4.6.6-BUILD-NOTES.txt",
    "extras\LICENSE.txt", "extras\VIIPER-SYSTRAY-NOTICE.md", "extras\VIIPER-SYSTRAY-LICENSE.txt",
    "extras\VIIPER-WDL-NOTICE.txt", "extras\USBip-0.9.7.7-x64.exe",
    "extras\HidHide_1.5.230_x64.exe", "extras\FakerInput_0.1.0_x64.msi"
)
$missing = $required | Where-Object { -not (Test-Path -LiteralPath (Join-Path $publishPath $_) -PathType Leaf) }
if ($missing) { throw "Missing from the package: $($missing -join ', ')" }

# 3) VIIPER checksum sidecar, bound to this exact copy.
$viiperName = "VIIPER-0.1.9-rc4.6.6-x64.exe"
$viiperPath = Join-Path $publishPath "extras\$viiperName"
$viiperHash = (Get-FileHash -LiteralPath $viiperPath -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText("$viiperPath.sha256", "$viiperHash *$viiperName`n", [Text.Encoding]::ASCII)

# 4) Satellite resource folders go under Lang\<culture>.
$cultures = Get-ChildItem -LiteralPath $publishPath -Directory |
    Where-Object { Get-ChildItem -LiteralPath $_.FullName -Filter *.resources.dll -File }
foreach ($dir in $cultures) {
    if ($dir.Name -notmatch '^[A-Za-z0-9]+(-[A-Za-z0-9]+)*$') { throw "Invalid culture folder: $($dir.Name)" }
    $dest = Join-Path $publishPath "Lang\$($dir.Name)"
    if (Test-Path -LiteralPath $dest) { throw "Already exists: $dest" }
    New-Item -ItemType Directory -Force (Split-Path $dest) | Out-Null
    Move-Item -LiteralPath $dir.FullName -Destination $dest
}

# 5) Release marker and the list of files this package owns.
$utf8 = New-Object Text.UTF8Encoding($false)
[IO.File]::WriteAllText((Join-Path $publishPath "DS4Windows.release"), "$Version`n", $utf8)
$manifestName = ".ds4windows-managed-files.txt"
$prefix = $publishPath.TrimEnd('\') + '\'
$files = Get-ChildItem -LiteralPath $publishPath -Recurse -File -Force |
    Where-Object { $_.Name -ne $manifestName } |
    ForEach-Object { $_.FullName.Substring($prefix.Length).Replace('\', '/') } |
    Sort-Object -CaseSensitive
[IO.File]::WriteAllText((Join-Path $publishPath $manifestName), (($files -join "`n") + "`n"), $utf8)

# 6) Package folder + portable ZIP.
Move-Item -LiteralPath $publishPath -Destination $packageDir
$portableExtra = @("viiper.exe", "viiper.exe.sha256", "DS4Windows.portable")
$portableManifest = ((@($files) + $portableExtra | Sort-Object -CaseSensitive) -join "`n") + "`n"
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$zip = [IO.Compression.ZipFile]::Open($zipPath, [IO.Compression.ZipArchiveMode]::Create)
try {
    $level = [IO.Compression.CompressionLevel]::Optimal
    foreach ($rel in $files) {
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,
            (Join-Path $packageDir $rel.Replace('/', '\')), "DS4Windows/$rel", $level) | Out-Null
    }
    $addText = {
        param($name, $text)
        $entry = $zip.CreateEntry("DS4Windows/$name", $level)
        $writer = New-Object IO.StreamWriter($entry.Open(), $utf8)
        $writer.Write($text); $writer.Dispose()
    }
    & $addText $manifestName $portableManifest
    [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,
        (Join-Path $packageDir "extras\$viiperName"), "DS4Windows/viiper.exe", $level) | Out-Null
    & $addText "viiper.exe.sha256" "$viiperHash *viiper.exe`n"
    & $addText "DS4Windows.portable" "DS4Windows portable package v1`n"
}
finally { $zip.Dispose() }

$zipHash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
[IO.File]::WriteAllText($sumsPath, "$zipHash  DS4Windows-BR-x64.zip`n", [Text.Encoding]::ASCII)

$size = [math]::Round((Get-Item -LiteralPath $zipPath).Length / 1MB, 1)
Write-Host "Pronto: $zipPath ($size MB, $($files.Count) arquivos)"

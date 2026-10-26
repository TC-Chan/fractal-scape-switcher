[CmdletBinding()]
param([string]$OutputDirectory, [switch]$SkipOnlineAudit)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (!$OutputDirectory) { $OutputDirectory = Join-Path $repo ('publish\package-' + [guid]::NewGuid().ToString('N')) }
$OutputDirectory = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $OutputDirectory) { throw 'Use a new output directory to avoid mixing package versions.' }
$packageRoot = Join-Path $OutputDirectory 'FractalAudioSwitcher-Windows-x64'
$appDirectory = Join-Path $packageRoot 'app'
New-Item -ItemType Directory -Path $appDirectory -Force | Out-Null
$project = Join-Path $repo 'src\FractalAudioSwitcher\FractalAudioSwitcher.csproj'
$publishArguments = @('publish', $project, '-c', 'Release', '-r', 'win-x64', '--self-contained', 'true', '-p:PublishSingleFile=false', '-o', $appDirectory)
if ($SkipOnlineAudit) { $publishArguments += '-p:NuGetAudit=false' }
& dotnet @publishArguments
if ($LASTEXITCODE -ne 0) { throw 'Publishing failed; package not created.' }
foreach ($name in @('Install.cmd', 'Install.ps1', 'Uninstall.ps1', 'README.txt')) {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination (Join-Path $packageRoot $name)
}
$zip = Join-Path $OutputDirectory 'FractalAudioSwitcher-Windows-x64.zip'
Compress-Archive -LiteralPath $packageRoot -DestinationPath $zip -CompressionLevel Optimal
$hash = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
[IO.File]::WriteAllText(($zip + '.sha256'), $hash + '  ' + [IO.Path]::GetFileName($zip))
Write-Host "Package: $zip"

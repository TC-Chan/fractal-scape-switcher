[CmdletBinding()]
param([string]$OutputDirectory, [switch]$SkipOnlineAudit)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
if (!$OutputDirectory) { $OutputDirectory = Join-Path $repo ('artifacts\build-' + [guid]::NewGuid().ToString('N')) }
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
$compiler = Join-Path $env:SystemRoot 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) { throw 'The built-in Windows .NET Framework compiler was not found.' }
$installer = Join-Path $repo 'FractalAudioSwitcher-Setup.exe'
$setupSource = Join-Path $PSScriptRoot 'Setup.cs'
$icon = Join-Path $repo 'src\FractalAudioSwitcher\Assets\icon_black.ico'
& $compiler /nologo /target:winexe /optimize+ /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll ('/win32icon:' + $icon) ('/resource:' + $zip + ',Package.zip') ('/out:' + $installer) $setupSource
if ($LASTEXITCODE -ne 0) { throw 'Setup executable compilation failed.' }
$installerHash = (Get-FileHash -LiteralPath $installer -Algorithm SHA256).Hash
[IO.File]::WriteAllText((Join-Path $OutputDirectory 'FractalAudioSwitcher-Setup.exe.sha256'), $installerHash)
Write-Host "Installer: $installer"
Write-Host "Package: $zip"

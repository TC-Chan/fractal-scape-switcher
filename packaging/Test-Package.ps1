[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$PackageDirectory)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$testRoot = Join-Path $repo ('publish\package-checks-' + [guid]::NewGuid().ToString('N'))
$destination = Join-Path $testRoot 'installed-app'
$config = Join-Path $testRoot 'settings\config.json'
New-Item -ItemType Directory -Path (Split-Path $config) -Force | Out-Null
[IO.File]::WriteAllText($config, '{"PollIntervalMs":250,"RestoreEndpointId":"preserve-speaker","RestoreEndpointNameHint":"Test speaker","DebounceMs":500,"DryRun":true}')
$installer = Join-Path ([IO.Path]::GetFullPath($PackageDirectory)) 'Install.ps1'
$windowsPowerShell = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
for ($attempt = 0; $attempt -lt 2; $attempt++) {
    & $windowsPowerShell -NoProfile -ExecutionPolicy Bypass -File $installer -NoLaunch -NoIntegration -Destination $destination -ConfigurationPath $config
    if ($LASTEXITCODE -ne 0) { throw 'Isolated installation failed.' }
    $settings = Get-Content -LiteralPath $config -Raw | ConvertFrom-Json
    if ($settings.PollIntervalMs -ne 500 -or $settings.RestoreEndpointId -ne 'preserve-speaker' -or $settings.DebounceMs -ne 500 -or !$settings.DryRun) {
        throw 'Installation modified unexpected settings.'
    }
}
if (@(Get-ChildItem -LiteralPath (Split-Path $config) -Filter '*.bak').Count -ne 2) { throw 'Expected one settings backup per installation.' }
foreach ($file in @('FractalAudioSwitcher.exe', 'coreclr.dll', 'hostfxr.dll', 'System.Windows.Forms.dll', 'Assets\icon_white.ico', 'Assets\icon_black.png', 'Uninstall.ps1', '.fractal-switcher-installed')) {
    if (!(Test-Path -LiteralPath (Join-Path $destination $file))) { throw "Installed file missing: $file" }
}
$freshConfig = Join-Path $testRoot 'fresh-settings\config.json'
& $windowsPowerShell -NoProfile -ExecutionPolicy Bypass -File $installer -NoLaunch -NoIntegration -Destination (Join-Path $testRoot 'fresh-app') -ConfigurationPath $freshConfig
if ($LASTEXITCODE -ne 0 -or (Get-Content -LiteralPath $freshConfig -Raw | ConvertFrom-Json).PollIntervalMs -ne 500) { throw 'Fresh installation failed.' }

# The app must bootstrap from the bundled runtime and exit before accessing audio/settings.
$created = $false
$name = 'Local\FractalAudioSwitcher-' + [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
$mutex = [Threading.Mutex]::new($true, $name, [ref]$created)
try {
    if (!$created) { throw 'Close the running app before running packaged startup verification.' }
    $process = Start-Process -FilePath (Join-Path $destination 'FractalAudioSwitcher.exe') -WindowStyle Hidden -PassThru
    if (!$process.WaitForExit(10000)) { $process.Kill(); throw 'Packaged duplicate did not exit.' }
    if ($process.ExitCode -ne 0) { throw "Packaged startup failed: $($process.ExitCode)" }
} finally {
    if ($created) { $mutex.ReleaseMutex() }
    $mutex.Dispose()
}
Write-Host 'PASS: Fresh install, reinstall, bundled runtime startup, assets, settings backup, and 500 ms configuration.'
Write-Host 'No live startup entries, shortcuts, audio devices, or user settings were modified.'

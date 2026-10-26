[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
try {
    $expected = [IO.Path]::GetFullPath((Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Programs\FractalAudioSwitcher')).TrimEnd('\')
    $actual = [IO.Path]::GetFullPath($PSScriptRoot).TrimEnd('\')
    if ($actual -ne $expected -or !(Test-Path -LiteralPath (Join-Path $actual '.fractal-switcher-installed'))) {
        throw 'Uninstall must run from the registered per-user installation folder.'
    }
    if (Get-Process -Name FractalAudioSwitcher -ErrorAction SilentlyContinue) {
        throw 'Exit Fractal Audio Switcher from its tray menu, then try uninstalling again.'
    }
    $runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
    $entry = Get-ItemProperty -Path $runKey -Name 'Fractal Audio Switcher' -ErrorAction SilentlyContinue
    $expectedCommand = '"' + (Join-Path $actual 'FractalAudioSwitcher.exe') + '"'
    if ($entry -and $entry.'Fractal Audio Switcher' -eq $expectedCommand) {
        Remove-ItemProperty -Path $runKey -Name 'Fractal Audio Switcher'
    }
    $shortcut = Join-Path ([Environment]::GetFolderPath('Programs')) 'Fractal Audio Switcher.lnk'
    if (Test-Path -LiteralPath $shortcut) { Remove-Item -LiteralPath $shortcut }
    $uninstallKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\FractalAudioSwitcher'
    if (Test-Path -LiteralPath $uninstallKey) { Remove-Item -LiteralPath $uninstallKey -Recurse }
    # Both absolute paths were verified above before removing the application folder.
    Remove-Item -LiteralPath $actual -Recurse -Force
    Write-Host 'Fractal Audio Switcher removed. Settings and logs were retained.'
} catch {
    Add-Type -AssemblyName System.Windows.Forms
    [void][Windows.Forms.MessageBox]::Show($_.Exception.Message, 'Fractal Audio Switcher', 'OK', 'Warning')
    exit 1
}

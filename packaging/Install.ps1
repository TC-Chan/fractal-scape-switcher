[CmdletBinding()]
param(
    [switch]$NoLaunch,
    [switch]$NoIntegration,
    [string]$Destination,
    [string]$ConfigurationPath
)

$ErrorActionPreference = 'Stop'
$appName = 'Fractal Audio Switcher'
$defaultDestination = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Programs\FractalAudioSwitcher'
if (!$Destination) { $Destination = $defaultDestination }
$Destination = [IO.Path]::GetFullPath($Destination).TrimEnd('\')
if (!$NoIntegration -and $Destination -ne [IO.Path]::GetFullPath($defaultDestination).TrimEnd('\')) {
    throw 'An integrated installation must use the standard per-user application folder.'
}
if ($NoIntegration -and (!$ConfigurationPath -or !$NoLaunch)) {
    throw 'Isolated verification requires an explicit configuration path and -NoLaunch.'
}
if (!$ConfigurationPath) {
    $ConfigurationPath = Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'FractalAudioSwitcher\config.json'
}

$payload = Join-Path $PSScriptRoot 'app'
$requiredFiles = @('FractalAudioSwitcher.exe', 'FractalAudioSwitcher.dll', 'FractalAudioSwitcher.runtimeconfig.json', 'coreclr.dll', 'hostfxr.dll', 'hostpolicy.dll', 'System.Windows.Forms.dll', 'Assets\icon_black.png', 'Assets\icon_white.ico')
foreach ($required in $requiredFiles) {
    if (!(Test-Path -LiteralPath (Join-Path $payload $required) -PathType Leaf)) {
        throw "Package is incomplete: $required. Extract the entire ZIP before installing."
    }
}
$payloadFullPath = [IO.Path]::GetFullPath($payload).TrimEnd('\')
if ($Destination -eq $payloadFullPath -or $payloadFullPath.StartsWith($Destination + '\', [StringComparison]::OrdinalIgnoreCase)) {
    throw 'The installation folder cannot contain the source package.'
}
if (!$NoIntegration) {
    if (Get-Process -Name FractalAudioSwitcher -ErrorAction SilentlyContinue) {
        throw 'Exit Fractal Audio Switcher from its tray menu, then run Install.cmd again.'
    }
}

# Parse before installing so a malformed existing configuration is never silently replaced.
if (Test-Path -LiteralPath $ConfigurationPath) {
    $settingsText = [IO.File]::ReadAllText($ConfigurationPath)
    $settings = $settingsText | ConvertFrom-Json
    if ($null -eq $settings -or $settings -isnot [pscustomobject]) { throw 'The existing configuration must be a JSON object.' }
} else {
    $settings = [pscustomobject]@{}
}
$settings | Add-Member -NotePropertyName PollIntervalMs -NotePropertyValue 500 -Force

New-Item -ItemType Directory -Path $Destination -Force | Out-Null
Copy-Item -Path (Join-Path $payload '*') -Destination $Destination -Recurse -Force
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Uninstall.ps1') -Destination (Join-Path $Destination 'Uninstall.ps1') -Force
$settingsDirectory = Split-Path $ConfigurationPath -Parent
New-Item -ItemType Directory -Path $settingsDirectory -Force | Out-Null
if (Test-Path -LiteralPath $ConfigurationPath) {
    $backup = $ConfigurationPath + '.before-install-' + [guid]::NewGuid().ToString('N') + '.bak'
    Copy-Item -LiteralPath $ConfigurationPath -Destination $backup
}
[IO.File]::WriteAllText($ConfigurationPath, ($settings | ConvertTo-Json -Depth 32), [Text.UTF8Encoding]::new($false))
[IO.File]::WriteAllText((Join-Path $Destination '.fractal-switcher-installed'), 'FractalAudioSwitcher per-user installation')

if (!$NoIntegration) {
    $exe = Join-Path $Destination 'FractalAudioSwitcher.exe'
    $runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
    if (!(Test-Path -LiteralPath $runKey)) { New-Item -Path $runKey -Force | Out-Null }
    New-ItemProperty -Path $runKey -Name $appName -Value ('"' + $exe + '"') -PropertyType String -Force | Out-Null

    $shortcutPath = Join-Path ([Environment]::GetFolderPath('Programs')) ($appName + '.lnk')
    $shell = New-Object -ComObject WScript.Shell
    try {
        $shortcut = $shell.CreateShortcut($shortcutPath)
        $shortcut.TargetPath = $exe
        $shortcut.WorkingDirectory = $Destination
        $shortcut.IconLocation = $exe + ',0'
        $shortcut.Save()
    } finally {
        if ($shortcut) { [void][Runtime.InteropServices.Marshal]::ReleaseComObject($shortcut) }
        [void][Runtime.InteropServices.Marshal]::ReleaseComObject($shell)
    }

    $uninstallKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\FractalAudioSwitcher'
    if (!(Test-Path -LiteralPath $uninstallKey)) { New-Item -Path $uninstallKey -Force | Out-Null }
    $uninstaller = Join-Path $Destination 'Uninstall.ps1'
    $powershellPath = Join-Path $env:SystemRoot 'System32\WindowsPowerShell\v1.0\powershell.exe'
    $properties = @{
        DisplayName = $appName
        DisplayVersion = '1.1.0'
        DisplayIcon = $exe
        InstallLocation = $Destination
        UninstallString = '"' + $powershellPath + '" -NoProfile -ExecutionPolicy Bypass -File "' + $uninstaller + '"'
    }
    foreach ($property in $properties.GetEnumerator()) {
        New-ItemProperty -Path $uninstallKey -Name $property.Key -Value $property.Value -PropertyType String -Force | Out-Null
    }
    New-ItemProperty -Path $uninstallKey -Name NoModify -Value 1 -PropertyType DWord -Force | Out-Null
    New-ItemProperty -Path $uninstallKey -Name NoRepair -Value 1 -PropertyType DWord -Force | Out-Null
    if (!$NoLaunch) { Start-Process -FilePath $exe -WorkingDirectory $Destination -WindowStyle Hidden }
}

Write-Host "Installed to $Destination"
Write-Host 'Polling is set to 500 ms. Existing speaker preferences and logs are preserved.'
if (!$NoIntegration) { Write-Host 'Start with Windows is enabled. You can change it from the tray menu.' }

param([switch]$Quiet)
$ErrorActionPreference = 'Stop'
$source = $PSScriptRoot
if (-not $env:LOCALAPPDATA) { throw 'LOCALAPPDATA is not set.' }
$target = Join-Path $env:LOCALAPPDATA 'URL-Mask'
$name = 'urlmask.helper'
$ids = @('oafbloflogocilggjaoadhndbmhegjfh', 'effldfghabmmdldgmdafbodigdlkdimm')
$unpacked = Test-Path -LiteralPath "$source\extension"
$net = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"

Get-Process UrlMask -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$target\UrlMask.exe" } | Stop-Process -Force -PassThru | Wait-Process

New-Item -ItemType Directory -Force $target | Out-Null
& "$net\csc.exe" /nologo /target:winexe /platform:x64 "/out:$target\UrlMask.exe" "/win32manifest:$source\helper\app.manifest" `
    "/r:$net\System.Web.Extensions.dll" "/r:$net\WPF\UIAutomationClient.dll" "/r:$net\WPF\UIAutomationTypes.dll" "/r:$net\WPF\WindowsBase.dll" `
    "$source\helper\UrlMask.cs"
if ($LASTEXITCODE -ne 0) { throw 'The helper could not be built.' }

if ($unpacked) {
    Copy-Item -LiteralPath "$source\extension" $target -Recurse -Force
    Get-ChildItem -LiteralPath "$target\extension" -Recurse -File | Where-Object {
        -not (Test-Path -LiteralPath ("$source\extension" + $_.FullName.Substring("$target\extension".Length)))
    } | Remove-Item -Force
}

$json = [ordered]@{
    name = $name; description = 'URL Mask helper'; path = "$target\UrlMask.exe"; type = 'stdio'
    allowed_origins = @($ids | ForEach-Object { "chrome-extension://$_/" })
} | ConvertTo-Json
[IO.File]::WriteAllText("$target\$name.json", $json, (New-Object Text.UTF8Encoding $false))

$key = "HKCU:\Software\Google\Chrome\NativeMessagingHosts\$name"
New-Item $key -Force | Out-Null
Set-Item $key "$target\$name.json"

if (-not $Quiet -and -not $unpacked) {
    Write-Host ''
    Write-Host 'The helper is installed.' -ForegroundColor Green
    Write-Host 'Now click the URL Mask icon in Chrome and choose "Try again".'
}
elseif (-not $Quiet) {
    Set-Clipboard "$target\extension"
    Write-Host ''
    Write-Host 'The helper is installed. Now in Chrome:' -ForegroundColor Green
    Write-Host '  1. Open chrome://extensions'
    Write-Host '  2. Turn on "Developer mode" in the top right corner'
    Write-Host '  3. Click "Load unpacked" and select this folder'
    Write-Host '     (the path is already in your clipboard):'
    Write-Host "     $target\extension" -ForegroundColor Cyan
}

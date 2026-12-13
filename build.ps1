$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$root = $PSScriptRoot
$dist = "$root\dist"
$utf8 = New-Object Text.UTF8Encoding $false
$manifest = [IO.File]::ReadAllText("$root\extension\manifest.json")
$version = ($manifest | ConvertFrom-Json).version

if (-not [IO.File]::ReadAllText("$root\extension\common.js").Contains("const VERSION = `"$version`";")) { throw 'VERSION in common.js does not match the manifest.' }

function New-Zip($path, $files) {
    if (Test-Path -LiteralPath $path) { Remove-Item -LiteralPath $path }
    $zip = [IO.Compression.ZipFile]::Open($path, 'Create')
    try {
        foreach ($name in $files.Keys) {
            $stream = $zip.CreateEntry($name, 'Optimal').Open()
            try { $stream.Write($files[$name], 0, $files[$name].Length) } finally { $stream.Dispose() }
        }
    }
    finally { $zip.Dispose() }
    "{0}  {1:n0} bytes, {2} files" -f (Split-Path $path -Leaf), (Get-Item -LiteralPath $path).Length, $files.Count
}

New-Item -ItemType Directory -Force $dist | Out-Null

$store = [ordered]@{}
foreach ($file in Get-ChildItem -LiteralPath "$root\extension" -Recurse -File) {
    $store[$file.FullName.Substring("$root\extension\".Length).Replace('\', '/')] = [IO.File]::ReadAllBytes($file.FullName)
}
$withoutKey = $manifest -replace '(?m)^\s*"key":.*\r?\n', ''
if (($withoutKey | ConvertFrom-Json).key) { throw 'The key must not be in the store package.' }
$store['manifest.json'] = $utf8.GetBytes($withoutKey)
New-Zip "$dist\url-mask-store-$version.zip" $store

$helper = [ordered]@{}
foreach ($name in 'Install.cmd', 'install.ps1', 'helper/UrlMask.cs', 'helper/app.manifest', 'helper/README.txt') {
    $helper[$name.Replace('helper/README', 'README')] = [IO.File]::ReadAllBytes("$root\$($name.Replace('/', '\'))")
}
New-Zip "$dist\url-mask-helper-$version.zip" $helper

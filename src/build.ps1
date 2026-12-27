param([switch]$First,[switch]$Test)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$flags = @('/nologo','/optimize+','/platform:anycpu','/codepage:65001','/r:System.Windows.Forms.dll','/r:System.Drawing.dll')
if ($First) { $flags += '/define:FIRST' }
if ($Test) { $flags += @('/target:exe','/main:Cronopol.Verify','/out:Verify.exe') }
else { $flags += @('/target:winexe','/main:Cronopol.Desktop','/out:Cronopol.exe') }
if (Test-Path 'Clock.ico') { $flags += '/win32icon:Clock.ico' }
$src = Get-ChildItem -Filter '*.cs' | Where-Object { $Test -or $_.Name -ne 'Verify.cs' } | Select-Object -ExpandProperty FullName
& $compiler @flags @src
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if ($Test) {
    & '.\Verify.exe'
    if ($LASTEXITCODE -ne 0) { throw 'Uma ou mais verificações falharam.' }
}
} finally {
    Pop-Location
}

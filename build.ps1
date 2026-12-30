$ErrorActionPreference = 'Stop'
$destination = Split-Path -Parent $PSScriptRoot
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compiler)) {
    $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (!(Test-Path -LiteralPath $compiler)) { throw '找不到 Windows .NET Framework C# 编译器。' }
& $compiler /nologo /target:winexe /reference:System.Windows.Forms.dll /codepage:65001 "/out:$destination\全流程漫剧工作台.exe" "$PSScriptRoot\Launcher.cs"
if ($LASTEXITCODE -ne 0) { throw '桌面程序编译失败。' }
Copy-Item -LiteralPath "$PSScriptRoot\index.html" -Destination "$destination\工作台预览.html" -Force
Copy-Item -LiteralPath "$PSScriptRoot\hero-background.mp4" -Destination "$destination\hero-background.mp4" -Force

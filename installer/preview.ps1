# Abre a janela do instalador em modo de prévia (não instala nada).
# F1 verificando · F2 confirmar · F3 progresso · F4 concluído · F5 reiniciar · F6 erro
$ErrorActionPreference = "Stop"
$project = Join-Path $PSScriptRoot "DS4Windows.Bootstrapper\DS4Windows.Bootstrapper.csproj"
Get-Process DS4Windows.Bootstrapper -ErrorAction SilentlyContinue | Stop-Process -Force
dotnet build $project -c Debug -p:Platform=x64 -v q -nologo
if ($LASTEXITCODE -ne 0) { throw "A prévia não compilou." }
$exe = Join-Path $PSScriptRoot "DS4Windows.Bootstrapper\bin\x64\Debug\net8.0-windows\win-x64\DS4Windows.Bootstrapper.exe"
Start-Process $exe -ArgumentList "--preview"

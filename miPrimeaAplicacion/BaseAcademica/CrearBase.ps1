$ErrorActionPreference = 'Stop'
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'Instale sqlcmd y SQL Server LocalDB.' }
sqlcmd -S '(localdb)\MSSQLLocalDB' -E -b -i (Join-Path $PSScriptRoot 'db_academica.sql')
if ($LASTEXITCODE -ne 0) { throw 'No se pudo crear la base.' }

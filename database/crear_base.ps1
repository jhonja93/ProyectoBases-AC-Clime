<#
.SYNOPSIS
  Crea (o actualiza) la base de datos acClimaDB en SQL Server.

.DESCRIPTION
  Ejecuta en orden 01_esquema.sql, 02_procedimientos.sql y, si se pide,
  03_datos_ejemplo.sql. Se puede ejecutar varias veces: solo crea lo que
  falta y actualiza los procedimientos.

.EXAMPLE
  .\crear_base.ps1                       # SQL Server Express local
  .\crear_base.ps1 -ConDatosEjemplo      # además carga datos de prueba
  .\crear_base.ps1 -Servidor "(localdb)\MSSQLLocalDB"
#>
param(
    [string]$Servidor = "localhost\SQLEXPRESS",
    [switch]$ConDatosEjemplo
)

$ErrorActionPreference = "Stop"
$carpeta = $PSScriptRoot

$sqlcmd = Get-Command sqlcmd -ErrorAction SilentlyContinue
if (-not $sqlcmd) {
    throw "No se encontró sqlcmd. Instálalo con: winget install Microsoft.Sqlcmd"
}

# go-sqlcmd no resuelve "localhost\INSTANCIA" sin el servicio SQL Browser;
# para un servidor local se usa memoria compartida (lpc:).
$destino = $Servidor
if ($destino -match '^(localhost|\.|\(local\))\\') { $destino = "lpc:" + ($destino -replace '^(\.|\(local\))\\', 'localhost\') }

$scripts = @("01_esquema.sql", "02_procedimientos.sql")
if ($ConDatosEjemplo) { $scripts += "03_datos_ejemplo.sql" }

foreach ($script in $scripts) {
    Write-Host "Ejecutando $script en $Servidor..."
    # -E: autenticación de Windows, -b: detenerse ante errores,
    # -C: confiar en el certificado local. Los scripts están en UTF-8.
    & $sqlcmd.Source -S $destino -E -b -C -i (Join-Path $carpeta $script)
    if ($LASTEXITCODE -ne 0) { throw "Falló $script" }
}

Write-Host "Base de datos acClimaDB lista en $Servidor."

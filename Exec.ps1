$ErrorActionPreference = 'Stop'

# Ensure commands run from the repository root, regardless of caller location.
Set-Location -Path $PSScriptRoot

dotnet run --project .\ProjetoOff.Api

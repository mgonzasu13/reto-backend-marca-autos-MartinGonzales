#!/usr/bin/env bash
set -euo pipefail

dotnet restore MarcasAutos.slnx
dotnet build MarcasAutos.slnx --no-restore
dotnet tool restore
mkdir -p coverage
root_directory="$(pwd)"

dotnet tool run dotnet-coverage -- collect \
  "dotnet test MarcasAutos.slnx --no-build --no-restore" \
  --settings tests/coverage.runsettings \
  --output coverage/coverage.cobertura.xml \
  --output-format cobertura \
  --include-files "$root_directory/tests/MarcasAutos.Api.Tests/bin/Debug/net10.0/MarcasAutos.Domain.dll" \
  --include-files "$root_directory/tests/MarcasAutos.Api.Tests/bin/Debug/net10.0/MarcasAutos.Application.dll" \
  --include-files "$root_directory/tests/MarcasAutos.Api.Tests/bin/Debug/net10.0/MarcasAutos.Infrastructure.dll" \
  --include-files "$root_directory/tests/MarcasAutos.Api.Tests/bin/Debug/net10.0/MarcasAutos.Api.dll"

#!/usr/bin/env bash
# Builds and publishes the pipeline staging schema as BiergartenPipeline on the throwaway SQL Server.
# Usage: publish-pipeline-generation-schema.sh   (requires MSSQL_SA_PASSWORD in the environment; run from the repo root)
set -euo pipefail

dotnet build apps/database/Biergarten.Database.Pipeline/Biergarten.Database.Pipeline.sqlproj -c Release
dotnet tool install --tool-path ./sqlpackage-tool microsoft.sqlpackage
./sqlpackage-tool/sqlpackage /Action:Publish \
  /SourceFile:apps/database/Biergarten.Database.Pipeline/bin/Release/Biergarten.Database.Pipeline.dacpac \
  /TargetConnectionString:"Server=localhost,14330;Database=BiergartenPipeline;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=true;TrustServerCertificate=true" \
  /p:CreateNewDatabase=true

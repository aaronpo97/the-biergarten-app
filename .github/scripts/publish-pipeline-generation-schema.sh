#!/usr/bin/env bash
# Builds and publishes the pipeline staging schema as BiergartenPipeline on the throwaway SQL Server.
# Usage: publish-pipeline-generation-schema.sh   (requires SA_PASSWORD in the environment; run from web/backend)
set -euo pipefail

dotnet build Database/Schema/Database.Schema.Generation/Database.Schema.Generation.sqlproj -c Release
dotnet tool install --tool-path ./sqlpackage-tool microsoft.sqlpackage
./sqlpackage-tool/sqlpackage /Action:Publish \
  /SourceFile:Database/Schema/Database.Schema.Generation/bin/Release/Database.Schema.Generation.dacpac \
  /TargetConnectionString:"Server=localhost,14330;Database=BiergartenPipeline;User Id=sa;Password=${SA_PASSWORD};Encrypt=true;TrustServerCertificate=true" \
  /p:CreateNewDatabase=true

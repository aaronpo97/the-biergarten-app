#!/usr/bin/env bash
# Publishes and runs the pipeline generator in mocked mode against BiergartenPipeline.
# Usage: run-mocked-pipeline-against-staging.sh   (requires SA_PASSWORD in the environment; run from web/backend)
set -euo pipefail

dotnet publish Database/Pipeline/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj \
  -c Release -o ./pipeline-publish /p:UseAppHost=false
dotnet ./pipeline-publish/biergarten-pipeline.dll --mocked --truncate --skip-avatar-upload \
  --connection-string "Server=localhost,14330;Database=BiergartenPipeline;User Id=sa;Password=${SA_PASSWORD};Encrypt=true;TrustServerCertificate=true"

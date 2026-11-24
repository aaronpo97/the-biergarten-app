#!/usr/bin/env bash
# Publishes and runs the pipeline generator in mocked mode against BiergartenPipeline.
# Usage: run-mocked-pipeline-against-staging.sh   (requires SA_PASSWORD in the environment; run from the repo root)
set -euo pipefail

dotnet publish apps/pipeline/src/Database.Pipeline.Generation/Database.Pipeline.Generation.csproj \
  -c Release -o ./pipeline-publish /p:UseAppHost=false

# The curated JSON fixtures are copied next to the published dll and resolved relative to the
# working directory, so the dll must be run from inside pipeline-publish/ rather than the repo root.
cd ./pipeline-publish
dotnet ./biergarten-pipeline.dll --mocked --truncate --skip-avatar-upload \
  --connection-string "Server=localhost,14330;Database=BiergartenPipeline;User Id=sa;Password=${SA_PASSWORD};Encrypt=true;TrustServerCertificate=true"

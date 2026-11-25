#!/usr/bin/env bash
# Backs up BiergartenPipeline on the throwaway SQL Server and extracts pipeline.bak onto the runner.
# Usage: backup-pipeline-database.sh   (requires MSSQL_SA_PASSWORD in the environment; run from the repo root)
set -euo pipefail

docker exec pipeline-transform-load-sqlserver /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q \
  "BACKUP DATABASE BiergartenPipeline TO DISK = '/var/opt/mssql/data/pipeline.bak';"
docker cp pipeline-transform-load-sqlserver:/var/opt/mssql/data/pipeline.bak \
  apps/pipeline/src/Biergarten.Pipeline.TransformLoad/pipeline.bak

# BACKUP DATABASE leaves the file unreadable outside the mssql service account; the
# Dockerfile also chmods it, but make it readable here too so later steps in this job
# (and anyone inspecting the runner's workspace) aren't tripped up by it.
chmod 644 apps/pipeline/src/Biergarten.Pipeline.TransformLoad/pipeline.bak

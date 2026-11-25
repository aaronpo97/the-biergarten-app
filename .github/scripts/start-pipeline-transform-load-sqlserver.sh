#!/usr/bin/env bash
# Starts a throwaway SQL Server container and waits until it accepts connections.
# Usage: start-pipeline-transform-load-sqlserver.sh   (requires MSSQL_SA_PASSWORD in the environment)
set -euo pipefail

docker run -d --name pipeline-transform-load-sqlserver \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD="$MSSQL_SA_PASSWORD" -e MSSQL_PID=Express \
  -p 14330:1433 \
  mcr.microsoft.com/mssql/server:2025-CU10-ubuntu-24.04

for i in $(seq 1 30); do
  docker exec pipeline-transform-load-sqlserver /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SELECT 1" >/dev/null 2>&1 && exit 0
  sleep 2
done

echo "sqlserver did not become healthy in time" >&2
exit 1

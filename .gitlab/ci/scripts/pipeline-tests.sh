#!/usr/bin/env bash
# Runs the pipeline tests against a throwaway SQL Server container.
# Usage: pipeline-tests.sh   (reads SQL_NETWORK, SQL_CONTAINER, SQLSERVER_IMAGE, DOTNET_SDK_IMAGE)
#
# The shell executor has no `services:`, so this script starts SQL Server itself on a
# per-job network. The caller removes the container and the network in after_script.
set -euo pipefail

: "${SQL_NETWORK:?}" "${SQL_CONTAINER:?}" "${SQLSERVER_IMAGE:?}" "${DOTNET_SDK_IMAGE:?}"

# The database lives only for this job, so a random password is enough. The prefix meets the
# SQL Server rule that a password has upper case, lower case, digit and symbol characters.
MSSQL_SA_PASSWORD="Aa1!$(openssl rand -hex 16)"
export MSSQL_SA_PASSWORD
export PIPELINE_TEST_DB_CONNECTION="Server=$SQL_CONTAINER,1433;Database=BiergartenPipelineTest;User Id=sa;Password=$MSSQL_SA_PASSWORD;Encrypt=true;TrustServerCertificate=true"

docker network create "$SQL_NETWORK"
docker run -d --name "$SQL_CONTAINER" --network "$SQL_NETWORK" \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD -e MSSQL_PID=Express \
  --health-cmd '/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SELECT 1"' \
  --health-interval 10s --health-timeout 5s --health-retries 12 --health-start-period 20s \
  "$SQLSERVER_IMAGE"

status=starting
for _ in $(seq 1 40); do
  status="$(docker inspect -f '{{.State.Health.Status}}' "$SQL_CONTAINER")"
  if [ "$status" = "healthy" ] || [ "$status" = "unhealthy" ]; then
    break
  fi
  sleep 5
done
if [ "$status" != "healthy" ]; then
  echo "SQL Server container $SQL_CONTAINER is '$status', not healthy, after waiting." >&2
  docker logs "$SQL_CONTAINER" >&2 || true
  exit 1
fi

# Publishing the dacpac gives the export service's integration tests a real schema to write
# into. Without it they skip rather than fail.
# shellcheck disable=SC2016 # The variables expand inside the container.
IN_CONTAINER_ARGS="--network $SQL_NETWORK -e MSSQL_SA_PASSWORD -e PIPELINE_TEST_DB_CONNECTION" \
  "$CI_PROJECT_DIR/.gitlab/ci/scripts/in-container.sh" "$DOTNET_SDK_IMAGE" '
    dotnet build Biergarten.slnx -c Release
    dotnet build apps/database/Biergarten.Database.Pipeline/Biergarten.Database.Pipeline.sqlproj -c Release
    dotnet tool install --tool-path /tmp/sqlpackage-tool microsoft.sqlpackage
    # The sqlpackage tool can target an older .NET runtime than the SDK image has.
    DOTNET_ROLL_FORWARD=Major /tmp/sqlpackage-tool/sqlpackage /Action:Publish \
      /SourceFile:apps/database/Biergarten.Database.Pipeline/bin/Release/Biergarten.Database.Pipeline.dacpac \
      /TargetConnectionString:"$PIPELINE_TEST_DB_CONNECTION" \
      /p:CreateNewDatabase=true
    dotnet test --project apps/pipeline/tests/Biergarten.Pipeline.Tests/Biergarten.Pipeline.Tests.csproj -c Release \
      --report-trx --report-trx-filename pipeline.trx \
      --coverage --coverage-output-format cobertura
  '

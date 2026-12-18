#!/usr/bin/env bash
# Removes the SQL Server container and network that pipeline-tests.sh started.
# Usage: pipeline-tests-cleanup.sh   (after_script; reads SQL_CONTAINER, SQL_NETWORK)
set -uo pipefail

: "${SQL_CONTAINER:?}" "${SQL_NETWORK:?}"
# The container or network is absent when pipeline-tests.sh stopped before it made them.
# -v also removes the container's anonymous volumes, which otherwise stay on the runner host.
docker rm -f -v "$SQL_CONTAINER" >/dev/null 2>&1 || echo "No container $SQL_CONTAINER to remove."
docker network rm "$SQL_NETWORK" >/dev/null 2>&1 || echo "No network $SQL_NETWORK to remove."

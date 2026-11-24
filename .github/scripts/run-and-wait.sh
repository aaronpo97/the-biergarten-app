#!/usr/bin/env bash
# Starts the given docker compose services and waits for them to exit.
# Usage: run-and-wait.sh <service...>   (run from deploy/compose/, with .env.test already generated)
set -euo pipefail

docker compose --env-file .env.test -f docker-compose.test.yaml up -d "$@"
docker compose --env-file .env.test -f docker-compose.test.yaml wait "$@" || true

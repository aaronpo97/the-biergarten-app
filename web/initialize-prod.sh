#!/usr/bin/env bash
#
# initialize-prod.sh

# See docs-site/src/content/docs/web/docker.md#first-deploy-and-reset-order.
#
# Requires: docker, and web/.env.prod already generated
#
# Usage:
#   ./initialize-prod.sh

set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")"

ENV_FILE=".env.prod"

if [[ ! -f "$ENV_FILE" ]]; then
    echo "Error: '$ENV_FILE' not found. Generate it first: ./generate-env.sh '$ENV_FILE'" >&2
    exit 1
fi

if [[ -z "${IMAGE_TAG:-}" ]]; then
    export IMAGE_TAG="sha-$(git rev-parse HEAD)"
fi
echo "Using IMAGE_TAG=${IMAGE_TAG}"

create_volume_if_missing() {
    local volume="$1"
    if ! docker volume inspect "$volume" >/dev/null 2>&1; then
        docker volume create "$volume" >/dev/null
    fi
}

create_volume_if_missing biergartendata-prod
create_volume_if_missing seaweedfsdata-prod

docker compose --env-file "$ENV_FILE" -f docker-compose.prod.yaml pull
docker compose --env-file "$ENV_FILE" -f docker-compose.prod.yaml up -d --wait

docker compose --env-file "$ENV_FILE" -f docker-compose.prod.migrate.yaml pull
docker compose --env-file "$ENV_FILE" -f docker-compose.prod.migrate.yaml run --rm database.schema

docker compose --env-file "$ENV_FILE" -f docker-compose.prod.seed.yaml pull
docker compose --env-file "$ENV_FILE" -f docker-compose.prod.seed.yaml run --rm database.seed

docker compose --env-file "$ENV_FILE" -f docker-compose.prod.yaml restart api.core

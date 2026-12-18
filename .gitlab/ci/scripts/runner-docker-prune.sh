#!/usr/bin/env bash
# Removes the Docker data that CI builds leave on the runner host: dangling images, and build
# cache that no build used in the last 72 hours.
# Usage: runner-docker-prune.sh [buildx builder]   (after_script; with a builder, also prunes
#        that builder's cache)
#
# The runner host also runs production, so this script never prunes volumes or tagged images.
# The 72-hour window keeps the cache that the next pipelines reuse.
set -euo pipefail

builder="${1:-}"

docker image prune -f
docker builder prune -af --filter until=72h
if [ -n "$builder" ]; then
  # build-and-push.sh makes the builder only when a publish job runs on this host.
  if docker buildx inspect "$builder" >/dev/null 2>&1; then
    docker buildx prune --builder "$builder" -af --filter until=72h
  else
    echo "No buildx builder $builder on this host; nothing to prune."
  fi
fi

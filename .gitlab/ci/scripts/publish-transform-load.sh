#!/usr/bin/env bash
# Builds and pushes the pipeline-transform-load image with the seed database from Git LFS.
# Usage: publish-transform-load.sh   (run after registry-login.sh)
set -euo pipefail

: "${CI_PROJECT_DIR:?}"
cd "$CI_PROJECT_DIR"
seed=apps/pipeline/seed/Biergarten.Database.Pipeline.bak
target=apps/pipeline/src/Biergarten.Pipeline.TransformLoad/pipeline.bak

# The checkout can leave the LFS pointer text in place; pull replaces it with the database.
git lfs pull --include="$seed"
if head -c 100 "$seed" | grep -q 'git-lfs.github.com'; then
  echo "ERROR: $seed is still a Git LFS pointer, not the database backup." >&2
  exit 1
fi
cp "$seed" "$target"
chmod 644 "$target"

.gitlab/ci/scripts/build-and-push.sh pipeline-transform-load . \
  apps/pipeline/src/Biergarten.Pipeline.TransformLoad/Dockerfile BUILD_CONFIGURATION=Release

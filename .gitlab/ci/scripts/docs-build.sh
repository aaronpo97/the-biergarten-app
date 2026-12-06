#!/usr/bin/env bash
# Builds the Astro Starlight docs site into apps/docs/dist.
# Usage: docs-build.sh   (reads NODE_IMAGE)
set -euo pipefail

: "${CI_PROJECT_DIR:?}" "${NODE_IMAGE:?}"
cd "$CI_PROJECT_DIR/apps/docs"
"$CI_PROJECT_DIR/.gitlab/ci/scripts/in-container.sh" "$NODE_IMAGE" "npm ci && npm run build"

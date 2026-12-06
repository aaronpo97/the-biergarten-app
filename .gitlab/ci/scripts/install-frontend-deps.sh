#!/usr/bin/env bash
# Installs frontend dependencies with a pinned npm that avoids a lockfile-parsing bug.
# Usage: install-frontend-deps.sh   (run from apps/web or apps/docs)
set -euo pipefail

# npm <11.11.1 has a bug that rejects a valid lockfile's optional/devOptional entries
# during `npm ci` (npm/cli#8726, fixed by npm/cli#9083).
npm install -g npm@^11.11.1
npm ci

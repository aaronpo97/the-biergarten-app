#!/usr/bin/env bash
# Removes the registry credentials from the runner host after a publish job.
# Usage: registry-logout.sh
set -uo pipefail

if ! docker logout "${CI_REGISTRY:?}"; then
  echo "WARNING: docker logout from $CI_REGISTRY failed." >&2
fi

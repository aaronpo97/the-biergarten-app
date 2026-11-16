#!/usr/bin/env bash
# Decides which test suites (backend/frontend/pipeline) a workflow run needs.
# Usage: determine-affected-suites.sh   (reads EVENT_NAME, BASE_SHA, HEAD_SHA, GITHUB_OUTPUT)

set -euo pipefail

# Pushes to main (including merges) always run the full suite.
if [ "$EVENT_NAME" != "pull_request" ]; then
  echo "backend=true" >> "$GITHUB_OUTPUT"
  echo "frontend=true" >> "$GITHUB_OUTPUT"
  echo "pipeline=true" >> "$GITHUB_OUTPUT"
  exit 0
fi

changed="$(git diff --name-only --diff-filter=ACMR "$BASE_SHA" "$HEAD_SHA")"

# Inputs shared by every suite force a full run
shared="$(echo "$changed" | grep -E '^web/docker-compose.*\.yaml$|^web/generate-env\.sh$|^web/package-lock\.json$|^\.github/workflows/tests\.yml$' || true)"
backend="$(echo "$changed" | grep -E '^web/backend/' || true)"
frontend="$(echo "$changed" | grep -E '^web/frontend/' || true)"
# Narrower than `backend` on purpose: the pipeline lives in the same solution but
# has its own job, mirroring how API.Specs is run separately against a live database.
pipeline="$(echo "$changed" | grep -E '^web/backend/(Database/Tooling|Database/Pipeline/Database\.Pipeline\.Orchestration|Database/Pipeline/Database\.Pipeline\.Orchestration\.Tests|Database/Schema/Database\.Schema\.Generation|Database/Database\.Connection|Configuration)/' || true)"

if [ -n "$shared" ]; then
  echo "backend=true" >> "$GITHUB_OUTPUT"
  echo "frontend=true" >> "$GITHUB_OUTPUT"
  echo "pipeline=true" >> "$GITHUB_OUTPUT"
else
  [ -n "$backend" ] && echo "backend=true" >> "$GITHUB_OUTPUT" || echo "backend=false" >> "$GITHUB_OUTPUT"
  [ -n "$frontend" ] && echo "frontend=true" >> "$GITHUB_OUTPUT" || echo "frontend=false" >> "$GITHUB_OUTPUT"
  [ -n "$pipeline" ] && echo "pipeline=true" >> "$GITHUB_OUTPUT" || echo "pipeline=false" >> "$GITHUB_OUTPUT"
fi

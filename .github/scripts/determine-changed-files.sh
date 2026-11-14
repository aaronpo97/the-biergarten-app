#!/usr/bin/env bash
# Splits a PR diff into frontend/backend/pipeline file lists for the format job.
# Usage: determine-changed-files.sh   (reads BASE_SHA, HEAD_SHA, GITHUB_OUTPUT)
set -euo pipefail

changed="$(git diff --name-only --diff-filter=ACMR "$BASE_SHA" "$HEAD_SHA")"

frontend="$(echo "$changed" | grep -E '^web/frontend/.*\.(ts|tsx|js|jsx|mjs|cjs|json|css|scss|html|md|ya?ml)$' || true)"
backend="$(echo "$changed" | grep -E '^web/backend/.*\.cs$' || true)"
pipeline="$(echo "$changed" | grep -E '^tooling/pipeline/.*\.(c|cc|cpp|cxx|h|hpp)$' || true)"

{
  echo "frontend<<FRONTEND_EOF"
  echo "$frontend"
  echo "FRONTEND_EOF"
  echo "backend<<BACKEND_EOF"
  echo "$backend"
  echo "BACKEND_EOF"
  echo "pipeline<<PIPELINE_EOF"
  echo "$pipeline"
  echo "PIPELINE_EOF"
} >> "$GITHUB_OUTPUT"

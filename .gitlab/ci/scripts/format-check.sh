#!/usr/bin/env bash
# Checks the formatting of the files that the merge request changes, per language.
# Usage: format-check.sh   (reads CI_MERGE_REQUEST_DIFF_BASE_SHA, NODE_IMAGE, DOTNET_SDK_IMAGE)
set -euo pipefail

: "${CI_PROJECT_DIR:?}" "${CI_MERGE_REQUEST_DIFF_BASE_SHA:?}" "${NODE_IMAGE:?}" "${DOTNET_SDK_IMAGE:?}"
scripts="$CI_PROJECT_DIR/.gitlab/ci/scripts"
tmp="$CI_PROJECT_DIR/.ci-tmp"
cd "$CI_PROJECT_DIR"
mkdir -p "$tmp"

git diff --name-only --diff-filter=ACMR "$CI_MERGE_REQUEST_DIFF_BASE_SHA" "$CI_COMMIT_SHA" > "$tmp/changed.txt"

# grep exits 1 when no file matches; an empty list is a normal result.
grep -E '^apps/web/.*\.(ts|tsx|js|jsx|mjs|cjs|json|css|scss|html|md|ya?ml)$' "$tmp/changed.txt" \
  | sed 's|^apps/web/||' > "$tmp/frontend.txt" || true
grep -E '^(apps/(api|pipeline)|libs)/.*\.cs$' "$tmp/changed.txt" > "$tmp/backend.txt" || true
# Paths are relative to apps/docs, where prettier runs.
{
  grep -E '^docs/.*\.(md|mdx)$' "$tmp/changed.txt" | sed 's|^|../../|' || true
  grep -E '^apps/docs/.*\.(ts|mjs|js|json|css|md|mdx)$' "$tmp/changed.txt" \
    | grep -vE '^apps/docs/(public/|package-lock\.json$)' | sed 's|^apps/docs/||' || true
} > "$tmp/docs.txt"

if [ -s "$tmp/frontend.txt" ]; then
  (cd apps/web && "$scripts/in-container.sh" "$NODE_IMAGE" \
    "$scripts/install-frontend-deps.sh && xargs npx prettier --check < $tmp/frontend.txt")
fi
if [ -s "$tmp/docs.txt" ]; then
  (cd apps/docs && "$scripts/in-container.sh" "$NODE_IMAGE" \
    "$scripts/install-frontend-deps.sh && xargs npx prettier --check < $tmp/docs.txt")
fi
if [ -s "$tmp/backend.txt" ]; then
  "$scripts/in-container.sh" "$DOTNET_SDK_IMAGE" \
    "dotnet tool restore && xargs dotnet csharpier check --config-path .csharpierrc.json < $tmp/backend.txt"
fi

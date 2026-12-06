#!/usr/bin/env bash
# Writes $CI_PROJECT_DIR/coverage.md from the Cobertura reports in deploy/compose/test-results.
# Usage: coverage-summary.sh   (after_script)
#
# The summary is informational: a render failure is reported, and the job result stays as it is.
set -uo pipefail

: "${CI_PROJECT_DIR:?}"
results="$CI_PROJECT_DIR/deploy/compose/test-results"
if find "$results" -name '*.cobertura.xml' -print -quit 2>/dev/null | grep -q .; then
  SAXON_CACHE="$CI_PROJECT_DIR/.ci-cache/saxon" \
    "$CI_PROJECT_DIR/.gitlab/ci/scripts/cobertura-to-markdown.sh" "$results" "$CI_PROJECT_DIR/coverage.md" \
    || echo "WARNING: could not render the coverage summary." >&2
else
  echo "No Cobertura reports found; skipping coverage summary."
fi

#!/usr/bin/env bash
# Renders a Cobertura coverage summary into the job summary, if any reports exist.
# Usage: render-coverage-report.sh   (run from deploy/compose/, with RUNNER_TEMP, GITHUB_STEP_SUMMARY, and GITHUB_WORKSPACE set)
set -euo pipefail

if find test-results -name '*.cobertura.xml' -print -quit 2>/dev/null | grep -q .; then
  # test-results is written by the test containers; the report goes to the runner temp dir.
  "$GITHUB_WORKSPACE/.github/scripts/cobertura-to-markdown.sh" test-results "$RUNNER_TEMP/coverage.md"
  cat "$RUNNER_TEMP/coverage.md" >> "$GITHUB_STEP_SUMMARY"
else
  echo "No Cobertura reports found; skipping coverage report."
fi

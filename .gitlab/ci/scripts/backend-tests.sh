#!/usr/bin/env bash
# Builds and runs the API specs and unit tests in the compose test stack.
# Usage: backend-tests.sh   (run after compose-tests-prepare.sh)
set -euo pipefail
scripts="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=SCRIPTDIR/compose-test-env.sh
. "$scripts/compose-test-env.sh"

compose build --with-dependencies api-specs unit-tests
"$scripts/run-and-wait.sh" api-specs unit-tests
"$scripts/check-exit-codes.sh" \
  test-env-schema-application test-env-schema-pipeline test-env-schema-application-staging \
  test-env-pipeline test-env-pipeline-transform-load test-env-api-specs test-env-unit-tests

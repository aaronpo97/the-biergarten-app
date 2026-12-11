#!/usr/bin/env bash
# Builds and runs the web tests in the compose test stack.
# Usage: frontend-tests.sh   (run after compose-tests-prepare.sh)
set -euo pipefail
scripts="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
# shellcheck source=SCRIPTDIR/compose-test-env.sh
. "$scripts/compose-test-env.sh"

compose build web-tests
"$scripts/run-and-wait.sh" web-tests
"$scripts/check-exit-codes.sh" test-env-web-tests

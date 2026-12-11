#!/usr/bin/env bash
# Prints the service logs when the job failed, then removes the test stack and its volumes.
# Usage: compose-tests-teardown.sh   (after_script; reads CI_JOB_STATUS)
set -euo pipefail
# shellcheck source=SCRIPTDIR/compose-test-env.sh
. "$(dirname "${BASH_SOURCE[0]}")/compose-test-env.sh"

if [ "${CI_JOB_STATUS:-}" = "failed" ]; then
  compose logs || echo "WARNING: could not read the compose service logs." >&2
fi
compose down -v

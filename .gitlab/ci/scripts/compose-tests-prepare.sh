#!/usr/bin/env bash
# Generates .env.test and removes any test stack that an earlier job left behind.
# Usage: compose-tests-prepare.sh
set -euo pipefail
# shellcheck source=SCRIPTDIR/compose-test-env.sh
. "$(dirname "${BASH_SOURCE[0]}")/compose-test-env.sh"

./generate-env.sh .env.test
# A job that stopped before its after_script leaves the stack and its volumes. The SQL
# Server volume keeps the old SA password, and generate-env.sh makes a new one.
compose down -v

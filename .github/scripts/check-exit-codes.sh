#!/usr/bin/env bash
# Reports each named container's exit code and fails if any is non-zero.
# Usage: check-exit-codes.sh <container-name...>
set -uo pipefail

status=0
for name in "$@"; do
  code="$(docker inspect -f '{{.State.ExitCode}}' "$name" 2>/dev/null || echo 1)"
  echo "$name exited with $code"
  if [ "$code" != "0" ]; then
    status=1
  fi
done
exit $status

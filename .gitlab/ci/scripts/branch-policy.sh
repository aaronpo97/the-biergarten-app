#!/usr/bin/env bash
# Fails an MR into production whose source is not this project's development branch,
# or that squashes on merge. See docs/web/branching.md.
# Usage: branch-policy.sh   (reads the CI_MERGE_REQUEST_* variables)
set -uo pipefail

status=0
if [ "$CI_MERGE_REQUEST_SOURCE_BRANCH_NAME" != "development" ]; then
  echo "ERROR: only development can merge into production, not '$CI_MERGE_REQUEST_SOURCE_BRANCH_NAME'." >&2
  echo "Open the MR into development instead." >&2
  status=1
fi
if [ "$CI_MERGE_REQUEST_SOURCE_PROJECT_ID" != "$CI_PROJECT_ID" ]; then
  echo "ERROR: the source branch is in project $CI_MERGE_REQUEST_SOURCE_PROJECT_ID, not in this project." >&2
  status=1
fi
if [ "${CI_MERGE_REQUEST_SQUASH_ON_MERGE:-}" = "true" ]; then
  echo "ERROR: Squash commits is on. A squashed release stops the next fast-forward." >&2
  echo "Turn Squash commits off on the MR, then run the pipeline again." >&2
  status=1
fi
exit $status

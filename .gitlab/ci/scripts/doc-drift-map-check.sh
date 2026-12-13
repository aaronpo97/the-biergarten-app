#!/usr/bin/env bash
# Fails when a path glob in the doc-drift skill's path map matches no tracked file, so the
# map cannot point at moved or renamed paths without notice.
# Usage: doc-drift-map-check.sh   (run from anywhere inside the repository)
set -euo pipefail

cd "$(git rev-parse --show-toplevel)"
skill=.claude/skills/doc-drift/SKILL.md

if [ ! -f "$skill" ]; then
  echo "ERROR: $skill not found." >&2
  exit 1
fi

# The map is the text between the two markers. Each backtick token in it is a path glob.
map=$(sed -n '/<!-- doc-drift-map:start -->/,/<!-- doc-drift-map:end -->/p' "$skill")
# shellcheck disable=SC2016  # the backticks are literal Markdown, not command substitution
globs=$(printf '%s\n' "$map" | grep -o '`[^`]*`' | tr -d '`' | sort -u || true)

if [ -z "$globs" ]; then
  echo "ERROR: no path globs found between the doc-drift-map markers in $skill." >&2
  exit 1
fi

status=0
count=0
while IFS= read -r glob; do
  count=$((count + 1))
  if ! git ls-files --error-unmatch -- ":(glob)$glob" > /dev/null 2>&1; then
    echo "ERROR: '$glob' in $skill matches no tracked file. Update the path map." >&2
    status=1
  fi
done <<< "$globs"

if [ "$status" -eq 0 ]; then
  echo "All $count path globs in $skill match a tracked file."
fi
exit "$status"

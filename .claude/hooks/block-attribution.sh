#!/usr/bin/env bash
# Blocks tool attribution in commit messages and MR text (.claude/CLAUDE.md).
# A message read from a file (git commit -F) is not inspected.
input=$(cat)
command -v jq >/dev/null || { echo "block-attribution: jq is missing." >&2; exit 2; }
tool=$(jq -r '.tool_name // empty' <<<"$input")
text=$(jq -r '.tool_input | .. | strings' <<<"$input")
if [[ "$tool" == "Bash" ]] &&
  ! grep -qE 'git([[:space:]]+-[^[:space:]]+([[:space:]]+[^-[:space:]]+)?)*[[:space:]]+commit|glab[[:space:]]+mr[[:space:]]+(create|update)' <<<"$text"; then
  exit 0
fi
if grep -qiE 'co-authored-by:|generated with \[?claude|claude-session:' <<<"$text"; then
  echo "Remove the tool or session attribution from the commit or MR text (.claude/CLAUDE.md)." >&2
  exit 2
fi

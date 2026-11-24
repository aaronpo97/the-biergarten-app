#!/usr/bin/env bash
# Blocks `cp deploy/compose/.env.example`: generate-env.sh substitutes randomized secrets for placeholders.
cmd=$(jq -r '.tool_input.command // empty')
if [[ "$cmd" =~ (cp|mv|cat)[[:space:]].*\.env\.example ]]; then
  echo "Use deploy/compose/generate-env.sh <file> instead of copying .env.example (it randomizes secrets)." >&2
  exit 2
fi

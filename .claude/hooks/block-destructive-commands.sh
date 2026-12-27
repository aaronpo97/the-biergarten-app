#!/usr/bin/env bash
# Blocks pushes to production and Docker prunes that can delete production data
# (the CI runner host also runs production). A best-effort guard, not a security boundary.
input=$(cat)
command -v jq >/dev/null || { echo "block-destructive-commands: jq is missing." >&2; exit 2; }
cmd=$(jq -r '.tool_input.command // empty' <<<"$input")
# Match only at the start of a command, so that quoted prose does not trigger a block.
start=$'(^|[;&|(\n])[[:space:]]*(sudo[[:space:]]+)?'
args=$'[^;&|\n]*'

block() {
  echo "Blocked: $1 Ask the user to run it if it is intended." >&2
  exit 2
}

push="${start}git([[:space:]]+-C[[:space:]]+[^[:space:]]+)?[[:space:]]+push"
to_production="${push}${args}([[:space:]:+]|refs/heads/)production"'([[:space:];&|)]|$)'
if [[ "$cmd" =~ $to_production ]]; then
  block "production changes only through a merge request from development."
fi
if [[ "$cmd" =~ $push ]] &&
  [[ $(git -C "${CLAUDE_PROJECT_DIR:-.}" branch --show-current 2>/dev/null) == "production" ]]; then
  block "the current branch is production."
fi

docker="${start}docker[[:space:]]+"
if [[ "$cmd" =~ ${docker}volume[[:space:]]+(prune|rm|remove) ]] ||
  [[ "$cmd" =~ ${docker}system[[:space:]]+prune${args}--volumes ]] ||
  [[ "$cmd" =~ ${docker}(image|system)[[:space:]]+prune${args}[[:space:]](-[a-z]*a[a-z]*|--all) ]]; then
  block "this Docker command can delete production volumes or images."
fi

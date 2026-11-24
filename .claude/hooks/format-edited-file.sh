#!/usr/bin/env bash
# Formats the single edited file: csharpier for .cs, prettier for frontend ts/tsx/css/json.
f=$(jq -r '.tool_input.file_path // empty')
[[ -f "$f" ]] || exit 0
root="$(cd "$(dirname "$0")/../.." && pwd)"
case "$f" in
  "$root"/apps/api/*.cs|"$root"/apps/pipeline/*.cs|"$root"/libs/*.cs)
    cd "$root" && dotnet csharpier format --config-path .csharpierrc.json "$f" >/dev/null ;;
  "$root"/web/frontend/*.ts|"$root"/web/frontend/*.tsx|"$root"/web/frontend/*.css)
    cd "$root/web/frontend" && npx --no-install prettier --write "$f" >/dev/null ;;
esac
exit 0

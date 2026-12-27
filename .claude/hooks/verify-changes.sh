#!/usr/bin/env bash
# Stop hook: runs the checks for uncommitted changes. A failure sends Claude back once;
# on the retry it is reported to the user, so the session cannot loop.
input=$(cat)
command -v jq >/dev/null || { echo "verify-changes: jq is missing; no checks ran." >&2; exit 1; }
root="$(cd "$(dirname "$0")/../.." && pwd)"
cd "$root" || exit 1
changed=$(git status --porcelain --no-renames --untracked-files=all | cut -c4-) || {
  echo "verify-changes: git status failed; no checks ran." >&2
  exit 1
}

failures=""
run() {
  local out
  out=$("$@" 2>&1) || failures+="FAILED: $*"$'\n'"$(tail -n 30 <<<"$out")"$'\n'
}

if grep -qE '^apps/web/.*\.(ts|tsx|json|js|mjs)$' <<<"$changed"; then
  run npm --prefix apps/web run typecheck
  run npm --prefix apps/web run lint
fi

projects=()
if grep -qE '^(libs/|Directory\..*\.props$|global\.json$)' <<<"$changed"; then
  projects=(apps/api/tests/*.Tests/*.csproj libs/tests/*.Tests/*.csproj apps/pipeline/tests/*.Tests/*.csproj)
else
  grep -qE '^apps/api/.*\.(cs|csproj)$' <<<"$changed" && projects+=(apps/api/tests/*.Tests/*.csproj)
  grep -qE '^apps/pipeline/.*\.(cs|csproj|json)$' <<<"$changed" && projects+=(apps/pipeline/tests/*.Tests/*.csproj)
fi
for proj in "${projects[@]}"; do
  run dotnet test --project "$proj"
done

[[ -z "$failures" ]] && exit 0
if [[ $(jq -r '.stop_hook_active // false' <<<"$input") == "true" ]]; then
  jq -n --arg m "Checks still fail:"$'\n'"$failures" '{systemMessage: $m}'
  exit 0
fi
printf '%s' "$failures" >&2
exit 2

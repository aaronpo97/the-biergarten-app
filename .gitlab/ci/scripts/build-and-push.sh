#!/usr/bin/env bash
# Builds one image and pushes it to the project's GitLab container registry.
# Usage: build-and-push.sh <image> <context> <dockerfile> [KEY=VALUE build args...]
#
# Tags: `sha-<full sha>` always; `<version>` and `latest`
# for a `v<version>` tag. The registry holds the build cache under `<image>:buildcache`.
set -euo pipefail

name="${1:?usage: build-and-push.sh <image> <context> <dockerfile> [build args...]}"
context="${2:?usage: build-and-push.sh <image> <context> <dockerfile> [build args...]}"
dockerfile="${3:?usage: build-and-push.sh <image> <context> <dockerfile> [build args...]}"
shift 3

image="$CI_REGISTRY_IMAGE/$name"
args=(
  --file "$dockerfile"
  --tag "$image:sha-$CI_COMMIT_SHA"
  --label "org.opencontainers.image.source=$CI_PROJECT_URL"
  --label "org.opencontainers.image.revision=$CI_COMMIT_SHA"
  --label "org.opencontainers.image.created=$(date -u +%Y-%m-%dT%H:%M:%SZ)"
  --cache-from "type=registry,ref=$image:buildcache"
  --cache-to "type=registry,ref=$image:buildcache,mode=max"
  --push
)
for build_arg in "$@"; do
  args+=(--build-arg "$build_arg")
done
if [[ "${CI_COMMIT_TAG:-}" =~ ^v(.+)$ ]]; then
  version="${BASH_REMATCH[1]}"
  args+=(--tag "$image:$version" --tag "$image:latest" --label "org.opencontainers.image.version=$version")
fi

# Registry cache export needs the docker-container driver; the default docker driver cannot do it.
docker buildx inspect biergarten-builder >/dev/null 2>&1 \
  || docker buildx create --name biergarten-builder --driver docker-container
docker buildx build --builder biergarten-builder "${args[@]}" "$context"

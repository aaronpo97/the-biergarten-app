#!/usr/bin/env bash
# Runs a command in a container, with the checkout mounted at the same path and the
# current directory as the working directory.
# Usage: in-container.sh <image> <command>   (extra `docker run` flags in IN_CONTAINER_ARGS)
#
# The container runs as the runner user, so the next job can clean the files it writes.
set -euo pipefail

image="${1:?usage: in-container.sh <image> <command>}"
command="${2:?usage: in-container.sh <image> <command>}"
workspace="${CI_PROJECT_DIR:?CI_PROJECT_DIR is not set}"
cache="$workspace/.ci-cache"
mkdir -p "$cache"

# shellcheck disable=SC2086 # IN_CONTAINER_ARGS holds several flags.
docker run --rm \
  --user "$(id -u):$(id -g)" \
  -e HOME=/tmp \
  -e DOTNET_CLI_HOME=/tmp \
  -e DOTNET_NOLOGO=1 \
  -e NUGET_PACKAGES="$cache/nuget" \
  -e npm_config_cache="$cache/npm" \
  -e NPM_CONFIG_PREFIX=/tmp/npm-global \
  -v "$workspace:$workspace" \
  -w "$PWD" \
  ${IN_CONTAINER_ARGS:-} \
  "$image" bash -c "export PATH=/tmp/npm-global/bin:\$PATH; set -euo pipefail; $command"

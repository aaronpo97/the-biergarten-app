#!/usr/bin/env bash
# Logs docker in to the project's GitLab container registry with the job token.
# Usage: registry-login.sh
set -euo pipefail

: "${CI_REGISTRY:?}" "${CI_REGISTRY_USER:?}" "${CI_REGISTRY_PASSWORD:?}"
echo "$CI_REGISTRY_PASSWORD" | docker login --username "$CI_REGISTRY_USER" --password-stdin "$CI_REGISTRY"

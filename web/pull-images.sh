#!/usr/bin/env bash

# pull-images.sh
#
# Pulls the Biergarten App container images published to GHCR by the
# Publish workflow.
#
# Usage:
#   ./pull-images.sh [tag]
#
#   tag  Explicit tag to pull for every image (e.g. latest, v1.2.0).
#        Skips the GitHub API lookup. Defaults to each image's newest
#        sha-* tag.
#
# Requires: gh (authenticated, with the read:packages scope), docker.
#
# Authenticate gh first (one-time, or whenever gh reports a 403 on packages):
#   gh auth refresh -s read:packages --hostname github.com
#
# This script then logs Docker into ghcr.io using the gh token on every run,
# since Docker keeps its own credential store separate from gh's.

set -euo pipefail

OWNER="aaronpo97"
REPO="the-biergarten-app"
IMAGES=(api-core database-schema database-seed frontend)

if ! command -v gh >/dev/null 2>&1; then
    echo "Error: gh CLI is required but was not found on PATH." >&2
    exit 1
fi

if ! command -v docker >/dev/null 2>&1; then
    echo "Error: docker is required but was not found on PATH." >&2
    exit 1
fi

EXPLICIT_TAG="${1:-}"

if [[ -z "$EXPLICIT_TAG" ]] && ! gh auth status 2>&1 | grep -q "read:packages"; then
    echo "Error: gh is missing the 'read:packages' scope needed to look up GHCR tags." >&2
    echo "Run: gh auth refresh -s read:packages --hostname github.com" >&2
    exit 1
fi

gh auth token | docker login ghcr.io -u "$(gh api user -q .login)" --password-stdin >/dev/null

latest_sha_tag() {
    local image="$1"
    gh api "/users/${OWNER}/packages/container/${REPO}%2F${image}/versions" --paginate \
        -q '[.[] | select(.metadata.container.tags | length > 0)] | sort_by(.updated_at) | last | .metadata.container.tags[] | select(startswith("sha-"))'
}

for image in "${IMAGES[@]}"; do
    tag="$EXPLICIT_TAG"
    if [[ -z "$tag" ]]; then
        tag="$(latest_sha_tag "$image")"
        if [[ -z "$tag" ]]; then
            echo "Error: could not find a published sha-* tag for '${image}'." >&2
            exit 1
        fi
    fi

    ref="ghcr.io/${OWNER}/${REPO}/${image}:${tag}"
    echo "Pulling ${ref}..."
    docker pull "$ref"
done

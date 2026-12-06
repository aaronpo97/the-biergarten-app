# shellcheck shell=bash
# Sourced by the compose test scripts: moves to deploy/compose and defines `compose`
# for the test stack.
: "${CI_PROJECT_DIR:?}"
cd "$CI_PROJECT_DIR/deploy/compose" || exit 1
compose() { docker compose --env-file .env.test -f docker-compose.test.yaml "$@"; }

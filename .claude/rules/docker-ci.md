---
paths:
  - "web/docker-compose*.yaml"
  - "web/generate-env.sh"
  - "web/.env*"
  - ".github/workflows/**"
---

# Docker and CI

_Read more: [Docker](docs-site/src/content/docs/web/docker.md#1-development-docker-composedevyaml) ·
[Testing — Running tests with Docker](docs-site/src/content/docs/web/testing.md#running-tests-with-docker-recommended) ·
[Environment variables](docs-site/src/content/docs/web/environment-variables.md) ·
[Testing — CI](docs-site/src/content/docs/web/testing.md#continuous-integration)_

```bash
cd web && ./generate-env.sh .env.dev && cd ..
docker compose --env-file web/.env.dev -f web/docker-compose.dev.yaml up --build -d

cd web && ./generate-env.sh .env.test && cd ..
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml up -d
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml wait api.specs unit.tests frontend.tests
docker compose --env-file web/.env.test -f web/docker-compose.test.yaml down -v
```

- Generate env files with `web/generate-env.sh` (it randomizes secrets); a hook blocks
  `cp web/.env.example`.
- Results land in `web/test-results/`, not `./test-results/`.
- `--abort-on-container-exit` is deliberately avoided: the one-shot `database.schema*`,
  `database.pipeline`, and `database.pipeline.transform-load` jobs exit mid-run and would end the
  run early.
- `tests.yml` path-filters by diff, so a test job may legitimately not run; `tests-passed` is the
  required status check. `format.yml` lints only changed files, per language.

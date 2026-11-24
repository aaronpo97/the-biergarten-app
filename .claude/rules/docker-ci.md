---
paths:
  - "deploy/compose/docker-compose*.yaml"
  - "deploy/compose/generate-env.sh"
  - "deploy/compose/.env*"
  - ".github/workflows/**"
---

# Docker and CI

_Read more: [Docker](docs-site/src/content/docs/web/docker.md#1-development-docker-composedevyaml) ·
[Testing — Running tests with Docker](docs-site/src/content/docs/web/testing.md#running-tests-with-docker-recommended) ·
[Environment variables](docs-site/src/content/docs/web/environment-variables.md) ·
[Testing — CI](docs-site/src/content/docs/web/testing.md#continuous-integration)_

```bash
cd deploy/compose && ./generate-env.sh .env.dev && cd ../..
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up --build -d

cd deploy/compose && ./generate-env.sh .env.test && cd ../..
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api.specs unit.tests frontend.tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

- Generate env files with `deploy/compose/generate-env.sh` (it randomizes secrets); a hook blocks
  `cp deploy/compose/.env.example`.
- Results land in `deploy/compose/test-results/`, not `./test-results/`.
- `--abort-on-container-exit` is deliberately avoided: the one-shot `database.schema*`,
  `database.pipeline`, and `database.pipeline.transform-load` jobs exit mid-run and would end the
  run early.
- `tests.yml` path-filters by diff, so a test job may legitimately not run; `tests-passed` is the
  required status check. `format.yml` lints only changed files, per language.

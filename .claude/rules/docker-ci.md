---
paths:
    - 'deploy/compose/docker-compose*.yaml'
    - 'deploy/compose/generate-env.sh'
    - 'deploy/compose/.env*'
    - '.gitlab-ci.yml'
    - '.gitlab/ci/**'
---

# Docker and CI

_Read more: [Docker](docs/web/docker.md#1-development-docker-composedevyaml) ·
[Testing — Running tests with Docker](docs/web/testing.md#running-tests-with-docker-recommended) ·
[Environment variables](docs/web/environment-variables.md) ·
[Testing — CI](docs/web/testing.md#continuous-integration)_

```bash
cd deploy/compose && ./generate-env.sh .env.dev && cd ../..
docker compose --env-file deploy/compose/.env.dev -f deploy/compose/docker-compose.dev.yaml up --build -d

cd deploy/compose && ./generate-env.sh .env.test && cd ../..
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml up -d
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml wait api-specs unit-tests web-tests
docker compose --env-file deploy/compose/.env.test -f deploy/compose/docker-compose.test.yaml down -v
```

- Generate env files with `deploy/compose/generate-env.sh` (it randomizes secrets); a hook blocks
  `cp deploy/compose/.env.example`.
- Results land in `deploy/compose/test-results/`, not `./test-results/`.
- `--abort-on-container-exit` is deliberately avoided: the one-shot `schema-application*`,
  `pipeline`, and `pipeline-transform-load` jobs exit mid-run and would end the
  run early.
- CI is `.gitlab-ci.yml` plus `.gitlab/ci/*.yml`, on a self-hosted shell-executor runner tagged
  `self-hosted`. .NET and Node run in containers through `.gitlab/ci/scripts/in-container.sh`.
- CI YAML holds no inline shell. Each `script`, `before_script` and `after_script` entry calls
  one executable `.sh` file in `.gitlab/ci/scripts/` (`#!/usr/bin/env bash`, `set -euo pipefail`,
  a header comment with purpose and usage). The script sets its own working directory, because
  `after_script` starts a new shell. Add a new script to the job's `rules:changes` paths.
  Run `shellcheck -x` on changed scripts.
- In an MR, `.gitlab/ci/tests.yml` runs a suite only when its paths change, so a test job may
  legitimately not run. All suites run on pushes to `development`; a push to `production` runs no tests (the commit already passed). `format` checks only changed files, per language: prettier for `apps/web` and `docs/`, csharpier for .NET.
  `doc-drift-map` runs on every MR and fails if a glob in the `doc-drift` skill's path map matches no tracked file.
- `deploy-production` is a manual job on `production` pipelines. It runs
  `deploy/ansible/playbooks/deploy.yml` in a container built from `deploy/ansible/Dockerfile`,
  with protected File variables `DEPLOY_*` ([Ansible — Deploy from GitLab CI](docs/web/ansible.md#deploy-from-gitlab-ci)).
  Never print or commit the inventory, vault or key that the job writes.
- `publish` runs only on `production` and `v*` tags. `branch-policy` fails any MR into
  `production` whose source is not `development` or that squashes.
- The runner host also runs production (`biergartendata-prod` and the other external volumes).
  CI cleanup (`runner-docker-prune.sh`) removes only dangling images and old build cache.
  Never add a volume prune or `image prune -a` to CI.
- The compose test jobs and `pipeline-tests` share `resource_group: compose-test-env`: the
  stack uses fixed container names, and one of two SQL Servers that start together can crash.

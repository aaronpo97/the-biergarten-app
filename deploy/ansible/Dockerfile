# Ansible controller for the deploy-production CI job (.gitlab/ci/scripts/deploy-production.sh).
# The job builds it from stdin, so the build context holds no inventory or vault file.
FROM python:3.13-slim

ARG ANSIBLE_CORE_VERSION=2.22.1

RUN apt-get update \
  && apt-get install -y --no-install-recommends openssh-client \
  && rm -rf /var/lib/apt/lists/* \
  && pip install --no-cache-dir "ansible-core==${ANSIBLE_CORE_VERSION}"

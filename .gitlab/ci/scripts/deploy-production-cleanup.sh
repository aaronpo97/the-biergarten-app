#!/usr/bin/env bash
# Removes the inventory, vault and SSH key files that deploy-production.sh wrote into the checkout.
# Usage: deploy-production-cleanup.sh   (after_script)
set -euo pipefail

: "${CI_PROJECT_DIR:?}"
rm -f "$CI_PROJECT_DIR/deploy/ansible/inventory.ini" \
  "$CI_PROJECT_DIR/deploy/ansible/group_vars/webservers/vault.yml" \
  "$CI_PROJECT_DIR/deploy/ansible/.ssh_key"

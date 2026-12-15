#!/usr/bin/env bash
# Runs deploy/ansible/playbooks/deploy.yml against the production VPS from a container.
# Usage: deploy-production.sh
#
# Reads these CI/CD variables (type File, protected, environment scope `production`):
#   DEPLOY_SSH_PRIVATE_KEY   SSH key of the inventory's ansible_user
#   DEPLOY_SSH_KNOWN_HOSTS   known_hosts lines for the VPS (ssh-keyscan -p <port> <host>)
#   DEPLOY_INVENTORY         inventory.ini content
#   DEPLOY_VAULT_YML         group_vars/webservers/vault.yml content, plain or ansible-vault encrypted
#   DEPLOY_VAULT_PASSWORD    optional; required when DEPLOY_VAULT_YML is encrypted
# and DEPLOY_IMAGE_TAG (default sha-$CI_COMMIT_SHA) and SKIP_MIGRATE (default false).
set -euo pipefail

: "${CI_PROJECT_DIR:?}" "${CI_COMMIT_SHA:?}"
ansible_dir="$CI_PROJECT_DIR/deploy/ansible"
image_tag="${DEPLOY_IMAGE_TAG:-sha-$CI_COMMIT_SHA}"
skip_migrate="${SKIP_MIGRATE:-false}"
controller=biergarten-ansible:ci

case "$skip_migrate" in
  true | false) ;;
  *)
    echo "ERROR: SKIP_MIGRATE must be true or false, not '$skip_migrate'." >&2
    exit 1
    ;;
esac

require_file() { # <variable name>
  if [ -z "${!1:-}" ] || [ ! -f "${!1}" ]; then
    echo "ERROR: CI/CD variable $1 is missing or is not of type File." >&2
    echo "Set it as a protected File variable for the production environment." >&2
    exit 1
  fi
}
for name in DEPLOY_SSH_PRIVATE_KEY DEPLOY_SSH_KNOWN_HOSTS DEPLOY_INVENTORY DEPLOY_VAULT_YML; do
  require_file "$name"
done

# ansible.cfg and group_vars are found relative to deploy/ansible, so the inventory and
# the vault go there. These paths are gitignored, and deploy-production-cleanup.sh removes them.
install -m 600 "$DEPLOY_INVENTORY" "$ansible_dir/inventory.ini"
install -m 600 "$DEPLOY_VAULT_YML" "$ansible_dir/group_vars/webservers/vault.yml"
# GitLab writes File variables as 0644, and ssh refuses a private key that others can read.
install -m 600 "$DEPLOY_SSH_PRIVATE_KEY" "$ansible_dir/.ssh_key"
# `glab variable set` strips the final newline, and ssh cannot load a key without it
# ("error in libcrypto"). Add the newline when it is missing.
if [ -n "$(tail -c 1 "$ansible_dir/.ssh_key")" ]; then
  echo >> "$ansible_dir/.ssh_key"
fi

docker_args=(
  --rm
  -v "$CI_PROJECT_DIR:$CI_PROJECT_DIR"
  -w "$ansible_dir"
  -v "$ansible_dir/.ssh_key:/run/secrets/ssh_key:ro"
  -v "$DEPLOY_SSH_KNOWN_HOSTS:/run/secrets/known_hosts:ro"
  -e ANSIBLE_CONFIG="$ansible_dir/ansible.cfg"
  -e ANSIBLE_HOME=/tmp/ansible
  -e ANSIBLE_PRIVATE_KEY_FILE=/run/secrets/ssh_key
  -e ANSIBLE_SSH_EXTRA_ARGS="-o UserKnownHostsFile=/run/secrets/known_hosts -o StrictHostKeyChecking=yes"
)

# shellcheck disable=SC2016 # $ANSIBLE_VAULT is the literal header of an encrypted file.
if head -n 1 "$ansible_dir/group_vars/webservers/vault.yml" | grep -q '^\$ANSIBLE_VAULT;'; then
  require_file DEPLOY_VAULT_PASSWORD
  docker_args+=(
    -v "$DEPLOY_VAULT_PASSWORD:/run/secrets/vault_password:ro"
    -e ANSIBLE_VAULT_PASSWORD_FILE=/run/secrets/vault_password
  )
fi

echo "Building the Ansible controller image."
docker build --progress=plain --tag "$controller" - < "$ansible_dir/Dockerfile"

echo "Deploying image_tag=$image_tag (skip_migrate=$skip_migrate)."
docker run "${docker_args[@]}" "$controller" \
  ansible-playbook playbooks/deploy.yml -e "image_tag=$image_tag" -e "skip_migrate=$skip_migrate"

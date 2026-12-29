---
title: Ansible deployment
description: 'Ansible playbooks and roles that deploy, reset and proxy The Biergarten App production stack.'
lastUpdated: 2026-12-28
tags:
  - ansible
  - deployment
  - docker-compose
  - secrets
---

Notes on the `deploy/ansible/` directory.

## Prepare the host

Do these steps one time on each new VPS, before the first deploy.
The commands are for AlmaLinux 10 with SELinux enforcing and firewalld.
Replace `<port>`, `<host>` and `<key>` with your values.

| Requirement                          | Reason                                                        |
| ------------------------------------ | ------------------------------------------------------------- |
| Docker Engine and Compose plugin     | Preflight runs `docker version` and `docker compose version`. |
| `net.ipv4.ip_forward = 1`            | Docker starts only when IPv4 forwarding is on.                |
| `ansible_user` (`biergarten-deploy`) | Ansible connects as this user with an SSH key.                |
| Rootless Docker for `ansible_user`   | The playbooks run without `become` and use this daemon.       |
| Python 3                             | Ansible modules run with Python on the host.                  |
| SSH port open, host key recorded     | CI connects with `StrictHostKeyChecking=yes`.                 |

The [host playbooks](#host-playbooks-ansible-project) cover every requirement except the host key.
Use them when you can. Follow the [manual steps](#prepare-the-host-by-hand) on a host without them.

### Make the CI key

Make a key only for CI on your workstation:

```bash
ssh-keygen -t ed25519 -f ~/.ssh/biergarten_ci -N '' -C biergarten-ci
```

- Put the private key in the `DEPLOY_SSH_PRIVATE_KEY` CI/CD variable.
- Only the `.pub` file goes to the host.

### Prepare the host with ansible-project

`ansible-project` defines the `biergarten-deploy` user in `provision/group_vars/webservers.yml`.
Copy the public key to that repository:

```bash
cp ~/.ssh/biergarten_ci.pub <ansible-project>/provision/deploy-keys/biergarten-deploy.pub
```

Then run the provision playbook from `provision/`:

```bash
ansible-playbook playbook.yml --ask-become-pass
```

The run installs Docker and opens SSH port 1997 in firewalld and SELinux.
It creates `biergarten-deploy` with the key, no sudo rule, and a rootless Docker daemon that starts at boot.
It prints the SSH host key fingerprints at the end.
Keep that output for the [host key](#record-the-host-key) step.

To rotate the CI key, replace the content of `biergarten-deploy.pub` and run the playbook again.
The role removes the old key.

### Prepare the host by hand

#### Docker

Install Docker Engine and the Compose plugin from the [official Docker instructions](https://docs.docker.com/engine/install/) for your distribution.
Then turn on IPv4 forwarding and start the service:

```bash
echo 'net.ipv4.ip_forward = 1' | sudo tee /etc/sysctl.d/99-docker.conf
sudo sysctl --system
sudo systemctl reset-failed docker
sudo systemctl enable --now docker
```

#### Deploy user and SSH key

Put the public key on the host:

```bash
sudo useradd -m biergarten-deploy
sudo install -d -m 700 -o biergarten-deploy -g biergarten-deploy /home/biergarten-deploy/.ssh
sudo install -m 600 -o biergarten-deploy -g biergarten-deploy biergarten_ci.pub /home/biergarten-deploy/.ssh/authorized_keys
sudo restorecon -Rv /home/biergarten-deploy/.ssh
```

`restorecon` gives `authorized_keys` the correct SELinux label. With an incorrect label, sshd refuses the key.

#### Rootless Docker

The deploy user runs its own Docker daemon, so the user needs no sudo rule.
Make sure that `/etc/subuid` and `/etc/subgid` have a line for the user. `useradd` on AlmaLinux adds the lines.

```bash
grep ^biergarten-deploy: /etc/subuid /etc/subgid
sudo dnf install -y docker-ce-rootless-extras slirp4netns
sudo loginctl enable-linger biergarten-deploy
sudo machinectl shell biergarten-deploy@ /bin/bash -lc \
  'dockerd-rootless-setuptool.sh install --force && systemctl --user enable --now docker && docker context use rootless'
```

`--force` lets the rootless daemon run next to the system daemon.
`enable-linger` keeps the daemon on after logout and starts it at boot.
`machinectl` opens a login session, which `systemctl --user` needs. `sudo -u` does not open one.

#### SSH port

Open the SSH port in firewalld:

```bash
sudo firewall-cmd --permanent --add-port=<port>/tcp
sudo firewall-cmd --reload
```

If sshd uses a port other than 22, also add the port to SELinux with `sudo semanage port -a -t ssh_port_t -p tcp <port>`.

### Record the host key

Do this step by hand on both paths. CI uses the host key to prove it reached the real host, so check the key over a second channel, apart from the playbook.

Scan the key from your workstation and print its fingerprints:

```bash
ssh-keyscan -p <port> <host> > known_hosts
ssh-keygen -lf known_hosts
```

Compare them with the fingerprints that the provision playbook printed, or with `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub` on the host.
When they match, put the file content in the `DEPLOY_SSH_KNOWN_HOSTS` CI/CD variable.

### Verify the host

```bash
ssh -p <port> -i <key> biergarten-deploy@<host> 'python3 --version && docker info --format "{{json .SecurityOptions}}" && docker compose version'
```

All three commands must succeed.
The `docker info` output must contain `name=rootless`.

## Setup

```bash
cd deploy/ansible
cp inventory.ini.example inventory.ini
cp group_vars/webservers/vault.yml.example group_vars/webservers/vault.yml
$EDITOR group_vars/webservers/vault.yml
ansible-vault encrypt group_vars/webservers/vault.yml
```

- Edit host, port and user in `inventory.ini`.
- Fill in every secret in `vault.yml` before encrypting.
- Set `vault_smtp_host` and `vault_seaweedfs_public_url` in `vault.yml`. Review the other `SMTP_*` values.
- Add `--ask-vault-pass` when `vault.yml` is encrypted.

### Get the files from GitLab CI

When the [CI/CD variables](#deploy-from-gitlab-ci) are set, copy `inventory.ini` and `vault.yml` from them with `glab`.
You must have the Maintainer role or higher. The commands do not print the values.

```bash
cd deploy/ansible
get_var() { # <variable name>
  glab api "projects/:id/variables/$1?filter[environment_scope]=production" |
    python3 -c 'import json, sys; print(json.load(sys.stdin)["value"], end="")'
}
(umask 077 &&
  get_var DEPLOY_INVENTORY > inventory.ini &&
  get_var DEPLOY_VAULT_YML > group_vars/webservers/vault.yml)
```

- `umask 077` makes both files readable only by you.
- The files are gitignored. Do not commit them.
- Add `--ask-vault-pass` when `DEPLOY_VAULT_YML` is encrypted.
- To connect with the CI key, add `--private-key <key>` to each `ansible-playbook` command.

## What it does

- Deploys `deploy/compose/docker-compose.prod.yaml` to a VPS.
- Uses images already published to the GitLab container registry by `.gitlab/ci/publish.yml`.
- Drives Docker through the `docker` CLI. The host needs Docker and the Compose plugin. No Python Docker SDK.
- Uses `ansible.builtin` modules only. `requirements.yml` lists no collections.
- Run from `deploy/ansible/` so `ansible.cfg` applies (inventory, `roles_path`, pipelining).

## Layout

| Path                              | Purpose                                                         |
| --------------------------------- | --------------------------------------------------------------- |
| `ansible.cfg`                     | Inventory path, roles path, SSH pipelining, `become` off        |
| `inventory.ini`                   | Host, port, user. Gitignored. Copy from `inventory.ini.example` |
| `group_vars/webservers/vars.yml`  | Non-secret settings and the `biergarten_env` map                |
| `group_vars/webservers/vault.yml` | Secrets (`vault_*`). Gitignored. Encrypt with `ansible-vault`   |
| `playbooks/deploy.yml`            | Deploy (role `biergarten`)                                      |
| `playbooks/reset.yml`             | Wipe stack and data volumes                                     |
| `playbooks/nginx.yml`             | Reference nginx vhost (role `biergarten_nginx`)                 |
| `roles/biergarten/`               | Deploy tasks, defaults, `env.prod.j2`                           |
| `roles/biergarten_nginx/`         | Reference vhost, handlers, template                             |

## Variables

### Run-time flags (`-e`)

| Flag              | Default        | Meaning                                         |
| ----------------- | -------------- | ----------------------------------------------- |
| `image_tag`       | none, required | `sha-<40 hex>`, semver without `v`, or `latest` |
| `biergarten_init` | `false`        | First deploy: create volumes and seed           |
| `confirm_seed`    | `false`        | Must be `true` when `biergarten_init=true`      |
| `skip_migrate`    | `false`        | Skip the schema job (rollbacks)                 |
| `confirm_wipe`    | `false`        | Required by `reset.yml`                         |

### Role defaults

`roles/biergarten/defaults/main.yml`:

- `biergarten_init`, `confirm_seed`, `skip_migrate`: `false`.
- `biergarten_health_url`: `http://127.0.0.1:5656/healthz`.
- `biergarten_wait_timeout`: `300` seconds for `compose up --wait`.
- `biergarten_image_tag_pattern`: regex that validates `image_tag`.

### Group variables

`group_vars/webservers/vars.yml`:

- `biergarten_deploy_dir`: `~/the-biergarten-app` in the home of `ansible_user`.
- `biergarten_compose_files`: prod, migrate and seed compose files.
- `biergarten_volumes`: `biergartendata-prod`, `seaweedfsdata-prod`, `dataprotection-prod`.
- `container_registry`: `registry.gitlab.com`.

### `biergarten_env`

- Rendered into `.env.prod` by `env.prod.j2`.
- Mirrors `deploy/compose/.env.example`, without `DB_CONNECTION_STRING` and the `FEATURED_BREWERY_*` variables. Compose supplies the defaults for those variables. See [Environment Variables](../environment-variables/).
- `SMTP_HOST` and `SEAWEEDFS_PUBLIC_URL` come from `vault_smtp_host` and `vault_seaweedfs_public_url`. Preflight fails while either is empty.
- `SEAWEEDFS_PUBLIC_URL` must be reachable from browsers. Download URLs are signed against it.
- The host proxy must route that URL to port `8333` of `seaweedfs`. `docker-compose.prod.yaml` publishes only the `web` port, so this route needs a published `seaweedfs` port first.

### Vault secrets

- `vault_registry_username`, `vault_registry_token` (GitLab project deploy token with only `read_registry`).
- `vault_db_password`, `vault_access_token_secret`, `vault_refresh_token_secret`, `vault_confirmation_token_secret`, `vault_session_secret`.
- `vault_smtp_username`, `vault_smtp_password`.
- `vault_seaweedfs_access_key_id`, `vault_seaweedfs_secret_access_key`.
- Values that go into `.env.prod` must not contain a single quote or newline (preflight checks).
- Generate with `openssl rand -base64 32`.

## Deploy

```bash
ansible-playbook playbooks/deploy.yml --ask-vault-pass -e image_tag=sha-<40hex>
ansible-playbook playbooks/deploy.yml --ask-vault-pass -e image_tag=1.4.0
```

Accepted `image_tag` values:

| Source               | Tag                                |
| -------------------- | ---------------------------------- |
| Push to `production` | `sha-<40-hex commit>`              |
| Git tag `v1.4.0`     | `1.4.0`, or `sha-...`, or `latest` |

## Deploy from GitLab CI

The `deploy-production` job (`.gitlab/ci/deploy.yml`) runs `playbooks/deploy.yml` from the runner.
It runs in each `production` pipeline after `publish`, and it starts only when you click **Run**.
It deploys `image_tag=sha-<pipeline commit>`.

```
push to production → publish (sha-<commit> images) → deploy-production (manual) → Ansible over SSH → VPS
```

- `.gitlab/ci/scripts/deploy-production.sh` builds the controller image from `deploy/ansible/Dockerfile` (pinned `ansible-core`) and runs the playbook in it.
- The job writes `inventory.ini`, `vault.yml` and a `0600` copy of the SSH key (`.ssh_key`) into `deploy/ansible/`, and `deploy-production-cleanup.sh` removes them in `after_script`.
  The job copies the key because GitLab writes File variables with mode `0644`, and ssh does not use a key that other users can read.
  `glab variable set` removes the final newline of the key, and ssh cannot load a key without it (`error in libcrypto`).
  The job adds the newline to the copy when it is missing.
- `resource_group: production` runs one deploy at a time.
- The job records a deployment in the `production` environment (**Operate → Environments**).
- The playbook runs without `become`. `ansible_user` needs no sudo rule.
- SSH checks the host key against `DEPLOY_SSH_KNOWN_HOSTS` (`StrictHostKeyChecking=yes`).
- [Prepare the host](#prepare-the-host) gives the steps for the user, the key, rootless Docker and the host key.

### CI/CD variables

Add each variable in **Settings → CI/CD → Variables**.
Set type **File**, **Protected**, and environment scope `production`.
Protect the `production` branch, so that only its pipelines can read the variables.

| Variable                 | Required                  | Content                                                             |
| ------------------------ | ------------------------- | ------------------------------------------------------------------- |
| `DEPLOY_SSH_PRIVATE_KEY` | Yes                       | Private key of `ansible_user`. Use a key only for CI.               |
| `DEPLOY_SSH_KNOWN_HOSTS` | Yes                       | Output of `ssh-keyscan -p <port> <host>`. Check the fingerprints.   |
| `DEPLOY_INVENTORY`       | Yes                       | The content of `inventory.ini`                                      |
| `DEPLOY_VAULT_YML`       | Yes                       | The content of `vault.yml`, plain or encrypted with `ansible-vault` |
| `DEPLOY_VAULT_PASSWORD`  | If the vault is encrypted | The vault password                                                  |

The job fails before it connects when a required variable is missing or is not of type **File**.

### Job variables

| Variable           | Default        | Meaning                                         |
| ------------------ | -------------- | ----------------------------------------------- |
| `DEPLOY_IMAGE_TAG` | `sha-<commit>` | Image tag to deploy. Same rules as `image_tag`. |
| `SKIP_MIGRATE`     | `false`        | `true` skips the schema job (rollbacks)         |

Set them in the manual job form before you click **Run**.
For a rollback from CI, use **Build → Pipelines → Run pipeline** on `production` with
`DEPLOY_IMAGE_TAG=<previous>` and `SKIP_MIGRATE=true`, then run `deploy-production`.
The same [rollback limits](#rollback) apply: the compose files come from the pipeline commit.

First deploy (`biergarten_init`), `reset.yml` and `nginx.yml` stay manual commands from a workstation.

## Deploy flow

Tasks run in this order (`roles/biergarten/tasks/main.yml`):

| Step            | Tag         | Notes                                                                                                           |
| --------------- | ----------- | --------------------------------------------------------------------------------------------------------------- |
| `preflight.yml` | `preflight` | Validates tag, flags, required settings, secret characters, Docker and Compose                                  |
| `files.yml`     | `files`     | Creates the deploy dir (`0750`), copies compose files, templates `.env.prod` (`0600`)                           |
| `login.yml`     | `login`     | `docker login registry.gitlab.com` from Vault. Credentials persist in `~/.docker/config.json` of `ansible_user` |
| `pull.yml`      | `pull`      | Pulls images for all three compose files                                                                        |
| `init.yml`      | `init`      | Only with `biergarten_init`. Creates missing external volumes                                                   |
| `up_db.yml`     | `up`        | `up -d --wait sqlserver seaweedfs`                                                                              |
| `migrate.yml`   | `migrate`   | Runs `schema-application`, then `schema-application-staging`. Skipped by `skip_migrate`                         |
| `seed.yml`      | `init`      | Only with `biergarten_init`. Runs `pipeline-transform-load`                                                     |
| `up_all.yml`    | `up`        | `up -d --wait` for the full stack                                                                               |
| `post.yml`      | `post`      | Polls `/healthz` (12 tries, 5 s), then prints `compose ps`                                                      |

Notes:

- The migration runs before the new API starts, so the API never meets an old schema.
- `deploy.yml` sets `IMAGE_TAG` once as play-level `environment`.
- `--tags` runs only the named tasks. Skipping `files` is rarely wise.
- `.env.prod` is overwritten on every run. Vault must hold every secret first.

## First deploy

```bash
ansible-playbook playbooks/deploy.yml --ask-vault-pass -e image_tag=sha-<40hex> \
  -e biergarten_init=true -e confirm_seed=true
```

- Creates the three external volumes, applies the schema, seeds, starts the stack.
- Seed content is AI-generated. Keep `AiDisclosureDialog` in the frontend.
- `dataprotection-prod` holds the ASP.NET DataProtection key ring (`/keys` in `api`) across restarts. Session cookies and tokens use the secrets in `.env.prod`.

## Fresh start

```bash
ansible-playbook playbooks/reset.yml --ask-vault-pass -e confirm_wipe=true
```

- Asserts `confirm_wipe=true`.
- Runs `compose down --remove-orphans` when `.env.prod` exists.
- Force-removes any container still holding a data volume.
- Runs `docker volume rm -f` on all three volumes.
- Destroys database rows, uploads and the key ring.
- Redeploy with `biergarten_init=true` and `confirm_seed=true`. A new `vault_db_password` becomes the `sa` password.

## Rollback

```bash
ansible-playbook playbooks/deploy.yml --ask-vault-pass -e image_tag=<previous> -e skip_migrate=true
```

- Schema changes are forward-only.
- An older schema image against a newer database can be blocked (`BlockOnPossibleDataLoss=true`).
- Reverse data changes by hand if needed.
- Ansible deploys the compose files from the commit you run it from, and those files name the
  images. The images were renamed in #769 (for example `api-core` → `api`, `frontend` → `web`),
  and tags from before the rename exist only under the old names, in `ghcr.io`. To roll back to
  such a tag, check out a commit from before the rename. Then run the playbook from that checkout,
  with `vault_ghcr_username` and `vault_ghcr_token` in the vault.
- The "up" task passes `--remove-orphans`, so containers of a renamed or removed service stop
  and free their host ports.

## Host playbooks (ansible-project)

A separate repository, [`aaronpo97/ansible-project`](https://gitlab.com/aaronpo97/ansible-project), sets up the shared VPS and owns its live nginx config.
Run it before the first deploy. Run it again when the host or the proxy config changes.

| Path                                  | Purpose                                                                                                     |
| ------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| `provision/playbook.yml`              | Base host: EPEL and CRB, nginx, Docker, firewalld, SELinux, fail2ban, SSH hardening, `dnf-automatic`        |
| `deploy-apps/deploy-nginx-config.yml` | Renders every vhost, issues the SAN certificate (`cert-name ayerble.com`), runs health checks               |
| `deploy-apps/domains/<domain>.yml`    | One file per domain. `thebiergarten.app.yml` proxies to `127.0.0.1:5656` and redirects `archive.` to Vercel |

What the provision playbook changes on the host:

- SSH moves to port 1997. `/etc/ssh/sshd_config.d/00-hardening.conf` turns off password and root login.
- Docker manages its own NAT rules and turns on IPv4 forwarding.
- Docker binds published ports to `127.0.0.1` by default. Only nginx is reachable from outside.
- `sshd` accepts only the `ansible_user` of that repository and the users in `deploy_users` (`AllowUsers`).
- `biergarten-deploy` gets a restricted SSH key (no forwarding, no PTY), no sudo rule, and a rootless Docker daemon. See [Prepare the host with ansible-project](#prepare-the-host-with-ansible-project).
- nginx can connect only to the ports in `app_ports`, which include `5656`.

To change the public hostname or the upstream port of the app, edit `deploy-apps/domains/thebiergarten.app.yml` there and run `deploy-nginx-config.yml`.
Use the same port as `biergarten_health_url` and the `web` service in `docker-compose.prod.yaml`.

## nginx reference role

- Copy of the `thebiergarten.app` vhost. Not part of the normal deploy.
- The live config and the SAN certificate (`cert-name ayerble.com`) belong to [ansible-project](#host-playbooks-ansible-project).
- The role refuses to run unless `-e biergarten_nginx_apply=true`.
- `vhost.yml` backs up the existing conf (when present), renders, tests and reloads. On failure it restores the backup or removes the new file.
- The 443 block renders once the certificate exists. With `biergarten_nginx_manage_cert`, the role runs certbot before it reloads nginx. On a new host, first run the role with this flag off to load the vhost. Then run it again with the flag on. If you create the certificate outside the role, run the role again after the certificate exists.
- Certbot is off by default (`biergarten_nginx_manage_cert`). List every domain in `biergarten_nginx_cert_domains` when enabling it.
- nginx needs SELinux permission to connect to the upstream port. Label the port `http_port_t`, or turn on `httpd_can_network_connect`.

## Troubleshooting

- `Cannot connect to the Docker daemon`: the rootless daemon of `ansible_user` is not on. Run `systemctl --user status docker` in a `machinectl shell` session as that user.
- `Missing sudo password` from `nginx.yml`: that role needs root. Run it as an admin user with `--ask-become-pass`.
- `Check docker` fails: examine the rootless daemon. Run `journalctl --user -u docker` in a `machinectl shell` session as `ansible_user`.
- The system Docker service stops with `IPv4 forwarding is disabled`: set `net.ipv4.ip_forward = 1`. See [Docker](#docker).
- `biergarten_env.X is empty`: set `vault_smtp_host` and `vault_seaweedfs_public_url` in `vault.yml`.
- `image_tag is required`: pass `-e image_tag=...`.
- Changing `vault_db_password` leaves an existing `sa` password unchanged. Recreate the volume or change it inside SQL Server.
- `docker compose run` takes no `--no-build` on older Compose. The tasks omit it for `run`.

## Risks

- Never run the nginx playbook against the shared host.
- The reset playbook is destructive and unrecoverable without a backup.
- The registry deploy token lives in `~/.docker/config.json` of `ansible_user`. Keep it read-only.

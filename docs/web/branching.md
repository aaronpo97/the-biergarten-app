---
title: Branch strategy
description: 'How changes move from work branches to development and from development to production.'
lastUpdated: 2026-12-30
tags:
  - git
  - gitlab
  - ci
  - deployment
---

The project has two long-lived branches.
All work goes into `development` first.
Only `development` goes into `production`.

| Branch        | Purpose                                                       | Gets changes from                            | Merge method               |
| ------------- | ------------------------------------------------------------- | -------------------------------------------- | -------------------------- |
| `development` | Integration branch and GitLab default branch.                 | Work branches, through a merge request.      | Squash, then fast-forward. |
| `production`  | The code that runs in production. CI publishes its images.    | `development` only, through a merge request. | Fast-forward. No squash.   |
| Work branch   | One issue: a feature, bug fix, refactor, task or docs change. | Your commits.                                | Not applicable.            |

Nobody pushes directly to `development` or `production`.
Each change goes through a merge request (MR).

## Features, bug fixes, refactors and other changes

Features, bug fixes, refactors, tasks and docs changes all use the same steps.

1. Create a branch from `development`:

   ```bash
   git switch development
   git pull
   git switch -c <area>/<short-name>
   ```

2. Push the branch and open an MR into `development`.
   `development` is the default branch, so new MRs target it.
3. Wait for the MR pipeline to pass.
4. Merge with **Squash commits** on.
   Each MR becomes one commit on `development`, with the subject `<MR title> (!N)`.

The project uses the fast-forward merge method.
If `development` moved after you branched, select **Rebase** on the MR before you merge.

## Release to production

A release is an MR from `development` into `production`.
Create it with the GitLab API:

```bash
glab api -X POST "projects/:id/merge_requests" \
  -f source_branch=development -f target_branch=production \
  -f title="Release $(date +%Y-%m-%d)" \
  -F squash=false -F remove_source_branch=false
```

Then fill in the description with `.gitlab/merge_request_templates/Release.md`.

The command turns off **Squash commits** and **Delete source branch**.
`glab mr create` has no option to turn squash off, and the project turns squash on by default.

- **Squash commits** must stay off.
  A squash makes one new commit on `production` that `development` does not have.
  The next release then cannot fast-forward.
- **Delete source branch** must stay off, so `development` is kept.

If you create the MR in the GitLab UI, turn both options off before you merge.
Wait for the MR pipeline to pass, then merge.

GitLab fast-forwards `production` to the tip of `development`.
No merge commit is made, and the history stays linear.
After the merge, both branches point to the same commit.

`production` gets commits only from `development`, so `production` is always an ancestor of
`development`.
The release MR does not need a rebase.

Fixes for production also go through `development` first, then a release MR.

## Pipelines

| Event                               | Jobs                                                                                                                                                                        |
| ----------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| MR into `development`               | `format` on changed files, `doc-drift-map`. Test suites whose paths changed.                                                                                                |
| MR into `production`                | `branch-policy`, `format`, `doc-drift-map`, and test suites whose paths changed.                                                                                            |
| Push to `development` (an MR merge) | All test suites.                                                                                                                                                            |
| Push to `production` (a release)    | `publish` (images tagged `sha-<commit>`). `docs-pages` when docs change. Manual `deploy-production` ([Ansible — Deploy from GitLab CI](../ansible/#deploy-from-gitlab-ci)). |
| Push of a `v*` tag                  | `publish` (images tagged with the version and `latest`).                                                                                                                    |
| Push to `docs`                      | `docs-pages` when docs change.                                                                                                                                              |
| **Run pipeline** in the GitLab UI   | `docs-pages`, and the push jobs of the selected branch or tag.                                                                                                              |

A push to `production` runs no tests.
The fast-forward moves `production` to a commit that already passed on `development`.
The release MR pipeline also tests that commit before the merge.

[Testing — Continuous integration](../testing/#continuous-integration) lists the paths for each
suite.
[Docker — Publishing images](../docker/#publishing-images-gitlabcipublishyml) lists the image tags.

## Enforcement

GitLab has no setting that limits which branch can target another.
The `branch-policy` job (`.gitlab/ci/branch-policy.yml`) does this check.
It runs in each MR into `production` and fails when:

- the source branch is not `development`,
- the source branch is in a fork, or
- **Squash commits** is on.

The job reads the squash option when the pipeline starts.
If you change the option after that, run the pipeline again.

The project settings complete the rules:

| Setting                                  | Value                                                                    |
| ---------------------------------------- | ------------------------------------------------------------------------ |
| Default branch                           | `development`                                                            |
| Merge method                             | Fast-forward merge                                                       |
| Squash commits when merging              | Encourage (on by default, can be turned off)                             |
| Pipelines must succeed                   | On                                                                       |
| Protected `development` and `production` | Allowed to push: No one. Allowed to merge: Maintainers. Force push: off. |

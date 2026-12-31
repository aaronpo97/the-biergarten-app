---
paths:
    - '.gitlab/**'
    - '.gitlab-ci.yml'
---

# GitLab workflow

Work is tracked in the GitLab project `aaronpo97/the-biergarten-app` (private).
Use `glab` for all project operations.
Milestones group issues by slice of product, so several are open at once and an `S`-number is a
label, not an order. Labels beyond defaults: `segment:*`, `area:*`, `priority:*`, `blocked`,
`needs refinement`, `decision` (needs a product decision). `glab label list` and
`glab api "projects/:id/milestones"` give current values.

<!-- TODO(gitlab-migration): record here what tracks the Status, Priority and Size of issues
     (for example issue board lists, labels or weight). -->

- Each MR needs one issue. Pick the template in `.gitlab/issue_templates/` by the kind of work:

    | Work                                              | Template                   | Labels            |
    | ------------------------------------------------- | -------------------------- | ----------------- |
    | New behaviour, for app users or for operators     | `feature_request.md` (BDD) | `feature` + `BDD` |
    | Defect                                            | `bug_report.md`            | `bug`             |
    | Engineering work with no new behaviour for anyone | `task.md`                  | `task`            |

    Operators are users too. New behaviour for the maintainer who runs the app (for example a CI
    deploy job) is a story with an "As a maintainer" user story. Refactors, script moves and
    dependency updates are tasks.

    Each template applies its labels with a `/label` quick action. Add an area label and a
    `priority:*` label.

- The BDD template has User Story, numbered Given-When-Then criteria, Subtasks and Context.
  The bug template has Steps to Reproduce, Expected and Actual Behaviour.
  The task template has Goal, Done When and Subtasks.
- Fill in the MR template (`.gitlab/merge_request_templates/Default.md`): `Closes #N` to close the issue on merge, a ` ```release-note `
  block for user-facing changes. The `merge-request-descriptions` skill covers house style.
- GitLab refers to issues as `#N` and to MRs as `!N`.
- Branches ([Branch strategy](docs/web/branching.md)): MRs for features, bug fixes,
  refactors, tasks and docs target `development` (the
  default branch) and squash-merge with `!N` in the subject. Only `development` merges into
  `production`, by fast-forward with squash off. There is no `main` branch.

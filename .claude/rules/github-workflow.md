---
paths:
  - ".github/**"
---

# GitHub workflow

Work is tracked in `aaronpo97/the-biergarten-app` (private) and GitHub Project #3, with `Status`
(Backlog / Ready / In progress / In review / Done), `Priority` (P0–P2), and `Size` (XS–XL) fields.
Milestones group issues by slice of product, so several are open at once and an `S`-number is a
label, not an order. Labels beyond defaults: `segment:*`, `area:*`, `priority:*`, `blocked`,
`needs refinement`, `decision` (needs a product decision). `gh label list` and
`gh api repos/aaronpo97/the-biergarten-app/milestones` give current values.

- Each PR needs one issue on the project. Pick the template by the kind of work:

  | Work | Template | Labels |
  | --- | --- | --- |
  | New behaviour | `feature_request.md` (BDD) | `feature` + `BDD` |
  | Defect | `bug_report.md` | `bug` |
  | Engineering work with no user-facing change | `task.md` | `task` |

  Add an area label and add the issue to GitHub Project #3.
- The BDD template has User Story, numbered Given-When-Then criteria, Subtasks and Context.
  The bug template has Steps to Reproduce, Expected and Actual Behaviour.
  The task template has Goal, Done When and Subtasks.
- Fill in `.github/pull_request_template.md`: `Fixes #N` to auto-close, a ` ```release-note `
  block for user-facing changes. The `pull-request-descriptions` skill covers house style.
- PRs are squash-merged into `main` with the PR number in the subject.

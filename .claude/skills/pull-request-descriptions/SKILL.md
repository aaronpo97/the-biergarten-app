---
name: pull-request-descriptions
description: Write, review or improve pull request titles and descriptions (what and why, approach,
    testing, compatibility, linked issues, release notes), based on practice from Google,
    Kubernetes, .NET, GitHub, Git and Conventional Commits. Use this skill whenever the user
    asks to open, draft, write, summarise, polish or review a PR or pull request description
    or title, asks for a PR summary from a branch or diff, or says things like "write up
    this change", "describe these changes" or "fill in the PR template", even if they never
    say "description".
---

# Writing pull request descriptions

A pull request description is a permanent record of a change. It is read first by
reviewers, and later by engineers who are trying to understand why the code looks the way
it does. It must answer two questions on its own:

1. **What** is changing? Enough that a reader understands the change without reading the
   whole diff.
2. **Why** is it changing? The context, the problem, and the decisions that the code alone
   does not reveal.

Everything else in this skill supports those two answers.

## Workflow

### 1. Establish the facts from evidence

Describe what the change actually does, not what the branch name or the author's intent
suggests.

- Read the diff against the base branch (for example `git diff <base>...HEAD`) and the
  commit log (`git log <base>..HEAD`).
- Read the linked issue or ticket, if there is one, to capture the motivation.
- If the diff cannot be accessed, ask the user for it or for a summary. Do not invent
  details.

### 2. Follow the repository's own conventions first

Repository rules override this skill.

- Look for `.github/pull_request_template.md`, `pull_request_template.md`,
  `docs/pull_request_template.md` or a `PULL_REQUEST_TEMPLATE/` folder. If one exists,
  fill in every section of it and keep its headings.
- Check `CONTRIBUTING.md` and a handful of recently merged PRs for title style (prefixes,
  capitalisation, issue-reference format).
- If no template exists, use `assets/pull_request_template.md` as the structure.

### 3. Write the title

- Make it a short, specific summary of what the PR does, and make it stand alone in a list
  of titles.
- Write it in the imperative mood, as if giving an order to the codebase: "Remove the size
  limit on the message freelist", not "Removing..." or "Fixed...". A useful test is to
  complete the sentence "If applied, this change will ...".
- Omit the trailing full stop.
- Aim for 50 characters or fewer and stay within 72. These are the limits that Kubernetes
  and .NET publish for commit subjects; they are a sensible guide for titles because a
  squash merge may reuse the title as the commit subject.
- Add an area or type prefix only when the repository uses one (for example `router: ...`,
  or `fix(parser): ...` under Conventional Commits). Follow the repository's casing
  convention. Sources differ on whether the first word is capitalised.
- Reject vague titles such as "Fix bug", "Fix build", "Phase 1", "Add convenience
  functions" or "Moving code from A to B". Name the bug, and say what was done.

### 4. Write the body

Use this order. Include a section only when it has something useful to say.

| Section                    | Content                                                                                                                              |
| -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------ |
| **Summary**                | The what and the why, as short sentences or bullet points. Problem first, then the outcome.                                          |
| **Related issues**         | Closing keywords and links (see step 5).                                                                                             |
| **Approach and context**   | How it works, why this approach, alternatives rejected, known shortcomings, follow-up work, relevant benchmarks or design documents. |
| **Testing**                | What was actually run and observed (see step 7).                                                                                     |
| **Compatibility and risk** | Breaking changes, deprecations, migration path, configuration, data or rollback concerns (see step 6).                               |
| **User-facing change**     | A release-note sentence, or "None".                                                                                                  |
| **Notes for reviewers**    | Where to start, what needs scrutiny, how generated or bulk changes were produced, screenshots for visual changes.                    |

Writing guidance:

- Keep sentences short. One idea per sentence. A reader should never have to re-read a
  sentence to get the idea.
- Default to bullet points ("jot notes") over paragraphs. Use a paragraph only for the one
  or two sentences that frame the problem; everything else — approach, testing,
  compatibility, reviewer notes — is a list.
- If a sentence needs a comma to join two ideas, split it into two bullets instead.
- Describe the problem in the present tense ("The parser fails when ...") and the change
  in the imperative or plain present tense. Avoid "Currently" and "I changed".
- Explain the reasoning rather than narrating the diff. Reviewers can see which lines
  changed; they cannot see why.
- Mention shortcomings honestly. A known limitation stated by the author builds trust and
  saves review time.
- Summarise the essential points of external links in the text. Links may be inaccessible
  to future readers because of access controls or retention policies.
- Write for a reader with no prior context, in clear and measured prose. Avoid promotional
  language.
- Match the repository's language variant. If there is no convention, use the variant the
  user writes in.

### 5. Link issues correctly

- Use a closing keyword (`close`, `closes`, `closed`, `fix`, `fixes`, `fixed`, `resolve`,
  `resolves`, `resolved`) followed by the reference, in the PR description: `Fixes #123`.
- For an issue in another repository use `Fixes owner/repo#123`. For several issues,
  repeat the keyword for each: `Fixes #10, fixes #11`.
- Closing keywords only take effect when the PR targets the repository's default branch.
- Use "Related to #123" when the PR should not close the issue (for example, partial
  progress, or a flaky-test fix).
- Do not put closing keywords or `@mentions` in commit messages if the project forbids it.
  Kubernetes blocks keywords in commit messages and notes that mentions re-notify people
  on every update.

### 6. Flag breaking changes, deprecations and release notes

- State plainly whether the change is breaking. If it is, describe what breaks, who is
  affected, and how to migrate. Under Conventional Commits, mark it with `!` after the
  type or a `BREAKING CHANGE:` footer.
- For deprecations, name what is deprecated and the recommended replacement.
- If the project uses release notes, write one or two plain sentences from the user's
  point of view. Write "None" when there is no user-facing change. If upgrading users must
  act, say that action is required.
- Some projects reject breaking changes outright or require an issue and design discussion
  first. The .NET runtime, for example, states that contributions with breaking changes
  will be rejected and asks for an issue and API review before any API addition. If the
  diff suggests this applies, say so to the user.

### 7. Report testing honestly

- State only what was actually run and what was observed. Never claim tests passed, or
  imply manual verification, unless there is evidence in this session or the user has told
  you so.
- If testing was not done, or only partly done, say so and say what remains. Where
  evidence is missing, leave a clearly marked placeholder for the author to complete, for
  example `TODO(author): confirm manual test on Windows`.
- For a bug fix, note the test that fails without the fix.

### 8. Disclose AI assistance when required

If the repository's template or contributing guide asks for disclosure of AI use, complete
it accurately. Kubernetes' current template includes an "AI usage disclosure" section. The
author remains responsible for understanding and verifying every change, so do not
describe changes the author could not explain.

### 9. Review before finalising

- Does the title read as an imperative, standalone summary?
- Could a stranger understand the what and the why from the Summary alone?
- Is every sentence short, with one idea each? Is everything beyond the opening frame a
  bullet, not a paragraph?
- Does every statement match the diff? Cross-check names, counts, file paths and
  behaviours.
- Is the PR a single logical change? If the description needs many "and"s or unrelated
  sections, recommend splitting the PR (see below).
- After review feedback changes the code, re-read the description and update it so it
  still reflects what the PR does.

## Scope and size

A description can reveal a PR that is too broad.

- Do not mix unrelated changes in one PR. A style change should never be bundled with a
  bug fix (.NET runtime guidance).
- Small PRs are reviewed faster and are more likely to be correct. Kubernetes states a
  preference for many small, obvious PRs over a few unreviewable ones.
- If the description grows long, treat it as a signal to split the change into
  finer-grained pieces (Git guidance).
- Use a Draft PR for work in progress; a `[WIP]` title prefix is an alternative that .NET
  and Kubernetes both document.

## Anti-patterns

- Restating the diff line by line instead of explaining intent.
- A title or body that only says what the code does ("Update file") and not why.
- Links with no summary of their content.
- Claiming verification that did not happen.
- Leaving template headings in place with unedited placeholder text.
- Describing the PR as originally written after review has materially changed it.

## Further material

- `assets/pull_request_template.md`: the default template to use when the repository has
  none.
- `references/examples.md`: worked examples (bug fix, refactor, feature with a breaking
  change), and weak versus strong descriptions.
- `references/sources.md`: the sources behind this guidance, what was taken from each, and
  where they disagree. Read it when the user asks why a rule exists or when a repository's
  convention conflicts with this skill.

## Summary

<!--
State WHAT is changing and WHY, in two to five sentences.
A reader should understand the change without opening the diff.
Describe the problem first, then the outcome.
-->

## Type of change

<!-- Tick the one option that best describes this MR. -->

- [ ] Bug fix
- [ ] New feature
- [ ] Refactor (no change in behaviour)
- [ ] Performance improvement
- [ ] Documentation
- [ ] Tests only
- [ ] Build, CI or dependency update
- [ ] Other (please specify):

## Related issues

<!--
Link the issue(s) this MR relates to. Use one keyword per issue so that each is closed on merge:

  Fixes #123
  Fixes #124, fixes #125
  Fixes group/other-project#456

Closing keywords only take effect when the MR targets the repository's default branch.
Use "Related to #123" if the MR should not close the issue.
Every MR links one issue (BDD, bug or task) that is on the project.
-->

## Approach and context

<!--
Explain how the change works and why this approach was chosen.
Include, where relevant:
  - The decisions you made that are not obvious from the code.
  - Alternatives you considered and why you rejected them.
  - Known limitations or shortcomings, and any planned follow-up work.
  - Background such as benchmark results or design documents.

Summarise the key points of any external link. Links may be inaccessible to future readers.
-->

## How this was tested

<!--
Describe what you ran and what you observed. Be specific, and state only what you actually did.
For example: the automated tests added or changed, manual steps and their outcome,
environments or platforms covered, and anything you were unable to test.
For a bug fix, note the test that fails without the fix.
-->

## Compatibility and risk

- [ ] This change is backwards compatible.
- [ ] This change is **breaking** (complete the details below).
- [ ] This change deprecates existing behaviour (complete the details below).

<!--
If breaking or deprecating, describe: what changes, who is affected,
and the migration path or recommended alternative.
Also note any deployment, configuration, data migration or rollback considerations.
-->

## User-facing change

<!--
Does this MR change behaviour that users, operators or API consumers will notice?
If not, write "None".
If so, write one or two sentences suitable for release notes, in plain language and from the
user's point of view. If users must take action when upgrading, state clearly that action is required.
-->

```release-note

```

## Notes for reviewers

<!--
Help reviewers focus. For example:
  - Where to start, or a suggested order in which to read the files.
  - Areas where you would particularly value scrutiny, or where you are uncertain.
  - How any mechanical, generated or bulk changes were produced (for example a search-and-replace
    or a code generator), so that reviewers can reproduce the steps.
-->

## Screenshots

<!--
Required for every MR that changes what a user sees. For all other MRs, write "No visual change".

What to include:
  - Before and after of each changed page or component. A new page or component needs only "after".
  - Widths: 390 px (mobile) and 1280 px (desktop).
  - Themes: all four (Lager, Stout, Cassis, Weizen) when the MR changes colours or theme tokens.
    Lager alone for layout, copy or behaviour changes.
  - Each changed state: for example hover, focus, selected, error, empty and loading.
  - A recording for motion or a multi-step flow.

How to capture:
  - Close the AI content notice first.
  - Use seed or mock data only.
  - Crop to the change, and label each image with its page, width and theme.
  - State below which of the items above you did not capture, and why.
-->

| Page or component | Width | Theme | Before | After |
| ----------------- | ----- | ----- | ------ | ----- |
|                   |       |       |        |       |

## Checklist

- [ ] The MR has a single, focused purpose and contains no unrelated changes.
- [ ] The title is a clear, imperative summary of the change (for example, "Add retry to payment client").
- [ ] I have added or updated tests that cover this change.
- [ ] The build succeeds and the tests pass locally.
- [ ] The code follows the existing patterns and style of this repository.
- [ ] I have updated documentation, changelogs or API references where required.
- [ ] For a UI/UX change, the screenshots follow the guidance above.
- [ ] I have reviewed my own diff, and this description reflects the final state of the change.

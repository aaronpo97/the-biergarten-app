<!--
Release MR: `development` into `production`.
Title: "Release YYYY-MM-DD". Add " (2)" for a second release on the same day.
Turn **Squash commits** and **Delete source branch** off.
-->

## Summary

<!-- One or two sentences on what users or operators get from this release. -->

## Changes

<!--
One bullet for each MR in `git log origin/production..origin/development`:
  - Redesign the brewery detail page (!940)
-->

## Related issues

<!-- "Related to #123, #124". The feature MRs close the issues. -->

## Deployment notes

<!--
Database changes and whether a reset is necessary, new or changed settings, and rollback concerns.
Write "None" if there are none.
-->

## User-facing change

```release-note

```

## Screenshots

<!--
"After" images of each visible change, at 390 px and 1280 px.
Reuse the uploads from the feature MRs. Write "No visual change" if there is none.
-->

## Before merging

- [ ] The pipeline of this MR passes.
- [ ] **Squash commits** is off.
- [ ] **Delete source branch** is off.

## After merging

- [ ] The `production` pipeline publishes the images.
- [ ] Run the manual `deploy-production` job.

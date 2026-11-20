# Beer feature: data requirements

Covers `/beers` (`routes/beers.tsx`) and `/beers/:id` (`routes/beer-detail.tsx`).
Both routes are built and live. This document lists what's real vs. filler, and
what backend work closes each gap.

## Status legend

- ✅ **Available**: real data, wired up.
- ⚠️ **Partial**: endpoint exists but is missing a field the design needs.
- ❌ **Missing**: no backend support; page shows filler or local-only state.

## Beers index (`/beers`)

| Field                                          | Status | Source                                                    | Gap                                                                                                                                                                   |
| ---------------------------------------------- | ------ | --------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Signed-in state                                | ✅     | `getOptionalAuth`                                         |                                                                                                                                                                       |
| Beer list (name, brewery, style, ABV/IBU/SRM)  | ❌     | `FILLER_BEERS`                                            | `Features.Beers` is an empty scaffold - see "Cross-cutting" below.                                                                                                    |
| Style family                                   | ❌     | Derived from `STYLE_PROFILES`, a hand-assembled lookup    | No `Beer.BeerStyle` join carrying a family grouping, and `BeerStyle` itself only stores a name and description.                                                       |
| ABV/IBU/SRM "typical for the style" ranges     | ❌     | `STYLE_PROFILES`                                          | See the style-range reconciliation note below.                                                                                                                        |
| Average rating, rating count                   | ❌     | `FILLER_BEERS`                                            | No `BeerPostRating` table.                                                                                                                                            |
| "Trending this week" / "Newly added" strip     | ❌     | `weeklyCheckIns`/`addedDaysAgo` fields, invented          | No check-in table to aggregate from, and `addedDaysAgo` isn't backed by a real `CreatedAt`.                                                                           |
| Quick filters (Session/Hoppy/Dark/Sour/Strong) | ❌     | Client-side predicates over filler fields                 | Work once the fields above are real; no backend change needed beyond that.                                                                                            |
| Style family / brewery / ABV/IBU/SRM filters   | ❌     | Client-side, over the full in-memory `FILLER_BEERS` array | Real breweries use server-side pagination (`brewery-directory.tsx`'s `limit`/`offset`); a real beer catalogue of any size needs the same, plus server-side filtering. |
| Want-to-try (bookmark)                         | ❌     | Local `useState`, lost on reload                          | No bookmark/save-list concept, same shape of gap as brewery likes.                                                                                                    |

## Beer detail (`/beers/:id`)

| Field                                       | Status | Source                                    | Gap                                                                                                                                                             |
| ------------------------------------------- | ------ | ----------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Signed-in state, username                   | ✅     | `getOptionalAuth`                         |                                                                                                                                                                 |
| Hero (name, brewery, place, description)    | ❌     | `FILLER_BEERS`                            | `BeerPost` exists as a domain entity (per CLAUDE.md, with `BrewedById` linking to `BreweryPost`) but nothing exposes it over the API, not even a read endpoint. |
| Vital statistics (ABV, IBU, SRM + ranges)   | ❌     | `FILLER_BEERS` + `STYLE_PROFILES`         | Needs both a real `BeerPost` read and real style ranges - see the reconciliation note below.                                                                    |
| Flavour profile, tasting notes, ingredients | ❌     | `FILLER_BEERS`, only the 4 flagship beers | The other 12 beers render the same empty state a genuinely under-documented beer would show today - a legitimate product state, not a shortcut.                 |
| Ratings (average, histogram)                | ❌     | `FILLER_BEERS`                            | No `BeerPostRating` table. Closest precedent is `BeerPostComment.Rating`, a per-comment field, not a standalone rating.                                         |
| Comments (list + post)                      | ❌     | `FILLER_BEERS`, local state               | `BeerPostComment` table exists (per `BREWERY_HANDOFF.md`'s cross-reference) but has zero query/command/controller wiring.                                       |
| Check-in (rating + format + venue + note)   | ❌     | Local `useState`, lost on reload          | No concept at all. The nearest precedent (`BeerPostComment`) conflates rating with comment text and has no serving-format, venue, or structured-note columns.   |
| Want-to-try (bookmark)                      | ❌     | Local `useState`, lost on reload          | Same gap as the index page.                                                                                                                                     |
| Availability (release type, formats)        | ❌     | `FILLER_BEERS`, only the 4 flagship beers | No columns for either.                                                                                                                                          |
| Where to find it (venues)                   | ❌     | `FILLER_BEERS`, only the 4 flagship beers | Brand-new domain - no venue/stocking concept anywhere in the schema.                                                                                            |
| "More from the brewery"                     | ❌     | `FILLER_BEERS`, hand cross-referenced ids | Needs the same "beers by brewery" query `BREWERY_HANDOFF.md` already asks for.                                                                                  |
| "Similar beers"                             | ❌     | `FILLER_BEERS`, hand cross-referenced ids | Needs the "beers by brewery" query, plus a product decision on what "similar" means (same style? same family? nearest ABV?).                                    |

## Cross-cutting: the Beers feature is empty

`Features.Beers` (backend) has a `.csproj` and nothing else: no query handlers,
no controller, no DTOs. Per CLAUDE.md it is absent from `Biergarten.API.slnx`,
referenced by nothing, and its `RootNamespace` is still `Features.Breweries`.
`BeerPost` exists as a domain entity (with `BrewedById` linking to
`BreweryPost`) but nothing exposes it over the API. This blocks every row in
both tables above, plus:

- The brewery detail page's own beer list and style breakdown
  (`BreweryHandoff.md`'s `FILLER_BEERS`/`FILLER_BEER_STYLES`-style gaps).
- Any future beer-style filter on the brewery directory.

## Known inconsistency: a second filler style-range dataset exists on `feature/beer-styles/prototype`

An unmerged sibling branch, `feature/beer-styles/prototype`, independently built
a Beer Styles page with its own filler ABV/IBU/SRM range table
(`utils/filler-beer-styles.ts`), generated from the real pipeline output at
`web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json/beer-styles.json`. This feature's `STYLE_PROFILES`
(`utils/filler-beers.ts`) copies that branch's numbers verbatim for every style
name that matches, to avoid the two features disagreeing about the same style's
numbers - but two styles keep this page's own, different numbers instead,
because the four flagship beers here were built against them:

- **Czech Pale Lager**: this page uses ABV 4.2–5.8% (from the original design
  prototype); the sibling branch's entry is 3.0–4.1% for the same name.
- **Fruited Gose vs. Gose**: this page's "Fruited Gose" (ABV 4–5.5%, IBU 4–12,
  SRM 3–6) is close to but not identical to the sibling branch's plain "Gose"
  entry (ABV 4.2–4.8%, IBU 5–15, SRM 2–5).

"German Pils" has no match in either source and is hand-invented in both
places independently.

Once `Features.Beers` is real and/or `Beer.BeerStyle` is widened with real
ABV/IBU/SRM ranges (see below), both features should read that one real table
and this divergence disappears by construction. Until then, whichever branch
merges second should reconcile its style-range table against the other's.

## Known duplication: shared UI not yet hoisted to `app/components/ui/`

A few small presentational pieces are implemented independently per feature
folder rather than shared. `PanelCard` and `utils/srm-colour.ts` were the same
interim pattern between this feature and the (now-merged) beer-styles work;
`PanelCard` has since been hoisted to `app/components/ui/PanelCard.tsx` and
`srm-colour.ts` reconciled onto one copy now that both features share a
branch. What's left:

- `components/beers/StarRating.tsx` is a line-for-line copy of
  `features/breweries/components/shared/StarRating.tsx`.
- `components/beers/Avatar.tsx` reimplements the initials-placeholder avatar
  markup already inlined in breweries' `CommentItem.tsx` and as the fallback
  branch of users' `ProfileAvatar.tsx`.
- `components/beers/EmptyState.tsx` (added to de-duplicate this feature's own
  five dashed-border placeholders) is a third, differently-styled sibling of
  `features/users/components/profile/EmptyState.tsx` (a card with padding,
  not a dashed-border inline block) - not a drop-in match today, but another
  candidate for the same future extraction.

None of this is a functional gap; it is frontend cleanup worth doing once a
fuller `app/components/ui/` extraction is in scope, not backend work.

## Summary of backend work

1. Stand up `Features.Beers` end-to-end, following the `Features.Breweries`
   vertical-slice pattern: query handlers, a controller, DTOs for a beer list
   and a single beer read.
2. Add `Features.Beers` to `Biergarten.API.slnx` and fix its `RootNamespace`.
3. Widen `Beer.BeerStyle` with real ABV/IBU/SRM ranges (ideally sourced the
   same way `web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json/beer-styles.json` already sources them) - this
   serves both this feature and `feature/beer-styles/prototype` from one table
   instead of two independently-invented ones.
4. `BeerPostRating` table + an aggregate query (average, count, histogram),
   mirroring whatever shape `BreweryPostRating` (also not yet built, per
   `BREWERY_HANDOFF.md`) ends up taking.
5. Wire up the existing-but-unused `BeerPostComment` table: query, command,
   controller.
6. A new check-in table: rating + serving format + venue + optional note,
   FK'd to `BeerPost` and `UserAccount`.
7. A want-to-try join table (composite `BeerPostId`/`UserAccountId`, like
   `UserFollow`), covering both this page's and the index page's bookmark
   button.
8. Availability columns (release type, formats) on `BeerPost`, or a small
   lookup table if formats should be a shared enum across beers.
9. A brand-new venue/stocking entity - which venues carry which beer, in
   which formats, plus however distance ends up being computed (the
   `BreweryPost` location join is the closest existing precedent).
10. A "beers by brewery" query, reusable by both the brewery detail page and
    this page's "More from the brewery" section.
11. (Product decision, not code) what "similar beers" means - same style,
    same family, nearest ABV, or some combination.
12. Server-side pagination and filtering for the index page once the beer
    catalogue is large enough that shipping the whole list client-side (as
    this filler implementation does) stops being reasonable - mirror
    `brewery-directory.tsx`'s `limit`/`offset` + `useFetcher` pattern.

Once these land, swap `FILLER_BEERS` (`utils/filler-beers.ts`) for loader data
and `authorizedRequest`-based mutations (see `auth.server.ts`), the same way
`BREWERY_HANDOFF.md` describes for `brewery-detail.tsx`.

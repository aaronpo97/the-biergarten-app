# Beer feature: data requirements

Covers `/beers` (`routes/beers.tsx`), `/beers/:id` (`routes/beer-detail.tsx`),
`/beers/new` (`routes/beer-new.tsx`) and `/beers/:id/edit`
(`routes/beer-edit.tsx`). All four read and write through `beers.server.ts`,
which calls the `Biergarten.Api.Features.Beers` slice (`/api/beer`,
`/api/beer-style`). This document lists what is real, what is filler, what is
local-only, and what backend work closes each gap.

## Status legend

- ✅ **Available**: real data, wired up.
- ⚠️ **Partial**: endpoint exists but is missing a field the design needs.
- 🟡 **Filler**: no backend support; the page shows filler from
  `utils/filler-beers.ts`. The filler comes from the beer ID (`getFillerStats`,
  `getFillerDetail`), so each beer shows the same values on every load.
- ❌ **Missing**: no backend support; the page shows local-only state.

## Beers index (`/beers`)

| Field                                      | Status | Source                                                             | Gap                                                                                                            |
| ------------------------------------------ | ------ | ------------------------------------------------------------------ | -------------------------------------------------------------------------------------------------------------- |
| Signed-in state                            | ✅     | `getOptionalAuth`                                                  |                                                                                                                |
| Beer list (name, brewery, style, ABV, IBU) | ✅     | `GET /api/beer?limit=24&offset`                                    | The loader gets 24 beers per page. The grid loads the next page when its end scrolls into view.                |
| Added date ("Newly added", "Newest" sort)  | ✅     | `BeerDto.CreatedAt`                                                |                                                                                                                |
| Add a beer                                 | ✅     | Link to `/beers/new`                                               | Shown to signed-in visitors.                                                                                   |
| SRM colour                                 | 🟡     | `getFillerStats`: a value in the family's colour range             | `BeerPost` has no SRM column.                                                                                  |
| Average rating, rating count               | 🟡     | `getFillerStats`                                                   | API exists; not wired up (#590).                                                                               |
| Style family                               | 🟡     | `getStyleProfile`: `STYLE_PROFILES`, then a word in the style name | `Beer.BeerStyle` has no family column (#376).                                                                  |
| "Trending this week" strip                 | 🟡     | `getFillerStats().weeklyCheckIns`                                  | No check-in table to aggregate (#179).                                                                         |
| Search, sort, quick filters, range filters | 🟡     | Client-side over the loaded pages                                  | Filters and sort apply to the loaded beers only. Server-side filters and sort on `GET /api/beer` replace this. |
| Want-to-try (bookmark)                     | ❌     | Local `useState`, lost on reload                                   | No bookmark/save-list concept (#591).                                                                          |

## Beer detail (`/beers/:id`)

| Field                                       | Status | Source                                                                                   | Gap                                                                                                               |
| ------------------------------------------- | ------ | ---------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| Signed-in state, username                   | ✅     | `getOptionalAuth`                                                                        |                                                                                                                   |
| Hero (name, brewery, place, description)    | ✅     | `GET /api/beer/{id}`                                                                     | An unknown ID throws a 404 that the route error boundary renders.                                                 |
| Posted by, added and updated dates          | ✅     | `BeerDto.PostedByUsername`, `CreatedAt`, `UpdatedAt`                                     |                                                                                                                   |
| Edit and delete (poster only)               | ✅     | `/beers/:id/edit`, route action → `DELETE /api/beer/{id}`                                | The API also checks ownership (403).                                                                              |
| Vital statistics (ABV, IBU)                 | ✅     | `GET /api/beer/{id}`                                                                     |                                                                                                                   |
| "Typical for the style" ranges              | 🟡     | `getStyleProfile`                                                                        | `Beer.BeerStyle` has no range columns (#372, #373). The seed's style JSON has ABV and IBU ranges for every style. |
| SRM colour, family breadcrumb               | 🟡     | `getFillerStats`                                                                         | Same gaps as the index page.                                                                                      |
| Flavour profile, tasting notes, ingredients | 🟡     | `getFillerDetail`: copied from one full filler beer                                      | No columns (#594).                                                                                                |
| Ratings (average, histogram)                | 🟡     | `getFillerStats`; a check-in adds to it in local state                                   | API exists; not wired up (#590).                                                                                  |
| Comments (list + post)                      | 🟡     | `getFillerDetail` (one to three from a shared pool); a new comment stays in local state  | API exists (#506); not wired up yet (#590). A beer delete removes its comment rows.                               |
| Check-ins (recent activity, check-in modal) | 🟡     | `getFillerDetail` (two to four from a shared pool); a new check-in stays in local state  | No check-in concept (#179).                                                                                       |
| Want-to-try (bookmark)                      | ❌     | Local `useState`, lost on reload                                                         | Same gap as the index page (#591).                                                                                |
| Availability (release type, formats)        | 🟡     | `getFillerDetail`                                                                        | No columns (#592).                                                                                                |
| Where to find it (venues)                   | 🟡     | `getFillerDetail`                                                                        | No venue/stocking concept (#593).                                                                                 |
| "More from the brewery"                     | ✅     | `GET /api/brewery/{id}/beers?limit=4`                                                    | The route drops the current beer and shows up to three. The colour swatches are filler.                           |
| "Similar beers"                             | 🟡     | Real beers from `GET /api/beer?limit=60`, same filler family first, other breweries only | Needs a product decision on what "similar" means (same style? same family? nearest ABV?) and a query for it.      |

## Add and edit (`/beers/new`, `/beers/:id/edit`)

| Field                       | Status | Source                                       | Gap                                                                                      |
| --------------------------- | ------ | -------------------------------------------- | ---------------------------------------------------------------------------------------- |
| Brewery                     | ✅     | `?breweryId` from the brewery page's link    | `/beers/new` without it asks the visitor to open the brewery page first.                 |
| Style picker                | ✅     | `GET /api/beer-style`                        |                                                                                          |
| Name, description, ABV, IBU | ✅     | `POST /api/beer`, `PUT /api/beer/{id}`       | `schemas.ts` repeats the API's limits so the form shows field errors before the request. |
| Stale-edit protection       | ✅     | `RowVersion` round trip; the API returns 409 | The edit page shows the API message and keeps the entered values.                        |

## Known duplication: shared UI not yet hoisted to `app/components/ui/`

A few small presentational pieces are implemented independently per feature
folder rather than shared:

- `components/beers/Avatar.tsx` reimplements the initials-placeholder avatar
  markup already inlined in breweries' `CommentItem.tsx` and as the fallback
  branch of users' `ProfileAvatar.tsx`.
- `components/beers/EmptyState.tsx` is a differently-styled sibling of
  `features/users/components/profile/EmptyState.tsx` (a card with padding, not a
  dashed-border inline block) - not a drop-in match today, but another candidate
  for the same future extraction.

None of this is a functional gap; it is frontend cleanup worth doing once a
fuller `app/components/ui/` extraction is in scope, not backend work.

## Summary of remaining backend work

1. Range columns on `Beer.BeerStyle` (#372, #373), to replace the filler
   "typical for the style" ranges.
2. An SRM column on `BeerPost`, or a decision to show the style's colour range
   instead.
3. None for ratings, comments and likes: the endpoints exist (#506), and wiring
   the pages to them is frontend work (#590).
4. Check-ins (#179), want-to-try (#591), availability (#592), venues (#593),
   tasting notes (#594).
5. Server-side filters and sort on `GET /api/beer` (style, ABV/IBU range, name
   search), so the index page can page on the server instead of sending every
   beer to the browser.
6. (Product decision, not code) what "similar beers" means.

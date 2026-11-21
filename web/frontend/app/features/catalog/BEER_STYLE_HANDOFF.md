# Beer style feature: data requirements

Covers `/beer-styles` (`routes/beer-styles.tsx`) and `/beer-styles/:styleName`
(`routes/beer-style-detail.tsx`). Both routes are built and live. This document
lists what's real vs. filler, and what backend work closes each gap.

## Status legend

- ✅ **Available**: real data, wired up.
- ⚠️ **Partial**: the data exists somewhere, but not where the page can reach it.
- ❌ **Missing**: no backend support; the page shows filler.

## Start here: the data already exists, one layer too early

`web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json/beer-styles.json` holds all 100 styles with `min_abv`,
`max_abv`, `min_ibu`, `max_ibu` and `wikipedia_link`. `Beer.BeerStyle`
(`Database/Schema/Database.Schema.Application/Tables/Beer/BeerStyle.sql`) stores
`StyleName` and `Description`, so the seeder drops the rest on the way in.

Widening that table and the insert is the cheapest high-value change in this
document. On its own it turns the vital statistics, the matchmaker, three of
the four sorts, and two of the four taste axes from filler into real data,
without touching a single aggregate or new join.

The frontend currently reads the same JSON through
`utils/filler-beer-styles.ts`, generated from it by
`scripts/generate-beer-style-filler.py`. Fields are labelled there as `real`,
`derived`, `placeholder` or `lorem`.

## Cross-cutting: there is no beer style API

`Features.Beers` contains one file, `Features.Beers.csproj`. There is no
controller, query handler or DTO, so no endpoint serves beer styles or beers.
Every section below that needs server data is blocked behind standing this
project up, following the `Features.Breweries` vertical-slice pattern.

Once it exists, the frontend swap is small by design: the routes import filler
modules directly, in the shape a `beer-styles.server.ts` would return (compare
`breweries.server.ts`).

## Beer styles index (`/beer-styles`)

### Colour spectrum hero

| Field                             | Status | Source                           | Gap                                                                                 |
| --------------------------------- | ------ | -------------------------------- | ----------------------------------------------------------------------------------- |
| Every style, ordered palest first | ⚠️     | `FILLER_BEER_STYLES`             | Needs `GET /api/beer-style`. The ordering itself is client-side and stays that way. |
| Per-style SRM colour range        | ❌     | Keyword buckets in the generator | No colour column. See "Colour is the one invented field" below.                     |

### Leaderboard rail

| Field                             | Status | Source                      | Gap                                                                                                                        |
| --------------------------------- | ------ | --------------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| Most listed style, site-wide      | ❌     | `FILLER_SITE_LEADERBOARD`   | `COUNT(*) … GROUP BY BeerStyleID` over `Beer.BeerPost`. Needs the beers feature; needs no new tables.                      |
| Most listed style in your region  | ❌     | `FILLER_REGION_STATS`       | Same aggregate, joined to a region. The join chain already exists in full — see below.                                     |
| Biggest climber this month        | ❌     | `rankChange`, a seeded PRNG | Needs the same count windowed over two periods. `BeerPost.CreatedAt` supports this, so it is a query, not a schema change. |
| Total listings behind the figures | ❌     | `FILLER_TOTAL_LISTINGS`     | `COUNT(*)` over `Beer.BeerPost`.                                                                                           |

### Styles by region (map and leaderboard)

**This feature needs no new tables.** `Beer.BeerPost.BrewedByID` →
`Brewery.BreweryPost` → `Brewery.BreweryPostLocation.CityID` →
`Geolocation.City.StateProvinceID` → `Geolocation.StateProvince`, which already
carries `ISO3166_2`. Every region figure on this page is one `GROUP BY` away
once beers are exposed over the API.

| Field                                | Status | Source                                                                                                                                 | Gap                                                                                                                                                          |
| ------------------------------------ | ------ | -------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Region names, ISO codes, coordinates | ⚠️     | `web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json/locations.json`, via `FILLER_REGION_STATS` | Real values, but shipped in the client bundle. Wants an endpoint returning regions that actually have listings, with a representative coordinate per region. |
| Style counts per region              | ❌     | Seeded PRNG                                                                                                                            | The `GROUP BY` described above.                                                                                                                              |
| Reader's own region                  | ⚠️     | Browser geolocation, matched to the nearest region by haversine                                                                        | Works, but matches the _nearest listed region_, not the region the reader is inside. A reverse-geocoding or point-in-polygon endpoint would make it exact.   |
| Region boundaries                    | ❌     | Circle markers sized by listings                                                                                                       | A true choropleth needs subdivision GeoJSON, which the app doesn't ship. Markers were chosen so the section works without it.                                |
| Logged-in reader's home region       | ❌     | Not attempted                                                                                                                          | `Social.UserProfile` has only `Biography`. A home-city or home-region column would skip the geolocation prompt entirely for signed-in readers.               |

### Style explorer (matchmaker, filters, grid)

| Field                            | Status | Source                                      | Gap                                                                                                                          |
| -------------------------------- | ------ | ------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------- |
| Search over name and description | ✅     | Client-side over the loaded list            | Fine at 100 styles. A `?search=` parameter becomes worthwhile past a few hundred.                                            |
| Filter by ABV and IBU bucket     | ⚠️     | Real figures from the seed JSON, via filler | Unblocked by the `BeerStyle` column work. The bucket thresholds themselves are editorial and live in `utils/style-taste.ts`. |
| Filter by family                 | ❌     | Keyword match on the style name             | No family or parent-style concept. Wants either a `Family` column or a self-referencing `ParentBeerStyleID`.                 |
| Filter by colour band            | ❌     | Derived from the invented SRM ranges        | Blocked on the colour columns.                                                                                               |
| Sort by most listed              | ❌     | `FILLER_STYLE_TOTALS`                       | The site-wide aggregate above.                                                                                               |
| Listings badge per card          | ❌     | `FILLER_STYLE_TOTALS`                       | Same. Styles with no figure render without a badge rather than showing a zero.                                               |

### Browse by family

| Field            | Status | Source                          | Gap                                                                   |
| ---------------- | ------ | ------------------------------- | --------------------------------------------------------------------- |
| Family groupings | ❌     | Keyword match on the style name | Same family column as above. The current mapping is in the generator. |

### Taste glossary

Fully client-side editorial copy in `utils/style-taste.ts`, and deliberately so
— it explains the site's own vocabulary. Two of its five entries are marked
"Not measured yet" in the UI, and those marks should come down as the data
lands:

| Term                 | Status | Gap                                                                                                                  |
| -------------------- | ------ | -------------------------------------------------------------------------------------------------------------------- |
| Dry or sweet         | ❌     | Needs original and final gravity on either `BeerStyle` (as a range) or `BeerPost` (per beer). Neither column exists. |
| Light or full bodied | ❌     | Not calculable from gravity alone. Wants a tasting-notes field, or drinker ratings on a body axis.                   |

## Beer style detail (`/beer-styles/:styleName`)

### Routing

| Field   | Status | Source                                      | Gap                                                                                                                                                                     |
| ------- | ------ | ------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| URL key | ⚠️     | Slug derived from `StyleName` at build time | `AK_BeerStyle_StyleName` makes names unique, so slugs are stable today. A `Slug` column (or a slug lookup on the API) would keep links working when a style is renamed. |

### Header and colour scale

| Field             | Status | Source                       | Gap                                   |
| ----------------- | ------ | ---------------------------- | ------------------------------------- |
| Name, description | ✅     | Already on `Beer.BeerStyle`  | Needs only the endpoint.              |
| Wikipedia link    | ⚠️     | Seed JSON, dropped on insert | One `NVARCHAR` column on `BeerStyle`. |
| SRM colour range  | ❌     | Keyword buckets              | See below.                            |
| Family badge      | ❌     | Keyword match                | Family column.                        |

### Vital statistics and taste profile

| Field                          | Status | Source                            | Gap                                                                                                               |
| ------------------------------ | ------ | --------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| ABV range, IBU range           | ⚠️     | Seed JSON, dropped on insert      | Four `DECIMAL`/`INT` columns on `BeerStyle`. The bars are already drawn from these numbers.                       |
| Colour range                   | ❌     | Keyword buckets                   | Two columns, plus sourcing — see below.                                                                           |
| Sweetness axis                 | ❌     | Rendered as an empty dashed track | Gravity figures, as in the glossary table. The empty state is intentional and should survive until data exists.   |
| Glassware, serving temperature | ❌     | Not attempted                     | No columns. The archived Next.js app carried `glassware` per style, so the concept has precedent in this project. |
| Origin note                    | ❌     | `FILLER_ORIGIN_NOTE`, lorem ipsum | Wants an origin country or region on `BeerStyle`, ideally FK'd to `Geolocation.Country`.                          |

### Beers and breweries in this style

| Field                          | Status | Source                   | Gap                                                                         |
| ------------------------------ | ------ | ------------------------ | --------------------------------------------------------------------------- |
| Beers brewed to this style     | ❌     | `FILLER_STYLE_BEERS`     | `GET /api/beer?styleId=` or similar. Blocked on the beers feature.          |
| Breweries known for this style | ❌     | `FILLER_STYLE_BREWERIES` | Aggregate over the same join, grouped by `BrewedByID`. Needs no new tables. |

Both lists are identical on every style page, which is the clearest available
signal that the section is not wired up.

### Pairings, serving, related styles

| Field          | Status | Source                             | Gap                                                                                                                                      |
| -------------- | ------ | ---------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| Food pairings  | ❌     | `FILLER_PAIRINGS`, lorem ipsum     | No column and no sourced data. A `BeerStylePairing` table, or a simple delimited column, would carry it.                                 |
| Serving note   | ❌     | `FILLER_SERVING_NOTE`, lorem ipsum | Same.                                                                                                                                    |
| Related styles | ⚠️     | Same family, nearest in strength   | Works, and reads sensibly, but it is only as good as the invented family mapping. A curated `RelatedBeerStyle` join table would beat it. |

## Colour is the one invented field

Every other placeholder on these pages is either a real figure stuck in the
seed file, or an aggregate waiting on a query. Colour is different: nothing in
this project records it, and no source was reachable to fill it in properly.

What the code does today, in `tooling`-generated `utils/filler-beer-styles.ts`:

- Four styles carry ranges taken from published guidelines — Munich Helles,
  American IPA, Hefeweizen and Irish Dry Stout. They are flagged `srmSourced: true`.
- The other 96 get a range from a keyword bucket matched against the style name
  (anything containing "stout" lands at 30–40 SRM, and so on). They are flagged
  `srmSourced: false`, and the detail page says so in the UI: "The colour range
  is an estimate from this style's family."

The SRM to hex mapping in `utils/srm-colour.ts` is the standard homebrewing
chart and is sound; it is the per-style _ranges_ that need a real source.
Closing this means adding `MinSrm`/`MaxSrm` to `BeerStyle` and populating them
from BJCP or Brewers Association guidelines, at which point the `srmSourced`
flag and its UI note can both come out.

## Summary of backend work

1. Widen `Beer.BeerStyle` with `MinAbv`, `MaxAbv`, `MinIbu`, `MaxIbu` and
   `WikipediaLink`, and carry them through the seeder from
   `web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json/beer-styles.json`. Largest payoff per unit of work.
2. Stand up `Features.Beers`: query, DTO and controller for beer styles
   (list and by-slug), following the `Features.Breweries` slice pattern.
3. Add `MinSrm`/`MaxSrm` to `BeerStyle`, sourced from a published guideline.
4. Add a family concept: a `Family` column, or `ParentBeerStyleID` for a
   hierarchy.
5. Add a `Slug` column, so a renamed style keeps its URL.
6. Expose beers: a query for beers by style, and the brewery aggregate behind
   "breweries known for it".
7. Add the popularity aggregates: listings per style site-wide, listings per
   style per region, and the trailing-month rank movement. All three are
   `GROUP BY` queries over tables that already exist.
8. Add origin, glassware and serving temperature to `BeerStyle`, plus pairings
   (a child table or a delimited column).
9. Add original and final gravity, so the sweetness axis and the dry/sweet
   glossary entry can come out of their unmeasured state.
10. Optional, and it improves the region feature most: a home region on
    `Social.UserProfile`, and a reverse-geocoding endpoint so an anonymous
    reader's coordinates resolve to the region they are actually in.

Once these land, the swap is: replace the filler imports in
`routes/beer-styles.tsx` and `routes/beer-style-detail.tsx` with loader calls
through a new `beer-styles.server.ts`, and delete `utils/filler-beer-styles.ts`,
`utils/filler-style-stats.ts` and `utils/filler-style-detail.ts`. The component
props are already shaped around the real fields.

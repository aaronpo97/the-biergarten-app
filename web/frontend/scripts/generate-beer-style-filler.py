"""Regenerate the beer style filler modules under app/features/catalog/utils.

Run from web/frontend:

    python3 scripts/generate-beer-style-filler.py

Writes:
  app/features/catalog/utils/filler-beer-styles.ts   styles, families, colour buckets
  app/features/catalog/utils/filler-style-stats.ts   popularity and region figures

Both outputs are placeholders standing in for an API that does not exist yet;
see app/features/catalog/BEER_STYLE_HANDOFF.md. Run prettier over the two files
afterwards, since this script does not format its output.
"""

import json
import random
import re
import unicodedata
from pathlib import Path

ROOT = Path(__file__).resolve().parents[3]
# The pipeline owns the curated data; this script reads the same files it seeds from.
CURATED = ROOT / "web/backend/Database/Pipeline/Database.Pipeline.Generation/Infrastructure/CuratedData/Json"


def read_curated(name: str):
    path = CURATED / name
    if not path.is_file():
        raise SystemExit(f"generate-beer-style-filler: curated data file not found: {path}")
    return json.loads(path.read_text())


STYLES_OUT = ROOT / "web/frontend/app/features/catalog/utils/filler-beer-styles.ts"

styles = read_curated("beer-styles.json")


def slugify(name: str) -> str:
    decomposed = unicodedata.normalize("NFKD", name)
    ascii_name = "".join(c for c in decomposed if not unicodedata.combining(c))
    ascii_name = ascii_name.replace("ß", "ss")
    slug = re.sub(r"[^a-z0-9]+", "-", ascii_name.lower()).strip("-")
    return slug


# Family assignment. Ordered: the first matching rule wins, so the narrow
# rules (sour, wheat) sit above the broad ones (lager, pale ale).
FAMILY_RULES = [
    (
        "Sours & Wild Ales",
        [
            "lambic", "gueuze", "faro", "gose", "berliner weisse", "flanders",
            "oud bruin", "brett", "mixed-fermentation", "wild ale",
            "lichtenhainer",
        ],
    ),
    (
        "Belgian & Farmhouse",
        [
            "belgian", "trappist", "witbier", "saison", "biere de garde",
            "bière de garde", "grisette", "biere brut", "bière brut",
        ],
    ),
    (
        "Wheat Beers",
        [
            "weizen", "weisse", "wheat", "roggenbier", "grodziskie", "sahti",
        ],
    ),
    (
        "Stouts & Porters",
        ["stout", "porter"],
    ),
    (
        "Lagers",
        [
            "lager", "pilsner", "helles", "marzen", "märzen", "festbier",
            "bock", "dunkel", "schwarzbier", "vienna", "kellerbier",
            "rauchbier", "california common", "czech", "altbier", "kolsch",
            "kölsch", "cream ale",
        ],
    ),
    (
        "Pale Ales & IPAs",
        [
            "ipa", "pale ale", "bitter", "amber ale", "blonde ale",
            "irish red", "esb",
        ],
    ),
    (
        "Strong & Specialty",
        [
            "barleywine", "wheatwine", "old ale", "wee heavy", "scottish",
            "strong ale", "winter warmer", "fruit beer", "spice", "pumpkin",
            "kvass", "kentucky common", "mild ale", "brown ale",
        ],
    ),
]

FAMILY_ORDER = [
    "Lagers",
    "Pale Ales & IPAs",
    "Stouts & Porters",
    "Wheat Beers",
    "Belgian & Farmhouse",
    "Sours & Wild Ales",
    "Strong & Specialty",
]


def family_for(name: str) -> str:
    lowered = name.lower()
    for family, keywords in FAMILY_RULES:
        if any(keyword in lowered for keyword in keywords):
            return family
    return "Strong & Specialty"


# Colour buckets. Keyword-derived SRM ranges, not sourced per style (see
# BEER_STYLE_HANDOFF.md). Ordered light to dark; first match wins.
COLOUR_RULES = [
    ([30, 40], [
        "imperial stout", "irish dry stout", "sweet stout", "oatmeal stout",
        "american stout", "foreign extra stout", "american porter",
        "robust porter", "black ipa", "schwarzbier", "eisbock",
    ]),
    ([18, 30], [
        "porter", "stout", "dunkel", "brown ale", "mild ale", "wee heavy",
        "doppelbock", "munich dunkel", "oud bruin", "rauchbier",
        "belgian quadrupel", "belgian strong dark", "weizenbock", "old ale",
        "winter warmer", "roggenbier", "czech dark",
    ]),
    ([10, 18], [
        "amber", "vienna", "marzen", "märzen", "altbier", "irish red",
        "belgian dubbel", "flanders red", "barleywine", "bock",
        "california common", "english ipa", "belgian pale ale",
        "scottish export", "kentucky common", "dunkelweizen", "best bitter",
        "extra special bitter", "ordinary bitter", "english pale ale",
        "international dark",
    ]),
    ([5, 10], [
        "ipa", "pale ale", "saison", "biere de garde", "bière de garde",
        "maibock", "festbier", "kellerbier", "sahti", "grodziskie",
        "trappist single", "blonde ale", "belgian blonde", "wheatwine",
        "scottish", "american wheat",
    ]),
    ([2, 5], [
        "light lager", "pilsner", "helles", "pale lager", "kolsch", "kölsch",
        "witbier", "berliner weisse", "gose", "lambic", "gueuze", "faro",
        "kristalweizen", "hefeweizen", "cream ale", "american lager",
        "lichtenhainer", "kvass", "biere brut", "bière brut", "grisette",
        "belgian strong golden", "belgian tripel", "session ipa", "white ipa",
    ]),
]

# The four ranges below are the only SRM figures taken from a published
# source rather than derived - BJCP 2021 / Brewers Association 2025.
SOURCED_SRM = {
    "Munich Helles": [3, 5],
    "American IPA": [6, 14],
    "Hefeweizen": [3, 6],
    "Irish Dry Stout": [25, 40],
}


def srm_for(name: str):
    if name in SOURCED_SRM:
        return SOURCED_SRM[name], True
    lowered = name.lower()
    for srm_range, keywords in COLOUR_RULES:
        if any(keyword in lowered for keyword in keywords):
            return srm_range, False
    return [8, 16], False


LOREM = (
    "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod "
    "tempor incididunt ut labore et dolore magna aliqua."
)
LOREM_SHORT = "Lorem ipsum dolor sit amet, consectetur adipiscing elit."
LOREM_PAIRINGS = [
    "Lorem ipsum",
    "Dolor sit amet",
    "Consectetur adipiscing",
    "Sed do eiusmod",
]


def ts_string(value: str) -> str:
    escaped = value.replace("\\", "\\\\").replace("'", "\\'")
    return f"'{escaped}'"


seen_slugs = {}
rows = []

for style in styles:
    name = style["name"]
    slug = slugify(name)
    if slug in seen_slugs:
        raise SystemExit(f"slug collision: {slug} ({name} vs {seen_slugs[slug]})")
    seen_slugs[slug] = name

    srm, srm_sourced = srm_for(name)
    rows.append(
        {
            "slug": slug,
            "name": name,
            "family": family_for(name),
            "description": style["description"],
            "minAbv": style["min_abv"],
            "maxAbv": style["max_abv"],
            "minIbu": style["min_ibu"],
            "maxIbu": style["max_ibu"],
            "minSrm": srm[0],
            "maxSrm": srm[1],
            "srmSourced": srm_sourced,
            "wikipediaLink": style["wikipedia_link"],
        }
    )

rows.sort(key=lambda row: row["name"])

lines = [
    "// Filler data for /beer-styles and /beer-styles/:styleName.",
    "// See BEER_STYLE_HANDOFF.md for what each field needs from the backend.",
    "//",
    "// Regenerate with scripts/generate-beer-style-filler.py; do not edit by hand.",
    "//",
    "// Generated from pipeline CuratedData/Json/beer-styles.json, which already carries every",
    "// field in the `real` list below. Beer.BeerStyle stores only StyleName and",
    "// Description, so the rest never reaches the API.",
    "//",
    "// real        name, description, minAbv, maxAbv, minIbu, maxIbu, wikipediaLink",
    "// derived     family (keyword match on the style name)",
    "// placeholder minSrm, maxSrm - keyword-derived colour buckets. Only Munich Helles,",
    "//             American IPA, Hefeweizen and Irish Dry Stout carry ranges taken from",
    "//             BJCP 2021 / Brewers Association 2025; `srmSourced` marks those four.",
    "// lorem       pairings, servingNote, originNote - no citable source was reachable.",
    "",
    "export interface FillerBeerStyle {",
    "    slug: string;",
    "    name: string;",
    "    family: BeerStyleFamily;",
    "    description: string;",
    "    minAbv: number;",
    "    maxAbv: number;",
    "    minIbu: number;",
    "    maxIbu: number;",
    "    minSrm: number;",
    "    maxSrm: number;",
    "    /** True where the SRM range comes from a published guideline, not a keyword bucket. */",
    "    srmSourced: boolean;",
    "    wikipediaLink: string;",
    "}",
    "",
    "export const BEER_STYLE_FAMILIES = [",
]
for family in FAMILY_ORDER:
    lines.append(f"    {ts_string(family)},")
lines += [
    "] as const;",
    "",
    "export type BeerStyleFamily = (typeof BEER_STYLE_FAMILIES)[number];",
    "",
    "export const FILLER_BEER_STYLES: FillerBeerStyle[] = [",
]

for row in rows:
    lines.append("    {")
    lines.append(f"        slug: {ts_string(row['slug'])},")
    lines.append(f"        name: {ts_string(row['name'])},")
    lines.append(f"        family: {ts_string(row['family'])},")
    lines.append(f"        description: {ts_string(row['description'])},")
    lines.append(f"        minAbv: {row['minAbv']},")
    lines.append(f"        maxAbv: {row['maxAbv']},")
    lines.append(f"        minIbu: {row['minIbu']},")
    lines.append(f"        maxIbu: {row['maxIbu']},")
    lines.append(f"        minSrm: {row['minSrm']},")
    lines.append(f"        maxSrm: {row['maxSrm']},")
    lines.append(f"        srmSourced: {'true' if row['srmSourced'] else 'false'},")
    lines.append(f"        wikipediaLink: {ts_string(row['wikipediaLink'])},")
    lines.append("    },")

lines += [
    "];",
    "",
    "// Lorem ipsum: pairings and serving notes are identical for every style because",
    "// there is no per-style source behind them yet.",
    f"export const FILLER_PAIRINGS = {json.dumps(LOREM_PAIRINGS)};",
    "",
    f"export const FILLER_SERVING_NOTE = {ts_string(LOREM)};",
    "",
    f"export const FILLER_ORIGIN_NOTE = {ts_string(LOREM_SHORT)};",
    "",
]

STYLES_OUT.write_text("\n".join(lines))
print(f"wrote {STYLES_OUT} - {len(rows)} styles")

counts = {}
for row in rows:
    counts[row["family"]] = counts.get(row["family"], 0) + 1
for family in FAMILY_ORDER:
    print(f"  {family}: {counts.get(family, 0)}")


# --------------------------------------------------------------------------
# Popularity and region figures
# --------------------------------------------------------------------------

STATS_OUT = ROOT / "web/frontend/app/features/catalog/utils/filler-style-stats.ts"

SEED = 20261024

locations = read_curated("locations.json")["cities"]


# Styles that get a heavier hand in the filler draw, so the leaderboards look
# like a real catalogue instead of a flat distribution.
POPULAR = {
    "American IPA": 9,
    "New England IPA": 8,
    "Hefeweizen": 6,
    "Munich Helles": 6,
    "Irish Dry Stout": 6,
    "American Pale Ale": 5,
    "Saison": 5,
    "Witbier": 5,
    "Märzen": 4,
    "Imperial Stout": 4,
    "Czech Premium Pale Lager": 4,
    "Oatmeal Stout": 3,
    "Belgian Tripel": 3,
    "Gose": 3,
    "Double IPA": 3,
    "American Amber Ale": 3,
    "Vienna Lager": 2,
    "Kölsch": 2,
    "Baltic Porter": 2,
    "Flanders Red Ale": 2,
}

style_names = [style["name"] for style in styles]
weights = [POPULAR.get(name, 1) for name in style_names]

rng = random.Random(SEED)

# One representative city per region, first occurrence wins.
regions = {}
for city in locations:
    code = city["iso3166_2"]
    if code in regions:
        continue
    regions[code] = {
        "code": code,
        "regionName": city["state_province"],
        "countryName": city["country"],
        "countryCode": city["iso3166_1"],
        "latitude": city["latitude"],
        "longitude": city["longitude"],
    }

region_rows = []
for region in regions.values():
    # Three to five styles listed per region, drawn against the weights above.
    picked = {}
    draws = rng.randint(3, 5)
    while len(picked) < draws:
        name = rng.choices(style_names, weights=weights, k=1)[0]
        picked.setdefault(name, rng.randint(2, 31))
    ranked = sorted(picked.items(), key=lambda item: (-item[1], item[0]))
    region_rows.append(
        {
            **region,
            "beerCount": sum(count for _, count in ranked),
            "styles": [
                {"slug": slugify(name), "name": name, "beerCount": count}
                for name, count in ranked
            ],
        }
    )

region_rows.sort(key=lambda row: (row["countryName"], row["regionName"]))

# Site-wide totals are the sum of the regional draws, so the two leaderboards
# agree with each other.
site_totals = {}
for region in region_rows:
    for entry in region["styles"]:
        site_totals[entry["name"]] = site_totals.get(entry["name"], 0) + entry["beerCount"]

site_ranked = sorted(site_totals.items(), key=lambda item: (-item[1], item[0]))[:8]
site_rows = [
    {
        "slug": slugify(name),
        "name": name,
        "beerCount": count,
        # Month-over-month movement: another filler figure, needed by the
        # "biggest climber" tile.
        "rankChange": rng.choice([0, 1, -1, 2, -2, 3, -3, 4]),
    }
    for name, count in site_ranked
]

climber = max(site_rows, key=lambda row: row["rankChange"])


def ts(value) -> str:
    if isinstance(value, str):
        return "'" + value.replace("\\", "\\\\").replace("'", "\\'") + "'"
    return str(value)


lines = [
    "// Popularity figures for /beer-styles. See BEER_STYLE_HANDOFF.md.",
    "// Regenerate with scripts/generate-beer-style-filler.py; do not edit by hand.",
    "//",
    "// real        region names, ISO 3166-2 codes and coordinates, from",
    "//             pipeline CuratedData/Json/locations.json",
    "// real        style names and slugs, from pipeline CuratedData/Json/beer-styles.json",
    "// filler      every count, rank and rank change, drawn from a PRNG seeded with",
    f"//             {SEED} so the figures stay stable across builds and Storybook runs",
    "",
    "export interface StyleRanking {",
    "    slug: string;",
    "    name: string;",
    "    beerCount: number;",
    "}",
    "",
    "export interface SiteStyleRanking extends StyleRanking {",
    "    /** Places gained or lost over the trailing month. */",
    "    rankChange: number;",
    "}",
    "",
    "export interface RegionStyleStats {",
    "    /** ISO 3166-2 subdivision code, matching Geolocation.StateProvince. */",
    "    code: string;",
    "    regionName: string;",
    "    countryName: string;",
    "    countryCode: string;",
    "    latitude: number;",
    "    longitude: number;",
    "    beerCount: number;",
    "    /** Styles listed in this region, most listed first. */",
    "    styles: StyleRanking[];",
    "}",
    "",
    "export const FILLER_SITE_LEADERBOARD: SiteStyleRanking[] = [",
]

for row in site_rows:
    lines.append("    {")
    lines.append(f"        slug: {ts(row['slug'])},")
    lines.append(f"        name: {ts(row['name'])},")
    lines.append(f"        beerCount: {row['beerCount']},")
    lines.append(f"        rankChange: {row['rankChange']},")
    lines.append("    },")

lines += [
    "];",
    "",
    "/** The style that gained the most places this month. */",
    f"export const FILLER_CLIMBER_SLUG = {ts(climber['slug'])};",
    "",
    "export const FILLER_REGION_STATS: RegionStyleStats[] = [",
]

for region in region_rows:
    lines.append("    {")
    lines.append(f"        code: {ts(region['code'])},")
    lines.append(f"        regionName: {ts(region['regionName'])},")
    lines.append(f"        countryName: {ts(region['countryName'])},")
    lines.append(f"        countryCode: {ts(region['countryCode'])},")
    lines.append(f"        latitude: {region['latitude']},")
    lines.append(f"        longitude: {region['longitude']},")
    lines.append(f"        beerCount: {region['beerCount']},")
    lines.append("        styles: [")
    for entry in region["styles"]:
        lines.append(
            "            { slug: %s, name: %s, beerCount: %d },"
            % (ts(entry["slug"]), ts(entry["name"]), entry["beerCount"])
        )
    lines.append("        ],")
    lines.append("    },")

total_beers = sum(region["beerCount"] for region in region_rows)

lines += [
    "];",
    "",
    "/** Site-wide listings per style slug. Styles with no entry are not listed anywhere. */",
    "export const FILLER_STYLE_TOTALS: Record<string, number> = {",
]

for name, count in sorted(site_totals.items(), key=lambda item: item[0]):
    lines.append(f"    {ts(slugify(name))}: {count},")

lines += [
    "};",
    "",
    "/** Total listings behind the leaderboards, for the section subheadings. */",
    f"export const FILLER_TOTAL_LISTINGS = {total_beers};",
    "",
    "/** Region shown before geolocation resolves, or when the reader declines it. */",
    f"export const FILLER_DEFAULT_REGION_CODE = {ts(region_rows[0]['code'])};",
    "",
]

STATS_OUT.write_text("\n".join(lines))
print(f"wrote {STATS_OUT}")
print(f"{len(region_rows)} regions, {total_beers} filler listings")
print("site leaderboard:")
for row in site_rows:
    print(f"  {row['name']}: {row['beerCount']} ({row['rankChange']:+d})")
print(f"climber: {climber['name']}")
print(f"default region: {region_rows[0]['regionName']} ({region_rows[0]['code']})")

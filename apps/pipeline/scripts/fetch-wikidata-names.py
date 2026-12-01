#!/usr/bin/env python3
"""Download forename and surname counts from Wikidata (CC0) for the countries
that the sigpwned name files do not cover.

Each query result goes to one JSON file in the cache directory. A later run uses
the cached files again, so an interrupted download continues where it stopped.
A query that fails after all attempts stops the run with an error.

Usage: fetch-wikidata-names.py CACHE_DIR
"""

import json
import sys
import time
import urllib.error
import urllib.parse
import urllib.request
from pathlib import Path

ENDPOINT = "https://query.wikidata.org/sparql"
USER_AGENT = "name-dataset-builder/1.0"
ATTEMPTS = 5
PAUSE_SECONDS = 2
ROW_LIMIT = 300

DATA_DIR = (
    Path(__file__).resolve().parent.parent
    / "src/Biergarten.Pipeline/Infrastructure/CuratedData/Json"
)

# Few people hold these territories as a citizenship (P27) in Wikidata, so the
# query selects people by place of birth instead.
BIRTHPLACE_CODES = {"AW", "CW", "GU", "HK", "MO", "NC", "PF", "PR"}

# P297 also returns the island of Cyprus (Q644636) for CY.
ITEM_OVERRIDES = {"CY": "Q229"}

PROPERTIES = {"forenames": "P735", "surnames": "P734"}


def run_query(query: str) -> list[dict[str, str]]:
    url = f"{ENDPOINT}?{urllib.parse.urlencode({'query': query})}"
    request = urllib.request.Request(
        url,
        headers={
            "Accept": "application/sparql-results+json",
            "User-Agent": USER_AGENT,
        },
    )
    error: Exception | None = None
    for attempt in range(1, ATTEMPTS + 1):
        delay = 10 * attempt
        try:
            with urllib.request.urlopen(request, timeout=90) as response:
                # A query that times out mid-stream returns HTTP 200 with a
                # truncated body, which json.loads rejects.
                rows = json.loads(response.read())["results"]["bindings"]
            return [{k: v["value"] for k, v in row.items()} for row in rows]
        except urllib.error.HTTPError as exc:
            if exc.code != 429 and exc.code < 500:
                raise
            error = exc
            retry_after = exc.headers.get("Retry-After", "")
            if retry_after.isdigit():
                delay = max(delay, int(retry_after))
        except (OSError, json.JSONDecodeError) as exc:
            error = exc
        if attempt < ATTEMPTS:
            print(f"  attempt {attempt} failed ({error}), wait {delay}s", flush=True)
            time.sleep(delay)
    raise RuntimeError(f"Query failed after {ATTEMPTS} attempts:\n{query}") from error


def missing_codes() -> dict[str, list[str]]:
    """Return the name kinds that each country in locations.json lacks."""

    def load(name: str):
        return json.loads((DATA_DIR / name).read_text(encoding="utf-8"))

    countries = {city["iso3166_1"] for city in load("locations.json")}
    covered = {
        "forenames": set(load("forenames-by-country.json")),
        "surnames": set(load("surnames-by-country.json")),
    }
    gaps = {
        code: [kind for kind in PROPERTIES if code not in covered[kind]]
        for code in sorted(countries)
    }
    return {code: kinds for code, kinds in gaps.items() if kinds}


def resolve_items(codes: list[str]) -> dict[str, str]:
    values = " ".join(f'"{code}"' for code in codes)
    rows = run_query(
        f"SELECT ?code ?item WHERE {{ VALUES ?code {{ {values} }} ?item wdt:P297 ?code }}"
    )
    found: dict[str, set[str]] = {}
    for row in rows:
        found.setdefault(row["code"], set()).add(row["item"].rsplit("/", 1)[1])
    items = {}
    for code in codes:
        candidates = {ITEM_OVERRIDES[code]} if code in ITEM_OVERRIDES else found.get(code, set())
        if len(candidates) != 1:
            raise RuntimeError(f"Expected one Wikidata item for {code}, got {sorted(candidates)}")
        items[code] = candidates.pop()
    return items


def name_query(item: str, prop: str, by_birthplace: bool) -> str:
    people = (
        f"?place wdt:P131* wd:{item}. ?person wdt:P19 ?place."
        if by_birthplace
        else f"?person wdt:P27 wd:{item}."
    )
    # Name items keep their Latin-script label under "mul" when it is the same in
    # most languages, so the English label alone misses many names.
    return f"""
SELECT ?name ?bearers ?en ?mul
       (GROUP_CONCAT(DISTINCT STRAFTER(STR(?type), "entity/"); separator=" ") AS ?types)
WHERE {{
  {{
    SELECT ?name (COUNT(DISTINCT ?person) AS ?bearers) WHERE {{
      {people}
      ?person wdt:P31 wd:Q5; wdt:{prop} ?name.
    }}
    GROUP BY ?name
    ORDER BY DESC(?bearers) ?name
    LIMIT {ROW_LIMIT}
  }}
  OPTIONAL {{ ?name rdfs:label ?en. FILTER(LANG(?en) = "en") }}
  OPTIONAL {{ ?name rdfs:label ?mul. FILTER(LANG(?mul) = "mul") }}
  OPTIONAL {{ ?name wdt:P31 ?type. }}
}}
GROUP BY ?name ?bearers ?en ?mul
ORDER BY DESC(?bearers) ?name
"""


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    cache = Path(sys.argv[1])
    cache.mkdir(parents=True, exist_ok=True)

    gaps = missing_codes()
    items = resolve_items(list(gaps))
    for code, kinds in gaps.items():
        for kind in kinds:
            target = cache / f"{code}-{kind}.json"
            if target.exists():
                continue
            by_birthplace = code in BIRTHPLACE_CODES
            rows = run_query(name_query(items[code], PROPERTIES[kind], by_birthplace))
            result = {
                "item": items[code],
                "method": "birthplace" if by_birthplace else "citizenship",
                "accessed": time.strftime("%Y-%m-%d", time.gmtime()),
                "rows": rows,
            }
            # Rename after the write so that an interrupted run leaves no partial file.
            partial = target.with_suffix(".partial")
            partial.write_text(json.dumps(result, ensure_ascii=False), encoding="utf-8")
            partial.replace(target)
            print(f"{code} {kind}: {len(rows)}", flush=True)
            time.sleep(PAUSE_SECONDS)
    print("done", flush=True)


if __name__ == "__main__":
    main()

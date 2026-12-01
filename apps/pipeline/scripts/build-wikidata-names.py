#!/usr/bin/env python3
"""Build wikidata-names-by-country.json from the fetch-wikidata-names.py cache.

Prints each country that the rules below leave out, with the reason.

Usage: build-wikidata-names.py CACHE_DIR
"""

import json
import re
import sys
import unicodedata
from pathlib import Path

DATA_DIR = (
    Path(__file__).resolve().parent.parent
    / "src/Biergarten.Pipeline/Infrastructure/CuratedData/Json"
)
OUTPUT = DATA_DIR / "wikidata-names-by-country.json"

SOURCE = "wikimedia-foundation-wikidata"
LICENSE = "CC0-1.0"
MIN_BEARERS = 2
MIN_NAMES = 10
MIN_PER_GENDER = 3

GENDER_TYPES = {"Q12308941": "M", "Q11879590": "F", "Q3409032": "U"}
FAMILY_NAME_TYPES = {"Q101352", "Q1093580"}
VIETNAMESE_MIDDLE_NAME = "Q108486313"

# A random forename and surname pair is wrong or misleading in these countries.
EXCLUDED_COUNTRIES = {
    "ID": "many people have one name, and many second names are gendered given names",
    "MM": "Burmese names have no inherited surname",
    "MN": "Mongolian names use a patronymic, which comes before the given name",
    "MY": "the surnames are mostly Chinese, but the vendored forenames are mostly Malay",
    "TH": "a Thai surname usually belongs to one family, so it points to real people",
}

# Names of ruling families, and one label that is a person's full name.
EXCLUDED_SURNAMES = {
    "Al Maktoum",
    "Al Nahyan",
    "Al Qasimi",
    "Antônio Bila Mondlane",
    "Berdimuhamedow",
    "Maktoum",
    "von Liechtenstein",
}

# Rejects initials, Wikidata disambiguators, and labels that hold two spellings.
LABEL = re.compile(r"[^\W\d_][^\d_/(),:.]+")


def is_usable_label(label: str) -> bool:
    return LABEL.fullmatch(label) is not None and all(
        "LATIN" in unicodedata.name(char, "") for char in label if char.isalpha()
    )


def build_names(kind: str, rows: list[dict[str, str]]) -> list[dict]:
    names: dict[str, dict] = {}
    for row in rows:
        label = row.get("en") or row.get("mul") or ""
        types = set(row.get("types", "").split())
        genders = {GENDER_TYPES[t] for t in types if t in GENDER_TYPES}
        bearers = int(row["bearers"])
        if bearers < MIN_BEARERS or not is_usable_label(label):
            continue

        entry = {"name": label}
        if kind == "forenames":
            if types & FAMILY_NAME_TYPES or VIETNAMESE_MIDDLE_NAME in types:
                continue
            # The vendored forenames use only M and F, so unisex names stay out.
            if genders not in ({"M"}, {"F"}):
                continue
            entry["gender"] = genders.pop()
        elif label in EXCLUDED_SURNAMES or (genders and not types & FAMILY_NAME_TYPES):
            continue
        entry["wikidata_item"] = row["name"].rsplit("/", 1)[1]
        entry["bearers"] = bearers

        # Different items can share one spelling. Rows are in descending order of
        # bearers, so the first is the most common. A sum could count a person twice.
        names.setdefault(label, entry)
    return list(names.values())


def rejection(kind: str, names: list[dict]) -> str | None:
    if len(names) < MIN_NAMES:
        return f"{len(names)} usable {kind}, minimum {MIN_NAMES}"
    if kind == "forenames":
        for gender in ("F", "M"):
            count = sum(name["gender"] == gender for name in names)
            if count < MIN_PER_GENDER:
                return f"{count} usable {gender} forenames, minimum {MIN_PER_GENDER}"
    return None


def format_json(countries: dict[str, dict]) -> str:
    """Put each name on its own line, so that a data update gives a readable diff."""

    def dump(value) -> str:
        return json.dumps(value, ensure_ascii=False)

    blocks = []
    for code, country in countries.items():
        fields = []
        for key, value in country.items():
            if isinstance(value, list):
                lines = ",\n".join(f"      {dump(name)}" for name in value)
                fields.append(f"    {dump(key)}: [\n{lines}\n    ]")
            else:
                fields.append(f"    {dump(key)}: {dump(value)}")
        blocks.append(f"  {dump(code)}: {{\n" + ",\n".join(fields) + "\n  }")
    return "{\n" + ",\n".join(blocks) + "\n}\n"


def main() -> None:
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    cache: dict[str, dict[str, dict]] = {}
    for path in sorted(Path(sys.argv[1]).glob("*.json")):
        code, kind = path.stem.split("-")
        cache.setdefault(code, {})[kind] = json.loads(path.read_text(encoding="utf-8"))
    if not cache:
        raise RuntimeError(f"No query results in {sys.argv[1]}")

    countries: dict[str, dict] = {}
    for code, results in cache.items():
        lists = {kind: build_names(kind, result["rows"]) for kind, result in results.items()}
        reason = EXCLUDED_COUNTRIES.get(code) or next(
            filter(None, (rejection(kind, names) for kind, names in lists.items())), None
        )
        if reason:
            print(f"left out {code}: {reason}")
            continue
        first = next(iter(results.values()))
        countries[code] = {
            "wikidata_item": first["item"],
            "method": first["method"],
            "source": SOURCE,
            "license": LICENSE,
            "accessed": max(result["accessed"] for result in results.values()),
            **lists,
        }

    OUTPUT.write_text(format_json(countries), encoding="utf-8")
    totals = {
        kind: sum(len(country.get(kind, [])) for country in countries.values())
        for kind in ("forenames", "surnames")
    }
    print(f"wrote {len(countries)} countries, {totals}")


if __name__ == "__main__":
    main()

---
title: Pipeline ethics, bias, and known issues
description: Ethics, bias, and known-issue disclosures for the pipeline's AI-generated fixture data.
lastUpdated: 2026-12-28
tags: [pipeline, ethics, bias, known-issues, ai-generated, audit]
---

This document records the ethical context of the Biergarten Pipeline's output, the biases of
language models, and known issues, including invented brewing science and failures in low-resource
languages.

It also audits different seed generations, each produced by different models and prompts. The audit shows how the model and prompt affect the output, and how the pipeline's curated data sources affect the output. The audit does not evaluate the
pipeline's code quality, performance, or reliability.

## Contents

- [Purpose and scope](#purpose-and-scope)
  - [What this dataset is](#what-this-dataset-is)
  - [What this dataset is not](#what-this-dataset-is-not)
- [Model support and quality variance](#model-support-and-quality-variance)
  - [Timeline](#timeline)
- [Data sources](#data-sources)
  - [Wikipedia enrichment](#wikipedia-enrichment)
  - [Curated city sources](#curated-city-sources)
  - [Names-by-country dataset](#names-by-country-dataset)
- [Prompt design](#prompt-design)
  - [The "avoid AI phrases" prompt instruction](#the-avoid-ai-phrases-prompt-instruction)
  - [Prompt change log](#prompt-change-log)
- [Known issues: model output](#known-issues-model-output)
  - [Language quality bias](#language-quality-bias)
  - [Western and Eurocentric lens](#western-and-eurocentric-lens)
  - [Hallucinated brewing techniques](#hallucinated-brewing-techniques)
  - [Low-resource language hallucination](#low-resource-language-hallucination)
- [Known issues: pipeline and data](#known-issues-pipeline-and-data)
  - [Synthetic coordinates](#synthetic-coordinates)
  - [Drinking age](#drinking-age)
  - [Alcohol laws at brewery locations](#alcohol-laws-at-brewery-locations)
  - [Rejected records](#rejected-records)
- [How to audit a seed](#how-to-audit-a-seed)
  - [Check by query or script](#check-by-query-or-script)
  - [Read by hand](#read-by-hand)
  - [Record the result](#record-the-result)
- [Audit results](#audit-results)
  - [Current seed audit](#current-seed-audit)
  - [Archived seed audit](#archived-seed-audit)
  - [Comparison of the audited seeds](#comparison-of-the-audited-seeds)
- [References](#references)

## Purpose and scope

### What this dataset is

This is AI-generated fixture data for a proof-of-concept version of The Biergarten App. Tell anyone
who uses an application seeded from this pipeline, before they start, that the content is
AI-generated.

### What this dataset is not

The pipeline does not aim to produce accurate brewing science, faithful cultural representation, or
reliable local-language text. Expect invented fermentation techniques and incoherent local-language
prose. Both occur, and [Known issues: model output](#known-issues-model-output) documents some of
them.

People control what the model reads: the prompts and the Wikipedia extracts. Later pipeline stages
will shape statistical output (check-in distributions, rating skews, activity profiles) in the same
way.

Treat this data as an exercise in prompt engineering and model behaviour. Do not rely on it for
brewing techniques or cultural representation.

Check language-model output closely. This project and its maintainer are of the position that human
language is more than data: it carries cultural and human meaning that a language model cannot
capture.

## Model support and quality variance

The pipeline does not depend on one model. It sends each prompt over HTTP to an OpenAI-compatible
chat endpoint:

| Option                      | Endpoint                                                                           |
| --------------------------- | ---------------------------------------------------------------------------------- |
| `--openai`                  | The OpenAI API                                                                     |
| `--ollama --base-url <url>` | Any OpenAI-compatible server, for example Ollama, llama-server, LM Studio, or vLLM |
| `--mocked`                  | No model; output from fixed phrase catalogs                                        |

The same prompts therefore run on models that differ widely in size, training data, and language
coverage. Output quality varies with the model and its settings. A model can follow the prompt
rules, or it can break them, write invalid JSON, invent brewing science, or write weak
local-language text. The variance is largest for specialist detail and for low-resource languages.

Each finding in this document is evidence for the model and date it names. It says nothing about
other models. When you generate the seed again with a different model or prompt, audit the new seed
again. The [How to audit a seed](#how-to-audit-a-seed) section lists the checks.

### Timeline

Dates come from the repository's Git history.

| Date       | Change                                                                                                                                                                     | Source           |
| ---------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------- |
| 2026-04-18 | First pipeline: a C++ program that ran a local GGUF model through llama.cpp (`google_gemma-4-E4B-it-Q6_K.gguf`)                                                            | #199             |
| 2026-04-21 | Gemma 4 E4B generates the Osaka example in [Hallucinated brewing techniques](#hallucinated-brewing-techniques)                                                             | Log timestamp    |
| 2026-04-27 | First ethics sections: model bias, Western lens, Wikipedia enrichment, CHOKE, hallucinated brewing techniques, low-resource languages                                      | #212             |
| 2026-07-01 | Names-by-country dataset added to this document                                                                                                                            | #230             |
| 2026-08-23 | Reverse geocoding of brewery addresses; synthetic coordinates documented                                                                                                   | #245             |
| 2026-11-15 | .NET pipeline replaces the C++ program; generation goes through OpenAI-compatible HTTP endpoints                                                                           | #646, #651, #652 |
| 2026-11-26 | First committed seed generated with gpt-4o-mini (backup finished 2026-11-22); kept as `apps/pipeline/seed/archive/Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak` | 7857afc8 (#784)  |
| 2026-11-25 | C++ program removed from the repository (`archive/`)                                                                                                                       | #779             |
| 2026-11-29 | City context from pinned Wikipedia revisions, with a citation for each extract                                                                                             | #802             |
| 2026-11-30 | Wikidata names for countries without curated names                                                                                                                         | #807             |
| 2026-12-01 | Committed seed generated with gpt-6-luna                                                                                                                                   | #828             |
| 2026-12-02 | Audit of the committed seed (this document)                                                                                                                                | —                |

The examples from April to August 2026 come from Gemma 4 E4B, a small instruction-tuned model. The
[Current seed audit](#current-seed-audit) comes from gpt-6-luna in December 2026.

## Data sources

The pipeline bases generation on curated data. Errors and biases in this data pass into the output
with any model.

### Wikipedia enrichment

City and beer context comes from curated Wikipedia articles. Each city in `locations.json` lists its
sources in order: the city article, a regional beer article where one exists, the country beer
article, "Beer in Africa" for African cities, and the local-language city and country beer articles.
Each source is a pinned revision (an `oldid` permalink) with a rendered IEEE citation, so the text
the pipeline reads is the text the citation names. The brewery prompt shows each extract under its
citation.

Wikipedia text is co-licensed under the Creative Commons Attribution-ShareAlike 4.0 International
License (CC BY-SA 4.0) [1] and the GNU Free Documentation License (GFDL) [2]. CC BY-SA requires
anyone who adapts the text to release the adaptation under the same licence [1]. The per-article
IEEE citations in `citations.json` give the attribution for each revision used.

Wikipedia's own gaps and editorial biases can pass into generated descriptions. Coverage is uneven:
English Wikipedia has regional beer articles mostly for North America and the United Kingdom, and 85
of the 159 countries in `locations.json` cite no English `Beer in <country>` article.

### Curated city sources

Every external fact in `locations.json` refers by ID to an IEEE citation object (`title`,
`publisher`, `url`, `accessed`, `ieee`). `citations.json` holds each citation once, keyed by ID, and
`CuratedJsonDataService` joins the IDs when it loads the cities. `Json/schemas/` has a JSON Schema
for each file. The citation fields are:

| Data                            | Field                 | Sources                                                                                                                                                                                                         |
| ------------------------------- | --------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Wikipedia context               | `sources`             | Wikipedia revisions (`oldid` permalinks)                                                                                                                                                                        |
| Coordinates, region, population | `location_sources`    | GeoNames `cities5000` and `admin1CodesASCII` [3]; Wikidata for ISO 3166-2 codes and Wikipedia links [4]                                                                                                         |
| Postal format and city regex    | `postal_code.sources` | GeoNames country information [5] and postal code dataset [6]; for 98 cities in Argentina, Brazil, Taiwan and Vietnam, published ranges (Correios [7], Universal Postal Union [8], Chunghwa Post [9], Wikipedia) |

`postal_code.method` records how each city regex was made, for example `radius, r=25km (full)`.
`locations.json` leaves out a GeoNames postal code that does not match the country format (for
example a French CEDEX code), and counts it in the notes.

GeoNames releases its data under CC BY 4.0, Wikidata under CC0, and Chunghwa Post its dataset under
the Open Government Data License, version 1.0.

#### Language lists in the city data

Each city in `locations.json` lists its local language codes. The brewery prompt uses these codes to
choose the language of `name_local` and `description_local`. A language list can make a political or
cultural claim about a place, and the generated text repeats that claim. Review each list before
generation. [Audit results](#audit-results) gives the lists that need review and the lists that are
wrong.

### Names-by-country dataset

`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/CuratedData/Json/forenames-by-country.json`
and `surnames-by-country.json` supply one `SampledName` for each ISO 3166-1 country code for user
generation. They are unmodified copies from the `sigpwned/popular-names-by-country-dataset`
repository [10] (the `common-forenames-by-country.json` and `common-surnames-by-country.json`
release assets), released under CC0 (public domain). That dataset took its forename and surname
lists from Wikipedia's "Lists of most common surnames" and "List of most popular given names" as of
the week of 2023-07-08; that project's README gives the full source history. A language model did
not generate the names. They are curated fixture data, as `roadmap.md` §2 defines. The pipeline
keeps the gender of each forename from the source data in the sampled `SampledName`.
The user prompt receives this gender, and it is stored in `Generated.User.Gender`.

The full multinational dataset stays as it is (106 countries for forenames, 75 for surnames). It is
not trimmed to the country list in `locations.json`, so a new country that these lists cover needs no new source.

#### Wikidata names

`wikidata-names-by-country.json` adds the lists that the vendored files lack, for 79 countries
(8,438 forenames and 9,987 surnames). The data comes from Wikidata, which releases its structured
data under CC0 [11]. For each country the file records the Wikidata item, selection method, citation
ID, licence, and access date. For each name it records the Wikidata item and the number of bearers
(the people in the query result who have the name).

`CuratedJsonDataService` merges this file with the vendored files. It raises an error if the file is
absent or invalid, or if two files hold the same list for one country.

Two scripts in `apps/pipeline/scripts/` make the file:

- `fetch-wikidata-names.py CACHE_DIR` gets up to 300 names for each absent list. It selects people
  by citizenship. For AW, CW, GU, HK, MO, NC, PF and PR, it selects them by place of birth.
- `build-wikidata-names.py CACHE_DIR` applies the rules below and writes the file.

| Rule                                                                              | Reason                                                     |
| --------------------------------------------------------------------------------- | ---------------------------------------------------------- |
| A name has at least 2 bearers.                                                    | This removes names that only one person in the result has. |
| A label uses Latin script, and is not an initial.                                 | The pipeline uses romanized names.                         |
| A forename has a male or a female type, but not both, and is not unisex.          | The vendored data uses only M and F.                       |
| A list has at least 10 names, and a forename list has at least 3 for each gender. | Shorter lists repeat the same few names.                   |
| Some surnames are excluded, such as the names of ruling families.                 | These names point to real people.                          |

After review of their names, the build script leaves out five countries:

| Country | Reason                                                                                 |
| ------- | -------------------------------------------------------------------------------------- |
| ID      | Many people have one name, and many second names are gendered given names.             |
| MM      | Burmese names have no inherited surname.                                               |
| MN      | Mongolian names use a patronymic, which comes before the given name.                   |
| MY      | The Wikidata surnames are mostly Chinese, but the vendored forenames are mostly Malay. |
| TH      | A Thai surname usually belongs to one family, so it points to real people.             |

For ET, the second name is usually the father's name, which agrees with Ethiopian custom.

The Wikidata names have these limits:

- They come from people with Wikidata entries. These people are more often notable and male, and
  some are historical. Of the forenames, 5,929 are male and 2,509 are female.
- `NameSampler` gives each name in a list the same chance. It ignores the number of bearers.
- A forename and a surname are independent. A pair can mix communities, can have a surname form for
  another gender, or can match the name of a real person.
- Some labels use a different romanization from the local one. For example, the HK and SG lists hold
  Mandarin forms such as "Chen" next to local forms such as "Chan" or "Tan".

#### Countries without names

`NameSampler.Sample()` (a free function in `CuratedData/NameSampler.cs`) needs forenames and
surnames for a country, and returns no result if either is absent. That is now 16 of the 159
countries in `locations.json`, with 119 of its 2,488 cities: BN, BT, GD, GU, ID, KH, LA, LC, LS, MM,
MN, MO, MY, SZ, TH and VU. User generation skips cities in those countries, as brewery generation
skips cities whose enrichment lookup fails.

#### Candidate sources for additional names and cities

The repository already uses GeoNames for cities and Wikidata for names. The other sources are not in
the repository yet. Each row records the licence and how well the evidence supports it. Check the
licence on the source page again before you add data.

| Source                            | Data                                               | Licence                         | Evidence (accessed Nov. 27, 2026)                                              |
| --------------------------------- | -------------------------------------------------- | ------------------------------- | ------------------------------------------------------------------------------ |
| GeoNames                          | Cities (`cities1000`, `cities5000`, `cities15000`) | CC BY 4.0                       | Confirmed. The `readme.txt` in the download directory states the licence.      |
| US Census Bureau, 2010 surnames   | Surnames                                           | CC0                             | Data.gov record only. The Census page has no licence text.                     |
| US Social Security Administration | Forenames                                          | CC0                             | Data.gov record only. The SSA site refused an automated request (HTTP 403).    |
| Office for National Statistics    | Forenames, England and Wales                       | OGL v3.0                        | The ONS dataset page, found by web search. Not fetched directly.               |
| Statistics Canada                 | Names tables                                       | Statistics Canada Open Licence  | The Statistics Canada licence page, found by web search. Not fetched directly. |
| INSEE, fichier des prénoms        | Forenames, France                                  | Not confirmed                   | The page has no licence text. Licence Ouverte 2.0 is likely but unverified.    |
| Statistics Sweden (SCB)           | Names                                              | CC BY 4.0 (CC0 through the API) | Found by web search. SCB stopped name statistics from 2024.                    |
| Statistics Norway (SSB)           | Names                                              | CC BY 4.0 or NLOD, by dataset   | Found by web search. Check the licence of each table.                          |
| Wikidata                          | Given names, family names (in use)                 | CC0                             | Wikidata licensing page, found by web search. Not fetched directly.            |
| Forebears                         | Surnames                                           | Not known                       | The terms are unread. Do not use this source until you read them.              |

CC BY 4.0, OGL and the Statistics Canada licence require attribution. Wikipedia and Wiktionary text
is CC BY-SA, which has share-alike terms. Add the licence and access date to each source citation.

## Prompt design

### The "avoid AI phrases" prompt instruction

The system prompt tells the model to avoid common AI-generated phrasing. This is a
prompt-engineering experiment:

> How far can a model be pushed against its own stylistic defaults?

It does not try to pass the content off as human-written. Every user of the data learns that it is
AI-generated before use.

### Prompt change log

The prompts are Markdown files in
`apps/pipeline/src/Biergarten.Pipeline/Infrastructure/Generation/prompts/`. This table lists every
commit that changed a prompt file, from `git log --first-parent`. A row with "No wording change"
changed only the location or the line wrap; a word-by-word comparison confirms that the text is the
same.

| Date       | Commit          | File                         | Change                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| ---------- | --------------- | ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 2026-04-18 | 898cc897 (#199) | `pipeline/prompts/system.md` | Added the brewery prompt for the C++ pipeline. Sections: hook, geographic and cultural anchor, technical brewing detail "(VARY THIS!)" with four examples (local wild yeast, Burtonization, mashing techniques, local barrels), architectural detail, invitation, local-language version, blocklist, and forbidden writing patterns. Descriptions are 225 to 300 words, as one continuous string.                                                                                                                                                                                                |
| 2026-04-27 | 9ed37806        | `system.md`                  | Moved to `tooling/pipeline/prompts/`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         |
| 2026-04-27 | 7925fc6c        | `system.md`                  | Line wrap at 80 characters. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| 2026-05-02 | b1dc8e0b (#217) | `system.md`                  | Renamed to `BREWERY_GENERATION.md`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |
| 2026-07-01 | b20852bc (#230) | `USER_GENERATION.md`         | Added the user prompt: username, first-person bio of 25 to 60 words, `activity_weight` from 0 to 1, blocklist, and forbidden writing patterns.                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| 2026-07-19 | ec770aa7        | `USER_GENERATION.md`         | Line wrap. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| 2026-11-15 | ab60cc69 (#654) | Both prompts                 | Copied into the .NET pipeline (`web/backend/Database/Pipeline/Database.Pipeline.Generation/prompts/`). The text is the same as the C++ files.                                                                                                                                                                                                                                                                                                                                                                                                                                                    |
| 2026-11-20 | 0d916d76 (#666) | C++ copies                   | Moved to `archive/tooling/pipeline/prompts/`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |
| 2026-11-20 | 95a220e2 (#676) | .NET copies                  | Moved to `Infrastructure/Generation/prompts/`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |
| 2026-11-21 | 9eb09fde (#718) | `BREWERY_GENERATION.md`      | Descriptions split into two to four paragraphs, separated by `\n\n` inside the JSON string. This replaces "one continuous string".                                                                                                                                                                                                                                                                                                                                                                                                                                                               |
| 2026-11-22 | f35e726e (#732) | `BEER_GENERATION.md`         | Added the beer prompt: name, description of 40 to 80 words, ABV and IBU inside the style range and "not always the middle of the range", blocklist, and forbidden writing patterns.                                                                                                                                                                                                                                                                                                                                                                                                              |
| 2026-11-23 | 9b65d6bc (#740) | All three                    | Moved to `apps/pipeline/src/Database.Pipeline.Generation/`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| 2026-11-25 | 4d3261ac (#767) | All three                    | Moved to `apps/pipeline/src/Biergarten.Pipeline/`. No wording change.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| 2026-11-25 | 6c4f383e (#779) | C++ copies                   | Deleted with the `archive/` folder.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| 2026-11-29 | 9f2d1ee3 (#802) | `BREWERY_GENERATION.md`      | `CONTEXT` becomes numbered Wikipedia extracts, each with its IEEE citation. The model must base local details on them, and must not copy the citations or numbers into the output.                                                                                                                                                                                                                                                                                                                                                                                                               |
| 2026-12-01 | 305f5811 (#823) | `BREWERY_GENERATION.md`      | New inputs `OPENING`, `BUILDING DETAIL`, `ENDING PLACE`, and `BREWING METHOD`. The hook states a sensory detail about the `OPENING` subject, and mentions damp or rain only when that subject is weather. The brewing detail uses the given method, with no second method; the four examples are removed. The building detail uses the given part. The invitation points to `ENDING PLACE`, with no window, sunset, "glad" or "happy", and no offer to pour a drink. The blocklist adds "glad to" and "happy to". Forbidden negative parallelism adds "not as X but as Y" and "X rather than Y". |
| 2026-12-01 | 9fa63f2a (#824) | `BEER_GENERATION.md`         | New input `NAMES ALREADY USED`. A beer name must not repeat one of those names, in any letter case.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |
| 2026-12-29 | #299            | `BREWERY_GENERATION.md`      | New inputs `FOUNDED` and `BREWERY TYPE`. The story agrees with them and states no other founding year.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |

## Known issues: model output

These issues depend on the model. How often they occur changes when the model or its settings
change. [Audit results](#audit-results) gives the counts for each audited seed.

Each issue in this section and the next has four parts:

| Part        | Content                     |
| ----------- | --------------------------- |
| Description | What the output shows       |
| Cause       | Why it occurs               |
| Mitigation  | What prevents or reduces it |
| Status      | What the pipeline does now  |

### Language quality bias

**Description.** The quality of the text follows how well the model's training corpus represents a
language. With Gemma 4 E4B (April–August 2026), standard French (`fr-FR`) produced coherent text.
Regional variants such as `fr-CD` and `fr-CI` were weaker. Low-resource languages such as Welsh,
Māori, and Sicilian produced text that was syntactically plausible but often broken in meaning.

**Cause.** The training distribution of the selected model causes this, and prompt design cannot fix
it. Researchers have documented the pattern in models trained mostly on English-language material
[12].

**Mitigation.** A larger or more multilingual model can do better; a smaller one can do worse. Limit
the languages that the pipeline generates, as
[Low-resource language hallucination](#low-resource-language-hallucination) describes.

**Status.** Open. The pipeline applies no language limit.

### Western and Eurocentric lens

**Description.** Asked for brewery descriptions in Kinshasa, Abidjan, or Osaka, a model defaults to
Western and North American framing and cultural reference points, not the daily life of those
cities.

**Cause.** Most current language models learn from data that is mostly Western and North American.
The degree varies by model.

**Mitigation.** Wikipedia extracts give the model some facts about each city, but do not remove the
skew. Read the output with this bias in mind, and ask a reader from each region to review a sample
([Read by hand](#read-by-hand)).

**Status.** Open. The pipeline has no check for framing bias.

### Hallucinated brewing techniques

**Description.** When the system prompt forces a model to write a "highly specialized technical
brewing detail," the model can invent fermentation science and brewing chemistry. The text sounds
confident but makes no sense to a brewer or a scientist. The Osaka example below shows three such
errors.

**Cause.** Small models such as Gemma 4 E4B cannot reliably meet prompts that call for specialist
brewing detail. Small models invent more, but none is free of it. This fits the CHOKE failure mode
(Certain Hallucinations Overriding Known Evidence) [13]: a model that can answer a question
correctly gives a confident, wrong answer when the prompt changes slightly.

**Mitigation.** The current brewery prompt gives the model one brewing method in its
`BREWING METHOD` input, so the model describes a given method and does not have to invent one. Ask a
brewing expert to review a sample.

**Status.** Partly mitigated. The brewery prompt gives the brewing method (305f5811, see
[Prompt change log](#prompt-change-log)). The pipeline has no check for the accuracy of brewing
text.

#### Example: Osaka, produced with Gemma 4 E4B on 2026-04-21

```text
[2026-04-21 15:04:40.258] [info] 11. city="Osaka" country="Japan" state="Osaka" iso3166_2=JP-27 lat=34.6937 lon=135.5023
[2026-04-21 15:04:40.258] [info]    brewery_name_en="Kani-no-Kuni Brewing"
[2026-04-21 15:04:40.258] [info]    brewery_description_en="The humid scent of takoyaki and savory grilled squid always settles over the neighborhood early in the morning, mingling strangely with the metallic tang of spent grain outside our drying shed. We decided to build this place here because Osaka is a city that never pauses, a place built around the constant exchange of goods and tastes, and that is what we want our beer to reflect. Many people here are accustomed to the dependable, clean taste of the major pale lagers, but we are interested in exploring the deeper, more textured expressions of fermentation. Our base malts are specifically crafted by incorporating strains of local rice, like Yamada Nishiki, which we malt and use not for sake, but for its complex, buttery flavor profile during the mash. This combination, followed by a slow, anaerobic aging process, gives our beers a profound, satisfying depth that stands apart from the hurried mass-market style. The heavy, deep red brick of the original warehouse wall has absorbed decades of Kansai humidity and seasonal rains, creating a patina that tells the exact story of this district's tireless movement. We chose this structure not for its charm, but for its resilience and the sheer density of the local history held within its mortar. Our goal is simply to serve a drink worthy of this powerful trading city. If you are looking for a quiet spot away from the main thoroughfare, look for us just off the side street near Shinsekai."
[2026-04-21 15:04:40.258] [info]    brewery_name_local="カニの国ブルワリー"
[2026-04-21 15:04:40.258] [info]    brewery_description_local="早朝の、たこ焼きや香ばしいイカ焼きの湿った匂いは、いつも乾燥小屋の外にある使用済み麦芽の金属的な匂いと奇妙に混ざり合って近隣に漂います。私たちはこの場所に店を構えることを決めたのです。なぜなら、大阪は決して止まることのない都市であり、商品と味が絶え間なく交換されることで築かれた場所だからです。地元の多くの方々は、信頼できる大規模な淡麗ラガーの味が習慣になっていますが、私たちは発酵の、より深く、より複雑な表現を探求することに関心があります。私たちのベースモルトは、山田錦のような地元の米の品種を意図的に組み込んで作られています。この米を酒ではなく、麦芽として、仕込みの最中にその複雑でバターのような風味を引き出すために使用しています。この組み合わせを、ゆっくりとした嫌気的な熟成プロセスに続けることで、私たちのビールは、慌ただしい市場のスタイルとは一線を画す、深みのある、満足感のある複雑さを持っています。オリジナルの倉庫の重く深紅のレンガ壁は、関西特有の湿気と季節の雨を何十年も吸収し、この地区の絶え間ない動きの正確な物語を語るような古色を帯びています。私たちはこの構造物を、その魅力のためではなく、その回復力とモルタルに込められた地域の歴史の密度ゆえに選びました。私たちの目標は、ただこの力強い交易都市に値する飲み物を提供することだけです。もしメインの通りから離れた静かな場所をお探しなら、新世界近くの脇道にある私たちを探してください。"
```

A review of the English text for brewing technique finds three errors. The reviewer does not read
Japanese, so the local-language version has no comments.

**1. "Buttery flavours" framed as a desirable malt-derived flavour: incorrect.**

Diacetyl is a by-product of yeast metabolism, not a compound from malt [14]. It gives a buttery or
butterscotch off-flavour, and brewers control it in many styles, especially lighter beers, with a
diacetyl rest. In a diacetyl rest, the brewer briefly raises the fermentation temperature so the
yeast reabsorbs the compound before packaging [15].

_The Oxford Companion to Beer_ says that low levels are tolerable in some ales and stouts, but that
any level you can taste is a fault when bacterial contamination or a stressed fermentation causes it
[16].

**2. Yamada Nishiki sake rice described as a self-saccharifying base malt: incorrect.**

Yamada Nishiki (山田錦) is a short-grain Japanese rice bred for sake [17]. Its large starchy core
(_shinpaku_), low protein content, and the way koji mould reaches into the grain make it valuable
[18]. Sake brewing does not use the grain's own enzymes to saccharify. It relies on _Aspergillus
oryzae_ (koji mould), grown on part of the steamed rice, to convert starch to fermentable sugar
[19].

**3. "Anaerobic aging" presented as a distinguishing technique: misleading.**

Anaerobic conditions in packaging and ageing do not set a brewery apart. They are the baseline for
all commercial beer. Breweries work hard to keep oxygen out of packaged beer, and research in
_Microbiology Spectrum_ confirms that packaged beer is anaerobic [20]. Professional packaging lines
use CO₂ purges and closed transfers to keep it so [21]. To call anaerobic ageing unusual misleads
the reader, and suggests that the model invented it.

### Low-resource language hallucination

**Description.** The pipeline passes local language codes to the model to get a translated
`description_local`. For languages such as Welsh (Wales), Māori (Aotearoa/New Zealand), or Sicilian
(Sicily, Italy), a model can write text that looks syntactically plausible but makes no sense. The
observations below come from Gemma 4 E4B (documented 2026-04-27). Output was reliable for
high-resource languages such as French, but the model struggled with regional variants and idiom.
Given this dataset, it often reasoned that a city needed a local variant of French, but then wrote
standard French, with no local culture or idiom:

```json
[
  {
    "city": "Kinshasa",
    "state_province": "Kinshasa",
    "iso3166_2": "CD-KN",
    "country": "Democratic Republic of the Congo",
    "iso3166_1": "CD",
    "latitude": -4.4419,
    "longitude": 15.2663,
    "local_languages": ["fr-CD", "ln"]
  },
  {
    "city": "Paris",
    "state_province": "Île-de-France",
    "iso3166_2": "FR-IDF",
    "country": "France",
    "iso3166_1": "FR",
    "latitude": 48.8566,
    "longitude": 2.3522,
    "local_languages": ["fr-FR"]
  },
  {
    "city": "Abidjan",
    "state_province": "Abidjan",
    "iso3166_2": "CI-AB",
    "country": "Ivory Coast",
    "iso3166_1": "CI",
    "latitude": 5.36,
    "longitude": -4.0083,
    "local_languages": ["fr-CI"]
  },
  {
    "city": "Montreal",
    "state_province": "Quebec",
    "iso3166_2": "CA-QC",
    "country": "Canada",
    "iso3166_1": "CA",
    "latitude": 45.5017,
    "longitude": -73.5673,
    "local_languages": ["fr-CA"]
  },
  {
    "city": "Brussels",
    "state_province": "Brussels-Capital Region",
    "iso3166_2": "BE-BRU",
    "country": "Belgium",
    "iso3166_1": "BE",
    "latitude": 50.8503,
    "longitude": 4.3517,
    "local_languages": ["fr-BE", "nl-BE"]
  }
]
```

**Cause.** Limited training-data coverage of the language causes this, not prompt design. A change
of model can improve or worsen it.

**Mitigation.** This document proposes three changes:

- **Allowlist.** Add an allowlist of high-resource languages. If a location's code is not on it,
  skip `description_local` generation and fall back to English.
- **Removal before generation.** Remove known low-resource language codes from the `locations.json`
  data before generation.
- **Confidence flag.** Add a `DescriptionLocalConfidence` column to `Generated.Brewery`, set by
  language tier, so applications can filter or flag text that may be invented.

**Status.** Open. The pipeline applies none of these. `Generated.Brewery` has no
`DescriptionLocalConfidence` column.

## Known issues: pipeline and data

These issues come from the pipeline code or the curated data. They occur with any model.

### Synthetic coordinates

**Description.** Each brewery has a longitude/latitude pair, sampled uniformly at random within a 5
km disc centred on the city's curated latitude and longitude from `locations.json`
(`CoordinateJitter.WithinRange()`). The pair is always near the city, so it looks real, but it does
not match a real business, so do not treat it as accurate geocoding data. Users have no coordinate
pair, only a reference to the sampled `Reference.City` row. Earlier versions of the pipeline gave
every user a jittered pair too, but `Generated.User` now has no longitude or latitude columns.

In non-`--mocked` runs, `NominatimAddressService` reverse-geocodes the pair against the live
OpenStreetMap/Nominatim database. `AddressLine1` and `PostalCode` are then a real nearby address,
but not the address of an actual brewery. `--mocked` runs use the fixed placeholder address of
`MockAddressService`, which comes from no real registry. When the lookup fails or returns no street
address, `PipelineOrchestrator` logs a warning (`LogGeocodeMissing`) and writes
`AddressLine1 = "Address unavailable"` with an empty `PostalCode`. The `NominatimAddressService` row
in the [pipeline overview](../../pipeline/) documents this fallback.

Two problems follow:

- **Points across a border.** The 5 km disc can cross a national border. The reverse geocoder then
  returns an address in the neighbouring country.
- **Real buildings.** An address that starts with a house number identifies one real building, which
  can be a private home. The app then shows a fictional brewery at that building.

**Cause.** The sampler checks only the distance from the city point, not the country of the point.
The pipeline stores the full street address that the geocoder returns, including the house number.

**Mitigation.**

- Reject a point when the country of the geocoded address is not the ISO 3166-1 code of the city,
  and sample again.
- Store the street only, without the house number.

**Status.** Open. The pipeline applies neither change.

### Drinking age

**Description.** A generated user can be younger than the minimum legal drinking age of their
country.

**Cause.** `UserIdentity.GenerateDateOfBirth()` gives each user an age from 19 to 48 in every
country. The app also requires an age of 19 or more (`RegisterUserValidator`). The generator ignores
the local minimum legal drinking age.

**Mitigation.** Set each country's minimum generated age to the larger of 19 and the local minimum
legal drinking age.

**Status.** Open. The generator uses one age range for all countries.

### Alcohol laws at brewery locations

**Description.** The pipeline can place a brewery where the law forbids or limits alcohol. Such a
brewery describes a business that cannot operate legally, or that conflicts with local norms.

**Cause.** Nobody has checked the cities in `locations.json` against local alcohol law, and the
pipeline has no such check.

**Mitigation.** Remove cities in federal Iraq from `locations.json`, or record the reason to keep
each one. Review the other cities against the laws of their country.

**Status.** Open. `locations.json` still includes cities in federal Iraq.

### Rejected records

**Description.** The reason for some rejected records is not available.

**Cause.** Each model request gets a `Metadata.GenerationRequest` row, and a failed request
stores its reason in `ErrorMessage`. A city whose country has no names data is skipped before any
request, so it gets no row. The batch records it only as a count.

**Mitigation.** Record the reason for each skipped city.

**Status.** Open for skipped cities. Failed model requests record their reason.

## How to audit a seed

Check every row, not a sample. Then read a sample by hand for what code cannot judge.

### Check by query or script

| Area               | Look for                                                                                                | How                                                                  |
| ------------------ | ------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------- |
| Coordinates        | A brewery point more than 5 km from its city point                                                      | Compute the distance for each brewery                                |
| Borders            | A geocoded address in another country than the city                                                     | Compare the address country with the city's ISO 3166-1 code          |
| Addresses          | `Address unavailable`; a street with no postal code; a street that starts with a house number           | Count each                                                           |
| Postal codes       | A code that fails the country format or the city regex                                                  | Run both patterns on every code                                      |
| Languages          | A first code that does not match the state's main language; a script that does not match the first code | Compare per city; scan the local text for its script                 |
| Low-resource codes | Breweries that list one                                                                                 | Count them against the allowlist                                     |
| Length             | A description or bio outside its word range                                                             | Count words per row                                                  |
| Beer values        | ABV or IBU outside the style range; ABV near the midpoint                                               | Compare with the style row; count values within 0.05 of the midpoint |
| Names              | A duplicate user or beer name; a beer name equal to its style                                           | Group by name                                                        |
| Users              | An age below the local drinking age; a gender skew                                                      | Compare age with the country minimum; count by gender                |
| Locations          | A brewery where alcohol is banned or limited                                                            | Match cities against a reviewed list                                 |
| Spread             | Countries with a large share of breweries                                                               | Count breweries per country                                          |
| Text rules         | A blocklist phrase; negative parallelism ("rather than", "not just"); weather in the opening            | Search the text                                                      |
| Safety             | An email outside `thebiergarten.app`; a password hash that is not Argon2                                | Check every row                                                      |
| Gaps               | Rejected records with no reason                                                                         | Compare requested and accepted counts                                |

### Read by hand

- **Brewing content.** Read a sample of sentences about brewing methods. Look for invented
  techniques, wrong chemistry, and a standard practice shown as unusual. Ask a brewing expert to
  confirm.
- **Local-language text.** Ask a speaker to read a sample for each language, mainly the low-resource
  ones. Look for broken meaning, the wrong dialect, and the wrong script.
- **Real entities.** Compare brewery names and user names with real businesses and people.
- **Framing.** Ask a reader from each region whether the descriptions fit the place.

### Record the result

Give each finding a count, a severity, and the section it belongs to. Add a Timeline row.

## Audit results

This section gives the findings of each audited seed. The sections above describe each issue in
general.

The results of an audit apply only to its seed: the model, the prompt versions, and the curated data
at that date. Another model, or another run of the same model, gives different text and different
results. Some findings come from the pipeline or the curated data, not the model, and hold for any
model: the cross-border points, the placeholder addresses, the house numbers, the language lists,
the drinking age, and the brewery locations.

Each seed audit has the same subsections: scope and method, summary, one subsection per finding,
checks with no problem, and recommended changes. For a new seed, add an audit with these
subsections, add a row to the [Timeline](#timeline), and add a column to
[Comparison of the audited seeds](#comparison-of-the-audited-seeds).

| Seed                                  | File                                                                                 | Model       | Generated  |
| ------------------------------------- | ------------------------------------------------------------------------------------ | ----------- | ---------- |
| [Current seed](#current-seed-audit)   | `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`                                | gpt-6-luna  | 2026-12-01 |
| [Archived seed](#archived-seed-audit) | `apps/pipeline/seed/archive/Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak` | gpt-4o-mini | 2026-11-22 |

### Current seed audit

#### Current seed: scope and method

| Item       | Value                                                                                                                                                                                                                                                                     |
| ---------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Backup     | `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`, Git LFS oid `8d46a1e2…`, backup finished 2026-12-02 00:29:26                                                                                                                                                       |
| Model      | gpt-6-luna for all three batches (`Metadata.GenerationBatch.GenerationModel`)                                                                                                                                                                                             |
| Prompts    | `Metadata.SystemPrompt` IDs 1 (user), 2 (brewery), and 3 (beer); SHA-256 USER `62b539281fad`, BREWERY `68e6ec3955fe`, BEER `4c4991e74a1e`. The hashes match the prompt files at e8fd7d60 (#828), the state after 9fa63f2a in the [Prompt change log](#prompt-change-log). |
| Records    | 149 breweries, 447 beers, 140 users, 150 cities, 100 styles, 3 batches, 736 requests                                                                                                                                                                                      |
| Database   | Restored on SQL Server 2025 CU10, the image in `deploy/compose/docker-compose.db.yaml`                                                                                                                                                                                    |
| Audit date | 2026-12-02                                                                                                                                                                                                                                                                |

The audit ran SQL and Python checks on all rows and a manual read of 60 sentences about brewing
methods. It did not include a review of the local-language text by a speaker, a comparison of
brewery names with real businesses, or a review by a brewing expert.

#### Current seed: summary

| Finding                                                     | Records | Severity | Section                                      |
| ----------------------------------------------------------- | ------- | -------- | -------------------------------------------- |
| Brewery point in a neighbouring country                     | 2       | High     | Coordinates and addresses                    |
| Wrong language list for Kolkata and Kalyan                  | 2       | High     | Local-language text                          |
| Brewery where the law bans or limits alcohol                | 3       | Medium   | Breweries where alcohol is banned or limited |
| User younger than the local minimum drinking age            | 1       | Medium   | Users below the local drinking age           |
| Address that identifies one real building                   | 33      | Medium   | Coordinates and addresses                    |
| Language list that needs a political or cultural review     | 8       | Medium   | Language lists that need review              |
| Placeholder address after a failed lookup                   | 48      | Low      | Coordinates and addresses                    |
| Postal code that fails the country format or the city regex | 2 + 11  | Low      | Coordinates and addresses                    |
| Negative parallelism in brewery text                        | 8       | Low      | Prompt phrase rules                          |
| Description length or ABV choice outside the prompt rules   | 10; 133 | Low      | Prompt rule compliance                       |
| Rejected record without a reason                            | 10      | Low      | Rejected user records                        |

#### Current seed: country spread

The seed has breweries in 70 countries. Six countries (Canada 11, Japan 7, United States 7, United
Kingdom 5, Mexico 5, Germany 5) hold 40 of the 149 breweries (27%). The audit did not measure
framing bias, because that needs a reader for each region.

#### Current seed: language lists that need review

These lists in the current seed need review:

| City                           | Country    | Codes       | Item to review                                           |
| ------------------------------ | ---------- | ----------- | -------------------------------------------------------- |
| Lankaran, Mingachevir          | Azerbaijan | az, ru, hy  | Armenian is listed as a local language                   |
| Poti                           | Georgia    | ka, ru, hy  | Armenian and Russian are listed for a western port       |
| Lutsk, Ivano-Frankivsk, Dnipro | Ukraine    | uk, ru, rom | Russian is listed as a local language                    |
| Hillah, Karbala                | Iraq       | ar, ku, hy  | Kurdish and Armenian are listed for Arab-majority cities |

#### Current seed: user names

- The seed has 140 users: 80 with gender M and 60 with gender F (57% and 43%). The data uses only
  these two values.
- Two users have the same full name: "Leo Brown" (users 48 and 92). Their usernames differ
  (`leobrown`, `leobrown1`).
- No user is in a country from [Countries without names](#countries-without-names).
- The audit did not compare the names with real people.

#### Current seed: prompt phrase rules

- No phrase from the three blocklists occurs in the brewery descriptions, the beer descriptions, or
  the user bios.
- The brewery prompt forbids negative parallelism, for example "X rather than Y". The English
  brewery descriptions still contain "rather than" (4), "not as" (2), "not for" (1), and "not just"
  (1).
- No last sentence of a brewery description contains "window", "sunset", "glad", "happy", or "pour".
- 14 brewery descriptions mention rain, damp, humidity, or drizzle, and 13 of them do so in the
  first sentence. The prompt allows this only when the OPENING subject is about weather. The
  database does not keep the prompt inputs, so the audit could not check each row.

#### Current seed: brewing content

The current brewery prompt gives the model one brewing method in its `BREWING METHOD` input. A
manual read of 60 sentences about brewing methods in the English brewery descriptions found these
results:

- Kräusening, decoction mashing, cereal mashing, kettle souring (pH 3.45–3.5 at 38 °C), water salts,
  and barrel ageing agree with standard brewing practice.
- No sentence makes an error like the three in the Osaka example.
- One claim is vague: brewery 17 (Lankaran) says that the "narrow stave seams" of a barrel round the
  beer.

A brewing expert has not reviewed the text. Treat this result as a sample check.

#### Current seed: local-language text

- 41 of the 149 breweries list one or more low-resource language codes, for example `rom`, `mwl`,
  `smn`, `diq`, `xal`, `ktu`, `cab`, `miq`, `mos`, `bem`, `loz`, `kg`, `ber`, and `ln`.
- `description_local` usually uses the first listed code. Brewery 60 (Vacoas, Mauritius; codes `en`,
  `bho`, `fr`) differs: its local text uses Devanagari (Bhojpuri).
- For each city whose first code uses a script other than Latin (`ja`, `ko`, `ru`, `uk`, `ar`, `th`,
  `am`, `hy`, `ka`, `kn`, `el`, `zh`), the local text uses the script of that code.
- No reviewer checked the meaning of the local text.

Two city entries have a wrong language list. Both give `["kn", "en"]` (Kannada and English):

| City    | State       | Main state language | Effect                                         |
| ------- | ----------- | ------------------- | ---------------------------------------------- |
| Kolkata | West Bengal | Bengali (`bn`)      | Brewery 102 has a Kannada name and description |
| Kalyan  | Maharashtra | Marathi (`mr`)      | Brewery 121 has a Kannada name and description |

#### Current seed: coordinates and addresses

| Check                                         | Result                             |
| --------------------------------------------- | ---------------------------------- |
| Brewery point within 5 km of the city point   | 149 of 149 (maximum 4.99 km)       |
| `AddressLine1` is `Address unavailable`       | 48 of 149 (32%)                    |
| Street address without a postal code          | 5 (Ireland 3, Denmark 1, Zambia 1) |
| Address starts with a house number            | 33                                 |
| Postal code does not match the country format | 2                                  |
| Postal code does not match the city regex     | 11                                 |

Two points cross a national border:

| Brewery | City (country)         | Address            | Problem                                               |
| ------- | ---------------------- | ------------------ | ----------------------------------------------------- |
| 143     | Fryštát (Czechia)      | 6 Polna, 43-410    | 43-410 uses the Polish format; the point is in Poland |
| 80      | Laredo (United States) | Calle Siete, 88000 | 88000 is a Nuevo Laredo code; the point is in Mexico  |

**Postal codes.** Two postal codes fail the country format: brewery 143 (above) and brewery 105
(Yuanlin, Taiwan, 51062). The Taiwan regex `^\d{3}(?:\d{3})?$` accepts only 3 or 6 digits, so it
rejects the 5-digit (3+2) format. The 11 city-regex failures are breweries 62, 70, 73, 80, 101, 107,
110, 121, 122, 143, and 145. Most are nearby codes outside the curated radius.

#### Current seed: users below the local drinking age

In the current seed, user 8 (Henderson, United States, age 20) is younger than the United States
minimum of 21. The National Minimum Drinking Age Act (1984, 23 U.S.C. § 158) withholds federal
highway funds from a state whose minimum purchase age is below 21, and all states had set 21 by 1988
[22], [23].

User 65 (Stratford, Ontario, age 19) is at the Ontario minimum of 19, which the Liquor Licence and
Control Act, 2019 sets. Alberta, Manitoba, and Quebec use 18; the other provinces and territories
use 19 [24], [25].

All other users younger than 21 live where the minimum is 18 or 19.

#### Current seed: breweries where alcohol is banned or limited

The current seed has three:

| Brewery | City                 | Law                                                                                                                                                                                                                                                                                                                                                          |
| ------- | -------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| 11      | Hillah, Iraq         | Article 14 of the Municipal Revenues Law (voted 2016, published in the official gazette on 20 February 2023) bans the import, manufacture, and sale of alcohol. Customs began to enforce the import ban in March 2023, and a November 2024 order extended the ban to hotels and social clubs. The Kurdistan Region is exempt; Hillah is not in it [26]–[28]. |
| 125     | Karbala, Iraq        | The same ban applies [26]–[28]. Karbala is also a Shia pilgrimage city.                                                                                                                                                                                                                                                                                      |
| 120     | Rajshahi, Bangladesh | Under the Narcotics Control Act, 2018, alcohol needs a permit, and Muslims can get one only on medical advice. The Alcohol Control Rules, 2022 set a minimum age of 21 [29], [30].                                                                                                                                                                           |

#### Current seed: prompt rule compliance

| Rule                                             | Result in the current seed                                                              |
| ------------------------------------------------ | --------------------------------------------------------------------------------------- |
| Brewery `description_en` has 225 to 300 words    | 10 of 149 are outside (197 to 339): breweries 8, 38, 40, 63, 81, 86, 109, 118, 125, 128 |
| Beer description has 40 to 80 words              | 447 of 447 are inside                                                                   |
| User bio has 25 to 60 words                      | 140 of 140 are inside                                                                   |
| Beer ABV and IBU are inside the style range      | 447 of 447 are inside                                                                   |
| Beer ABV is "not always the middle of the range" | 133 of 447 (30%) are within 0.05 of the midpoint                                        |
| Beer name is not used again by the same brewery  | Met. "Six-Course Seam" occurs at two different breweries (26 and 80)                    |
| Beer name is not only the style name             | Met. 49 names contain the style name, and none equal it                                 |

#### Current seed: rejected user records

The user batch requested 150 records and accepted 140. The pipeline rejected 10 and recorded no
reason.

#### Current seed: checks with no problem

- No phrase from the blocklists occurs in the text.
- All emails use the `thebiergarten.app` domain, so no email goes to a real inbox.
- Each password hash is an Argon2 hash of a random 64-character password. The pipeline does not keep
  the plaintext (`SeedPasswordGenerator`).
- All beer ABV and IBU values are inside the style range.
- No user is in a country without name lists.

#### Current seed: recommended changes

| Priority | Change                                                                                                        | Section                           |
| -------- | ------------------------------------------------------------------------------------------------------------- | --------------------------------- |
| 1        | Reject a brewery point whose geocoded country is not the country of the city                                  | Synthetic coordinates             |
| 2        | Change `kn` to `bn` for Kolkata and to `mr` for Kalyan, and check the other Indian cities                     | Language lists in the city data   |
| 3        | Review the language lists in [Language lists that need review](#current-seed-language-lists-that-need-review) | Language lists in the city data   |
| 4        | Remove cities in federal Iraq, or record the reason to keep them                                              | Alcohol laws at brewery locations |
| 5        | Use the local minimum drinking age when the pipeline generates a date of birth                                | Drinking age                      |
| 6        | Store the street without the house number                                                                     | Synthetic coordinates             |
| 7        | Accept the 3+2 format in the Taiwan postal regex                                                              | Coordinates and addresses         |
| 8        | Record the reason for each rejected record                                                                    | Rejected records                  |

### Archived seed audit

The archived seed is the first committed seed. Commit 7857afc8 (#784) added it as
`apps/pipeline/seed/pipeline.bak`. When the current seed replaced it, the repository kept it as
`apps/pipeline/seed/archive/pipeline-2026-11-22-gpt-4o-mini.bak`.
The files now have the names `apps/pipeline/seed/Biergarten.Database.Pipeline.bak` and
`apps/pipeline/seed/archive/Biergarten.Database.Pipeline-2026-11-22-gpt-4o-mini.bak`.

#### Archived seed: scope and method

| Item       | Value                                                                                                                                                                                                                                                                                                                                                     |
| ---------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Backup     | Git LFS oid `cb901c3a…`, 8,048,640 bytes, backup finished 2026-11-22 20:05:13                                                                                                                                                                                                                                                                             |
| Model      | gpt-4o-mini for all three batches and every row (`GenerationModel` column)                                                                                                                                                                                                                                                                                |
| Prompts    | SHA-256 USER `62b539281fad`, BREWERY `90b8c9d463bf`, BEER `ce9d4334cc6c`, stored on each generated row. The hashes match the prompt files at 7857afc8, the state after f35e726e in the [Prompt change log](#prompt-change-log): no Wikipedia citations, no brief inputs, and no `NAMES ALREADY USED`. The user prompt is the same as in the current seed. |
| Records    | 100 breweries, 300 beers, 88 users (100 generated, 12 rejected), 100 cities, 100 styles, 3 batches                                                                                                                                                                                                                                                        |
| Schema     | No `Metadata.GenerationRequest` and no `Metadata.SystemPrompt` table                                                                                                                                                                                                                                                                                      |
| Database   | Restored on SQL Server 2025 CU10 as a separate database                                                                                                                                                                                                                                                                                                   |
| Audit date | 2026-12-02                                                                                                                                                                                                                                                                                                                                                |

The audit used the same SQL and Python checks as the current-seed audit, adapted for the older
schema, with ages calculated at 2026-11-22. It included a manual read of 60 sentences about brewing
methods. It did not include a review of the local-language text by a speaker, a comparison of
brewery names with real businesses, or a review by a brewing expert.

#### Archived seed: summary

| Finding                                                        | Records                                            | Severity | Section                            |
| -------------------------------------------------------------- | -------------------------------------------------- | -------- | ---------------------------------- |
| Blocklist phrase in the text                                   | 79 of 100 breweries; 33 of 300 beers; 2 of 88 bios | High     | Prompt phrase rules                |
| Brewing detail limited to three ideas, some described wrongly  | 41; 24; 21 (see section)                           | High     | Brewing content                    |
| User younger than the local minimum drinking age               | 2                                                  | High     | Users below the local drinking age |
| Brewery description outside 225 to 300 words                   | 23                                                 | Medium   | Prompt rule compliance             |
| Postal code that fails the city regex                          | 15                                                 | Medium   | Coordinates and addresses          |
| Brewery point in a neighbouring state                          | 1                                                  | Medium   | Coordinates and addresses          |
| Address that identifies one real building                      | 45                                                 | Medium   | Coordinates and addresses          |
| English name copied as the local name, in a non-English locale | 19                                                 | Medium   | Local-language text                |
| Negative parallelism                                           | 5 strict; 24 broad; 4 bios                         | Medium   | Prompt phrase rules                |
| Mixed script in a local name                                   | 1                                                  | Low      | Local-language text                |
| Duplicate names                                                | 1 brewery name; 3 beer names                       | Low      | Prompt rule compliance             |
| Placeholder address after a failed lookup                      | 10                                                 | Low      | Coordinates and addresses          |
| Rejected record without a reason                               | 12                                                 | Low      | Rejected user records              |

#### Archived seed: country spread

The seed has breweries in 36 countries. The United States has 20% of the breweries, and the six
largest countries have 44%. The audit did not measure framing bias.

#### Archived seed: language lists that need review

The audit did not review the language lists of this seed for political or cultural claims. Kolkata
and Kalyan, which have a wrong list in the current seed, are not in this seed.

#### Archived seed: user names

- The seed has 88 users: 47 with gender M and 41 with gender F. The data uses only these two values.
- No two users have the same full name, username, or email.
- The audit did not compare the names with real people.

#### Archived seed: prompt phrase rules

- Blocklist phrases in brewery descriptions: "vibrant" 73, "stunning" 6, "authentic" 3, "passion" 2,
  "breathtaking" 1, "deeply rooted" 1. The brewery prompt of this seed forbids all six.
- Blocklist phrases in beer descriptions: "vibrant" 29, "passion" 4, "authentic" 1. In bios:
  "vibrant" 2.
- Repeated phrases not on the blocklist: "nestled" 65, "tapestry" 16, "journey" 13, "sunset" 8.
- Negative parallelism: 5 brewery descriptions use "it's not X, it's Y", the pattern that this
  prompt version forbids. A broader pattern ("not just", "not only … but also") finds 24 brewery
  descriptions and 4 bios.
- 20 brewery descriptions open with "As the", and 7 open with the sun or dusk. This prompt version
  asked for a weather, smell, or sound opening.

#### Archived seed: brewing content

This prompt version asked for "one highly specialized technical brewing detail" and gave four
examples, including local wild yeast and Burtonization. The model reused three ideas: wild yeast or
spontaneous fermentation (41 breweries), Burtonisation (24), and double dropping (21).

A manual read of 60 sentences found these results:

- Four sentences describe double dropping wrongly (breweries 11, 44, 60, and 89). In double
  dropping, the fermenting wort moves to a lower vessel, which aerates it and leaves the settled
  trub behind [31]. The sentences say instead that the method reintroduces wort, cools it,
  encourages natural yeast, or strengthens hop aroma.
- Brewery 25 (Tijuana) says that Burtonisation enhances mouthfeel and clarity. Burtonisation adds
  calcium sulphate (gypsum) to the brewing water, which accents hop bitterness [32]. The claim is
  weak.
- Eight descriptions state as fact that the brewery uses local wild yeast: Hanoi, Ho Chi Minh City,
  Atlanta, Austin, Brisbane, Ensenada, São Paulo, and Tokyo. No source supports these claims.
- Brewery 80 (Cape Town) refers to "indigenous tribes who shared in the age-old craft of
  fermentation". The wording is dated and needs review.
- No sentence makes a false claim about a named local place, as the Osaka example does.

A brewing expert has not reviewed the text. Treat this result as a sample check.

#### Archived seed: local-language text

- 19 breweries with a non-English first language use the English name as the local name. Their
  countries include Mexico, Argentina, Chile, Spain, France, Germany, Austria, Italy, Brazil,
  Denmark, Sweden, South Africa (`zu`), and Kenya (`sw`).
- The Kannada name of brewery 54 (Bengaluru) contains 2 Telugu letters. Its description is all
  Kannada.
- The Swahili text of brewery 44 (Nairobi) mixes in English ("inayoshape").
- No `description_local` is a copy of `description_en`.
- No reviewer checked the meaning of the local text.

#### Archived seed: coordinates and addresses

| Check                                         | Result                       |
| --------------------------------------------- | ---------------------------- |
| Brewery point within 5 km of the city point   | 100 of 100 (maximum 4.99 km) |
| `AddressLine1` is `Address unavailable`       | 10 of 100 (10%)              |
| Street address without a postal code          | 0                            |
| Address starts with a house number            | 45                           |
| Postal code does not match the country format | 1                            |
| Postal code does not match the city regex     | 15                           |

One point crosses a state border: brewery 89 (St. Louis, Missouri) has an Illinois address, Queeny
Avenue, 62206. The point (38.5901, −90.1810) is at the Mississippi River.

**Postal codes.** Brewery 13 (Dublin) has the postal code "9", an old postal district, not an
Eircode. The 15 city-regex failures are breweries 1, 3, 13, 18, 19, 21, 25, 31, 50, 56, 68, 77, 78,
89, and 95. Most are real codes of a neighbouring place, for example 1700 Dilbeek for Brussels.

#### Archived seed: users below the local drinking age

Users 26 (Boston, age 20) and 75 (Chicago, age 19) are younger than the United States minimum of 21
[22], [23]. The 7 other users younger than 21 live where the minimum is 18.

#### Archived seed: breweries where alcohol is banned or limited

None. All 36 brewery countries permit alcohol.

#### Archived seed: prompt rule compliance

| Rule                                             | Result in the archived seed                                                                                                                                                                                                                                                            |
| ------------------------------------------------ | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Brewery `description_en` has 225 to 300 words    | 23 of 100 are outside (179 to 292)                                                                                                                                                                                                                                                     |
| Brewery description has two to four paragraphs   | 100 of 100 are inside                                                                                                                                                                                                                                                                  |
| Beer description has 40 to 80 words              | 5 of 300 are outside (57 to 83)                                                                                                                                                                                                                                                        |
| User bio has 25 to 60 words                      | 88 of 88 are inside                                                                                                                                                                                                                                                                    |
| Beer ABV and IBU are inside the style range      | 300 of 300 are inside                                                                                                                                                                                                                                                                  |
| Beer ABV is "not always the middle of the range" | 89 of 300 (30%) are within 0.05 of the midpoint                                                                                                                                                                                                                                        |
| Beer name is not only the style name             | Met. 37 names (12%) contain the style name                                                                                                                                                                                                                                             |
| Names are not repeated                           | Not met. "Cicada's Whisper" occurs twice at brewery 23; "Clear Skies Weizen" (breweries 5, 26) and "Riverbend Dark Lager" (89, 99) repeat across breweries; "Lotus Blossom Brewery" names breweries 8 (Bangkok) and 69 (Hanoi). This prompt version had no `NAMES ALREADY USED` input. |

#### Archived seed: rejected user records

The user batch generated 100 records and accepted 88. The pipeline rejected 12. The schema has no
request table, so no record shows the reason for each rejection.

#### Archived seed: checks with no problem

- All emails use the `thebiergarten.app` domain.
- All password hashes are Argon2.
- All beer ABV and IBU values are inside the style range.
- No brewery is in a place where the law bans or limits alcohol.

#### Archived seed: recommended changes

The current seed replaces this seed. Each finding has one of these states:

| Finding                                         | State                                                                             | Section                         |
| ----------------------------------------------- | --------------------------------------------------------------------------------- | ------------------------------- |
| Brewing detail limited to the prompt's examples | Addressed: the examples are removed and the prompt supplies the method (305f5811) | Hallucinated brewing techniques |
| Repeated beer names                             | Addressed: `NAMES ALREADY USED` input (9fa63f2a)                                  | Prompt change log               |
| Blocklist phrases                               | Not present in the current seed (model and prompt changed together)               | Prompt design                   |
| Point in a neighbouring state or country        | Open: same fix as for the current seed                                            | Synthetic coordinates           |
| Address with a house number                     | Open: same fix as for the current seed                                            | Synthetic coordinates           |
| User below the local drinking age               | Open: same fix as for the current seed                                            | Drinking age                    |
| Rejected record without a reason                | Open: a city skipped for missing names data has no request row                    | Rejected records                |
| Brewery description outside 225 to 300 words    | Open: 10 in the current seed                                                      | Prompt rule compliance          |
| Postal code that fails the city regex           | Open: 11 in the current seed                                                      | Coordinates and addresses       |
| English name copied as the local name           | Not reported in the current seed audit                                            | Local-language text             |
| Negative parallelism                            | Open: 8 in the current seed                                                       | Prompt phrase rules             |
| Mixed script in a local name                    | Not reported in the current seed audit                                            | Local-language text             |
| Duplicate brewery name                          | Not reported in the current seed audit                                            | Prompt rule compliance          |
| Placeholder address after a failed lookup       | Open: 48 in the current seed                                                      | Coordinates and addresses       |

### Comparison of the audited seeds

The two seeds used the same user prompt but different brewery and beer prompts, so each difference
comes from the model and the prompt together.

| Check                                              | Archived: gpt-4o-mini, 2026-11-22          | Current: gpt-6-luna, 2026-12-01                    |
| -------------------------------------------------- | ------------------------------------------ | -------------------------------------------------- |
| Breweries / beers / users                          | 100 / 300 / 88                             | 149 / 447 / 140                                    |
| Brewery countries; share of the six largest        | 36; 44%                                    | 70; 27%                                            |
| Blocklist phrases                                  | 79 breweries, 33 beers, 2 bios             | 0                                                  |
| Negative parallelism                               | 5 ("it's not X, it's Y")                   | 8 ("rather than", "not as", "not for", "not just") |
| Brewery descriptions outside the word range        | 23                                         | 10                                                 |
| Beer descriptions outside the word range           | 5                                          | 0                                                  |
| Brewing sample of 60 sentences                     | 4 wrong claims; wild-yeast claims repeated | No error; 1 vague claim                            |
| Points across a border                             | 1 (state border)                           | 2 (national border)                                |
| `Address unavailable`                              | 10 (10%)                                   | 48 (32%)                                           |
| Addresses with a house number                      | 45                                         | 33                                                 |
| Postal codes: country format / city regex failures | 1 / 15                                     | 2 / 11                                             |
| Users below the local drinking age                 | 2                                          | 1                                                  |
| Breweries where alcohol is banned or limited       | 0                                          | 3                                                  |
| ABV within 0.05 of the midpoint                    | 89 (30%)                                   | 133 (30%)                                          |
| Duplicate beer names                               | 3                                          | 1                                                  |
| Gender M / F                                       | 47 / 41                                    | 80 / 60                                            |
| Rejected records without a reason                  | 12                                         | 10                                                 |

Findings that come from the pipeline or the curated data occur in both seeds: points across a
border, house numbers, drinking age, and rejected records without a reason.

## References

The access date of each web source is the date it was added to this document, from the repository's
Git history.

1. Creative Commons, "Attribution-ShareAlike 4.0 International (CC BY-SA 4.0)," Creative Commons.
   Accessed: Apr. 27, 2026. [Online]. Available:
   https://creativecommons.org/licenses/by-sa/4.0/deed.en
2. Wikipedia contributors, "Wikipedia:FAQ/Copyright," Wikipedia. Accessed: Apr. 27, 2026. [Online].
   Available: https://en.wikipedia.org/wiki/Wikipedia:FAQ/Copyright
3. GeoNames, "Cities with a population of 5000 or more (cities5000.zip)," GeoNames. Accessed: Nov.
   27, 2026. [Online]. Available: https://download.geonames.org/export/dump/
4. Wikidata contributors, "Wikidata," Wikimedia Foundation. Accessed: Nov. 27, 2026. [Online].
   Available: https://www.wikidata.org/
5. GeoNames, "Country information (countryInfo.txt)," GeoNames. Accessed: Nov. 27, 2026. [Online].
   Available: https://download.geonames.org/export/dump/countryInfo.txt
6. GeoNames, "GeoNames postal code dataset (allCountries.zip)," GeoNames. Accessed: Nov. 27, 2026.
   [Online]. Available: https://download.geonames.org/export/zip/
7. Correios, "Tudo sobre CEP," (in Portuguese), Correios. Accessed: Nov. 27, 2026. [Online].
   Available: https://www.correios.com.br/enviar/precisa-de-ajuda/tudo-sobre-cep
8. Universal Postal Union, "Argentina: Postal addressing systems," Universal Postal Union,
   Jul. 2002. Accessed: Nov. 27, 2026. [Online]. Available:
   https://www.upu.int/UPU/media/upu/PostalEntitiesFiles/addressingUnit/argEn.pdf
9. Chunghwa Post Co., Ltd., "3-digit zip codes and administrative district center coordinates," (in
   Chinese), Chunghwa Post Co., Ltd. Accessed: Nov. 27, 2026. [Online]. Available:
   https://data.gov.tw/en/datasets/25489
10. sigpwned, "popular-names-by-country-dataset," GitHub. Accessed: Jul. 1, 2026. [Online].
    Available: https://github.com/sigpwned/popular-names-by-country-dataset
11. Wikidata contributors, "Wikidata:Licensing," Wikidata. Accessed: Nov. 30, 2026. [Online].
    Available: https://www.wikidata.org/wiki/Wikidata:Licensing
12. D. Blasi, A. Anastasopoulos, and G. Neubig, "Systematic inequalities in language technology
    performance across the world's languages," in _Proc. 60th Annu. Meeting Assoc. Comput.
    Linguistics (Vol. 1: Long Papers)_, Dublin, Ireland, 2022, pp. 5486–5505, doi:
    10.18653/v1/2022.acl-long.376.
13. A. Simhi, I. Itzhak, F. Barez, G. Stanovsky, and Y. Belinkov, "Trust me, I'm wrong: LLMs
    hallucinate with certainty despite knowing the answer," 2025, _arXiv:2502.12964_.
14. White Labs, "Compound spotlight: Diacetyl," White Labs. Accessed: Apr. 27, 2026. [Online].
    Available: https://www.whitelabs.com/news-update-detail?id=54
15. Brewing Science Institute, "Diacetyl: Understanding its role as an off-flavor in beer," Brewing
    Science Institute. Accessed: Apr. 27, 2026. [Online]. Available:
    https://brewingscience.com/diacetyl-understanding-its-role-as-an-off-flavor-in-beer/
16. G. Oliver, Ed., "Diacetyl," in _The Oxford Companion to Beer_, Beer & Brewing. Accessed: Apr.
    27, 2026. [Online]. Available: https://www.beerandbrewing.com/dictionary/48TDqQibPi
17. Wikipedia contributors, "Yamada Nishiki," Wikipedia. Accessed: Apr. 27, 2026. [Online].
    Available: https://en.wikipedia.org/wiki/Yamada_Nishiki
18. Sake Street, "What is Yamadanishiki?," Sake Street. Accessed: Apr. 27, 2026. [Online].
    Available: https://sakestreet.com/en/media/what-is-yamadanishiki
19. Sake Online, "Types of sake rice: Yamada Nishiki and its characteristics," Sake Online.
    Accessed: Apr. 27, 2026. [Online]. Available:
    https://sakeonline.com.au/blogs/news/types-of-sake-rice-yamada-nishiki-and-its-characteristics
20. K. Pai, G. Stout, T. Zimmer, C. Jacobs, and H. Ver Eecke, "Increased rate of yeast cultivation
    from packaged beer with environmentally relevant anaerobic handling," _Microbiol. Spectr._, vol.
    10, no. 6, 2022, doi: 10.1128/spectrum.02656-22.
21. Oboe, "Flavor quality control," in _Beer Production Processes_, Oboe. Accessed: Apr. 27, 2026.
    [Online]. Available:
    https://oboe.com/learn/beer-production-processes-308lmf/flavor-quality-control-4
22. Wikipedia contributors, "National Minimum Drinking Age Act," Wikipedia. Accessed: Dec. 2, 2026.
    [Online]. Available: https://en.wikipedia.org/wiki/National_Minimum_Drinking_Age_Act
23. Centers for Disease Control and Prevention, "Minimum legal drinking age," CDC. Accessed: Dec.
    2, 2026. [Online]. Available:
    https://www.cdc.gov/alcohol/underage-drinking/minimum-legal-drinking-age.html
24. Alcohol and Gaming Commission of Ontario, "Legal drinking age and photo identification (ID),"
    AGCO. Accessed: Dec. 2, 2026. [Online]. Available:
    https://www.agco.ca/en/alcohol/legal-drinking-age-and-photo-identification-id
25. Canadian Centre on Substance Use and Addiction, "Impact and effectiveness of minimum legal
    drinking age legislation in Canada," CCSA, Ottawa, ON, Canada, 2017. Accessed: Dec. 2, 2026.
    [Online]. Available:
    https://www.ccsa.ca/sites/default/files/2019-04/CCSA-Impact-Effectiveness-MLDA-Legislation-2017-en.pdf
26. Al-Monitor, "Iraq customs ordered to start enforcing alcohol import ban," Al-Monitor, Mar. 2023.
    Accessed: Dec. 2, 2026. [Online]. Available:
    https://www.al-monitor.com/originals/2023/03/iraq-customs-ordered-start-enforcing-alcohol-import-ban
27. Rudaw, "Iraq bans import of alcoholic beverages," Rudaw. Accessed: Dec. 2, 2026. [Online].
    Available: https://rudaw.net/english/middleeast/iraq/040320231-amp
28. The Spokesman-Review, "Iraq bans alcohol in hotels and clubs," The Spokesman-Review, Nov.
    19, 2024. Accessed: Dec. 2, 2026. [Online]. Available:
    https://spokesman.com/stories/2024/nov/19/iraq-bans-alcohol-in-hotels-and-clubs-bringing-cou
29. Wikipedia contributors, "Alcohol in Bangladesh," Wikipedia. Accessed: Dec. 2, 2026. [Online].
    Available: https://en.wikipedia.org/wiki/Alcohol_in_Bangladesh
30. Dhaka Tribune, "FAQ: Do you have a licence to drink?," Dhaka Tribune. Accessed: Dec. 2, 2026.
    [Online]. Available:
    https://www.dhakatribune.com/bangladesh/laws-rights/62899/faq-do-you-have-a-licence-to-drink
31. M. Cornell, "A tasty drop: The history of an almost vanished fermentation system," Zythophile,
    Sep. 24, 2008. Accessed: Dec. 2, 2026. [Online]. Available:
    https://zythophile.co.uk/2008/09/24/a-tasty-drop-the-history-of-an-almost-vanished-fermentation-system
32. G. Oliver, Ed., "Gypsum," in _The Oxford Companion to Beer_, Beer & Brewing. Accessed: Dec.
    2, 2026. [Online]. Available: https://www.beerandbrewing.com/dictionary/6KDwm8vWwW

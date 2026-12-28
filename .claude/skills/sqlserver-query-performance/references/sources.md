# Sources behind this guidance

All sources below were retrieved on 8 November 2026. Each URL and its specific
claim were checked live before being added here, per the citation protocol in
`SKILL.md` — never add an entry without doing the same.

## Sources and what was taken from each

| Source                                             | URL                                                                                                                                         | Used for                                                                                                                                                                                                    |
| -------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Index Architecture and Design Guide                | https://learn.microsoft.com/en-us/sql/relational-databases/sql-server-index-design-guide                                                    | General index design principles (clustered/nonclustered, unique index guidelines) behind the "decide the fix" step of the investigation workflow.                                                           |
| Query Processing Architecture Guide                | https://learn.microsoft.com/en-us/sql/relational-databases/query-processing-architecture-guide                                              | How the Query Optimizer produces and caches execution plans — background for reading a plan during investigation.                                                                                           |
| Execution Plan Overview                            | https://learn.microsoft.com/en-us/sql/relational-databases/performance/execution-plans                                                      | What a graphical execution plan shows and how retrieval methods/cost are represented.                                                                                                                       |
| SET STATISTICS TIME (Transact-SQL)                 | https://learn.microsoft.com/en-us/sql/t-sql/statements/set-statistics-time-transact-sql                                                     | Exact syntax (`SET STATISTICS TIME { ON \| OFF }`) and behavior for the before/after timing step in the workflow.                                                                                           |
| SET STATISTICS IO (Transact-SQL)                   | https://learn.microsoft.com/en-us/sql/t-sql/statements/set-statistics-io-transact-sql                                                       | Exact syntax and behavior (physical vs. logical IO) for the before/after I/O measurement step in the workflow.                                                                                              |
| sys.dm_db_missing_index_details (Transact-SQL)     | https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-objects/sys-dm-db-missing-index-details-transact-sql   | Column-level detail on a specific missing index, used in the "check DMVs" step.                                                                                                                             |
| sys.dm_db_missing_index_group_stats (Transact-SQL) | https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-views/sys-dm-db-missing-index-group-stats-transact-sql | Summary/impact stats for a missing-index group; joined with the details DMV to prioritize candidate indexes.                                                                                                |
| sys.dm_db_index_usage_stats (Transact-SQL)         | https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-objects/sys-dm-db-index-usage-stats-transact-sql       | Counts how often an existing index is actually used by the optimizer — used to find unused indexes.                                                                                                         |
| sys.dm_db_index_operational_stats (Transact-SQL)   | https://learn.microsoft.com/en-us/sql/relational-databases/system-dynamic-management-objects/sys-dm-db-index-operational-stats-transact-sql | Lower-level access/locking/latching stats per index partition, used alongside usage stats for a fuller picture.                                                                                             |
| Monitor Performance by Using the Query Store       | https://learn.microsoft.com/en-us/sql/relational-databases/performance/monitoring-performance-by-using-the-query-store                      | How Query Store tracks compilation/runtime metrics and plan changes over time, for investigations that need history rather than a single-run snapshot.                                                      |
| Create Filtered Indexes                            | https://learn.microsoft.com/en-us/sql/relational-databases/indexes/create-filtered-indexes                                                  | Syntax and design guidance for the `WHERE`-filtered nonclustered index shape used throughout this schema (the "ActiveOne" soft-delete pattern and the PR #572 covering index).                              |
| Spatial Indexes Overview                           | https://learn.microsoft.com/en-us/sql/relational-databases/spatial/spatial-indexes-overview                                                 | How SQL Server spatial indexes work (B-tree tessellation of `GEOGRAPHY`/`GEOMETRY` data), directly relevant to the existing `SIDX_BreweryPostLocation_Coordinates` index.                                   |
| Editions and Supported Features of SQL Server 2022 | https://learn.microsoft.com/en-us/sql/sql-server/editions-and-components-of-sql-server-2022                                                 | Confirms Online index create/rebuild and Resumable online index rebuilds are Enterprise-only (not available in Standard or Express) — backs the Express-edition caveat in `SKILL.md`.                       |
| SqlPackage CLI Reference                           | https://learn.microsoft.com/en-us/sql/tools/sqlpackage/cli-reference                                                                        | Parameters and actions (notably `Publish`) for the `sqlpackage` deployment model this repo's `schema-application` docker-compose service uses.                                                              |
| Dapper README (multi-mapping and `splitOn`)        | https://github.com/DapperLib/Dapper                                                                                                         | Not a Microsoft source, but the canonical documentation for the `splitOn` multi-mapping technique this repo's repositories use for every multi-table read (e.g. `BreweryRepositoryBase`'s `RatingSplitOn`). |

## Where sources disagree, and the resolution used

No disagreements were found among these sources — they cover distinct,
non-overlapping topics (index design, plan reading, DMVs, Query Store, edition
limits, deployment tooling, and Dapper's own mapping mechanism).

## Limits of this research

- The editions table reflects SQL Server 2022; the docker images in this repo
  currently pin `2025-CU10-ubuntu-24.04` (see `references/queries-and-schema.md`
  §5). Re-check the equivalent 2025 editions page if a caveat depends on an
  edition-gated feature and the 2022 and 2025 tables might differ.
- DMV documentation describes behavior as of the "ver17" (current) documentation
  set; column lists have changed across versions in the past, so re-verify
  column names if a query against these DMVs errors on an unexpected column.

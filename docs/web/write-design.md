---
title: Write design decisions and their sources
description:
  "Why repository writes are single SQL batches, how they handle concurrency and authorization,
  and the research behind each decision."
lastUpdated: 2026-12-04
tags:
  - sql
  - repository
  - database
  - sql-server
  - authorization
  - concurrency
---

This page records the design decisions for repository writes (create, update and delete) and the
sources that support each decision.
The rules that code must follow are in [Database — Writes](../database/#writes).
Numbers in square brackets refer to [References](#references).

## Summary

| Decision | Applies to | Sources |
| --- | --- | --- |
| [D1. One SQL batch per write](#d1-one-sql-batch-per-write) | All writes | [1]–[3] |
| [D2. Optimistic concurrency with `RowVersion`](#d2-optimistic-concurrency-with-rowversion) | Update, delete | [4]–[6] |
| [D3. Authorization in the handler, `RowVersion` guard in SQL](#d3-authorization-in-the-handler-rowversion-guard-in-sql) | Update, delete | [7]–[14] |
| [D4. Creates rely on the foreign key, with no lock](#d4-creates-rely-on-the-foreign-key-with-no-lock) | Create | [1], [2], [15]–[20] |
| [D5. Child rows cascade from their parent](#d5-child-rows-cascade-from-their-parent) | Delete | [21], [22] |

## D1. One SQL batch per write

The repository sends each write as one SQL batch, in one round trip.
The batch starts with `SET XACT_ABORT ON`.
When a write needs a transaction, `BEGIN TRAN` and `COMMIT` are in the batch text.
The repository does not use a `DbTransaction`, because `BeginTransactionAsync` and `CommitAsync`
are each one more round trip.

- After an error under `XACT_ABORT ON`, the transaction cannot commit.
  It allows only reads and a rollback [1], [2].
- `XACT_STATE()` returns `-1` for such a transaction, and the batch must roll it back [2].
- Sommarskog recommends both `TRY...CATCH` and `SET XACT_ABORT ON` [3].

## D2. Optimistic concurrency with `RowVersion`

An update or delete has `RowVersion = @RowVersion` in its `WHERE` clause.
If another request changed the row, the statement changes 0 rows and the batch raises `50409`
(409 Conflict).
The repository holds no lock between the read and the write.

- Optimistic concurrency holds no record locks, and a version check in the `WHERE` clause finds a
  conflict when 0 rows change [4], [5].
- A `rowversion` column changes on each write, so it identifies the version that the client
  read [6].
- Holding locks until commit, for example with the repeatable read isolation level, is a form of
  pessimistic locking [6].

## D3. Authorization in the handler, `RowVersion` guard in SQL

The handler decides who can change or delete a row.
The SQL only checks that the row did not change after that decision.

1. The handler reads the owner and the current `RowVersion`
   (for example `IBeerRepository.GetOwnershipAsync`).
2. The handler applies the rules (for example `BeerAuthorization.AuthorizeChangeAsync`) and raises
   404 or 403.
3. The write has `RowVersion = @RowVersion` in its `WHERE` clause.
   An update uses the client's row version.
   A delete uses the row version that step 1 read.

The rules are in C# only, and handler unit tests cover them.
The SQL does not repeat the rules.
If it did, a new rule (for example, an admin can delete any post) would have to change in two
places, and the two copies could disagree.

| Option | Result |
| --- | --- |
| Rules in the handler, `RowVersion` guard in SQL (chosen) | One place for rules. The write is atomic with the decision. |
| Rules in the handler, owner condition also in SQL | Atomic, but the rule exists twice and blocks a future admin rule. |
| Rules only in SQL | Secure, but a permission system that grows is hard to keep in SQL. |
| SQL Server row-level security | Suited to fixed structural rules such as tenancy, not to a full permission system. |

Evidence:

- ASP.NET Core resource-based authorization loads the resource first, then calls
  `IAuthorizationService.AuthorizeAsync` with the user, the resource and a policy [7].
  Its example rule is "only the author can update the document" [7].
- Each request that changes or deletes data must check access to that object, and the app must
  deny access by default [8]–[11].
  These sources do not say which layer must run the check.
- Database-level permission checks suit structural visibility rules.
  Rules such as "admins edit, only owners delete" are better in application code [12].
- A separate check followed by a write has a time-of-check to time-of-use gap.
  A condition in the write's `WHERE` clause closes it [13].
  This source is a vendor page.
  The `RowVersion` guard closes the same gap without a copy of the rule.
- SQL Server row-level security can enforce row rules with block predicates and a user id in
  `SESSION_CONTEXT` [14].

## D4. Creates rely on the foreign key, with no lock

A create sends the `INSERT` first.
The foreign keys check the referenced rows (user, brewery, style, city) in the same statement.
The `CATCH` looks for the missing row only when error 547 occurs, and raises `50404` (404).
If every referenced row exists, the `CATCH` re-raises the original error.

```sql
SET XACT_ABORT ON;

BEGIN TRY
    INSERT INTO Media.Photo (PhotoID, Hyperlink, UploadedByID)
    VALUES (@PhotoId, @Hyperlink, @UploadedById);
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547 AND NOT EXISTS (
        SELECT 1 FROM Auth.UserAccount WHERE UserAccountID = @UploadedById
    )
        THROW 50404, 'User not found.', 1;
    THROW;
END CATCH;
```

A create that writes two tables puts `BEGIN TRAN` and `COMMIT` inside the `TRY`.
Its `CATCH` starts with `IF XACT_STATE() <> 0 ROLLBACK;` [1], [2].

The earlier design checked the referenced rows first, under `REPEATABLEREAD`, and then inserted.
That design held locks and used more round trips.

- SQL Server takes locks for the foreign key check, also under read committed snapshot isolation.
  These locks block a concurrent delete of the parent [15]–[17].
  So the `INSERT` cannot write a row whose parent another request has deleted.
- A concurrent delete of the parent has two outcomes.
  If the delete commits first, the `INSERT` fails with 547, and 404 is the correct result.
  If the `INSERT` commits first, the delete fails or returns its own 409.
- SQL Server raises error 547 for both foreign key and `CHECK` violations [18], [19].
  So the `CATCH` re-raises 547 when every referenced row exists.
  The validators normally stop `CHECK` violations (for example ABV out of range) before the
  `INSERT`.
- In a single-session benchmark, checking first was faster than catching the error when many
  inserts failed [20].
  The benchmark does not cover concurrent sessions.
  In this app, a create that fails is rare.

Limits of the evidence:

- No official Microsoft page lists all variants of error 547.
  [18] and [19] show the same number for foreign key and `CHECK` violations.
- The foreign key locking evidence comes from expert blogs and a Microsoft archive post, not from
  the main isolation-level documentation.

## D5. Child rows cascade from their parent

A row that is part of a post uses `ON DELETE CASCADE` on its foreign key to the post.
Deleting the post removes the row in the same statement.
Beer comments, beer photo links, brewery photo links and brewery locations cascade today.
The brewery rating, comment and like foreign keys do not cascade yet.

- SQL Server allows a cascade chain: a table can cascade from a table that itself cascades [21].
- SQL Server rejects a foreign key that makes a second cascade path to the same table [22].
  The foreign keys from these child tables to `Auth.UserAccount` are `NO ACTION` for this reason.
- Write the child deletes in the repository instead when a child row has its own meaning, when
  the delete has side effects (for example, notifications), or when the app hides posts instead
  of deleting them (soft delete).

## References

[1] Microsoft, "TRY...CATCH (Transact-SQL)," Microsoft Learn. Accessed: Dec. 4, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/language-elements/try-catch-transact-sql>

[2] Microsoft, "XACT_STATE (Transact-SQL)," Microsoft Learn. Accessed: Dec. 4, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/functions/xact-state-transact-sql>

[3] E. Sommarskog, "Error and transaction handling in SQL Server, Part One." Accessed: Dec. 4,
2026. [Online]. Available: <https://sommarskog.se/error_handling/Part1.html>

[4] Microsoft, "Optimistic concurrency," Microsoft Learn (ADO.NET). Accessed: Dec. 4, 2026.
[Online]. Available: <https://learn.microsoft.com/en-us/sql/connect/ado-net/optimistic-concurrency>

[5] Microsoft, "Handling concurrency conflicts," Microsoft Learn (EF Core). Accessed: Dec. 4, 2026.
[Online]. Available: <https://learn.microsoft.com/ef/core/saving/concurrency>

[6] "Optimistic locking in SQL Server using the ROWVERSION data type," MSSQLTips. Accessed: Dec. 4,
2026. [Online]. Available:
<https://mssqltips.com/sqlservertip/1501/optimistic-locking-in-sql-server-using-the-rowversion-data-type>

[7] Microsoft, "Resource-based authorization in ASP.NET Core," Microsoft Learn. Accessed: Dec. 4,
2026. [Online]. Available: <https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased>

[8] OWASP Foundation, "Insecure direct object reference prevention cheat sheet," OWASP Cheat Sheet
Series. Accessed: Dec. 4, 2026. [Online]. Available:
<https://cheatsheetseries.owasp.org/cheatsheets/Insecure_Direct_Object_Reference_Prevention_Cheat_Sheet.html>

[9] OWASP Foundation, "Authorization cheat sheet," OWASP Cheat Sheet Series. Accessed: Dec. 4,
2026. [Online]. Available: <https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html>

[10] OWASP Foundation, "A01:2021 – Broken access control," OWASP Top 10:2021. Accessed: Dec. 4,
2026. [Online]. Available: <https://owasp.org/Top10/2021/A01_2021-Broken_Access_Control/index.html>

[11] Cybersecurity and Infrastructure Security Agency, "Preventing web application access control
abuse," Cybersecurity Advisory AA23-208A, 2023. Accessed: Dec. 4, 2026. [Online]. Available:
<https://cisa.gov/news-events/cybersecurity-advisories/aa23-208a>

[12] F. Martinet, "Application vs. database: Where should permissions live?," Mergify Blog,
Sep. 18, 2025. Accessed: Dec. 4, 2026. [Online]. Available:
<https://mergify.com/blog/application-vs-database-where-should-permissions-live>

[13] middleBrick, "Time of check, time of use (ASP.NET, CockroachDB)." Accessed: Dec. 4, 2026.
[Online]. Available: <https://middlebrick.pages.dev/security/time-of-check-time-of-use/aspnet/db/cockroachdb>

[14] Microsoft, "Row-level security," Microsoft Learn (SQL Server). Accessed: Dec. 4, 2026.
[Online]. Available: <https://learn.microsoft.com/sql/relational-databases/security/row-level-security>

[15] "Foreign keys, blocking, and update conflicts," SQLPerformance.com, Jun. 2021. Accessed:
Dec. 4, 2026. [Online]. Available:
<https://sqlperformance.com/2021/06/sql-performance/foreign-keys-blocking-update-conflicts>

[16] Microsoft SQL Server Customer Advisory Team, "Considerations around validation errors 41305
and 41325 on memory optimized tables with foreign keys," Microsoft Learn (blog archive).
Accessed: Dec. 4, 2026. [Online]. Available:
<https://learn.microsoft.com/en-us/archive/blogs/sqlcat/considerations-around-validation-errors-41305-and-41325-on-memory-optimized-tables-with-foreign-keys>

[17] V. Mihalcea, "SQL Server foreign key locking." Accessed: Dec. 4, 2026. [Online]. Available:
<https://vladmihalcea.com/sql-server-foreign-key-locking>

[18] Microsoft, "FIX: A conflict with the foreign key constraint occurs when you update the case
of the column values in the primary key table or you pad column values in the primary key table
in SQL Server 2005," Microsoft Support, KB959015. Accessed: Dec. 4, 2026. [Online]. Available:
<https://support.microsoft.com/en-us/help/959015>

[19] Microsoft, "Lesson learned #276: ALTER TABLE statement conflicted with the CHECK constraint,"
Azure Database Support Blog, Microsoft Tech Community. Accessed: Dec. 4, 2026. [Online].
Available:
<https://techcommunity.microsoft.com/t5/azure-database-support-blog/lesson-learned-276-alter-table-statement-conflicted-with-the/ba-p/3713995>

[20] A. Bertrand, "Checking for potential constraint violations before entering SQL Server TRY and
CATCH logic," MSSQLTips. Accessed: Dec. 4, 2026. [Online]. Available:
<https://www.mssqltips.com/sqlservertip/2632/checking-for-potential-constraint-violations-before-entering-sql-server-try-and-catch-logic/>

[21] Microsoft, "Cascading referential integrity constraints," Microsoft Learn (SQL Server 2008
R2, previous versions). Accessed: Dec. 4, 2026. [Online]. Available:
<https://learn.microsoft.com/en-us/previous-versions/sql/sql-server-2008/ms186973(v=sql.100)>

[22] Microsoft, "Cascade delete," Microsoft Learn (EF Core). Accessed: Dec. 4, 2026. [Online].
Available: <https://learn.microsoft.com/ef/core/saving/cascade-delete>

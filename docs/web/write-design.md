---
title: Write design decisions and their sources
description:
  'Why repository writes are single SQL batches, how they handle concurrency and authorization,
  and the research behind each decision.'
lastUpdated: 2026-12-28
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
[D8](#d8-one-sql-statement-per-read) applies the round-trip rule to reads.
The rules that code must follow are in [Database — Writes](../database/#writes).
Numbers in square brackets refer to [References](#references).

## Summary

| Decision                                                                                                                | Applies to                                                                                                                                  | Sources             |
| ----------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- | ------------------- |
| [D1. One SQL batch per write](#d1-one-sql-batch-per-write)                                                              | All writes                                                                                                                                  | [1]–[3]             |
| [D2. Optimistic concurrency with `RowVersion`](#d2-optimistic-concurrency-with-rowversion)                              | Update and delete of posts and accounts                                                                                                     | [4]–[6]             |
| [D3. Authorization in the handler, `RowVersion` guard in SQL](#d3-authorization-in-the-handler-rowversion-guard-in-sql) | Update, delete                                                                                                                              | [7]–[14]            |
| [D4. Creates rely on the foreign key, with no lock](#d4-creates-rely-on-the-foreign-key-with-no-lock)                   | Create                                                                                                                                      | [1], [2], [15]–[20] |
| [D5. Child rows cascade from their parent](#d5-child-rows-cascade-from-their-parent)                                    | Delete                                                                                                                                      | [21], [22]          |
| [D6. A check before an insert holds `UPDLOCK, HOLDLOCK`](#d6-a-check-before-an-insert-holds-updlock-holdlock)           | Follow, brewery and beer rating, beer like, avatar, cover photo, brewery delete, account update and delete, password change, token rotation | [23]–[30]           |
| [D7. Closing a validity window in the same millisecond](#d7-closing-a-validity-window-in-the-same-millisecond)          | Beer rating, remove beer rating, unlike beer, set avatar, set cover photo                                                                   | None                |
| [D8. One SQL statement per read](#d8-one-sql-statement-per-read)                                                        | All reads                                                                                                                                   | [24], [31]          |

## D1. One SQL batch per write

The repository sends each write as one SQL batch, in one round trip.
The batch starts with `SET XACT_ABORT ON`.
[Database — Writes](../database/#writes) lists the batches that omit it.
When a write needs a transaction, `BEGIN TRAN` and `COMMIT` are in the batch text.
The repository does not use a `DbTransaction`, because `BeginTransactionAsync` and `CommitAsync`
are each one more round trip.

- After an error under `XACT_ABORT ON`, the transaction cannot commit.
  It allows only reads and a rollback [1], [2].
- `XACT_STATE()` returns `-1` for such a transaction, and the batch must roll it back [2].
- Sommarskog recommends both `TRY...CATCH` and `SET XACT_ABORT ON` [3].

## D2. Optimistic concurrency with `RowVersion`

An update or delete of a brewery post, a beer post or an account has `RowVersion = @RowVersion`
in its `WHERE` clause.
Profile updates, unfollow, rating removal and unlike use no row version.
If another request changed the row, the statement changes 0 rows and the batch raises `50409`
(409 Conflict).
The repository holds no lock between the handler's read and the write.
A lock that the write batch takes and releases at `COMMIT` is a different case.
[D6](#d6-a-check-before-an-insert-holds-updlock-holdlock) gives the writes that take one.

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

| Option                                                   | Result                                                                             |
| -------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| Rules in the handler, `RowVersion` guard in SQL (chosen) | One place for rules. The write is atomic with the decision.                        |
| Rules in the handler, owner condition also in SQL        | Atomic, but the rule exists twice and blocks a future admin rule.                  |
| Rules only in SQL                                        | Secure, but a permission system that grows is hard to keep in SQL.                 |
| SQL Server row-level security                            | Suited to fixed structural rules such as tenancy, not to a full permission system. |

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
This applies to a create that inserts a row with a new key and does not check for an existing row.
[D6](#d6-a-check-before-an-insert-holds-updlock-holdlock) covers a write that must find an existing
row before it inserts.
A create of a cascade child is the [exception](#exception-a-cascade-child-locks-its-parent-first).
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
`DapperUserStore.CreateAsync` is an exception: it has no `TRY` block.
Its second row references the first row of the same batch.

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

### Exception: a cascade child locks its parent first

A create of a child row that cascades from an existing parent row
([D5](#d5-child-rows-cascade-from-their-parent)) reads the parent row `WITH (HOLDLOCK)` inside
`BEGIN TRAN`, raises `50404` if it is absent, and then inserts.
`BeerCommentRepository.CreateAsync` uses this for the `Beer.BeerPost` row.
`RefreshTokenRepository.AddAsync` and `UserProfileRepository.CreateProfileAsync` are exceptions.
Their parent is the `Auth.UserAccount` row, and they insert with no lock on that row.

The cascade delete locks the parent row and then the child rows [28], [29].
An `INSERT` alone locks the new child row first and the parent row second, for the foreign key
check.
These opposite orders can deadlock, and the create then fails with error 1205 (503).
With the parent lock first, both writes use the same order [27].
A shared lock is sufficient, because the batch only reads the parent row.

Limits of the evidence:

- The lock order is a deduction from [28] and [29], and this repository has no concurrent-session
  test for it.

## D5. Child rows cascade from their parent

A row that is part of a post uses `ON DELETE CASCADE` on its foreign key to the post.
Deleting the post removes the row in the same statement.
Beer comments, beer ratings, beer likes, beer photo links, brewery photo links, brewery
locations, brewery ratings, brewery comments and brewery likes cascade.
An account delete removes the account's likes, ratings and follows in its own batch.

- SQL Server allows a cascade chain: a table can cascade from a table that itself cascades [21].
- SQL Server rejects a foreign key that makes a second cascade path to the same table [22].
  The foreign keys from these child tables to `Auth.UserAccount` are `NO ACTION` for this reason.
- Write the child deletes in the repository instead when a child row has its own meaning, when
  the delete has side effects (for example, notifications), or when the app hides posts instead
  of deleting them (soft delete).

## D6. A check before an insert holds `UPDLOCK, HOLDLOCK`

Some writes must find whether a row exists before they insert a row.
`RowVersion` cannot protect these writes, because the row to protect does not exist yet.
Also, the client sends no row version for these writes: the last request wins.
The batch reads the checked rows `WITH (UPDLOCK, HOLDLOCK)` and keeps the lock until `COMMIT`.

| Write                                                          | Locked rows                                                                                                                                                                                                                                                                              | Result without the lock                                                                                                                                                                           |
| -------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `UserFollowRepository.FollowAsync`                             | The `(follower, following)` key in `Social.UserFollow`                                                                                                                                                                                                                                   | Two requests both insert. The second fails on `UQ_UserFollow_UserAccount_FollowingID`.                                                                                                            |
| `BreweryRatingRepository.UpsertAsync`                          | The account row in `Auth.UserAccount` (shared `HOLDLOCK`), the brewery row in `Brewery.BreweryPost` (shared `HOLDLOCK`), then the active rating key (`UPDLOCK, HOLDLOCK`)                                                                                                                | Two requests both close the active rating and insert a new one. The second fails on `UX_BreweryPostRating_ActiveOne`.                                                                             |
| `BeerRatingRepository.UpsertAsync`                             | The account row in `Auth.UserAccount` (shared `HOLDLOCK`), the beer row in `Beer.BeerPost` (shared `HOLDLOCK`), then the active rating key (`UPDLOCK, HOLDLOCK`)                                                                                                                         | Two requests both close the active rating and insert a new one. The second fails on `UX_BeerPostRating_ActiveOne`.                                                                                |
| `BeerLikeRepository.LikeAsync`                                 | The account row in `Auth.UserAccount` (shared `HOLDLOCK`), the beer row in `Beer.BeerPost` (shared `HOLDLOCK`), then the active like key (`UPDLOCK, HOLDLOCK`)                                                                                                                           | Two requests both insert an active like. The second fails on `UX_BeerPostLike_ActiveOne`.                                                                                                         |
| `UserProfileRepository.SaveAvatarAsync`, `SaveCoverPhotoAsync` | The profile row in `Social.UserProfile`                                                                                                                                                                                                                                                  | Two requests both insert an active row. The second fails on `UX_UserAvatar_ActiveOne` or `UX_UserCoverPhoto_ActiveOne`.                                                                           |
| `BreweryRepository.DeleteAsync`                                | The brewery row (`XLOCK, HOLDLOCK` with its `RowVersion`), then the brewery's rows in `Beer.BeerPost`                                                                                                                                                                                    | A beer insert after the check makes the delete fail with error 547, not with its 409.                                                                                                             |
| `DapperUserStore.UpdateAsync`                                  | The account row in `Auth.UserAccount` (the `UPDATE` takes it first), then the account key in `Auth.UserVerification`                                                                                                                                                                     | Two confirmations both insert. The second fails on `AK_UserVerification_UserAccountID`.                                                                                                           |
| `DapperUserStore.SetPasswordHashAsync`                         | The account row in `Auth.UserAccount` (`UPDLOCK, HOLDLOCK`)                                                                                                                                                                                                                              | Two password changes both insert a credential, and the account has two active credentials. An account delete can deadlock with the change.                                                        |
| `DapperUserStore.DeleteAsync`                                  | The account row in `Auth.UserAccount` (`XLOCK, HOLDLOCK` with its `RowVersion`), the liked and rated rows in `Brewery.BreweryPost` and then `Beer.BeerPost` (shared `HOLDLOCK`), then the key ranges of the account in both `Social.UserFollow` indexes (the follow deletes, `HOLDLOCK`) | A like, rating or post delete at the same time can deadlock with the account delete. A follow insert after the follow deletes makes it fail with error 547, and the caller gets the wrong reason. |
| `RefreshTokenRepository.RotateAsync`                           | The account row in `Auth.UserAccount` (shared `HOLDLOCK`), then the old token row (the `UPDATE`)                                                                                                                                                                                         | An account delete can deadlock with the rotation: each holds a row that the other needs.                                                                                                          |

The rules:

- Use `UPDLOCK` and `HOLDLOCK` together.
  `HOLDLOCK` locks the key range, so it also locks a key that does not exist.
  `UPDLOCK` lets only one request hold the lock, so the second request waits before its check.
- Read the checked rows through an index whose key matches the `WHERE` clause.
  Without that index, `HOLDLOCK` locks every row and range that the scan reads.
- If the checked row can be absent, lock a parent row that always exists.
  For example, the first avatar has no active row, so the batch locks the profile row.
- If the parent row can be deleted with a cascade
  ([D5](#d5-child-rows-cascade-from-their-parent)), lock the parent row first.
  The cascade delete also starts at the parent row.
  When both writes lock the parent row first, they cannot deadlock.
- A rating, a like and a token rotation lock the account row first (shared `HOLDLOCK`).
  A rating and a like then lock the post row.
  An account delete starts at the account row, so these writes and the delete cannot deadlock.
  Comment, follow and beer creates do not lock the account row.
  An absent account raises `50404`.
- An account delete removes child rows of many posts.
  It locks those post rows (shared `HOLDLOCK`), breweries before beers, before it deletes the
  child rows.
  A cascade delete of a post also starts at the post row.
- Select the lock mode of the parent row from the table below.

| The parent row lock must                                                                                         | Parent row hint     | Example                                               |
| ---------------------------------------------------------------------------------------------------------------- | ------------------- | ----------------------------------------------------- |
| Make all writes for the parent run one at a time, because no child key exists to lock                            | `UPDLOCK, HOLDLOCK` | Avatar and cover photo: one profile, one active row   |
| Stop a parent delete, while `UPDLOCK, HOLDLOCK` on the child key makes writes for the same key run one at a time | `HOLDLOCK` (shared) | Likes, ratings or bookmarks by many users on one post |
| Stop a parent delete, and the batch updates the parent row later                                                 | `UPDLOCK, HOLDLOCK` | A batch that also changes a count column on the post  |

A shared lock blocks the `X` lock of the delete, but other shared locks do not block it.
So many users can write child rows of one post at the same time.
`UPDLOCK` is necessary only when the batch updates the locked row later.
Two shared locks on one row that both convert to `X` cause a deadlock, and a `U` lock prevents it.

- The locked read can also find a missing parent row and raise `50404`.
  The batch needs this read for the lock, so the insert-first rule of
  [D4](#d4-creates-rely-on-the-foreign-key-with-no-lock) does not apply.
- The lock and the `RowVersion` guard can be in the same batch.
  `BreweryRepository.DeleteAsync` uses `RowVersion` for the brewery row and the lock for the beer
  rows.

| Option                                             | Result                                                                                                                            |
| -------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| `UPDLOCK, HOLDLOCK` in the batch (chosen)          | One round trip. The second request waits, then finds the first request's row. Writes for the same locked row wait for each other. |
| No lock, catch error 2601 or 2627                  | Each write needs C# code for its constraint. A replace of an active row returns 409 or needs a retry.                             |
| `RowVersion`                                       | Not possible: no row exists to hold a version, and the client sends no version.                                                   |
| `SERIALIZABLE` isolation level for the transaction | Range locks on every read in the batch, not only on the checked rows. Without `UPDLOCK`, two requests can deadlock.               |

Evidence:

- `HOLDLOCK` is equal to `SERIALIZABLE`.
  `UPDLOCK` takes update locks and holds them until the transaction completes [23].
- Key-range locking prevents phantom inserts into a range that a serializable transaction read.
  It also covers a singleton fetch of a row that does not exist [24].
- Only one transaction at a time can hold a `U` lock on a resource [24].
- In a load test of check-then-insert, no hints caused primary key violations.
  `SERIALIZABLE` alone caused deadlocks.
  `UPDLOCK` with `SERIALIZABLE` caused no errors [26].
- Bertrand recommends `UPDLOCK, SERIALIZABLE` for the same race [25].
- If all concurrent transactions access objects in the same order, deadlocks are less likely [27].
- A `U` lock prevents the deadlock that occurs when sessions read a resource, lock it and update it
  later [24].
  A batch that only reads the parent row does not update it, so a shared lock is sufficient.
- In the plan of a delete with a cascade, the delete of the parent row runs first.
  A spool then gives the deleted rows to the branch that changes the child rows [28].
- A cascade takes key-range locks on the child rows as if the statement ran at `SERIALIZABLE`.
  It holds them until the statement ends [29].
- Microsoft recommends to avoid `HOLDLOCK` where possible, and not to use lock hints with optimized
  locking [24].
  Optimized locking is off by default in SQL Server 2025, and this database does not turn it on.
  It also does not use lock after qualification when a statement has `UPDLOCK` or `HOLDLOCK` [30].

Limits of the evidence:

- `Biergarten.Api.Specs` runs concurrent avatar uploads and concurrent cover photo uploads.
  No test runs the other writes from concurrent sessions.
- [28] shows the operator order of the delete plan, not the order in which it takes locks.
  The parent-first lock order is a deduction from that plan.
  This repository does not have a test that shows it.
- No source in this list gives a rule for the lock mode of the parent row.
  The table above is a deduction from the lock modes in [23] and [24].
- If the database turns on optimized locking or read committed snapshot isolation, check these
  rules again against [30].
- [26] is one workload from 2011, and its author warns against general conclusions.

## D7. Closing a validity window in the same millisecond

A rating row is valid from `ValidFrom` to `ValidTo`.
Both columns are `DATETIME2(3)`, and `CK_BeerPostRating_ValidRange` requires
`ValidTo > ValidFrom`.
Two writes in the same millisecond can give a `ValidTo` that equals `ValidFrom`.
So each batch that closes an active row reads the clock once into a `DATETIME2(3)` variable, and
closes the row at that time or at `ValidFrom` + 1 ms, whichever is later.

`BeerRatingRepository.UpsertAsync` computes this time once from the active row, after it takes its
locks.
`IUserProfileRepository.SaveAvatarAsync` and `SaveCoverPhotoAsync` compute `@ChangedAt` with the same rule.
It uses the time as the `ValidTo` of the old row and as the `ValidFrom` of the new row.
If there is no active row, the new row starts at the clock time.

```sql
SELECT @ChangedAt = CASE WHEN @Now > ValidFrom THEN @Now ELSE DATEADD(millisecond, 1, ValidFrom) END
FROM Beer.BeerPostRating
WHERE BeerPostID = @BeerPostId AND RatedByID = @UserId AND ValidTo IS NULL;

SET @ChangedAt = ISNULL(@ChangedAt, @Now);
```

- A replaced row ends at the time at which the new row starts, so the two rows do not overlap.
- In the same millisecond, the new row starts 1 ms after the clock time.
- `RemoveAsync` applies the same rule to the `ValidTo` of the row that it closes.
- `BeerLikeRepository.UnlikeAsync` applies it to a like row, for
  `CK_BeerPostLike_ValidRange`.
- The active-row rule stays true: `UX_BeerPostRating_ActiveOne` allows one row with a `NULL`
  `ValidTo` for each user and beer.
- `BreweryRatingRepository` closes a row at `SYSUTCDATETIME()`.
  Use of this rule for brewery ratings is a follow-up.

## D8. One SQL statement per read

A read is one SQL statement, sent in one round trip, for the same reason as
[D1](#d1-one-sql-batch-per-write).
These reads are exceptions:

- `GetByBreweryAsync` and `GetByBeerAsync` send two statements in one batch.
  The first statement finds whether the parent row exists.
- The find methods of `DapperUserStore` send three queries in sequence: the account, the password
  hash and the email confirmation.

When the result depends on more than one table, or on a fallback, the statement contains that
logic, for example as a subquery, `ISNULL` or a common table expression.
The handler does not join the results of more than one repository call.
`GetFollowingHandler` is an exception: it calls `userManager.FindByIdAsync` to find the user, then
`GetFollowingAsync`.

`FeaturedBreweryRepository.GetFeaturedAsync` is an example.
One statement chooses the brewery of the current window, or the most recently posted brewery, and
reads it with its location and the caller's rating:

```sql
WHERE bp.BreweryPostID = ISNULL(
    (SELECT fb.BreweryPostID FROM Brewery.FeaturedBrewery fb WHERE fb.ValidFrom = @DayStartUtc),
    (SELECT TOP (1) latest.BreweryPostID FROM Brewery.BreweryPost latest
     ORDER BY latest.CreatedAt DESC, latest.BreweryPostID DESC))
```

- Each repository call opens a connection and sends one more round trip.
- Between two calls, another request can change or delete the row that the first call returned.
  One statement makes this gap much smaller.
- One statement does not read one snapshot.
  This database uses the locking `READ COMMITTED` isolation level, with
  `READ_COMMITTED_SNAPSHOT` off.
  At this level, a statement releases its shared locks while it runs, so it can see changes that
  commit during the statement [24].
- Do not put a subquery in `COALESCE`.
  SQL Server rewrites `COALESCE(<subquery>, x)` as a `CASE` expression that runs the subquery
  twice, and at this isolation level the two runs can return different values [31].
  For example, a brewery deleted between the two runs makes the result `NULL`.
  `ISNULL` runs its first argument once [31].
- The read logic is in SQL, so a unit test with mocks cannot test it.
  Each read with a fallback must have a `Biergarten.Api.Specs` scenario for each branch.

## References

[1] Microsoft, "TRY...CATCH (Transact-SQL)," Microsoft Learn. Accessed: Dec. 4, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/language-elements/try-catch-transact-sql>

[2] Microsoft, "XACT_STATE (Transact-SQL)," Microsoft Learn. Accessed: Dec. 4, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/functions/xact-state-transact-sql>

[3] E. Sommarskog, "Error and transaction handling in SQL Server, Part One." Accessed: Dec. 4, 2026. [Online]. Available: <https://sommarskog.se/error_handling/Part1.html>

[4] Microsoft, "Optimistic concurrency," Microsoft Learn (ADO.NET). Accessed: Dec. 4, 2026.
[Online]. Available: <https://learn.microsoft.com/en-us/sql/connect/ado-net/optimistic-concurrency>

[5] Microsoft, "Handling concurrency conflicts," Microsoft Learn (EF Core). Accessed: Dec. 4, 2026.
[Online]. Available: <https://learn.microsoft.com/ef/core/saving/concurrency>

[6] "Optimistic locking in SQL Server using the ROWVERSION data type," MSSQLTips. Accessed: Dec. 4, 2026. [Online]. Available:
<https://mssqltips.com/sqlservertip/1501/optimistic-locking-in-sql-server-using-the-rowversion-data-type>

[7] Microsoft, "Resource-based authorization in ASP.NET Core," Microsoft Learn. Accessed: Dec. 4, 2026. [Online]. Available: <https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased>

[8] OWASP Foundation, "Insecure direct object reference prevention cheat sheet," OWASP Cheat Sheet
Series. Accessed: Dec. 4, 2026. [Online]. Available:
<https://cheatsheetseries.owasp.org/cheatsheets/Insecure_Direct_Object_Reference_Prevention_Cheat_Sheet.html>

[9] OWASP Foundation, "Authorization cheat sheet," OWASP Cheat Sheet Series. Accessed: Dec. 4, 2026. [Online]. Available: <https://cheatsheetseries.owasp.org/cheatsheets/Authorization_Cheat_Sheet.html>

[10] OWASP Foundation, "A01:2021 – Broken access control," OWASP Top 10:2021. Accessed: Dec. 4, 2026. [Online]. Available: <https://owasp.org/Top10/2021/A01_2021-Broken_Access_Control/index.html>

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

[23] Microsoft, "Table hints (Transact-SQL)," Microsoft Learn. Accessed: Dec. 5, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/queries/hints-transact-sql-table>

[24] Microsoft, "Transaction locking and row versioning guide," Microsoft Learn. Accessed: Dec. 5, 2026. [Online]. Available:
<https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-locking-and-row-versioning-guide>

[25] A. Bertrand, "Please stop using this UPSERT anti-pattern," SQLPerformance.com, Sep. 2, 2020.
Accessed: Dec. 5, 2026. [Online]. Available:
<https://sqlperformance.com/2020/09/locking/upsert-anti-pattern>

[26] M. J. Swart, "Mythbusting: Concurrent update/insert solutions," Sep. 8, 2011. Accessed: Dec. 5, 2026. [Online]. Available:
<https://michaeljswart.com/2011/09/mythbusting-concurrent-updateinsert-solutions/>

[27] Microsoft, "Deadlocks guide," Microsoft Learn (SQL Server). Accessed: Dec. 5, 2026. [Online].
Available: <https://learn.microsoft.com/sql/relational-databases/sql-server-deadlocks-guide>

[28] H. Kornelis, "Plansplaining, part 15. Foreign keys, part 4," SQLServerFast, Jan. 2021.
Accessed: Dec. 5, 2026. [Online]. Available:
<https://sqlserverfast.com/blog/hugo/2021/01/plansplaining-part-15-foreign-keys-part-4/>

[29] C. Cunningham, "Conor vs. isolation level upgrade on UPDATE/DELETE cascading RI," Microsoft
Learn (blog archive). Accessed: Dec. 5, 2026. [Online]. Available:
<https://learn.microsoft.com/en-us/archive/blogs/conor_cunningham_msft/conor-vs-isolation-level-upgrade-on-updatedelete-cascading-ri>

[30] Microsoft, "Optimized locking," Microsoft Learn (SQL Server). Accessed: Dec. 5, 2026. [Online].
Available: <https://learn.microsoft.com/sql/relational-databases/performance/optimized-locking>

[31] Microsoft, "COALESCE (Transact-SQL)," Microsoft Learn. Accessed: Dec. 20, 2026. [Online].
Available: <https://learn.microsoft.com/sql/t-sql/language-elements/coalesce-transact-sql>

# Worked examples

The examples are illustrative and invented. The weak and strong pairs echo the kinds of
inadequate descriptions Google's guidance lists ("Fix bug", "Fix build", "Phase 1").

## Contents

1. Weak versus strong titles
2. Bug fix
3. Refactor
4. Feature with a breaking change

## 1. Weak versus strong titles

| Weak                    | Why it fails                             | Stronger                                                     |
| ----------------------- | ---------------------------------------- | ------------------------------------------------------------ |
| Fix bug                 | Says neither which bug nor what changed. | Prevent duplicate invoices when a payment webhook is retried |
| Fix build               | No cause, no scope.                      | Pin the protobuf compiler version to restore CI builds       |
| Phase 1                 | Describes a project stage, not a change. | Add read-only order history endpoint                         |
| Updating the parser     | Wrong mood, no outcome.                  | Reject empty keys in the configuration parser                |
| Moving code from A to B | Only the mechanics.                      | Move retry logic into a shared HTTP client wrapper           |

## 2. Bug fix

**Title:** Prevent duplicate invoices when a payment webhook is retried

```markdown
## Summary

The payment provider retries webhook deliveries that don't get a response within five
seconds.

- Our handler creates the invoice before responding.
- A slow database write means the retry creates a second invoice for the same payment.
- This PR makes invoice creation idempotent on the provider's payment identifier.

## Related issues

Fixes #482

## Approach and context

- Adds a unique index on `invoices.payment_id` and handles the resulting conflict by
  returning the existing invoice.
- A distributed lock was considered and rejected: it adds an infrastructure dependency for
  a problem the database can already enforce.
- Known limitation: invoices created before this change are not deduplicated. A clean-up
  script is tracked in #490.

## How this was tested

- Added `InvoiceWebhookTests.RetriedDelivery_CreatesSingleInvoice`; it fails on the
  previous code and passes with this change.
- Ran the full test suite locally; all tests pass.
- TODO(author): confirm the migration on a copy of the staging database.

## Compatibility and risk

- [x] This change is backwards compatible.

The migration adds an index to a table of roughly 2 million rows. Run it outside peak
hours.

## User-facing change

None.
```

Note how the testing section separates what was done from what remains, rather than
implying the migration was verified.

## 3. Refactor

**Title:** Extract retry logic into a shared HTTP client wrapper

```markdown
## Summary

Three services each implement their own retry loop, with slightly different back-off
rules.

- This PR moves the logic into one wrapper.
- Retry behaviour is now defined in a single place.
- No behaviour changes are intended, except where noted below.

## Approach and context

- The wrapper keeps the most conservative existing settings: three attempts, exponential
  back-off starting at 200 ms.
- Billing previously retried five times. It now uses the shared default of three. This is
  a deliberate change — see below.

## Notes for reviewers

- Start with `HttpRetryClient.cs`, then read the three call-site changes, which are
  mechanical.
- The only behavioural difference is billing's retry count (5 to 3). Please confirm this
  is acceptable.
```

A refactor description earns its place by naming the one behavioural difference. Reviewers
cannot find it from the diff quickly.

## 4. Feature with a breaking change

**Title:** Require an explicit region when creating a storage client

````markdown
## Summary

The storage client falls back to a default region when none is supplied.

- This has caused data to be written to the wrong region, in at least two incidents (#311,
  #355).
- This PR makes the region a required argument.

## Related issues

Fixes #311, fixes #355

## Compatibility and risk

- [x] This change is **breaking**.

**What breaks:** `StorageClient.Create()` without a region now throws `ArgumentException`.
**Who is affected:** Any caller that relied on the default region. **Migration:** Pass the
region explicitly, for example `StorageClient.Create(region: "eu-west-1")`. A Roslyn
analyser, `STG001`, reports the affected call sites.

## User-facing change

```release-note
Breaking change: StorageClient.Create now requires a region. Action required: pass the region
explicitly when creating a client. See the migration notes in docs/migrating-storage-client.md.
```
````

```

Under Conventional Commits the title would be `feat(storage)!: require an explicit region when creating a client`, with a matching `BREAKING CHANGE:` footer in the squashed commit message.
```

---
paths:
  - "apps/database/**"
  - "apps/pipeline/**"
  - "libs/src/Database.Connection/**"
---

# Database

_Read more: [Database](apps/docs/src/content/docs/web/database.md) ·
[Schema diagrams](apps/docs/src/content/docs/web/diagrams/database-schema.md)_

- SQL Server 2025, schema declared in SQL Database Projects at
  `apps/database/Database.Schema.Application/` (app DB) and
  `apps/database/Database.Schema.Generation/` (pipeline staging DB), one `.sql` file
  per table. Deployment publishes a `.dacpac` with `sqlpackage`, which diffs against the target.
  **There is no migration history**: edit the table file to the desired end state.
- Tables are schema-qualified in code (`Auth.UserAccount`), never `dbo`.
- Seed data comes from the pipeline and is loaded into the app DB by the `Load.*` stored procedures
  (`apps/database/Database.Schema.ApplicationStaging/`), run by
  `apps/pipeline/src/Database.Pipeline.TransformLoad`. Several tables are schema-only with no
  repository or seed path yet; the Database doc maps which.

# Pipeline (`apps/pipeline/`)

_Read more: [Pipeline — Quick start](apps/docs/src/content/docs/pipeline/index.md#quick-start) ·
[Roadmap](apps/docs/src/content/docs/pipeline/roadmap.md)_

```bash
dotnet run --project apps/pipeline/src/Database.Pipeline.Generation -- --mocked  # deterministic; no model or network
dotnet test --project apps/pipeline/tests/Database.Pipeline.Generation.Tests/Database.Pipeline.Generation.Tests.csproj
```

- A .NET 10 CLI, not the archived C++ pipeline. `--openai`/`--ollama` talk to a chat endpoint over
  HTTP; there is no in-process inference or CMake/GPU toolchain.
- Run from `apps/pipeline/src/Database.Pipeline.Generation/` (or pass `--prompt-dir`) so its JSON
  fixtures and `prompts/` resolve.
- Writes into the pipeline's own `Generated`/`Reference`/`Metadata` schema
  (`Database.Schema.Generation`); loading into the app DB is the separate step above.

---
paths:
  - "web/backend/Database/**"
---

# Database

_Read more: [Database](docs-site/src/content/docs/web/database.md) ·
[Schema diagrams](docs-site/src/content/docs/web/diagrams/database-schema.md)_

- SQL Server 2025, schema declared in SQL Database Projects at
  `web/backend/Database/Schema/Database.Schema.Application/` (app DB) and
  `web/backend/Database/Schema/Database.Schema.Generation/` (pipeline staging DB), one `.sql` file
  per table. Deployment publishes a `.dacpac` with `sqlpackage`, which diffs against the target.
  **There is no migration history**: edit the table file to the desired end state.
- Tables are schema-qualified in code (`Auth.UserAccount`), never `dbo`.
- Seed data comes from the pipeline and is loaded into the app DB by the `Load.*` stored procedures
  (`Database/Schema/Database.Schema.ApplicationStaging/`), run by
  `Database/Pipeline/Database.Pipeline.TransformLoad`. Several tables are schema-only with no
  repository or seed path yet; the Database doc maps which.

# Pipeline (`web/backend/Database/Pipeline/`)

_Read more: [Pipeline — Quick start](docs-site/src/content/docs/pipeline/index.md#quick-start) ·
[Roadmap](docs-site/src/content/docs/pipeline/roadmap.md)_

```bash
dotnet run --project Database/Pipeline/Database.Pipeline.Generation -- --mocked  # deterministic; no model or network
dotnet test --project Database/Pipeline/Database.Pipeline.Generation.Tests/Database.Pipeline.Generation.Tests.csproj
```

- A .NET 10 CLI, not the archived C++ pipeline. `--openai`/`--ollama` talk to a chat endpoint over
  HTTP; there is no in-process inference or CMake/GPU toolchain.
- Run from `Database/Pipeline/Database.Pipeline.Generation/` (or pass `--prompt-dir`) so its JSON
  fixtures and `prompts/` resolve.
- Writes into the pipeline's own `Generated`/`Reference`/`Metadata` schema
  (`Database.Schema.Generation`); loading into the app DB is the separate step above.

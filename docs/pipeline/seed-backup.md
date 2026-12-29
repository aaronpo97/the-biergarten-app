---
title: Create the seed backup
description: 'Create an empty pipeline database, generate seed data, and save it as
  pipeline.bak for production.'
lastUpdated: 2026-12-28
tags:
  - pipeline
  - sql-server
  - docker
  - seed-data
---

This page shows how to create `apps/pipeline/seed/Biergarten.Database.Pipeline.bak`, starting with
no database. Production restores this file. See
[Production data](../../web/docker/#production-data).

| Step                                             | Result                                           |
| ------------------------------------------------ | ------------------------------------------------ |
| [1. Create the settings](#1-create-the-settings) | `seed.env`, which contains the database password |
| [2. Start SQL Server](#2-start-sql-server)       | An empty SQL Server container                    |
| [3. Create the database](#3-create-the-database) | `BiergartenPipeline`, with the pipeline tables   |
| [4. Generate the data](#4-generate-the-data)     | Users, breweries, and beers                      |
| [5. Check the data](#5-check-the-data)           | A decision to keep the data or generate it again |
| [6. Create the backup](#6-create-the-backup)     | A tested `pipeline.bak`                          |
| [7. Commit the backup](#7-commit-the-backup)     | The new seed in Git LFS                          |

## Before you start

You need:

- Docker, and at least 2 GB of memory for the SQL Server container.
- The .NET 10 SDK.
- Git LFS. Run `git lfs install` one time on each computer.
- An OpenAI API key with credit, or a local model. Mock data needs neither.

Use Bash or zsh. On Windows, use WSL. Use a checkout of the branch that will
contain the new backup. Do not change branches during these steps.

These steps use their own container, volume, and port (`1435`). They do not use
the development database.

## 1. Create the settings

Go to the repository root. Create a random password, and save it in `seed.env`:

```bash
(
  umask 077
  set -C
  password="Bg1-$(openssl rand -hex 16)"
  cat > seed.env <<SETTINGS
export SEED_DB_PASSWORD='$password'
export DB_CONNECTION_STRING='Server=127.0.0.1,1435;Database=BiergartenPipeline;User Id=sa;Password=$password;Encrypt=true;TrustServerCertificate=true'
SETTINGS
)
```

Git ignores `seed.env`. Only your user account can read the file. The command
fails if the file exists, because an existing database needs its original
password. To replace the file, first do the steps in
[Remove the database](#remove-the-database).

Load the settings, and create the `seed_sql` command. Do this again from the
repository root **in each new terminal**:

```bash
source ./seed.env
REPO="$(git rev-parse --show-toplevel)"
seed_sql() {
  SQLCMDPASSWORD="$SEED_DB_PASSWORD" docker exec -e SQLCMDPASSWORD \
    biergarten-seed-sqlserver /opt/mssql-tools18/bin/sqlcmd \
    -S localhost -U sa -C -b -W -s '|' "$@"
}
```

## 2. Start SQL Server

Use the same SQL Server image and edition as production. An older SQL Server
version cannot restore a backup from a newer version. Compare the image with
`deploy/compose/docker-compose.prod.yaml` before you continue:

```bash
MSSQL_SA_PASSWORD="$SEED_DB_PASSWORD" docker run -d \
  --platform linux/amd64 \
  --name biergarten-seed-sqlserver \
  -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD -e MSSQL_PID=Express \
  -p 127.0.0.1:1435:1433 \
  -v biergarten-seed-sqldata:/var/opt/mssql \
  mcr.microsoft.com/mssql/server:2025-CU10-ubuntu-24.04
```

Wait for a maximum of 2 minutes until SQL Server is ready:

```bash
for attempt in $(seq 1 60); do
  seed_sql -Q "SELECT 1" >/dev/null 2>&1 && break
  sleep 2
done
seed_sql -Q "SELECT @@VERSION"
```

The last command shows the SQL Server version. If it fails, run
`docker logs biergarten-seed-sqlserver`.

## 3. Create the database

Build the schema image, and use it to create the database:

```bash
docker build -t biergarten-seed-schema \
  -f "$REPO/apps/database/Biergarten.Database.Pipeline/Dockerfile" "$REPO" &&
DB_PASSWORD="$SEED_DB_PASSWORD" docker run --rm \
  --network container:biergarten-seed-sqlserver \
  -e DB_SERVER=localhost -e DB_NAME=BiergartenPipeline \
  -e DB_USER=sa -e DB_PASSWORD -e CLEAR_DATABASE=false \
  biergarten-seed-schema
```

The output must contain `Successfully published database`.

**Keep the name `BiergartenPipeline`.** The production restore needs the file
names that SQL Server makes from it: `BiergartenPipeline` and
`BiergartenPipeline_log`. Check the file names:

```bash
seed_sql -d BiergartenPipeline -Q "SELECT name FROM sys.database_files"
```

After a schema change, do this step again before you generate data. If the
database contains data, the new schema can fail to publish. If you do not need
the data, [remove the database](#remove-the-database) and start again.

## 4. Generate the data

:::caution

`--truncate` removes the generated data from earlier runs. To keep that data,
first [create a backup](#6-create-the-backup), and copy it to a different file
name. Run only one generator at a time.

:::

Run the generator from its project directory, because it reads prompts and data
files from there:

```bash
cd "$REPO/apps/pipeline/src/Biergarten.Pipeline"
```

### Test with mock data

Mock data needs no model or network, and has no cost. Use it to test these
steps:

```bash
dotnet run -c Release -- --mocked \
  --location-count 10 --beers-per-brewery 3 \
  --truncate --skip-avatar-upload
```

Do not commit a backup that contains mock data.

### Generate the final data

Enter your OpenAI key. The terminal does not show the key:

```bash
printf 'OpenAI key: '
read -rs OPENAI_API_KEY
export OPENAI_API_KEY
```

Select a model. First, use 3 cities to check the output and cost. **This run
uses paid API calls:**

```bash
MODEL=gpt-6-luna
dotnet run -c Release -- --openai --model "$MODEL" \
  --location-count 3 --beers-per-brewery 3 \
  --truncate --skip-avatar-upload
```

Then generate all the data. Change the number of cities if necessary. Do not let
the computer sleep during the run. On macOS, put `caffeinate -i` before
`dotnet`:

```bash
dotnet run -c Release -- --openai --model "$MODEL" \
  --location-count 150 --beers-per-brewery 3 \
  --truncate --skip-avatar-upload
```

When the run stops, remove the key from the terminal:

```bash
unset OPENAI_API_KEY
```

- `--skip-avatar-upload` is safe here. Production makes and uploads the avatars
  when it restores the backup.
- Some models reject `--temperature` and `--top-p`. Omit these flags unless the
  model supports them.
- You cannot continue a stopped run. Run the full command again.
- For a local model, see
  [Running against llama.cpp](../#running-against-llamacpp-llama-server).

## 5. Check the data

```bash
seed_sql -d BiergartenPipeline -Q "
SET NOCOUNT ON;
SELECT EntityType, GenerationModel, GenerationBatchStatusID AS Status,
       RecordsRequested AS Requested, RecordsAccepted AS Accepted,
       RecordsRejected AS Rejected, ErrorMessage
FROM Metadata.GenerationBatch ORDER BY StartedAt;
SELECT (SELECT COUNT(*) FROM Generated.[User]) AS Users,
       (SELECT COUNT(*) FROM Generated.Brewery) AS Breweries,
       (SELECT COUNT(*) FROM Generated.Beer) AS Beers;
SELECT b.EntityType, r.ErrorMessage
FROM Metadata.GenerationRequest r
JOIN Metadata.GenerationBatch b ON b.GenerationBatchID = r.GenerationBatchID
WHERE r.ErrorMessage IS NOT NULL;"
```

Continue only if all these conditions are true:

- The generator completed without an error.
- There are 3 batches (`User`, `Brewery`, and `Beer`), and the status of each
  batch is `3000` (completed).
- `GenerationModel` shows the correct model. For the final data, it does not
  show `mock`.
- You accept the counts and the failed requests. A city without name data does
  not get a user, and a failed request does not create a record.

Read some of the text before you accept the data. Validation does not check all
the writing rules or the quality of the translations. See
[Ethics and known issues](../ethics-and-known-issues/).

## 6. Create the backup

Create the backup in the container, and check the file:

```bash
seed_sql -Q "
BACKUP DATABASE BiergartenPipeline
TO DISK = '/var/opt/mssql/data/pipeline.bak'
WITH FORMAT, INIT, COPY_ONLY, CHECKSUM;" &&
seed_sql -Q "
RESTORE VERIFYONLY
FROM DISK = '/var/opt/mssql/data/pipeline.bak'
WITH CHECKSUM;"
```

Restore the backup to a temporary database. This uses the same file names as the
production restore. Compare the counts with the counts from step 5. Then the
last command removes the temporary database:

```bash
seed_sql -Q "
RESTORE DATABASE SeedRestoreTest
FROM DISK = '/var/opt/mssql/data/pipeline.bak'
WITH MOVE 'BiergartenPipeline' TO '/var/opt/mssql/data/SeedRestoreTest.mdf',
     MOVE 'BiergartenPipeline_log' TO '/var/opt/mssql/data/SeedRestoreTest_log.ldf';" &&
seed_sql -d SeedRestoreTest -Q "
SET NOCOUNT ON;
SELECT (SELECT COUNT(*) FROM Generated.[User]) AS Users,
       (SELECT COUNT(*) FROM Generated.Brewery) AS Breweries,
       (SELECT COUNT(*) FROM Generated.Beer) AS Beers;" &&
seed_sql -Q "DROP DATABASE SeedRestoreTest;"
```

If the counts are correct, copy the backup to the repository. **This replaces
the current `apps/pipeline/seed/Biergarten.Database.Pipeline.bak` in your checkout:**

```bash
docker cp \
  biergarten-seed-sqlserver:/var/opt/mssql/data/pipeline.bak \
  "$REPO/apps/pipeline/seed/Biergarten.Database.Pipeline.bak" &&
chmod 644 "$REPO/apps/pipeline/seed/Biergarten.Database.Pipeline.bak"
```

This test does not load the data into an application database. Test the load
before you release the backup. To find out how the load works, see
[Roadmap §10](../roadmap/#10-load--etl-generatedreference--app-schema).

## 7. Commit the backup

1. If the model changed, update its name in
   [Production data](../../web/docker/#production-data). The source file is
   `docs/web/docker.md`.
2. Add the files to Git, and make sure that Git LFS stores the backup:

   ```bash
   cd "$REPO"
   git add apps/pipeline/seed/Biergarten.Database.Pipeline.bak docs/web/docker.md
   git show :apps/pipeline/seed/Biergarten.Database.Pipeline.bak | head -n 1
   git status --short
   ```

   The `git show` command must show
   `version https://git-lfs.github.com/spec/v1`. If it does not, run
   `git lfs install`. Then run
   `git add --renormalize apps/pipeline/seed/Biergarten.Database.Pipeline.bak`, and check again.

3. Make sure that Git will commit only the correct files. Then commit them, and
   open a merge request:

   ```bash
   git commit -m "Regenerate the pipeline seed backup"
   git push -u origin HEAD
   ```

The schema in the backup must match the load procedures in the same release. The
`publish-pipeline-transform-load` job in `.gitlab/ci/publish.yml` puts
the backup in the `pipeline-transform-load` image.

:::caution

A new data set has new user and brewery IDs. If the application database already
contains seed data, the load can fail or add more breweries. Read
[Roadmap §10](../roadmap/#10-load--etl-generatedreference--app-schema) before
you load a new backup into an existing database.

:::

The backup contains the saved prompts, including Wikipedia text. Check the
Wikipedia license requirements before you publish the file outside the private
repository. See [Saved prompts](../#saved-prompts).

## Stop and start SQL Server

Stopping the container keeps the database:

```bash
docker stop biergarten-seed-sqlserver
docker start biergarten-seed-sqlserver
```

## Remove the database

:::danger

These commands permanently remove the database, the backup in the container, and
its password. Before you continue, make sure that you have a copy of all the
data that you need.

:::

From the repository root, run:

```bash
docker rm -f biergarten-seed-sqlserver
docker volume rm biergarten-seed-sqldata
docker rmi biergarten-seed-schema
rm seed.env
```

## Problems

| Problem                                                 | Solution                                                                                                                                                                    |
| ------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `seed.env` cannot be created because the file exists    | Load the existing file. To start again, first [remove the database](#remove-the-database).                                                                                  |
| The container name is already in use                    | Run `docker start biergarten-seed-sqlserver`. To start again, first [remove the database](#remove-the-database).                                                            |
| `Login failed for user 'sa'`                            | Use the `seed.env` file that you used to create the volume. SQL Server keeps its first password. If you do not have this file, [remove the database](#remove-the-database). |
| Port `1435` is already in use                           | Use a different port in both `seed.env` and the `docker run` command.                                                                                                       |
| `seed_sql: command not found`                           | Load the settings again in [step 1](#1-create-the-settings).                                                                                                                |
| The generator cannot find a file                        | Run it from `apps/pipeline/src/Biergarten.Pipeline`.                                                                                                                        |
| The generator reports an invalid column or object name  | Publish the schema again in [step 3](#3-create-the-database).                                                                                                               |
| The production restore cannot find `BiergartenPipeline` | Use this database name, and create the backup again.                                                                                                                        |

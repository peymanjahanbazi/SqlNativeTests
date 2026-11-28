# SqlNative test solution

The test solution brings up a database for every engine the ORM supports, seeds it with
a fixed set of tables and rows, and runs the tests of that engine against it.

```
SqlNative.Tests.slnx
├── SqlNative.Tests.Initialize   the console app that prepares the databases
├── SqlNative.Tests.MySql        the tests of the MySQL engine
├── SqlNative.Tests.MsSql        the tests of the SQL Server engine
├── SqlNative.Tests.PostgreSql   the tests of the PostgreSQL engine
└── SqlNative.Tests.Oracle       the tests of the Oracle engine
```

## The shared folder

`tests/Shared` holds everything the console app and the test projects have in common:
the fixed names (container names, ports, database names, passwords, connection strings)
and the SQL scripts. It is linked into every project as plain source, so all of them
compile the very same constants.

`tests/SharedTest` holds the xunit fixtures. Only the test projects compile it.

`tests/Shared/Sql` holds the structure and the seed data of every engine:

| File | Holds |
| --- | --- |
| `structure.mysql.sql` | the tables of the MySQL database |
| `structure.mssql.sql` | the tables of the SQL Server database, in `dbo` and in `library` |
| `structure.postgresql.sql` | the tables of the PostgreSQL database, in `public` and in `library` |
| `structure.oracle.sql` | the tables of the Oracle database |
| `seed.*.sql` | the rows that every database is seeded with |

The scripts are embedded as resources, so the loader always reads the current file and
never a stale copy in the output folder.

## Preparing the databases

The initializer generates the models with the `sqlnative-gen` tool, which has to be
installed once:

```bash
dotnet tool install --global SqlNative.ModelGenerator
```

```bash
dotnet run --project tests/SqlNative.Tests.Initialize
```

The console app asks which engines should be prepared:

```
Which database engine(s) should be initialized?
  1) MySQL
  2) SQL Server
  3) PostgreSQL
  4) Oracle
  0) all
Your choice (1-4, 0 for all, default 1):
```

For every selected engine it

1. creates the docker container and starts it,
2. waits until the database accepts connections,
3. drops the database and creates it again,
4. applies the structure script of the engine,
5. inserts the seed data,
6. runs `sqlnative-gen` to write the models into the test project of the engine.

The models are written to `tests/SqlNative.Tests.<Engine>/Models` and are part of the
repository, so the test projects compile without running the initializer first.

## Running the tests

```bash
dotnet test SqlNative.Tests.slnx
```

The tests need the databases of the engines they cover, so the initializer has to run
first. A test project can also be run on its own:

```bash
dotnet test tests/SqlNative.Tests.MySql
```

## The containers

| Engine | Container | Port | Image |
| --- | --- | --- | --- |
| MySQL | `sqlnative-mysql` | 3307 | `mysql:8.4` |
| SQL Server | `sqlnative-mssql` | 1434 | `mcr.microsoft.com/mssql/server:2025-latest` |
| PostgreSQL | `sqlnative-postgres` | 5433 | `postgres:16-alpine` |
| Oracle | `sqlnative-oracle` | 1522 | `gvenzl/oracle-free:23` |

Every database is called `sqlnative_test` and every user has the password
`SqlNative#2024`.

Oracle needs a few minutes to start, so the initializer waits up to ten minutes for it.

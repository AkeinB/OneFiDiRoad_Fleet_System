# ONE FI DI ROAD — Fleet Management System

**Group school project | Database handoff for the C# Windows desktop team**

## Scope
The SQL Server database supports vehicles, drivers, user accounts, assignments, trips, fuel, maintenance, service schedules, incidents, and login history. The team plans a desktop application now and may develop a web application in a later semester.

## Requirements
- SQL Server 2022 Express (or compatible SQL Server 2022 instance)
- SQL Server Management Studio (SSMS)
- Permission to create a database on your local instance

## Quick setup (new/local SQL Server instance only)
1. Clone/download this repository.
2. Open `Database/ONE_FI_DI_ROAD_Create_Portable.sql` in SSMS.
3. Connect to your **local test instance** (e.g. `.\SQLEXPRESS`).
4. Check that database `ONE_FI_DI_ROAD_DB` does **not** already exist. The script is intended for a fresh database and is not idempotent.
5. Execute the schema script. It creates the database and objects, **without data**.
6. Run `Database/DatabaseTests.sql` to inspect the schema and constraints.
7. Optionally execute `Database/SampleData.sql` **only on a fresh, empty development database**. It inserts fictional sample records, including disabled non-login test users.
8. Use `Documentation/Database_Documentation.md` and `Documentation/Data_Dictionary.csv` for development.

**Database name:** `ONE_FI_DI_ROAD_DB` in the exported portable script. Earlier development examples used `ONE_FI_DI_ROAD`; do not mix names in connection strings. Agree on a single name before integrating the app.

## Example C# connection string
```csharp
var connectionString = @"Server=.\SQLEXPRESS;Database=ONE_FI_DI_ROAD_DB;Integrated Security=True;TrustServerCertificate=True;";
```
Replace the server name as needed. This example assumes Windows authentication. Do not commit secrets or production credentials. `TrustServerCertificate=True` is a local development convenience, not a recommended production TLS configuration.

## Contents
- `Database/ONE_FI_DI_ROAD_Create_Portable.sql` — schema-only database installer
- `Database/SampleData.sql` — optional fictional data; not actual login accounts
- `Database/DatabaseTests.sql` — read-only checks
- `Documentation/Database_Documentation.md` — tables, relationships, rules, and integration notes
- `Documentation/Data_Dictionary.csv` — column-level schema inventory from SSMS

## Important limitations
- The schema was exported from the development database; the portable installer **has not been verified by execution on a teammate's SQL Server**. Test on a clean instance before accepting it.
- PasswordHash must contain a genuine password hash from an approved authentication implementation; placeholders in sample data are intentionally inactive.
- The database does not enforce all historical assignment overlap rules, trip-to-assignment matching, or cross-record odometer progression. See documentation.
- SQL scripts on GitHub are versioned files, **not a live shared SQL Server database**.

## Team workflow
Create a branch for changes; submit pull requests; review schema modifications together. Add numbered migration scripts for changes after the first deployment rather than re-running the full creation script. Keep backups outside GitHub and never commit actual fleet, staff, or account information.

# Service Desk — Exam Repo

> **Do not open `exam/` until you have finished.** It contains the answer key.

The app does not currently work. That's expected. See `TASKS.md`.

---

## Setup

### Requirements
- .NET 8 SDK
- Bun (https://bun.sh)
- `dotnet tool install --global dotnet-ef` (only if you want to add migrations yourself)

### Run

**Terminal 1 — API** (migrations apply automatically on boot):
```bash
cd api && dotnet run
```
Runs on `http://localhost:5099`.

**Terminal 2 — Frontend:**
```bash
cd web && bun install && bun run dev
```
Runs on `http://localhost:5173`.

---

## Database

SQLite is the default. The database file (`servicedesk.db`) is created automatically on first run and seeded with 24 tickets.

### Switching to SQL Server

1. Set `Database:Provider` to `SqlServer` in `api/appsettings.json`.
2. Start SQL Server:
   ```bash
   docker run -e ACCEPT_EULA=Y -e SA_PASSWORD=YourStrong\!Passw0rd \
     -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
   ```
3. Generate a new migration (SQLite and SQL Server have different schema outputs):
   ```bash
   cd api && dotnet ef migrations add InitSqlServer
   ```

### Resetting the database

Delete `api/servicedesk.db` and restart the API. The migration runs again and re-seeds.

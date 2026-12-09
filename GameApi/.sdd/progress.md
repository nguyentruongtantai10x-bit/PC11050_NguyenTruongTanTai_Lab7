# SDD ledger — plan: docs/superpowers/plans/2026-11-25-game-api.md

Task 1: complete (SDK 9.0.203 + scaffold + 4 pinned packages, build 0 errors)
Task 2: complete (models, DbContext, migration InitialCreate, DB game_asm1_demo created)
Task 3: complete (DTOs, services, JWT, Swagger, Program.cs)
Task 4: complete (AuthController, CharactersController, HTTP mapping verified)
Task 5: complete (TC01–TC12 + extra + DB checks, errors=0)

Task 1: Ruling: installed SDK 9.0.203 side-by-side instead of using SDK 10/11 — spec pins 8/9 and the instructor demo used 9.0.203 — cost is one 301 MB download, no conflict with existing SDKs.
Task 2: Ruling: kept MySqlServerVersion(8,0,0) against local MySQL 26.10.0 — migration, all 12 cases and DB checks pass — cost is untested MySQL-specific SQL beyond these queries.
Task 3: Ruling: kept JwtBearer/EF packages at 8.0.31 per spec while running on .NET 9 — build and auth tests pass — cost is a rolled-forward dependency at runtime.
Task 4: Ruling: returned 404 for editing another user's character — spec explicitly requires 404 over 403 — cost is no information leak about existence.
Task 5: Ruling: test script uses Invoke-WebRequest instead of curl.exe — curl.exe on Windows PowerShell stripped JSON quotes — cost is reliance on IE-free -UseBasicParsing mode.

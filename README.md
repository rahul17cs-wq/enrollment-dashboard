# Enrollment Dashboard

A secure ASP.NET Core (.NET 8) MVC application for managing and viewing enrollment records, built as part of the .NET Take-Home Exercise.

---

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB
- Visual Studio 2022 (17.8+) or VS Code with C# extension

### 1. Database Setup

Create the database:
```sql
CREATE DATABASE EnrollmentSystem;
```

Run the provided scripts (note: `SET QUOTED_IDENTIFIER ON;` was added to the top of both scripts to support the filtered index used on `Participants.Active`):
```bash
sqlcmd -S (localdb)\MSSQLLocalDB -d EnrollmentSystem -i database-schema.sql
sqlcmd -S (localdb)\MSSQLLocalDB -d EnrollmentSystem -i sample-data.sql
```

### 2. Run the Application
```bash
cd EnrollmentSystem
dotnet restore
dotnet build
dotnet run
```

Navigate to `https://localhost:7186/Enrollments` (port may vary — check console output). The application's `launchSettings.json` is configured to open directly to `/Enrollments` when run via `dotnet run` or Visual Studio.

### Connection String
Configured in `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=EnrollmentSystem;Integrated Security=true;TrustServerCertificate=true;"
}
```

---

## Architecture

```
/Models          - Domain entities (Participant, Programs, Enrollment) and ViewModels
/DataAccess       - ApplicationDbContext, Repository pattern (IEnrollmentRepository)
/Business         - Validation and business logic (IEnrollmentService)
/Controllers      - Thin controllers, delegate to Business layer
/Views            - Razor views (auto-encoded output)
```

**Flow:** Controller → Business (validation) → DataAccess (repository, stored procedures) → Database

**Key decisions:**
- **Repository pattern** (`IEnrollmentRepository`/`EnrollmentRepository`) isolates EF Core/SQL details from business logic, and supports future unit testing via mocking.
- **Business layer** (`IEnrollmentService`/`EnrollmentService`) owns all input validation (date ranges, status whitelist) so controllers stay thin and validation logic is reusable/testable independent of HTTP concerns.
- **Stored procedures** (`sp_GetEnrollments`, `sp_GetEnrollmentSummary`) are called via EF Core's `FromSqlInterpolated`, which automatically parameterizes inputs — satisfying both the "at least one stored procedure" and "parameterized queries throughout" requirements simultaneously.
- **Keyless entity types** (`EnrollmentListItem`, `EnrollmentSummary`) are used to map flattened/joined stored procedure result sets that don't correspond to a single table.
- Model class for the `Programs` table is named `Programs` (plural) to avoid clashing with ASP.NET Core's reserved `Program` class (the app entry point in `Program.cs`).

---

## Screenshots

- `enrollment_page_screenshot.png` — Dashboard view (`/Enrollments`) with summary statistics, filters, and the enrollment list (includes the XSS test case rendering safely as plain text).
- `enrollment_details_page.png` — Enrollment details view (`/Enrollments/Details/{id}`).
- `RunTests Screenshot.png` — Unit test run results (6/6 passing) from Visual Studio Test Explorer.

## Testing

A small xUnit test project (`/Tests`) covers the validation logic in `EnrollmentService`, using Moq to mock `IEnrollmentRepository` (no database dependency required to run these).

**Run tests:**
```bash
cd Tests
dotnet test
```

**Coverage (6 tests, all passing):**
- Rejects a date range where start date is after end date (`ArgumentException`)
- Rejects an invalid/unrecognized status value (`ArgumentException`) — directly defends the status whitelist used to prevent SQL injection via the `status` parameter
- Accepts all valid statuses (`Active`, `Completed`, `Withdrawn`) via a parameterized `[Theory]` test
- Returns `null` for a zero/negative enrollment ID (supports graceful IDOR/404 handling at the controller level)

These tests target the Business layer specifically, since that's where the security-relevant validation rules live — keeping them fast and independent of EF Core/SQL Server.

## Security Analysis

### Vulnerabilities Addressed in This Application

| Requirement | Implementation |
|---|---|
| SQL Injection Prevention | All queries use EF Core LINQ or `FromSqlInterpolated` (parameterized). No string concatenation of user input into SQL anywhere in the codebase. |
| XSS Prevention | All Razor views use default `@Model.Property` encoding. `Html.Raw()` is never used. Verified against sample data participant #6 (`<script>` in name) — renders as literal text. |
| IDOR — graceful ID handling | `Details(id)` returns `NotFound()` (404) for non-existent IDs instead of throwing/crashing. Verified with `/Enrollments/Details/9999`. |
| Input Validation | Business layer (`EnrollmentService`) validates: start date ≤ end date, status against a fixed whitelist (`Active`/`Completed`/`Withdrawn`), and page size bounds (1–100). Invalid input returns a user-facing error, never an unhandled exception. |

### Code Review Exercise — Vulnerabilities Found in Provided Sample Code

**1. SQL Injection — Critical (OWASP A03:2021)**
The code builds the SQL query by directly pasting in whatever the user typed for name, start date, and end date. That means someone could type something like `'; DROP TABLE Enrollments--` into the search box and actually wipe out the Enrollments table. I'd fix this by never building SQL with string concatenation — instead, pass user input as parameters (or just use EF Core's LINQ/`FromSqlInterpolated`, which handles this automatically).

**2. XSS — Critical (OWASP A03:2021)**
The Notes field gets rendered using `Html.Raw()`, which skips all encoding. So if a Note contains `<script>alert('xss')</script>`, that script will actually run for anyone viewing the page. The fix is simple — just don't use `Html.Raw` here. Razor encodes everything by default, so removing that one line fixes it.

**3. IDOR — High (OWASP A01:2021)**
The `Details(id)` action just grabs whatever ID is passed in, with no check for whether it exists or whether the current user should even be allowed to see it. So you could type `/Details?id=1`, `id=2`, etc. and browse through everyone's records, and a missing ID would just crash with a stack trace. I'd add a null check (return a proper 404) and, if there were logins, check the record actually belongs to that user.

**4. Missing Date Validation — High (OWASP A04:2021)**
Start date and end date go straight into the query with zero validation — no check that they're real dates, no check that start comes before end. A bad or malicious date string could break the query. Fix: parse and validate the dates before using them anywhere.

**5. Unsafe Delete Link — Critical (OWASP A01:2021 / CSRF)**
Delete is just a plain `<a href>` link — no confirmation, no CSRF token, no permission check. That means a malicious link could trick a logged-in user into deleting records just by clicking it, or someone could simply loop through IDs and delete everything. This needs to be a proper POST request with an anti-forgery token, a confirmation step, and an authorization check.

**6. Inconsistent Encoding — Medium (OWASP A03:2021)**
Everything else on the page is encoded safely by default, except Notes, which was deliberately unwrapped with `Html.Raw`. That inconsistency tells me there wasn't a real security pass over the views — some fields got protected, one didn't. I'd make it a rule that any use of `Html.Raw` needs a specific reason and a second look in code review.

**7. No Pagination — Medium (OWASP A04:2021)**
The search just returns every matching row with `.ToList()`, with no limit. A broad or empty search could pull back thousands of rows and slow the whole app down — basically a self-inflicted DoS. Fix: add pagination and cap how many rows can come back in one request.

### Known Scope Limitations (Documented, Not Overlooked)

- **IDOR — ownership/authorization checks:** This application has no authentication system (not required by the exercise's listed features). `Details()` gracefully handles non-existent IDs (404) but cannot verify per-user ownership, since there is no concept of a "current user." In production, this would require role- or ownership-based authorization on top of the existence check.
- **Delete functionality:** Not implemented, as it is not part of the required features — it only appears in the code review sample. The CSRF/Broken Access Control vulnerability above was identified and understood, but there's no corresponding code in this app to fix since the feature doesn't exist here.

---

## Query Optimization & Indexing

The provided `database-schema.sql` includes several indexes, which directly support the query patterns used by `sp_GetEnrollments` and `sp_GetEnrollmentSummary`:

| Index | Supports |
|---|---|
| `IX_Enrollments_EnrollmentDate` (on `EnrollmentDate DESC`) | The `WHERE @StartDate/@EndDate` filtering and `ORDER BY EnrollmentDate DESC` in `sp_GetEnrollments` — avoids a full table scan/sort when filtering or paging by date. |
| `IX_Enrollments_Status` (includes `ParticipantID`, `ProgramID`, `EnrollmentDate`) | The `@Status` filter in `sp_GetEnrollments`. Because `ParticipantID`/`ProgramID`/`EnrollmentDate` are included columns, SQL Server can satisfy a status-filtered query straight from the index without going back to the base table (a "covering index"). |
| `IX_Participants_Name` (on `LastName, FirstName`) | Future name-based lookups/search on participants. |
| `IX_Participants_Active` (filtered, `WHERE Active = 1`) | Queries that only care about active participants — the filtered index keeps it small and fast since it excludes inactive rows entirely. |

**Other optimization choices made in this app:**
- **Pagination** in `sp_GetEnrollments` uses `OFFSET ... FETCH NEXT ... ROWS ONLY`, so the database only returns the page actually requested instead of the entire result set — kept consistent through the Business layer's page-size cap (1–100) so a client can't request an unbounded number of rows.
- **`COUNT(*) OVER()`** is used in `sp_GetEnrollments` to get the total row count in the same query as the page of results, avoiding a second round-trip/query just to know how many total records exist (used to drive the dashboard's summary stats).
- **`sp_GetEnrollmentSummary`** is a separate, simpler aggregate query (just `COUNT`/`SUM(CASE...)`) rather than being computed in C# after pulling all rows back — pushing the aggregation down to the database is faster and avoids transferring unnecessary data over the wire.

**What I'd check with more time:** I'd want to look at the actual execution plans (e.g., via `SET STATISTICS IO ON` or SSMS's "Display Estimated Execution Plan") on `sp_GetEnrollments` with realistic data volumes, to confirm the indexes above are actually being chosen by the query optimizer rather than just being present.

**What I actually checked:** I ran `sp_GetEnrollments` and queried `sys.dm_db_index_usage_stats` afterward to see which indexes SQL Server actually used. With the current sample data (25 rows in `Enrollments`), `IX_Enrollments_EnrollmentDate` showed scans rather than seeks, and `IX_Enrollments_Status` wasn't used at all for this call — the primary keys on `Participants`/`Programs` did get seeked correctly for the joins. This is expected: SQL Server's optimizer reasonably prefers a full scan over an index seek when a table is this small, since scanning 25 rows directly is cheaper than the overhead of using a secondary index. At a realistic production scale (thousands+ rows), these same indexes would be expected to show seeks instead, since the cost of scanning the whole table would outweigh the index overhead.

## What I'd Improve With More Time

- Add authentication/authorization (e.g., ASP.NET Core Identity) and enforce per-user/role-based access on `Details()`.
- Add unit tests for `EnrollmentService` validation logic (date range, status whitelist) and repository methods (mocked `DbContext`).
- Add structured logging (Serilog) for audit trails, especially around validation failures and data access.
- Add client + server-side pagination controls (next/previous page UI) — backend already supports `pageNumber`/`pageSize`.
- Add caching for `sp_GetEnrollmentSummary` results, since summary stats change less frequently than the detailed list.
- Add a global exception-handling middleware for more consistent error responses across the app.

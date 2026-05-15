# HR Leaves Management Module

ASP.NET Core 8 Web API + Angular standalone frontend for leave requests, balances, approvals, leave types, settlements, and CSV export.

## Tech stack

- Backend: ASP.NET Core 8, EF Core 8 code-first, Swagger
- Database: SQLite by default for demo; SQL Server supported through `DatabaseProvider`
- Frontend: Angular 21 standalone components, RxJS/HttpClient, localStorage draft persistence

Angular 21 is used because the official Angular release table lists v21 as active on May 15, 2026, with v20/v19 in LTS.

## Run backend

```powershell
cd server
dotnet restore
dotnet run --urls http://localhost:5000
```

Swagger: `http://localhost:5000/swagger`

The API applies EF Core migrations automatically on startup and seeds demo employees, leave types, and balances.

To use SQL Server, set `DatabaseProvider` to `SqlServer` in `server/appsettings.json` and update the `SqlServer` connection string.

Manual migration command:

```powershell
dotnet ef database update
```

## Run frontend

```powershell
cd client
npm install
npm start
```

Frontend: `http://localhost:4200`

## API examples

Create leave request:

```http
POST http://localhost:5000/api/leave-requests
Content-Type: application/json

{
  "employeeId": 1,
  "leaveTypeId": 1,
  "startDate": "2026-06-01",
  "endDate": "2026-06-05",
  "reason": "Family travel"
}
```

Approve:

```http
POST http://localhost:5000/api/leave-requests/1/approve
```

Reject:

```http
POST http://localhost:5000/api/leave-requests/1/reject
Content-Type: application/json

{ "comment": "Coverage unavailable" }
```

Adjust balance:

```http
POST http://localhost:5000/api/settlements
Content-Type: application/json

{
  "employeeId": 1,
  "leaveTypeId": 1,
  "adjustmentDays": 2,
  "reason": "Annual carry-over"
}
```

CSV export:

```http
GET http://localhost:5000/api/leave-requests/export
```

## Implemented requirements

- Code-first EF Core entities, relationships, indexes, and initial migration
- Request validation: date order, business-day calculation, overlap detection, sufficient balance
- Approval workflow with balance deduction; rejection/cancellation rollback behavior
- Leave balances with accrued/fixed type support
- Leave type CRUD with `IsAccrued`
- Manual settlements and settlement history
- Dashboard filters by status/type/date, sorting, summary cards, progress bars, CSV export
- Apply form with real-time balance warning and draft persistence
- Bulk approve/reject with optional rejection comment
- Toast notifications and responsive layout

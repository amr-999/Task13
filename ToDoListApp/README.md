# ToDoListApp

ASP.NET Core 10 MVC · SQL Server · Visual Studio Solution (.slnx)

---

## Features

| Feature | Detail |
|---|---|
| CRUD | Create, Read, Update, Delete tasks |
| File attachments | Upload any file; download anytime |
| Deadline filtering | Filter task list by an exact date |
| Pagination | 5 tasks per page via X.PagedList |
| Urgent highlighting | Row turns red when deadline ≤ 24 h away |
| Delete confirmation | SweetAlert2 dialog before deleting |
| Auto-migration | `db.Database.Migrate()` on startup |

---

## Solution Layout

```
ToDoListApp.slnx                     ← Visual Studio Solution (.slnx)
└── ToDoListApp/
    ├── ToDoListApp.csproj           ← .NET 10, SQL Server packages
    ├── Program.cs
    ├── appsettings.json             ← LocalDB connection string
    ├── Controllers/
    │   ├── HomeController.cs
    │   └── TodoItemController.cs
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Migrations/
    │   ├── 20260101000000_InitialCreate.cs
    │   └── ApplicationDbContextModelSnapshot.cs
    ├── Models/
    │   └── TodoItem.cs
    ├── Views/
    │   ├── _ViewImports.cshtml
    │   ├── _ViewStart.cshtml
    │   ├── Shared/_Layout.cshtml
    │   ├── Home/Index.cshtml
    │   └── TodoItem/
    │       ├── Index.cshtml
    │       ├── Create.cshtml
    │       └── Edit.cshtml
    └── wwwroot/
        ├── css/site.css
        └── uploads/                 ← uploaded files land here
```

---

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 10.0+ |
| SQL Server | 2019 / 2022 / LocalDB / Azure SQL |
| Visual Studio | 2022 17.10+ (for .slnx support) |

---

## Quick Start

### 1 · Open the solution

Double-click **ToDoListApp.slnx** in Visual Studio 2022 (17.10+),
or open the folder in VS Code / Rider.

### 2 · Configure the connection string

Edit **appsettings.json**:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ToDoListAppDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

For a full SQL Server instance:

```
Server=YOUR_SERVER;Database=ToDoListAppDb;User Id=sa;Password=YOUR_PW;TrustServerCertificate=True
```

### 3 · Run

```bash
dotnet restore
dotnet run
```

The app calls `db.Database.Migrate()` on startup — the database and
table are created automatically from the included migration.

### 4 · (Optional) Add future migrations

```bash
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

---

## NuGet packages

| Package | Purpose |
|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer 10.0.0` | SQL Server EF Core provider |
| `Microsoft.EntityFrameworkCore.Tools 10.0.0` | EF Core CLI tooling |
| `Microsoft.EntityFrameworkCore.Design 10.0.0` | Design-time services |
| `X.PagedList.Mvc.Core 9.1.3` | Server-side pagination |

## CDN (no install)

| Library | Purpose |
|---|---|
| Bootstrap 5.3.3 | UI components |
| Bootstrap Icons 1.11.3 | Icon set |
| SweetAlert2 11 | Confirmation dialogs |

---

## Deadline Highlighting Logic

```csharp
// Models/TodoItem.cs
public bool IsUrgent  => Deadline > DateTime.Now && Deadline <= DateTime.Now.AddHours(24);
public bool IsOverdue => Deadline < DateTime.Now;
```

In `Index.cshtml` any row where either property is `true` receives the
CSS class `row-urgent` (pink/red background) so approaching and missed
deadlines are immediately visible.

---

## SQL Server Schema

```sql
CREATE TABLE TodoItems (
    Id          INT           IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000),
    Deadline    DATETIME2     NOT NULL,
    FilePath    NVARCHAR(500),
    FileName    NVARCHAR(260),
    CreatedAt   DATETIME2     NOT NULL DEFAULT GETDATE()
);
```

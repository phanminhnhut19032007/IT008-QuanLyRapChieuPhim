# IT008 - Quan ly rap chieu phim

## Source and structure

Prepared from main commit `bc5cdfb09829b5e1871938dffbf66d56d317fd2e`.

- `src/App`: WinForms presentation (GUI), configuration, images and resources.
- `src/BUS`: business services and validations.
- `src/DAL`: SQL Server data access, stored procedure calls.
- `src/DTO`: shared data models.
- `Database`: schema, sample data and sample poster assignments.

Dependencies: GUI -> BUS -> DAL; all layers can use DTO. Existing namespaces and resource names are intentionally preserved. The SQL scripts and legacy classes are retained to minimize changes to functionality. Demo QR tickets are not live payment processing.

## Requirements

Windows, .NET 10 SDK, SQL Server, SSMS and Microsoft Edge WebView2 Runtime. A Visual Studio version supporting .NET 10 can open the solution.

## Setup

1. For a new local demo database only, execute `Database/CinemaDB.sql`, then `Database/CinemaDB_DemoData.sql`, then `Database/CinemaDB_DemoPosters.sql` in SSMS. Do not run the create-database script over an existing database with data you want to keep.
2. Set the SQL Server instance in `src/App/App.config` (`CinemaDBConnection`). The default is `Server=.;Database=CinemaDB;Integrated Security=True;TrustServerCertificate=True;`.
3. Open `QuanLyRapChieuPhim.slnx`, set the GUI project as startup project, restore packages, and build. Or use PowerShell from this directory:

```powershell
dotnet restore QuanLyRapChieuPhim.slnx
dotnet build QuanLyRapChieuPhim.slnx
dotnet run --project src/App/QuanLyRapChieuPhim.GUI.csproj
```

The database creation script provides demo accounts `admin` and `khachhang1`, both with the initial demo password `123456`. Use only for local demonstrations. Do not commit real credentials or personal data.

## Before submission

Run the application on Windows and verify login, all Admin menu items, customer movie list and posters, booking, electronic ticket, profile, revenue report, and logout. Prepare demo showtimes near the presentation date. Exclude `.vs`, `bin`, `obj`, and personal local settings when creating the source-code ZIP. This restructuring has not been independently runtime-tested on Windows.
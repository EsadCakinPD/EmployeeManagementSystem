# Employee Management System (ASP.NET Web Forms)

A dynamic web application built with ASP.NET Web Forms (.NET Framework 4.8), C# and SQL Server LocalDB.

## Features
- Admin login with PBKDF2-hashed passwords stored in the database
- Dashboard listing employees by department (IT, HR, Finance)
- Employee details page
- Department-specific themes (`App_Themes`: IT, HR, Finance) and a shared master page
- Parameterised ADO.NET queries (protection against SQL injection)
- Access-denied page for unauthorised requests

## Requirements
- Visual Studio 2022 with the "ASP.NET and web development" workload
- .NET Framework 4.8
- SQL Server Express LocalDB (installed with Visual Studio)

## How to run
1. Clone or download this repository.
2. Open `EmployeeManagementSystem.slnx` in Visual Studio.
3. Restore NuGet packages (right-click the solution, then *Restore NuGet Packages*).
4. Press **F5**. The database `EmployeeDB` and the sample data are created automatically on first start.

Demo login: `admin` / `Admin123!`

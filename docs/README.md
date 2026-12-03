# EduSphere — Course Management System

EduSphere is a Windows-hosted educational web application for teacher and student accounts, course management and student enrollment. It uses AngularJS with TypeScript, ASP.NET Core 8 Web API, ADO.NET and SQL Server. IIS Express serves the frontend and API from one origin.

## Features
- Registration, login, JWT authentication and role-based access.
- Teacher course creation, viewing, editing and deletion.
- Student course browsing, enrollment and withdrawal; maximum five courses per student.
- Teacher enrollment dashboard, course search, card/table views and light/dark theme.

## Repository layout
```text
EduSphere/
  Database/          SQL scripts
  EduSphere.Api/     API, services, repositories, wwwroot
  EduSphere.Web/     AngularJS/TypeScript source
  EduSphere.Tests/   xUnit and Moq tests
  docs/              Project documentation
  EduSphere.sln
```

## Quick start
1. Open the solution in Visual Studio 2022; ensure .NET 8 targeting support, Node.js and SQL Server are available.
2. Apply the database scripts to a development SQL Server instance using SSMS.
3. Configure DefaultConnection and JWT settings locally (never commit secrets).
4. Set EduSphere.Api as the startup project, select IIS Express and press Ctrl+F5.
5. Open https://localhost:44380/ or the actual configured HTTPS URL.
6. Build tests before starting IIS; with IIS running, execute `dotnet test .\EduSphere.Tests\EduSphere.Tests.csproj --no-build`.

## Documentation index
- [Architecture](ARCHITECTURE.md)
- [Database design](DATABASE-DESIGN.md)
- [API documentation](API-DOCUMENTATION.md)
- [Test report](TEST-REPORT.md)
- [User guide](USER-GUIDE.md)
- [Deployment guide](DEPLOYMENT-GUIDE.md)

## Status
35 unit tests and 10 initial integration tests passed in separate observed runs. Manual browser E2E testing was deferred. Successful CRUD and enrollment-limit integration scenarios remain unverified. This documentation describes the supplied source and observed development setup; confirm any local changes before submission.

# EduSphere
AngularJS 1.8 + TypeScript, ASP.NET Core 8, ADO.NET, SQL Server LocalDB. Modern Indigo, light/dark, sidebar, split login, card/table catalog.

## Quick start (Windows)
1. Install Visual Studio 2022 ASP.NET workload, .NET 8 SDK, LocalDB, SSMS, Node LTS and Chrome.
2. Connect SSMS to `(localdb)\MSSQLLocalDB` using Windows authentication. Execute `Database/01_schema.sql` in full.
3. Open `EduSphere.sln`, set EduSphere.Api as startup project, choose IIS Express and press F5. Generated frontend JS is included; internet is required for AngularJS CDN.
4. Register a Teacher and a Student separately. Teacher creates courses; Student can only read. Swagger is at `/swagger` in Development.
5. After TypeScript changes, run `cd EduSphere.Client`, `npm.cmd install`, `npm.cmd run build`. Run `npm.cmd test` for frontend tests. From root run `dotnet test` for backend tests.

See GUIDE.md for phase checkpoints. This is a local assignment demo: teacher self-registration is intentionally allowed by the specification. JWT key in appsettings is local-only; replace via user secrets before any shared deployment. AngularJS is end-of-life; retained because assignment requires it. Backend and backend tests are adapted from supplied reference, not independently authored from scratch. Frontend and frontend tests are newly authored. TypeScript compilation checked; Windows/IIS/SQL Server and browser tests not executed in generation environment.

# Local Deployment Guide — Windows / IIS Express

## Prerequisites
Visual Studio 2022 with ASP.NET and web development support, .NET 8 SDK/targeting packs, Node.js/npm, SQL Server, SSMS and Git. Use approved IT installation procedures on managed computers.

## Database setup
Connect to the authorized SQL Server instance in SSMS. Execute the supplied schema script and enrollment extension in order. The practice queries script is optional. For existing databases, inspect schema and preserve data. Set `ConnectionStrings:DefaultConnection` to the correct server/database using local configuration. Example: `Server=YOUR_SQL_SERVER;Database=EduSphereDb;Trusted_Connection=True;TrustServerCertificate=True;` (development only; use trusted certificates in production).

## Local configuration
Use Visual Studio Manage User Secrets or `dotnet user-secrets` for JWT signing keys and other secrets. Ensure Jwt settings match Program.cs and any development overrides. Do not include real keys in Git. Confirm the development HTTPS certificate is trusted.

## Build frontend and backend
From the repository root:
```powershell
cd EduSphere.Web
npm.cmd install
npm.cmd run build
cd ..
dotnet build .\EduSphere.Api\EduSphere.Api.csproj
```
The configured API MSBuild target builds the frontend and copies dist into wwwroot. Confirm the target exists in the current csproj and that Program.cs enables default/static files. Use relative /api URLs in the frontend. Set EduSphere.Api as the sole startup project and select IIS Express. Press Ctrl+F5. Open the configured HTTPS URL and /swagger. If frontend-only changes are not picked up, stop IIS and rebuild.

## Testing without DLL locks
Stop IIS before building the test project:
```powershell
dotnet build .\EduSphere.Tests\EduSphere.Tests.csproj
```
Start IIS Express again, then run:
```powershell
dotnet test .\EduSphere.Tests\EduSphere.Tests.csproj --no-build
```
Use a development database and dedicated test accounts. Rebuild after source changes with IIS stopped.

## Git checkpoint
```powershell
git status
git add docs
git diff --cached --stat
git commit -m "Phase 7: Add EduSphere project documentation"
git push origin phase7
```
Use the actual active branch if different. Review changes before staging; exclude node_modules, bin, obj, .vs, temporary backups, secrets and generated reports unless explicitly required. Merge into main only after reviewing the branch and resolving conflicts.

## Scope
This is a local IIS Express development deployment, not a production IIS deployment. Production hosting, secret management, TLS, monitoring, backups and legacy AngularJS migration require separate planning.

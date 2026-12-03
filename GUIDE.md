# Step-by-Step Guide: ADO.NET + AngularJS Full-Stack App

Follow the phases in order. Each phase ends with a **Git checkpoint**, so your GitHub history shows the work step by step.

> **Assumptions (change them if your manager says otherwise)**
> - The "records" Teachers manage are **Courses** (Code, Title, Description, Credits). Each course is linked to the Teacher who created it (this gives you a real JOIN and an ER relationship).
> - **.NET 8** (LTS). If your Visual Studio only offers .NET 9 or 10, pick that and change `net8.0` to `net9.0` / `net10.0` in both `.csproj` files.
> - As the spec says, anyone can register as Student or Teacher. There is no approval step.
> - The AngularJS app is served by the Web API itself (from `wwwroot`), so **one F5 in IIS Express runs the whole app**. This also avoids CORS problems.

---

## Project layout
- EduSphere.sln: API and backend tests
- Database: schema, stored procedures and practice queries
- EduSphere.Api: controllers, services, repositories, middleware, wwwroot
- EduSphere.Client: TypeScript source, compiler configuration, Jasmine specs and Karma configuration
- Documentation: requirement mapping and verification

**How a request flows (MVC / Web API layers):**

```
AngularJS (view + controller) --$http + JWT--> CoursesController --> CourseService --> CourseRepository --ADO.NET--> SQL Server
                                                 (HTTP only)        (validation,       (SqlConnection, SqlCommand,
                                                                     business rules)     SqlDataReader, SqlDataAdapter)
```

---

## Phase 0: Install the tools (one time)

| Tool | Notes |
|---|---|
| **Visual Studio Community 2022** (or newer) | In the installer, tick the **ASP.NET and web development** workload. This includes IIS Express, the .NET 8 SDK and SQL Server **LocalDB**. |
| **SQL Server Management Studio (SSMS)** | To run the SQL scripts and look at data. |
| **Node.js LTS** | Needed for TypeScript compilation and Jasmine/Karma tests. Check with `node -v`. |
| **Git** | Check with `git --version`. Set your name once: `git config --global user.name "Your Name"` and `git config --global user.email "you@example.com"` |
| **Google Chrome** | Karma runs the frontend tests in headless Chrome. |

---

## Phase 1: Create the solution and the Git repository

### 1.1 Create an empty repository on GitHub
1. GitHub → **New repository** → name it `EduSphere-AdoNet`.
2. Do **not** tick "Add a README" or ".gitignore" (we bring our own). Click **Create repository**.
3. Keep the page open. You need the URL, for example `https://github.com/<you>/EduSphere-AdoNet.git`.

> If a teammate already created the repo: `git clone <url>`, open the `.sln` in Visual Studio and skip to Phase 2.

### 1.2 Create a blank solution in Visual Studio
1. **File → New → Project** → search **Blank Solution** → Next.
2. Solution name: `EduSphere`. Location: e.g. `C:\Projects`. → **Create**.
3. This creates `C:\Projects\EduSphere\EduSphere.sln`.

### 1.3 Add the first files and connect Git
1. Copy **`.gitignore`**, **`README.md`** and **`GUIDE.md`** from this package into `C:\Projects\EduSphere\`.
2. Open a terminal there (**View → Terminal** in Visual Studio, or right-click the folder → *Open in Terminal*) and run:

```bash
git init
git branch -M main
git add .
git commit -m "Initial commit: blank solution, gitignore, readme"
git remote add origin https://github.com/<you>/EduSphere-AdoNet.git
git push -u origin main
```

Refresh GitHub. You should see the files.

### 1.4 The Git routine you'll repeat in every phase

Work on a branch per phase, then merge it into `main`:

```bash
git checkout main
git pull                                  # get teammates' latest work (check-out)
git checkout -b feature/<phase-name>      # new branch for this phase

# ... do the work ...

git status                                # see what changed
git add .
git commit -m "<message>"                 # check-in
git push -u origin feature/<phase-name>
```

Then on GitHub: **Compare & pull request → Create pull request → Merge**. Back in the terminal:

```bash
git checkout main
git pull
```

Each phase below tells you the branch name and commit message.

---

## Phase 2: Database (SSMS)

**Branch:** `feature/database`

1. Open SSMS. Server name: `(localdb)\MSSQLLocalDB`, Authentication: *Windows Authentication* → **Connect**.
   (If you installed SQL Server Express instead, the server is `.\SQLEXPRESS`.)
2. In your repo folder, create a folder `Database` and copy **`01_schema.sql`** and **`02_practice_queries.sql`** from this package into it.
3. In SSMS: **File → Open → File** → `01_schema.sql` → press **F5**. You should see `EduSphereDb is ready.`
4. Refresh **Databases** in Object Explorer. Open `EduSphereDb → Tables` (see `dbo.Users`, `dbo.Courses`) and `Programmability → Stored Procedures` (see five `sp_Courses_*` procedures).
5. **ER diagram (for your submission):** right-click **Database Diagrams → New Database Diagram** → add both tables → you'll see the `FK_Courses_Users` line (one User → many Courses). Take a screenshot.

**What this covers:** tables, primary/foreign keys, CHECK and UNIQUE constraints. It's normalized: teacher details live only in `Users`, and `Courses` stores just the `CreatedByUserId`. `02_practice_queries.sql` has JOIN and subquery examples to run later, once you have data.

**Git checkpoint:**
```bash
git add .
git commit -m "Add database schema, stored procedures and practice queries"
```
Push, create PR, merge (routine 1.4).

---

## Phase 3: Create the Web API project and the backend code

**Branch:** `feature/api-backend`

### 3.1 Add the project
1. In Solution Explorer, right-click **Solution 'EduSphere'** → **Add → New Project**.
2. Choose **ASP.NET Core Web API** (C#) → Next.
3. Project name: `EduSphere.Api`. Location: leave the default (the solution folder) → Next.
4. Framework: **.NET 8.0 (Long Term Support)**. Authentication type: **None** (we add JWT ourselves). Tick **Configure for HTTPS**, **Use controllers**, **Enable OpenAPI support** → **Create**.
5. **Delete** these template files: `Controllers/WeatherForecastController.cs`, `WeatherForecast.cs`, and `EduSphere.Api.http` if present.

### 3.2 Install NuGet packages
**Tools → NuGet Package Manager → Package Manager Console**. Make sure **Default project** = `EduSphere.Api`, then run:

```powershell
Install-Package Microsoft.Data.SqlClient -Version 5.2.2
Install-Package Microsoft.AspNetCore.Authentication.JwtBearer -Version 8.0.11
Install-Package BCrypt.Net-Next -Version 4.0.3
```

(Swashbuckle is already there from the template.)
*Shortcut:* you can instead replace the content of `EduSphere.Api.csproj` with the one from this package and save. Visual Studio restores the packages automatically.

### 3.3 Paste the backend files
Copy these from this package's `EduSphere.Api` folder into your `EduSphere.Api` project folder (create the folders if missing; overwrite when asked):

| Copy from zip | To your project | What it does |
|---|---|---|
| `Models/User.cs`, `Models/Course.cs`, `Models/Roles.cs` | `EduSphere.Api/Models/` | Data classes (the **M** in MVC) |
| `DTOs/AuthDtos.cs`, `DTOs/CourseRequest.cs` | `EduSphere.Api/DTOs/` | Request/response shapes with validation attributes |
| `Exceptions/AppExceptions.cs` | `EduSphere.Api/Exceptions/` | 400/401/404/409/500 exception types |
| `Data/ICourseRepository.cs`, `Data/CourseRepository.cs`, `Data/IUserRepository.cs`, `Data/UserRepository.cs` | `EduSphere.Api/Data/` | **ADO.NET Data Access Layer** |
| `Services/*.cs` (5 files) | `EduSphere.Api/Services/` | Business logic, JWT creation, BCrypt hashing |
| `Middleware/ExceptionHandlingMiddleware.cs` | `EduSphere.Api/Middleware/` | Turns exceptions into JSON errors |
| `Controllers/AuthController.cs`, `Controllers/CoursesController.cs` | `EduSphere.Api/Controllers/` | API endpoints (the **C** in MVC) |
| `Program.cs` | replace `EduSphere.Api/Program.cs` | DI, JWT, Swagger, static files |
| `appsettings.json` | replace `EduSphere.Api/appsettings.json` | Connection string + JWT settings |
| `Properties/launchSettings.json` | replace `EduSphere.Api/Properties/launchSettings.json` | IIS Express profile, fixed ports |

Files copied in Explorer appear in Solution Explorer automatically (SDK-style projects include every `.cs` file in the folder).

### 3.4 Understand what you pasted (you'll be asked about this)

- **`CourseRepository`** uses **stored procedures**:
  - `GetAllAsync` → `SqlDataAdapter` + `DataSet` (disconnected: the adapter opens, fills and closes the connection)
  - `GetByIdAsync` → `SqlDataReader` (connected, forward-only, read-only)
  - `CreateAsync` / `UpdateAsync` / `DeleteAsync` → `SqlCommand.ExecuteScalarAsync`
- **`UserRepository`** uses **inline parameterized SQL** (`@Email`, `@Name` …). Values are never glued into the SQL string, which prevents SQL injection.
- The **connection string** is read from `appsettings.json` through `IConfiguration` (injected in the constructor).
- **`CourseService`** validates input and converts `SqlException` into `DataAccessException`, so the user never sees raw database errors.
- **`AuthService`** hashes passwords with **BCrypt** before saving, and on login verifies the hash and issues a **JWT** that contains the user's **role**.
- **`CoursesController`**: class-level `[Authorize]` (must be logged in). GET actions allow `Student,Teacher`. POST/PUT/DELETE are `[Authorize(Roles = "Teacher")]`.
- **OOP:** interfaces + dependency injection (abstraction, loose coupling), each class has one job (single responsibility), and the exception hierarchy uses inheritance.

### 3.5 Build
**Build → Rebuild Solution**. Output should say `Rebuild All: 1 succeeded`. If you get errors, see *Troubleshooting* at the end.

**Git checkpoint:**
```bash
git add .
git commit -m "Add Web API with ADO.NET DAL, services, JWT auth and role-based controllers"
```
Push, PR, merge.

---

## Phase 4: Configure and run the API in IIS Express, then test with Swagger

**Branch:** `feature/api-config`

### 4.1 Check `appsettings.json`
- **Connection string**:
  - LocalDB (default, already set): `Server=(localdb)\\MSSQLLocalDB;Database=EduSphereDb;Trusted_Connection=True;TrustServerCertificate=True;`
  - SQL Express: `Server=.\\SQLEXPRESS;Database=EduSphereDb;Trusted_Connection=True;TrustServerCertificate=True;`
  - Note the **double backslash** `\\` inside JSON.
- **Jwt:Key**: change it to any random text of **at least 32 characters**. The app refuses to start if it's shorter.

### 4.2 Run
1. In the toolbar's run dropdown (next to the green ▶), choose **IIS Express**.
2. Press **F5**. If asked to trust the development SSL certificate, click **Yes** both times.
3. The browser opens `https://localhost:44380/`. The packaged frontend is already included. Go to **`https://localhost:44380/swagger`**.

### 4.3 Test the API in Swagger
1. **POST `/api/auth/register`** → *Try it out* → body:
   ```json
   { "name": "Tina Teacher", "dateOfBirth": "1990-04-10", "designation": "Teacher", "email": "tina@test.com", "password": "secret1" }
   ```
   Execute → expect **201**.
2. Register a student the same way: `"designation": "Student"`, `"email": "sam@test.com"`.
3. **POST `/api/auth/login`** with `{ "email": "tina@test.com", "password": "secret1" }` → **200**. Copy the `token` value (without quotes).
4. Click **Authorize** (top right) → paste the token → Authorize → Close.
5. **POST `/api/courses`**:
   ```json
   { "code": "CS101", "title": "Intro to Programming", "description": "C# basics", "credits": 3 }
   ```
   → **201**. Then try **GET**, **PUT `/api/courses/1`** and **DELETE** → 200 / 200 / 204.
6. **Role check:** log in as `sam@test.com`, *Authorize* with Sam's token (Logout first in the dialog), and try **POST `/api/courses`** → **403 Forbidden**. **GET** still works → **200**. ✅ Student = read-only.
7. **Negative checks:** POST a course with `"credits": 50` → **400**. GET `/api/courses/999` → **404**. Call GET without a token (Logout in Authorize) → **401**.
8. In SSMS, run `SELECT * FROM dbo.Users` → `PasswordHash` starts with `$2a$` or `$2b$`, so the password is not stored in plain text ✅. Now run `02_practice_queries.sql` too.

**Git checkpoint:** (only if you changed `appsettings.json`)
```bash
git add .
git commit -m "Configure connection string and JWT settings for local IIS Express"
```

> A real app would keep the JWT key out of Git (e.g. with *Manage User Secrets*). For this assignment, appsettings.json is fine, but mention it if asked about security.

---

## Phase 5: AngularJS + TypeScript frontend
Branch: `feature/frontend`. Source is `EduSphere.Client/src/app.ts`; HTML and CSS live in `EduSphere.Api/wwwroot`. Run `npm.cmd install` then `npm.cmd run build` inside EduSphere.Client. The compiler emits wwwroot/app.js. F5 in IIS Express. Test both roles, search, pagination, card/table switch, theme switch, create/edit/delete and validation. Commit: `Add TypeScript frontend and Indigo dashboard`.

---

## Phase 6: Backend unit tests (xUnit + Moq)

**Branch:** `feature/backend-tests`

### 6.1 Add the test project
1. Right-click the solution → **Add → New Project** → **xUnit Test Project** (C#) → name `EduSphere.Api.Tests` → Framework **.NET 8.0** → Create.
2. Delete `UnitTest1.cs`.
3. Right-click **Dependencies** of the test project → **Add Project Reference** → tick `EduSphere.Api` → OK.
4. Package Manager Console, **Default project = `EduSphere.Api.Tests`**:
   ```powershell
   Install-Package Moq -Version 4.20.72
   ```
5. Double-click the test project to open its `.csproj` and add this inside `<Project>` (it lets tests use ASP.NET types like `DefaultHttpContext`):
   ```xml
   <ItemGroup>
     <FrameworkReference Include="Microsoft.AspNetCore.App" />
   </ItemGroup>
   ```
   *(Or replace the whole `.csproj` with the one from this package.)*

### 6.2 Paste the tests
Copy from this package's `EduSphere.Api.Tests/` into your test project folder:
- `Helpers/SqlExceptionFactory.cs`
- `Services/CourseServiceTests.cs`, `Services/AuthServiceTests.cs`
- `Controllers/CoursesControllerTests.cs`
- `Middleware/ExceptionHandlingMiddlewareTests.cs`

### 6.3 Run them
**Test → Test Explorer → Run All Tests** (or `dotnet test` in the terminal). Reference suite contains **47 test cases**; verify actual results (each `InlineData` row of a Theory counts as one).

### 6.4 What the tests cover (match against the assignment)

| Requirement | Tests |
|---|---|
| CRUD valid inputs → expected outputs | `GetAllAsync_ReturnsAllCourses`, `GetByIdAsync_ExistingId_ReturnsCourse`, `CreateAsync_ValidRequest_ReturnsCourseWithNewId`, `UpdateAsync_ExistingCourse_…`, `DeleteAsync_ExistingCourse_…` |
| Edge cases (null / invalid) | `CreateAsync_NullRequest_…`, `CreateAsync_InvalidValues_…` (6 cases), `GetByIdAsync_InvalidId_…` (0, -5), `…MissingCourse_ThrowsNotFound…`, `RegisterAsync_InvalidDesignation_…`, `RegisterAsync_FutureDateOfBirth_…` |
| **SqlException** handling | `GetAllAsync_WhenDatabaseFails_…`, `CreateAsync_WhenDatabaseFails_…`, `DeleteAsync_WhenDatabaseFails_…`, `LoginAsync_WhenDatabaseFails_…`, `DataAccessException_Returns500…` |
| Role-based access (Student can't CRUD, Teacher can) | `WriteActions_AreTeacherOnly_StudentCannotPerformThem` (Create/Update/Delete), `ReadActions_AllowStudentsAndTeachers`, `Controller_RequiresAuthentication` |
| Hashed passwords | `RegisterAsync_ValidRequest_StoresHashedPassword_NotPlainText` |
| Moq mocks the ADO.NET DAL | Every service test uses `Mock<ICourseRepository>` / `Mock<IUserRepository>`, so no database is touched |
| AAA pattern | Look for the `// Arrange // Act // Assert` comments |

**Why `SqlExceptionFactory`?** `SqlException` has no public constructor, so you can't write `new SqlException()`. `RuntimeHelpers.GetUninitializedObject` creates a real `SqlException` object for Moq to throw. This is a common question in reviews.

**Git checkpoint:**
```bash
git add .
git commit -m "Add xUnit + Moq unit tests for services, controller roles and error handling"
```
Push, PR, merge.

---

## Phase 7: Jasmine + Karma frontend tests
Branch: `feature/frontend-tests`. In EduSphere.Client run `npm.cmd install` and `npm.cmd test`. This compiles application and TypeScript specs and launches ChromeHeadless. Tests cover auth success/failure, catalog CRUD calls, JWT header and actual template role controls. Commit: `Add TypeScript Jasmine and Karma tests`. Record actual results, not assumed results.

---

## Phase 8: Deployment

### 8.1 IIS Express (required, already done)
The **IIS Express** profile in `launchSettings.json` hosts the API **and** the AngularJS app at `https://localhost:44380`. Pressing **F5** with that profile is your local deployment. Show this in your demo.

### 8.2 Full local IIS (optional, if your manager wants "deploy using IIS")
1. **Turn on IIS:** Windows search → *Turn Windows features on or off* → tick **Internet Information Services** → OK.
2. Install the **ASP.NET Core 8 Hosting Bundle** (from Microsoft's .NET 8 download page), then restart.
3. **Publish:** right-click `EduSphere.Api` → **Publish** → **Folder** → `C:\inetpub\EduSphere` → Finish → **Publish**.
4. **IIS Manager** (`inetmgr`):
   - **Application Pools → Add**: name `EduSpherePool`, .NET CLR version **No Managed Code**.
   - **Sites → Add Website**: name `EduSphere`, pool `EduSpherePool`, physical path `C:\inetpub\EduSphere`, port `8080`.
5. **Database access for IIS.** LocalDB doesn't work under IIS, so use SQL Server Express (`.\SQLEXPRESS`): run `01_schema.sql` there, then in SSMS:
   ```sql
   CREATE LOGIN [IIS APPPOOL\EduSpherePool] FROM WINDOWS;
   USE EduSphereDb;
   CREATE USER [IIS APPPOOL\EduSpherePool] FOR LOGIN [IIS APPPOOL\EduSpherePool];
   ALTER ROLE db_datareader ADD MEMBER [IIS APPPOOL\EduSpherePool];
   ALTER ROLE db_datawriter ADD MEMBER [IIS APPPOOL\EduSpherePool];
   GRANT EXECUTE TO [IIS APPPOOL\EduSpherePool];
   ```
   Then edit `C:\inetpub\EduSphere\appsettings.json` → `Server=.\\SQLEXPRESS;…`.
6. Browse to `http://localhost:8080`. (Swagger is only enabled in Development, so it won't show here. That's expected.)

**Git checkpoint:** Publish output is in `.gitignore`. Commit only if you changed code.

---

## Phase 9: Regression testing and final submission

**Regression testing** means re-running *all* tests after *any* code change to make sure nothing that used to work broke.

1. Make a small change, e.g. in `CourseService.ValidateRequest` change the max credits from 10 to 12.
2. Run both suites:
   ```bash
   dotnet test
   cd EduSphere.Client && npm test
   ```
3. `CreateAsync_InvalidValues_ThrowsBadRequest` (the "credits = 11" row) now **fails**. That's regression testing catching a changed rule. Undo the change and re-run → all green.
4. Final steps:
   ```bash
   git checkout main
   git pull
   git log --oneline          # your history shows every phase
   ```
5. Take screenshots for the submission: ER diagram, Swagger 201/403/401 results, Student vs Teacher pages, Test Explorer (all green), Karma output (actual results).

---

## Requirements checklist

| Assignment item | Where it's done |
|---|---|
| VS Community, ASP.NET Core Web API, SQL Server, AngularJS | Phases 3, 2, 5 |
| IIS Express local host | `launchSettings.json`, Phase 4 / 8.1 |
| Git + GitHub check-in/check-out, push/pull | Phase 1.4 routine, a branch + PR per phase |
| ADO.NET: SqlConnection, SqlCommand, SqlDataReader, SqlDataAdapter + DataSet | `CourseRepository.cs`, `UserRepository.cs` |
| Raw SQL **and** stored procedures | `UserRepository` (inline), `CourseRepository` (SPs) |
| No ORM | Only `Microsoft.Data.SqlClient` is used |
| Connection string in appsettings.json, injected | `appsettings.json` → `IConfiguration` in repository constructors |
| Dedicated DAL / Repository | `Data/` folder with interfaces |
| Parameterized queries | Every `command.Parameters.Add(...)` |
| xUnit + Moq, ≥5 tests, valid / edge / SqlException | `EduSphere.Api.Tests`, 47 cases |
| Role tests (Student can't CRUD, Teacher can) | `CoursesControllerTests` role section |
| Jasmine + Karma, ≥2 controllers/services, success / error / role UI, `$httpBackend` | `EduSphere.Client`, TypeScript specs |
| MVC / Web API pattern, OOP | Models / Controllers / Services / Repositories, interfaces + DI |
| SSMS, ER diagram, normalization, tables, joins & subqueries | Phase 2, `02_practice_queries.sql` |
| JWT authentication | `TokenService`, `Program.cs`, `src/app.ts` |
| Roles: Student = Read, Teacher = CRUD | `[Authorize(Roles=…)]` + `ng-if="vm.teacher"` |
| Hashed passwords | BCrypt in `PasswordHasher.cs` |
| Registration: Name, DOB, Designation, Email, Password | `views/register.html`, `RegisterRequest`, `AuthService.RegisterAsync` |
| HTTP interceptor sends JWT | `src/app.ts` |
| Role-based UI rendering | `courses.html` |
| Deploy locally with IIS | Phase 8 |
| Regression testing | Phase 9 |

---

## Troubleshooting

| Problem | Fix |
|---|---|
| `A network-related or instance-specific error… SQL Server` | Wrong server name in the connection string. Use exactly the server name that works in SSMS, with `\\` in JSON. |
| `Cannot open database "EduSphereDb"` | You didn't run `01_schema.sql`, or ran it on a different server. |
| `Could not find stored procedure 'dbo.sp_Courses_GetAll'` | Re-run the whole `01_schema.sql` (all of it, F5). |
| App crashes at start: `Jwt:Key … at least 32 characters` | Make the key longer in `appsettings.json`. |
| 401 on every course call | Token missing or expired (60 min). Log in again. In Swagger, click Authorize again. |
| 403 on POST/PUT/DELETE | You're logged in as a Student. That's correct behavior. |
| Login page is blank / Angular not loading | `index.html` loads AngularJS from a CDN, so you need internet. Press F12 → Console to see errors. |
| Browser shows old JS after changes | Hard refresh: **Ctrl + F5**. |
| `npm test`: "No binary for ChromeHeadless" | Install Chrome, or point to Edge: `set CHROME_BIN=C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe` then `npm test`. |
| Tests can't find `DefaultHttpContext` | Add the `FrameworkReference` from step 6.1.5. |
| `net8.0` not installed | Install the .NET 8 SDK, or change `TargetFramework` in both `.csproj` files to the version you have. |

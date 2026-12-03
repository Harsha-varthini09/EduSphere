# System Architecture

## Overview
```mermaid
flowchart TD
 A[AngularJS views and TypeScript controllers] --> B[IIS Express / ASP.NET Core]
 B --> C[Auth and Courses controllers]
 C --> D[Services and validation]
 D --> E[ADO.NET repositories]
 B --> F[Enrollments controller]
 F --> G[(SQL Server)]
 E --> G
```

## Responsibilities
| Layer | Responsibility |
|---|---|
| EduSphere.Web | Views, routing, API calls, dashboard and UI state |
| EduSphere.Api/Controllers | HTTP endpoints, authorization, status codes |
| Services | Authentication, password hashing, JWT creation, course validation |
| Data | Repository interfaces and SQL access using Microsoft.Data.SqlClient |
| DTOs / Models | Request and response contracts and domain data |
| Middleware | Central exception handling and HTTP error mapping |
| SQL Server | Persistent users, courses and enrollments |
| EduSphere.Tests | xUnit unit tests with Moq and live HTTP integration tests |

## Request flow
Login sends email and password to AuthController. AuthService looks up the user via IUserRepository, verifies the BCrypt password hash and returns a signed JWT with role and identity claims. Protected requests carry the token in the Authorization header. CourseService validates course data and calls ICourseRepository, which executes stored procedures. Enrollment operations currently use ADO.NET directly in EnrollmentsController, rather than a separate service/repository.

## Enrollment consistency
The enrollment POST uses a transaction and a lock on the student row to serialize competing enrollment requests for that student. It checks role, course existence, duplicate enrollment and the five-course maximum before inserting. A composite database key prevents duplicate student/course pairs.

## Hosting and security
The frontend is built with Vite and copied from dist to API/wwwroot by an MSBuild target. ASP.NET Core serves static files and API routes on the same origin. Use HTTPS, parameterized SQL, BCrypt password hashing and signed JWTs. Keep signing keys and credentials outside version control. Role authorization is implemented; course ownership enforcement for updates/deletes should be reviewed separately rather than assumed. AngularJS 1.x is end-of-life and should be considered a legacy assignment dependency, not a recommended new production stack.

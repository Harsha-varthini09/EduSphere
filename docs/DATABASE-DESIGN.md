# Database Design

Database: EduSphereDb (SQL Server). The supplied scripts are `Database/01_schema.sql`, `02_practice_queries.sql` and `03_enrollments.sql` (enrollment extension).

```mermaid
erDiagram
 USERS ||--o{ COURSES : creates
 USERS ||--o{ ENROLLMENTS : registers
 COURSES ||--o{ ENROLLMENTS : contains
```

## Tables
| Table | Columns | Keys and constraints |
|---|---|---|
| dbo.Users | Id, Name, DateOfBirth, Designation, Email, PasswordHash, CreatedAt | Id PK; unique Email; designation Student or Teacher |
| dbo.Courses | Id, Code, Title, Description, Credits, CreatedByUserId, CreatedAt, UpdatedAt | Id PK; unique Code; credits 1–10; creator FK to Users |
| dbo.Enrollments | StudentId, CourseId, EnrolledAt | Composite PK (StudentId, CourseId); both foreign keys; course deletion cascades; index on CourseId |

The five-course limit is enforced in the API transaction, not by a simple SQL CHECK constraint. User passwords are stored as hashes, not plaintext.

## Course stored procedures
- dbo.sp_Courses_GetAll — list courses and creator names using JOIN.
- dbo.sp_Courses_GetById — retrieve a course by ID.
- dbo.sp_Courses_Create — insert a course and return its ID.
- dbo.sp_Courses_Update — update course details.
- dbo.sp_Courses_Delete — delete a course.

User queries and enrollment operations use parameterized SQL directly.

## Read-only verification queries
```sql
USE EduSphereDb;
SELECT Id, Name, Designation FROM dbo.Users;
SELECT c.Code, c.Title, u.Name AS Teacher
FROM dbo.Courses c JOIN dbo.Users u ON c.CreatedByUserId = u.Id;
SELECT StudentId, COUNT(*) AS TotalEnrollments
FROM dbo.Enrollments GROUP BY StudentId HAVING COUNT(*) > 5;
```
The final query should return no rows; this is an expected invariant, not an observed result. Verify the actual database schema before running scripts against an existing instance. Do not reset existing data merely to test the application.

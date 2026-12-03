# API Documentation

Base URL: `https://localhost:44380` (development IIS Express; confirm launch settings). Swagger: `/swagger`. JSON request bodies use Content-Type application/json. Protected routes require `Authorization: Bearer <token>`.

| Method | Route | Access | Success |
|---|---|---|---|
| POST | /api/auth/register | Anonymous | 201 |
| POST | /api/auth/login | Anonymous | 200 |
| GET | /api/courses | Student, Teacher | 200 |
| GET | /api/courses/{id} | Student, Teacher | 200 |
| POST | /api/courses | Teacher | 201 |
| PUT | /api/courses/{id} | Teacher | 200 |
| DELETE | /api/courses/{id} | Teacher | 204 |
| GET | /api/enrollments | Student, Teacher | 200 |
| POST | /api/enrollments/{courseId} | Student | 201 |
| DELETE | /api/enrollments/{courseId} | Student | 204 |

## Request examples
Registration:
```json
{"name":"Demo Teacher","dateOfBirth":"1995-01-01","designation":"Teacher","email":"demo@example.test","password":"<local-test-password>"}
```
Login:
```json
{"email":"demo@example.test","password":"<local-test-password>"}
```
Login response includes token, expiresAt, userId, name, email and role. Registration returns user information without the password hash.

Course creation/update:
```json
{"code":"CS101","title":"Data Structures","description":"Introductory course","credits":4}
```
Enrollment POST/DELETE uses the course ID in the URL; no JSON body is required. Enrollment GET returns the student's own enrollments or enrollments in courses created by the authenticated teacher.

## Validation and errors
| Status | Meaning |
|---|---|
| 400 | Invalid input, missing required fields or invalid ID |
| 401 | Missing/invalid token or invalid login |
| 403 | Role not permitted |
| 404 | Requested course or enrollment not found |
| 409 | Duplicate registration, duplicate enrollment or enrollment limit |
| 500 | Unexpected server/data access failure |

Course code maximum 20 characters; title maximum 150; description maximum 1000; credits 1–10. Registration validates email, name, password (minimum six characters), role and date of birth. Middleware maps application exceptions to HTTP responses; framework validation responses may have a different JSON shape. Use Swagger to confirm current runtime contracts. Never publish actual JWTs or passwords in documentation.

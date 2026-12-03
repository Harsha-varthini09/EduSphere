# User Guide

## Getting started
Open the local EduSphere URL after IIS Express starts. Register using a name, date of birth, email, password and designation (Teacher or Student). Sign in with the registered email and password. Use only test accounts in a development environment.

## Teacher workflow
1. Sign in as Teacher and open the dashboard.
2. Open the courses section and create a course with a unique code, title, optional description and credits between 1 and 10.
3. Use search and card/table views to locate a course.
4. Edit course details or delete a test course when no longer needed. Deleting a course also removes its associated enrollment records in the supplied schema.
5. Review enrollment information for courses created by your account.

## Student workflow
1. Sign in as Student and browse available courses.
2. Select a course and use its enrollment action.
3. Review your enrolled courses. Duplicate enrollments are not permitted and the maximum is five.
4. Unenroll from a course to free a slot before enrolling in another.
5. Students cannot create, edit or delete courses through teacher-only API operations.

## Navigation and display
Use the sidebar to move between available pages, change the light/dark theme and view profile information. Sign out when finished, especially on shared computers. The exact labels may vary with the local frontend revision.

## Troubleshooting
| Symptom | Action |
|---|---|
| Login rejected | Verify email, password and account registration |
| Enrollment rejected | Check duplicate enrollment or five-course limit |
| Course not visible | Refresh the list and check search filters |
| Application unavailable | Confirm IIS Express and SQL Server are running |

These are intended workflows based on the supplied implementation; manual E2E verification is pending.

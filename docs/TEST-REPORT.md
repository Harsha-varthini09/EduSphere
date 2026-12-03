# Test Report — EduSphere

## Observed results
| Suite | Cases | Passed | Failed |
|---|---:|---:|---:|
| Authentication unit tests | 10 | 10 | 0 |
| Course unit tests | 16 | 16 | 0 |
| Password unit tests | 4 | 4 | 0 |
| Role unit tests | 5 | 5 | 0 |
| Initial HTTP integration tests | 10 | 10 | 0 |
| Total across separate successful runs | 45 | 45 | 0 |

Evidence: Visual Studio Test Explorer showed 35 passing unit tests. Developer PowerShell subsequently reported 10 succeeded, 0 failed, 0 skipped, duration 3.7 seconds for the integration suite. A single combined successful run has not been supplied as evidence.

## Integration scenarios
| Test | Expected | Observed final result |
|---|---|---|
| API_IsRunning | 401 | Pass |
| Courses_WithoutToken_Returns401 | 401 | Pass |
| Login_EmptyCredentials_Returns400 | 400 | Pass |
| Login_InvalidCredentials_Returns401 | 401 | Pass |
| Login_ValidTeacher_ReturnsToken | 200 and token | Pass |
| Teacher_CanRetrieveCourses | 200 | Pass |
| Student_CanRetrieveCourses | 200 | Pass |
| Student_CannotCreateCourse | 403 | Pass |
| Student_CanRetrieveEnrollments | 200 | Pass |
| Teacher_CanRetrieveEnrollments | 200 | Pass |

## Execution
Build tests with IIS stopped, start IIS using Ctrl+F5, then run:
```powershell
dotnet test .\EduSphere.Tests\EduSphere.Tests.csproj --no-build --logger "trx;LogFileName=EduSphere-FullTestResults.trx"
```
Expected report path: EduSphere.Tests/TestResults/EduSphere-FullTestResults.trx. The report is generated locally by this command; it is not included here. Configure dedicated local test accounts to match IntegrationTests.cs; do not commit real credentials.

## Issues encountered
Earlier runs had login-dependent failures, then HTTP connection failures. A later build attempt reported the API DLL was in use by another process. Running the prebuilt tests with --no-build while IIS was running produced the successful integration result. The exact causes of the earlier login failures were not independently confirmed.

## Outstanding coverage
Manual browser E2E (30 proposed scenarios) was deferred at the user's direction. Successful course CRUD over HTTP, enrollment creation/removal, duplicate enrollment, five-course boundary, dashboard synchronization and frontend behavior remain to be verified. Frontend automated tests are not evidenced. Do not report these as passed. The current suite is not proof of production readiness or full security coverage.

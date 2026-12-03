# EduSphere --- Phase 4 API Testing Report

## Testing Environment

-   IDE: Visual Studio 2022
-   Backend: ASP.NET Core Web API
-   Data Access: ADO.NET
-   Database: SQL Server (PSILENL115)
-   Hosting: IIS Express
-   API Testing Tool: Swagger
-   Version Control: Git and GitHub
-   Branch: phase4

## API Test Results

  Test Case               Expected Status   Actual Status   Result
  ----------------------- ----------------- --------------- --------
  Teacher Registration    200/201           201             Pass
  Student Registration    200/201           201             Pass
  Teacher Login           200               200             Pass
  Student Login           200               200             Pass
  GET Courses             200               200             Pass
  GET Course by ID        200               200             Pass
  Teacher Create Course   200/201           201             Pass
  Teacher Update Course   200/204           200             Pass
  Teacher Delete Course   204               204             Pass
  Student View Courses    200               200             Pass
  Student Create Course   403               403             Pass
  Student Update Course   403               403             Pass
  Student Delete Course   403               403             Pass
  Invalid Password        401               401             Pass
  Duplicate Email         409               409             Pass
  Invalid Credits         400               400             Pass
  Empty Required Fields   400               400             Pass
  Nonexistent Course      404               404             Pass
  Missing JWT Token       401               401             Pass

## Test Summary

-   Total tests: 19
-   Passed: 19
-   Failed: 0
-   Pass rate: 100%

All tests passed according to the tester's confirmation. For endpoints
with multiple acceptable success codes, the report uses 201 for
registration and creation and 200 for update; these individual codes
were not separately confirmed.

## Database Testing

-   SQL Server connectivity and Users and Courses tables verified.
-   Database practice coverage: password hashing, course records, INNER
    JOIN, LEFT JOIN, subqueries, aggregate functions and GROUP BY.

## Issues Encountered and Resolved

-   Initial registration returned HTTP 500 due to a SQL Server
    connectivity issue. The connection configuration was corrected and
    registration retested successfully.
-   Initial authenticated GET returned HTTP 401 with an invalid token.
    Authentication was retested successfully.
-   Student course creation returned HTTP 403 as expected.

## Conclusion

All 19 API test cases passed on final testing as confirmed by the
tester. Authentication, authorization, CRUD operations and input
validation met the expected test outcomes. Phase 4 API testing achieved
a 100% pass rate.

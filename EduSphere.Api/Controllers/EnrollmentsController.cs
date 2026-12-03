using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace EduSphere.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Student,Teacher")]
public class EnrollmentsController : ControllerBase
{
    private readonly string connectionString;
    public EnrollmentsController(IConfiguration config) => connectionString = config.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Missing connection string");
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        var filter = User.IsInRole("Teacher") ? "c.CreatedByUserId=@uid" : "e.StudentId=@uid";
        await using var cmd = new SqlCommand("SELECT e.CourseId,c.Code,c.Title,e.StudentId,u.Name,e.EnrolledAt FROM dbo.Enrollments e JOIN dbo.Courses c ON c.Id=e.CourseId JOIN dbo.Users u ON u.Id=e.StudentId WHERE " + filter + " ORDER BY c.Code,u.Name", connection);
        cmd.Parameters.Add("@uid", SqlDbType.Int).Value = UserId;
        await using var reader = await cmd.ExecuteReaderAsync();
        var rows = new List<object>();
        while (await reader.ReadAsync()) rows.Add(new { courseId=reader.GetInt32(0), code=reader.GetString(1), title=reader.GetString(2), studentId=reader.GetInt32(3), studentName=reader.GetString(4), enrolledAt=DateTime.SpecifyKind(reader.GetDateTime(5),DateTimeKind.Utc) });
        return Ok(rows);
    }
    [HttpPost("{courseId:int}")]
    [Authorize(Roles="Student")]
    public async Task<IActionResult> Enroll(int courseId)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        using var tx = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        // Lock the student's row for the entire transaction to serialize enrollment requests.
        async Task<int> Scalar(string sql) {
            await using var cmd = new SqlCommand(sql,connection,tx);
            cmd.Parameters.Add("@uid",SqlDbType.Int).Value=UserId;
            cmd.Parameters.Add("@cid",SqlDbType.Int).Value=courseId;
            return Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }
        if(await Scalar("SELECT Id FROM dbo.Users WITH (UPDLOCK,HOLDLOCK) WHERE Id=@uid AND Designation='Student'")==0) return Forbid();
        if(await Scalar("SELECT Id FROM dbo.Courses WITH (HOLDLOCK) WHERE Id=@cid")==0) return NotFound(new {message="Course not found."});
        if(await Scalar("SELECT COUNT(*) FROM dbo.Enrollments WHERE StudentId=@uid AND CourseId=@cid")>0) return Conflict(new {message="Already enrolled in this course."});
        if(await Scalar("SELECT COUNT(*) FROM dbo.Enrollments WHERE StudentId=@uid")>=5) return Conflict(new {message="You may enroll in a maximum of five courses."});
        await Scalar("INSERT INTO dbo.Enrollments(StudentId,CourseId) VALUES(@uid,@cid); SELECT 1;");
        tx.Commit();
        return StatusCode(201,new {message="Enrollment successful."});
    }
    [HttpDelete("{courseId:int}")]
    [Authorize(Roles="Student")]
    public async Task<IActionResult> Unenroll(int courseId)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var cmd = new SqlCommand("DELETE FROM dbo.Enrollments WHERE StudentId=@uid AND CourseId=@cid",connection);
        cmd.Parameters.Add("@uid",SqlDbType.Int).Value=UserId;
        cmd.Parameters.Add("@cid",SqlDbType.Int).Value=courseId;
        return await cmd.ExecuteNonQueryAsync()==0 ? NotFound(new {message="Enrollment not found."}) : NoContent();
    }
}

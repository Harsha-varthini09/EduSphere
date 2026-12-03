
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using EduSphere.Api.DTOs;
using EduSphere.Api.Models;
using Xunit;

namespace EduSphere.Tests;

public class IntegrationTests : IDisposable
{
    private readonly HttpClient client = new()
    {
        BaseAddress = new Uri("https://localhost:44380/")
    };

    [Fact]
    public async Task API_IsRunning()
    {
        var response = await client.GetAsync("api/courses");

        Assert.Equal(HttpStatusCode.Unauthorized,
                     response.StatusCode);
    }

    [Fact]
    public async Task Login_ValidTeacher_ReturnsToken()
    {
        var response = await client.PostAsJsonAsync(
            "api/auth/login",
            new
            {
                email = "teacher@edusphere.test",
                password = "Teacher@123"
            });

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponse>();

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.Equal("Teacher", result.Role);
    }

    [Fact]
    public async Task Login_InvalidCredentials_Returns401()
    {
        var response = await client.PostAsJsonAsync(
            "api/auth/login",
            new
            {
                email = "unknown@example.test",
                password = "InvalidPassword123"
            });

        Assert.Equal(HttpStatusCode.Unauthorized,
                     response.StatusCode);
    }

    [Fact]
    public async Task Login_EmptyCredentials_Returns400()
    {
        var response = await client.PostAsJsonAsync(
            "api/auth/login",
            new
            {
                email = "",
                password = ""
            });

        Assert.Equal(HttpStatusCode.BadRequest,
                     response.StatusCode);
    }

    [Fact]
    public async Task Courses_WithoutToken_Returns401()
    {
        var response = await client.GetAsync("api/courses");

        Assert.Equal(HttpStatusCode.Unauthorized,
                     response.StatusCode);
    }

    [Fact]
    public async Task Teacher_CanRetrieveCourses()
    {
        await LoginAs(
            "teacher@edusphere.test",
            "Teacher@123");

        var response = await client.GetAsync("api/courses");

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);

        var courses = await response.Content
            .ReadFromJsonAsync<List<Course>>();

        Assert.NotNull(courses);
    }

    [Fact]
    public async Task Student_CanRetrieveCourses()
    {
        await LoginAs(
            "student@edusphere.test",
            "Student@123");

        var response = await client.GetAsync("api/courses");

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);
    }

    [Fact]
    public async Task Student_CannotCreateCourse()
    {
        await LoginAs(
            "student@edusphere.test",
            "Student@123");

        var response = await client.PostAsJsonAsync(
            "api/courses",
            new
            {
                code = "TEST101",
                title = "Integration Test Course",
                description = "Testing authorization",
                credits = 3
            });

        Assert.Equal(HttpStatusCode.Forbidden,
                     response.StatusCode);
    }

    [Fact]
    public async Task Student_CanRetrieveEnrollments()
    {
        await LoginAs(
            "student@edusphere.test",
            "Student@123");

        var response = await client.GetAsync(
            "api/enrollments");

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);
    }

    [Fact]
    public async Task Teacher_CanRetrieveEnrollments()
    {
        await LoginAs(
            "teacher@edusphere.test",
            "Teacher@123");

        var response = await client.GetAsync(
            "api/enrollments");

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);
    }

    private async Task LoginAs(string email, string password)
    {
        var response = await client.PostAsJsonAsync(
            "api/auth/login",
            new { email, password });

        Assert.Equal(HttpStatusCode.OK,
                     response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<AuthResponse>();

        Assert.NotNull(result);
        Assert.False(string.IsNullOrEmpty(result.Token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", result.Token);
    }

    public void Dispose()
    {
        client.Dispose();
    }
}

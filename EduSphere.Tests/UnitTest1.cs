
using EduSphere.Api.Data;
using EduSphere.Api.DTOs;
using EduSphere.Api.Models;
using EduSphere.Api.Services;
using EduSphere.Api.Exceptions;
using Moq;
using Xunit;

namespace EduSphere.Tests;

public class AuthenticationTests
{
    private readonly Mock<IUserRepository> users = new();
    private readonly Mock<IPasswordHasher> hasher = new();
    private readonly Mock<ITokenService> tokens = new();

    private AuthService Service =>
        new(users.Object, hasher.Object, tokens.Object);

    private RegisterRequest Registration() => new()
    {
        Name = "Test Student",
        Email = "student@example.test",
        Password = "TestPassword123",
        Designation = "Student",
        DateOfBirth = new DateTime(2000, 1, 1)
    };

    [Fact]
    public async Task Register_ValidUser()
    {
        var request = Registration();

        users.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync((User?)null);

        hasher.Setup(x => x.Hash(request.Password))
            .Returns("mock-hash");

        users.Setup(x => x.CreateAsync(It.IsAny<User>()))
            .ReturnsAsync(1);

        var result = await Service.RegisterAsync(request);

        Assert.Equal(1, result.Id);
        Assert.Equal(request.Email, result.Email);

        users.Verify(x => x.CreateAsync(
            It.Is<User>(u => u.PasswordHash == "mock-hash")),
            Times.Once);
    }

    [Fact]
    public async Task Register_DuplicateEmail()
    {
        var request = Registration();

        users.Setup(x => x.GetByEmailAsync(request.Email))
            .ReturnsAsync(new User());

        await Assert.ThrowsAsync<ConflictException>(
            () => Service.RegisterAsync(request));

        users.Verify(x => x.CreateAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Register_InvalidEmail()
    {
        var request = Registration();
        request.Email = "invalid-email";

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.RegisterAsync(request));
    }

    [Fact]
    public async Task Register_ShortPassword()
    {
        var request = Registration();
        request.Password = "123";

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.RegisterAsync(request));
    }

    [Fact]
    public async Task Register_InvalidRole()
    {
        var request = Registration();
        request.Designation = "Admin";

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.RegisterAsync(request));
    }

    [Fact]
    public async Task Register_FutureDateOfBirth()
    {
        var request = Registration();
        request.DateOfBirth = DateTime.Today.AddDays(1);

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.RegisterAsync(request));
    }

    [Fact]
    public async Task Login_ValidCredentials()
    {
        var user = new User
        {
            Id = 1,
            Name = "Test Student",
            Email = "student@example.test",
            Designation = "Student",
            PasswordHash = "mock-hash"
        };

        users.Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(user);

        hasher.Setup(x => x.Verify("password123", user.PasswordHash))
            .Returns(true);

        tokens.Setup(x => x.CreateToken(user))
            .Returns(("test-token", DateTime.UtcNow.AddHours(1)));

        var result = await Service.LoginAsync(new LoginRequest
        {
            Email = user.Email,
            Password = "password123"
        });

        Assert.Equal("test-token", result.Token);
        Assert.Equal("Student", result.Role);
        Assert.Equal(1, result.UserId);
    }

    [Fact]
    public async Task Login_InvalidPassword()
    {
        users.Setup(x => x.GetByEmailAsync("student@example.test"))
            .ReturnsAsync(new User { PasswordHash = "mock-hash" });

        hasher.Setup(x => x.Verify("wrong", "mock-hash"))
            .Returns(false);

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => Service.LoginAsync(new LoginRequest
            {
                Email = "student@example.test",
                Password = "wrong"
            }));
    }

    [Fact]
    public async Task Login_UnknownEmail()
    {
        users.Setup(x => x.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => Service.LoginAsync(new LoginRequest
            {
                Email = "unknown@example.test",
                Password = "password123"
            }));
    }

    [Fact]
    public async Task Login_EmptyCredentials()
    {
        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.LoginAsync(new LoginRequest()));
    }
}

public class CourseTests
{
    private readonly Mock<ICourseRepository> repository = new();

    private CourseService Service => new(repository.Object);

    private CourseRequest Request() => new()
    {
        Code = "CS101",
        Title = "Computer Science",
        Description = "Introduction to programming",
        Credits = 3
    };

    [Fact]
    public async Task Create_ValidCourse()
    {
        repository.Setup(x => x.CreateAsync(It.IsAny<Course>()))
            .ReturnsAsync(10);

        var result = await Service.CreateAsync(Request(), 1);

        Assert.Equal(10, result.Id);
        Assert.Equal("CS101", result.Code);
        Assert.Equal(1, result.CreatedByUserId);
    }

    [Fact]
    public async Task GetAll_ReturnsCourses()
    {
        repository.Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Course>
            {
                new() { Id = 1, Code = "CS101" },
                new() { Id = 2, Code = "CS102" }
            });

        var result = await Service.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetById_ExistingCourse()
    {
        repository.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Course { Id = 1 });

        var result = await Service.GetByIdAsync(1);

        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetById_MissingCourse()
    {
        repository.Setup(x => x.GetByIdAsync(99))
            .ReturnsAsync((Course?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => Service.GetByIdAsync(99));
    }

    [Fact]
    public async Task Update_ExistingCourse()
    {
        repository.Setup(x => x.UpdateAsync(It.IsAny<Course>()))
            .ReturnsAsync(true);

        var result = await Service.UpdateAsync(1, Request());

        Assert.Equal(1, result.Id);
        Assert.Equal("Computer Science", result.Title);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task Update_MissingCourse()
    {
        repository.Setup(x => x.UpdateAsync(It.IsAny<Course>()))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => Service.UpdateAsync(99, Request()));
    }

    [Fact]
    public async Task Delete_ExistingCourse()
    {
        repository.Setup(x => x.DeleteAsync(1))
            .ReturnsAsync(true);

        await Service.DeleteAsync(1);

        repository.Verify(x => x.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task Delete_MissingCourse()
    {
        repository.Setup(x => x.DeleteAsync(99))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => Service.DeleteAsync(99));
    }

    [Fact]
    public async Task Create_EmptyCourseCode()
    {
        var request = Request();
        request.Code = "";

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_EmptyTitle()
    {
        var request = Request();
        request.Title = "";

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.CreateAsync(request, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(11)]
    public async Task Create_InvalidCredits(int credits)
    {
        var request = Request();
        request.Credits = credits;

        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.CreateAsync(request, 1));
    }

    [Fact]
    public async Task Create_InvalidTeacherId()
    {
        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.CreateAsync(Request(), 0));
    }

    [Fact]
    public async Task Create_NormalizesCourseCode()
    {
        var request = Request();
        request.Code = " cs101 ";

        repository.Setup(x => x.CreateAsync(It.IsAny<Course>()))
            .ReturnsAsync(1);

        var result = await Service.CreateAsync(request, 1);

        Assert.Equal("CS101", result.Code);
    }

    [Fact]
    public async Task GetById_InvalidId()
    {
        await Assert.ThrowsAsync<BadRequestException>(
            () => Service.GetByIdAsync(0));
    }
}

public class PasswordTests
{
    private readonly BcryptPasswordHasher hasher = new();

    [Fact]
    public void Hash_DoesNotStorePlainPassword()
    {
        var hash = hasher.Hash("TestPassword123");

        Assert.NotEqual("TestPassword123", hash);
    }

    [Fact]
    public void Verify_CorrectPassword()
    {
        var hash = hasher.Hash("TestPassword123");

        Assert.True(hasher.Verify("TestPassword123", hash));
    }

    [Fact]
    public void Verify_IncorrectPassword()
    {
        var hash = hasher.Hash("TestPassword123");

        Assert.False(hasher.Verify("WrongPassword", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        var first = hasher.Hash("TestPassword123");
        var second = hasher.Hash("TestPassword123");

        Assert.NotEqual(first, second);
    }
}

public class RoleTests
{
    [Theory]
    [InlineData("Student", true)]
    [InlineData("Teacher", true)]
    [InlineData("Admin", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void ValidateRole(string? role, bool expected)
    {
        Assert.Equal(expected, Roles.IsValid(role));
    }
}

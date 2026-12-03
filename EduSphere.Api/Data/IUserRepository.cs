using EduSphere.Api.Models;

namespace EduSphere.Api.Data;

/// <summary>Data Access Layer contract for users (accounts).</summary>
public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<int> CreateAsync(User user);           // returns new Id
}

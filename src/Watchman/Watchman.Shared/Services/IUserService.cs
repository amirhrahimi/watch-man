using Watchman.Shared.Models;

namespace Watchman.Shared.Services
{
    public interface IUserService
    {
        Task<List<User>> GetUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
    }
}
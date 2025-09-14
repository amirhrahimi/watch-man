using System.Net.Http.Json;
using Watchman.Shared.Models;

namespace Watchman.Shared.Services
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://jsonplaceholder.typicode.com";

        public UserService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            try
            {
                var users = await _httpClient.GetFromJsonAsync<List<User>>($"{BaseUrl}/users");
                return users ?? new List<User>();
            }
            catch (Exception ex)
            {
                // Log the exception (in a real app, use ILogger)
                Console.WriteLine($"Error fetching users: {ex.Message}");
                return new List<User>();
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            try
            {
                var user = await _httpClient.GetFromJsonAsync<User>($"{BaseUrl}/users/{id}");
                return user;
            }
            catch (Exception ex)
            {
                // Log the exception (in a real app, use ILogger)
                Console.WriteLine($"Error fetching user {id}: {ex.Message}");
                return null;
            }
        }
    }
}
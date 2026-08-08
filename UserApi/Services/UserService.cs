using UserApi.Models;

namespace UserApi.Services
{
    public class UserService : IUserService
    {
        static List<User> users = new List<User>
        {
                new Models.User { Id = 1, Name = "Alice", Role = "Admin" },
                new Models.User { Id = 2, Name = "Bob", Role = "User" },
                new Models.User { Id = 3, Name = "Charlie", Role = "User" },
        };
        public async Task<List<User>> GetAllUsersAsync()
            => await Task.FromResult(users);

        public Task<User?> GetUserByIdAsync(int id)
        {
            var result = users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(result);
        }

        public Task<User> CreateUserAsync(User user)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteUserAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateUserAsync(int id, User user)
        {
            throw new NotImplementedException();
        }
    }
}

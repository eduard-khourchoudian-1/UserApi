using Microsoft.EntityFrameworkCore;
using UserApi.Data;
using UserApi.Dtos;
using UserApi.Models;

namespace UserApi.Services
{
    public class UserService(AppDbContext db) : IUserService
    {
        public async Task<List<UserResponseDto>> GetAllUsersAsync()
            => await db.Users.Select(u => new UserResponseDto
            {
                Id = u.Id,
                Name = u.Name,
                Role = u.Role
            }).ToListAsync();
        

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var result = await db.Users.FindAsync(id);
            if (result == null)
            {
                return null;
            }
            return new UserResponseDto
            {
                Id = result.Id,
                Name = result.Name,
                Role = result.Role
            };
        }

        public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto createUserDto)
        {
            var user = new User
            {
                Name = createUserDto.Name,
                Role = createUserDto.Role
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Role = user.Role
            };
        }

        public async Task<bool> UpdateUserAsync(int id, UpdateUserRequestDto updateUserDto)
        {
            var existingUser = await db.Users.FindAsync(id);
            if (existingUser == null)
            {
                return false;
            }
            existingUser.Name = updateUserDto.Name;
            existingUser.Role = updateUserDto.Role;
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await db.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }
            db.Users.Remove(user);
            await db.SaveChangesAsync();
            return true;
        }
    }
}

using UserApi.Dtos;
using UserApi.Models;

namespace UserApi.Services
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<UserResponseDto?> GetUserByIdAsync(int id);
        Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto createUserDto);
        Task<bool> UpdateUserAsync(int id, UpdateUserRequestDto updateUserDto);
        Task<bool> DeleteUserAsync(int id);
    }
}

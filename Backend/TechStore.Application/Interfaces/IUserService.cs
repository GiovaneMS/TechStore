
using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync(string nomeOuEmail);
        Task<UserDto> GetByIdAsync(int id);
        Task<UserDto> CreateAsync(UserCreateDto userDto, int creatingUserId);
        Task UpdateAsync(int id, UserUpdateDto userDto, int updatingUserId);
        Task DeleteAsync(int id);
    }
}

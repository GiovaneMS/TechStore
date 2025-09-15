
using System.Threading.Tasks;
using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileDto> GetProfileAsync(int userId);
        Task UpdateProfileAsync(int userId, ProfileUpdateDto profileUpdateDto);
        Task ChangePasswordAsync(int userId, ChangePasswordDto changePasswordDto);
    }
}

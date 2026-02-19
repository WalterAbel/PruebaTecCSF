using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<LoginResponseDto> RegisterAsync(RegisterDto dto);
        string GenerateJwtToken(string username, string role);
    }
}

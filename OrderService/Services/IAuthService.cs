using OrderService.Models.DTOs;
using OrderService.Models;

namespace OrderService.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterDto request);
        Task<string?> LoginAsync(LoginDto request);
    }
}
//     var tokenDescriptor = new SecurityTokenDescriptor
using static OrderService.Models.User;

namespace OrderService.Models.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ConfirmPassword { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
    }
}
